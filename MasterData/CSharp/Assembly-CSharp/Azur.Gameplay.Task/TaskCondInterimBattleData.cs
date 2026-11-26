using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondInterimBattleData : TaskConditionBaseData
{
	[ProtoMember(14601)]
	public List<int> heroTeam { get; set; }

	[ProtoMember(14602)]
	public int configBattleId { get; set; }
}
