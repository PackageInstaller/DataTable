#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("引导创建目标点", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Action_SpawnDirectionPoint : Flow_Guide_Action_UIBase
{
	[ParadoxNotion.Design.Header("交互物生成坐标")]
	public Vector3 TargetPos;

	[ParadoxNotion.Design.Header("是否创建目标点")]
	public bool MarkTheDestination = true;

	[ParadoxNotion.Design.Header("唯一id，用于后续取消寻路点使用")]
	public int SourceId;

	public override string name
	{
		get
		{
			if (MarkTheDestination)
			{
				return $"引导创建目标点[LevelMissionNavigation Id:999999] \n SourceId:{SourceId} \n TargetPos:{TargetPos}";
			}
			return $"引导删除目标点 \n SourceId:{SourceId} \n TargetPos:{TargetPos}";
		}
	}

	public override void Invoke()
	{
		if (SourceId <= 0)
		{
			CSnapLogInstance.Error($"[Flow_Guide_Action_SpawnDirectionPoint] 目标点 SourceId:{SourceId} <= 0, 不符合规则！！！");
			return;
		}
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		DirectionGuideService service = world.GetService<DirectionGuideService>("DirectionGuideService");
		if (MarkTheDestination)
		{
			DirectionGuideSpawnData _spawnData = new DirectionGuideSpawnData
			{
				NavigationId = 999999,
				LevelType = EDirectionGuideLevelType.LevelMission,
				SourceId = (uint)SourceId,
				SubSourceId = 0L,
				ForceTargetPos = TargetPos,
				TargetEntityId = 0u
			};
			service.AddDirectionGuide(world, ref _spawnData);
		}
		else
		{
			service.RemoveDirectionGuide(world, EDirectionGuideLevelType.LevelMission, (uint)SourceId);
		}
	}
}
