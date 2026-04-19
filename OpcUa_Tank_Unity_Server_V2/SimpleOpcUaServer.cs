using Opc.Ua;
using Opc.Ua.Server;
namespace MiScadaWpf
{
    public class SimpleOpcUaServer : StandardServer
    {
        private readonly PlantVariables _vars;

        public SimpleNodeManager NodeManagerRef { get; private set; }

        public SimpleOpcUaServer(PlantVariables vars)
        {
            _vars = vars;
        }

        protected override MasterNodeManager CreateMasterNodeManager(
            IServerInternal server,
            ApplicationConfiguration config)
        {
            NodeManagerRef = new SimpleNodeManager(server, config, _vars);

            return new MasterNodeManager(
                server,
                config,
                null,
                NodeManagerRef);
        }
    }
}