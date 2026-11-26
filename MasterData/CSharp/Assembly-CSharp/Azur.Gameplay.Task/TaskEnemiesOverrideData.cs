using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskEnemiesOverrideData : TaskBaseOverrideData
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskEnemiesOverrideData;

	[ProtoMember(520601)]
	public int enemiesGroupId { get; set; }

	[ProtoMember(520603)]
	public bool isForcedBattle { get; set; }

	[ProtoMember(520604)]
	public int battleLength { get; set; }

	[ProtoMember(520605)]
	public int posAssetId { get; set; }

	[ProtoMember(520606)]
	public int invisibleLength { get; set; }

	[ProtoMember(520607)]
	public int battlePreStoryId { get; set; }

	[ProtoMember(520608)]
	public bool needStoryDoneThenBattle { get; set; }

	[ProtoMember(520609)]
	public bool needMultiPlayStoryInOnceLogin { get; set; }

	[ProtoMember(520610)]
	public bool useInlineEnemySlots { get; set; }

	[ProtoMember(520611)]
	public List<TaskEnemyDisplaySlotData> enemySlots { get; set; }

	[ProtoMember(520612)]
	public float corpseTime { get; set; }

	[ProtoMember(520613)]
	public int worldMapId { get; set; }

	public IReadOnlyList<EnemyDisplaySlot> GetInlineEnemyDisplaySlots()
	{
		if (enemySlots == null || enemySlots.Count <= 0)
		{
			return null;
		}
		List<EnemyDisplaySlot> list = new List<EnemyDisplaySlot>(enemySlots.Count);
		for (int i = 0; i < enemySlots.Count; i++)
		{
			list.Add(enemySlots.get_Item(i).ToEnemyDisplaySlot());
		}
		return list;
	}
}
