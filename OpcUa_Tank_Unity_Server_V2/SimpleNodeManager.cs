using Opc.Ua;
using Opc.Ua.Server;
using System;
using System.Collections.Generic;

namespace MiScadaWpf
{
    public class SimpleNodeManager : CustomNodeManager2
    {
        private ushort _namespaceIndex;
        private readonly PlantVariables _vars;

        public Dictionary<string, BaseDataVariableState> Variables { get; } = new();

        public SimpleNodeManager(IServerInternal server, ApplicationConfiguration config, PlantVariables vars)
            : base(server, config, "urn:MiScadaWpf")
        {
            _vars = vars;
        }

        // ============================================================
        // CREACIÓN DE NODOS OPC UA
        // ============================================================
        public override void CreateAddressSpace(IDictionary<NodeId, IList<IReference>> externalReferences)
        {
            _namespaceIndex = Server.NamespaceUris.GetIndexOrAppend("urn:MiScadaWpf");

            var folder = new FolderState(null)
            {
                NodeId = new NodeId("Plant", _namespaceIndex),
                BrowseName = new QualifiedName("Plant", _namespaceIndex),
                DisplayName = "Plant",
                TypeDefinitionId = ObjectTypeIds.FolderType
            };

            if (!externalReferences.TryGetValue(ObjectIds.ObjectsFolder, out IList<IReference> references))
            {
                externalReferences[ObjectIds.ObjectsFolder] = references = new List<IReference>();
            }

            folder.AddReference(ReferenceTypeIds.Organizes, true, ObjectIds.ObjectsFolder);
            references.Add(new NodeStateReference(ReferenceTypeIds.Organizes, false, folder.NodeId));

            AddPredefinedNode(SystemContext, folder);

            var root = FindPredefinedNode(ObjectIds.ObjectsFolder, typeof(FolderState)) as FolderState;
            root?.AddChild(folder);

            // ================= ACTUADORES (WRITE) =================
            CreateVar(folder, "B100_On", DataTypeIds.Boolean, true);
            CreateVar(folder, "B100_Speed", DataTypeIds.Double, true);

            CreateVar(folder, "B101_On", DataTypeIds.Boolean, true);
            CreateVar(folder, "B101_Speed", DataTypeIds.Double, true);

            CreateVar(folder, "B200_On", DataTypeIds.Boolean, true);
            CreateVar(folder, "B200_Speed", DataTypeIds.Double, true);

            CreateVar(folder, "B300_On", DataTypeIds.Boolean, true);
            CreateVar(folder, "B300_Speed", DataTypeIds.Double, true);

            CreateVar(folder, "TV400_Open", DataTypeIds.Double, true);
            CreateVar(folder, "LV200_Open", DataTypeIds.Double, true);
            CreateVar(folder, "LV201_Open", DataTypeIds.Double, true);
            CreateVar(folder, "FV300_Open", DataTypeIds.Double, true);

            CreateVar(folder, "XV105_Open", DataTypeIds.Boolean, true);
            CreateVar(folder, "XV203_Open", DataTypeIds.Boolean, true);
            CreateVar(folder, "XV202_Open", DataTypeIds.Boolean, true);
            CreateVar(folder, "XV302_Open", DataTypeIds.Boolean, true);
            CreateVar(folder, "XV304_Open", DataTypeIds.Boolean, true);

            CreateVar(folder, "Heater_On", DataTypeIds.Boolean, true);

            // ================= SOLO LECTURA =================
            CreateVar(folder, "MV_Open", DataTypeIds.Boolean, false);

            CreateVar(folder, "T1_VolumeL", DataTypeIds.Double, false);
            CreateVar(folder, "T2_VolumeL", DataTypeIds.Double, false);
            CreateVar(folder, "T3_VolumeL", DataTypeIds.Double, false);

            CreateVar(folder, "T1_LevelPercent", DataTypeIds.Double, false);
            CreateVar(folder, "T2_LevelPercent", DataTypeIds.Double, false);
            CreateVar(folder, "T3_LevelPercent", DataTypeIds.Double, false);

            CreateVar(folder, "T1_TempC", DataTypeIds.Double, false);
            CreateVar(folder, "TT400_ReturnTempC", DataTypeIds.Double, false);

            CreateVar(folder, "AutoMode", DataTypeIds.Boolean, false);

            SyncFromPlantVariables();
        }

        // ============================================================
        // CREAR VARIABLE OPC
        // ============================================================
        private void CreateVar(NodeState folder, string name, NodeId type, bool writable)
        {
            var variable = new BaseDataVariableState(folder)
            {
                NodeId = new NodeId(name, _namespaceIndex),
                BrowseName = new QualifiedName(name, _namespaceIndex),
                DisplayName = name,
                DataType = type,
                ValueRank = ValueRanks.Scalar,
                Value = GetValue(name),
                AccessLevel = writable ? AccessLevels.CurrentReadOrWrite : AccessLevels.CurrentRead,
                UserAccessLevel = writable ? AccessLevels.CurrentReadOrWrite : AccessLevels.CurrentRead
            };

            folder.AddChild(variable);
            AddPredefinedNode(SystemContext, variable);
            Variables[name] = variable;
        }

