using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Dungeon.Runtime.Datas;

public class DungeonGraphData
{
	public enum EDungeonGraphStatus
	{
		[InspectorName("初始状态")]
		DungeonGraphStatus_None,
		[InspectorName("副本开始（暂无")]
		DungeonGraphStatus_Start,
		[InspectorName("副本运行(暂无")]
		DungeonGraphStatus_Running,
		[InspectorName("副本胜利")]
		DungeonGraphStatus_Win,
		[InspectorName("副本失败")]
		DungeonGraphStatus_Lose,
		[InspectorName("玩法开始")]
		DungeonGraphPlayingStatus_Start,
		[InspectorName("玩法结束")]
		DungeonGraphPlayingStatus_End,
		[InspectorName("领取奖励")]
		DungeonGraphPlayingStatus_ClaimReward,
		[InspectorName("世界物体死亡")]
		DungeonGraphPlayingStatus_WorldObjectDie,
		[InspectorName("Entity死亡")]
		DungeonGraphPlayingStatus_EntityDead
	}

	public class DungeonGraphInternalEventData : IInternalEvent, IClass
	{
		public EDungeonGraphStatus dungeonStatus;

		public int dungeonStage;

		public int worldObjId;

		public int worldId;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			dungeonStatus = EDungeonGraphStatus.DungeonGraphStatus_None;
			worldObjId = 0;
		}
	}
}
