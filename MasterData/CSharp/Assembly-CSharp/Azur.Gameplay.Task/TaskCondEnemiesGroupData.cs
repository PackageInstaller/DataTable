using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondEnemiesGroupData : TaskConditionBaseData
{
	[ProtoMember(16001)]
	public List<TaskEnemiesOverrideData> enemiesDatas { get; set; }

	[ProtoMember(16002)]
	public bool allEnter { get; set; }

	[ProtoMember(16003)]
	public bool isAllForce { get; set; }

	[ProtoMember(16004)]
	public int findLength { get; set; }

	[ProtoMember(16005)]
	public bool isOverrideFinde { get; set; }

	[ProtoMember(16006)]
	public bool useExistEnemy { get; set; }

	[ProtoMember(16007)]
	public long createNpcId { get; set; }
}
