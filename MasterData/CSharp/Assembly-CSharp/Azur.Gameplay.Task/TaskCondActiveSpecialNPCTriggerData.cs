using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondActiveSpecialNPCTriggerData : TaskConditionBaseData
{
	[ProtoMember(16301)]
	public long createNpcId { get; set; }

	[ProtoMember(16302)]
	public TaskBaseOverrideData npcData { get; set; }

	[ProtoMember(16303)]
	public bool isNowCreate { get; set; }

	[ProtoMember(16304)]
	public int rangeLength { get; set; }

	[ProtoMember(16305)]
	public bool isRangeCheck { get; set; }

	[ProtoMember(16306)]
	public bool isDestroySpecialNpc { get; set; }

	[ProtoMember(16307)]
	public int specialNpcType { get; set; }

	[ProtoMember(16308)]
	public bool hasTime { get; set; }

	[ProtoMember(16309)]
	public int startTime { get; set; }

	[ProtoMember(16310)]
	public int endTime { get; set; }

	[ProtoMember(16311)]
	public string chestBtnText { get; set; }

	[ProtoMember(16312)]
	public int interactID { get; set; }

	[ProtoMember(16313)]
	public List<TaskCondActiveSpecialNPCTriggerChestItemData> chestItemDatas { get; set; }
}
