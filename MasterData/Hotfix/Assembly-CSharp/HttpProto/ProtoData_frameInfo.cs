using System;

namespace HttpProto;

[Serializable]
public class ProtoData_frameInfo
{
	public ProtoData_combatAction[] combat_actions;

	public uint frame_id;

	public long frame_time;

	public ProtoData_combatAction[] _combat_actions => combat_actions ?? new ProtoData_combatAction[0];
}
