using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldPlayable.TaskEscort;

[Serializable]
public class CheckpointConfig
{
	[Name("目标行为树State", 0)]
	public int targetBevTreeState;

	[Name("怪物Tag", 0)]
	public BBParameter<string> enemyTag;

	[Name("检查点Tag", 0)]
	[Description("npc到达该位置后会停下,直到怪物组被消灭,所以一般位于怪物组之前")]
	public BBParameter<string> checkpointTag;

	[Name("到达距离阈值", 0)]
	public BBParameter<float> checkpointDisThreshold;

	public CheckpointData GetCheckpointData()
	{
		return new CheckpointData
		{
			targetBevTreeState = targetBevTreeState,
			enemyTag = enemyTag.value,
			checkpointTag = checkpointTag.value,
			checkpointDisThreshold = checkpointDisThreshold.value
		};
	}
}
