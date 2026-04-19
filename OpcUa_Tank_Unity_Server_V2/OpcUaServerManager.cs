using Opc.Ua;
using Opc.Ua.Configuration;
using Opc.Ua.Security.Certificates;
using System;
using System.Threading.Tasks;
using MiScadaWpf;

namespace MiScadaWpf
{
    public class OpcUaServerManager
    {
        private ApplicationInstance _app;
        private SimpleOpcUaServer _server;
        private PlantVariables _vars;

        public string Endpoint => "opc.tcp://127.0.0.1:50000";
        public bool IsRunning => _server != null;

        public SimpleNodeManager NodeManager => _server?.NodeManagerRef;

        public void SetPlantVariables(PlantVariables vars)
        {
            _vars = vars;
        }

        public async Task Start()
        {
            if (_server != null) return;
            if (_vars == null) throw new InvalidOperationException("PlantVariables no está asignado.");

            _app = new ApplicationInstance
            {
                ApplicationName = "MiScadaWpfOpcUaServer",
                ApplicationType = ApplicationType.Server
            };

            var config = new ApplicationConfiguration
            {
                ApplicationName = "MiScadaWpfOpcUaServer",
                ApplicationType = ApplicationType.Server,
                ApplicationUri = "urn:localhost:MiScadaWpfOpcUaServer",

                ServerConfiguration = new ServerConfiguration
                {
                    BaseAddresses = { Endpoint },
                    SecurityPolicies = new ServerSecurityPolicyCollection
                    {
                        new ServerSecurityPolicy
                        {
                            SecurityMode = MessageSecurityMode.None,
                            SecurityPolicyUri = SecurityPolicies.None
                        }
                    },
                    UserTokenPolicies = new UserTokenPolicyCollection
                    {
                        new UserTokenPolicy(UserTokenType.Anonymous)
                    }
                },

                SecurityConfiguration = new SecurityConfiguration
                {
                    ApplicationCertificate = new CertificateIdentifier
                    {
                        StoreType = "Directory",
                        StorePath = "CertificateStores",
                        SubjectName = "CN=MiScadaWpfOpcUaServer"
                    },

                    TrustedPeerCertificates = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = "CertificateStores"
                    },

                    TrustedIssuerCertificates = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = "CertificateStores"
                    },

                    RejectedCertificateStore = new CertificateTrustList
                    {
                        StoreType = "Directory",
                        StorePath = "CertificateStores/Rejected"
                    },

                    AutoAcceptUntrustedCertificates = true
                },

                TransportQuotas = new TransportQuotas(),
                TraceConfiguration = new TraceConfiguration()
            };

            await config.Validate(ApplicationType.Server);
            _app.ApplicationConfiguration = config;

            var cert = await config.SecurityConfiguration.ApplicationCertificate.Find(true);

            if (cert == null)
            {
                var builder = CertificateFactory.CreateCertificate("CN=MiScadaWpfOpcUaServer");
                builder.SetNotBefore(DateTime.UtcNow.AddDays(-1));
                builder.SetNotAfter(DateTime.UtcNow.AddYears(5));
                builder.SetRSAKeySize(2048);
                cert = builder.CreateForRSA();
            }

            config.SecurityConfiguration.ApplicationCertificate.Certificate = cert;

            _server = new SimpleOpcUaServer(_vars);
            await _app.Start(_server);
        }

        public void Stop()
        {
            _server?.Stop();
            _server = null;
        }

        public void SyncVariablesToOpcNodes()
        {
            NodeManager?.SyncFromPlantVariables();
        }
    }
}