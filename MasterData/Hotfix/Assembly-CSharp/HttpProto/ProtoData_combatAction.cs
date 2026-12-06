using System;
using BProto.V.Combat;

namespace HttpProto;

[Serializable]
public class ProtoData_combatAction
{
	public CombatCmdType cmd_type;

	public uint frame_number;

	public uint remote_serial;
}