        // ============================================================
        // LEER VALORES DESDE _vars
        // ============================================================
        private object GetValue(string name)
        {
            return name switch
            {
                "B100_On" => _vars.B100_On,
                "B100_Speed" => _vars.B100_Speed,

                "B101_On" => _vars.B101_On,
                "B101_Speed" => _vars.B101_Speed,

                "B200_On" => _vars.B200_On,
                "B200_Speed" => _vars.B200_Speed,

                "B300_On" => _vars.B300_On,
                "B300_Speed" => _vars.B300_Speed,

                "TV400_Open" => _vars.TV400_Open,
                "LV200_Open" => _vars.LV200_Open,
                "LV201_Open" => _vars.LV201_Open,
                "FV300_Open" => _vars.FV300_Open,

                "XV105_Open" => _vars.XV105_Open,
                "XV203_Open" => _vars.XV203_Open,
                "XV202_Open" => _vars.XV202_Open,
                "XV302_Open" => _vars.XV302_Open,
                "XV304_Open" => _vars.XV304_Open,

                "Heater_On" => _vars.Heater_On,
                "MV_Open" => _vars.MV_Open,

                "T1_VolumeL" => _vars.T1_VolumeL,
                "T2_VolumeL" => _vars.T2_VolumeL,
                "T3_VolumeL" => _vars.T3_VolumeL,

                "T1_LevelPercent" => _vars.T1_LevelPercent,
                "T2_LevelPercent" => _vars.T2_LevelPercent,
                "T3_LevelPercent" => _vars.T3_LevelPercent,

                "T1_TempC" => _vars.T1_TempC,
                "TT400_ReturnTempC" => _vars.TT400_ReturnTempC,

                "AutoMode" => _vars.AutoMode,
                _ => 0
            };
        }

        // ============================================================
        // OPC UA WRITE (LA PARTE IMPORTANTE)
        // ============================================================
        public override void Write(
            OperationContext context,
            IList<WriteValue> nodesToWrite,
            IList<ServiceResult> errors)
        {
            base.Write(context, nodesToWrite, errors);

            for (int i = 0; i < nodesToWrite.Count; i++)
            {
                var nodeToWrite = nodesToWrite[i];

                if (errors[i] != null && StatusCode.IsBad(errors[i].StatusCode))
                    continue;

                string name = nodeToWrite.NodeId.Identifier.ToString();
                object value = nodeToWrite.Value.Value;

                try
                {
                    switch (name)
                    {
                        case "B100_On": _vars.B100_On = Convert.ToBoolean(value); break;
                        case "B100_Speed": _vars.B100_Speed = Math.Clamp(Convert.ToDouble(value), 0, 100); break;

                        case "B101_On": _vars.B101_On = Convert.ToBoolean(value); break;
                        case "B101_Speed": _vars.B101_Speed = Math.Clamp(Convert.ToDouble(value), 0, 100); break;

                        case "B200_On": _vars.B200_On = Convert.ToBoolean(value); break;
                        case "B200_Speed": _vars.B200_Speed = Math.Clamp(Convert.ToDouble(value), 0, 100); break;

                        case "B300_On": _vars.B300_On = Convert.ToBoolean(value); break;
                        case "B300_Speed": _vars.B300_Speed = Math.Clamp(Convert.ToDouble(value), 0, 100); break;

                        case "TV400_Open": _vars.TV400_Open = Math.Clamp(Convert.ToDouble(value), 0, 100); break;
                        case "LV200_Open": _vars.LV200_Open = Math.Clamp(Convert.ToDouble(value), 0, 100); break;
                        case "LV201_Open": _vars.LV201_Open = Math.Clamp(Convert.ToDouble(value), 0, 100); break;
                        case "FV300_Open": _vars.FV300_Open = Math.Clamp(Convert.ToDouble(value), 0, 100); break;

                        case "XV105_Open": _vars.XV105_Open = Convert.ToBoolean(value); break;
                        case "XV203_Open": _vars.XV203_Open = Convert.ToBoolean(value); break;
                        case "XV202_Open": _vars.XV202_Open = Convert.ToBoolean(value); break;
                        case "XV302_Open": _vars.XV302_Open = Convert.ToBoolean(value); break;
                        case "XV304_Open": _vars.XV304_Open = Convert.ToBoolean(value); break;

                        case "Heater_On": _vars.Heater_On = Convert.ToBoolean(value); break;

                        default:
                            continue;
                    }

                    if (Variables.TryGetValue(name, out var variable))
                    {
                        variable.Value = value;
                        variable.Timestamp = DateTime.UtcNow;
                        variable.ClearChangeMasks(SystemContext, false);
                    }
                }
                catch
                {
                    errors[i] = StatusCodes.BadTypeMismatch;
                }
            }
        }

        // ============================================================
        // SINCRONIZACIÓN VARS → OPC
        // ============================================================
        public void SyncFromPlantVariables()
        {
            foreach (var kv in Variables)
            {
                kv.Value.Value = GetValue(kv.Key);
                kv.Value.Timestamp = DateTime.UtcNow;
                kv.Value.ClearChangeMasks(SystemContext, false);
            }
        }
    }
}