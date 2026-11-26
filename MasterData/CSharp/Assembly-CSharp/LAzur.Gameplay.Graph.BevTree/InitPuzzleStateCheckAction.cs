using Azur.Gameplay.Graph.BevTree;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace LAzur.Gameplay.Graph.BevTree;

[Name("初始化自身玩法状态", 0)]
[Description("初始化自身玩法状态")]
public class InitPuzzleStateCheckAction : CommonOneBaseAction
{
	[Name("当前状态", 0)]
	public BBParameter<int> stateStep;

	[Name("本次是否完成", 0)]
	public BBParameter<bool> isComplete;

	[Name("是否结束", 0)]
	public BBParameter<bool> isFinish;

	protected override bool OnPlay()
	{
		stateStep.value = GetState();
		isComplete.value = GetIsComplete();
		isFinish.value = GetIsFinish();
		return true;
	}

	private bool GetIsComplete()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			return playableUnit.stateComplete;
		}
		if (entity == null)
		{
			return false;
		}
		return GraphHelper.GetGraphContinerComplate(EntityManager.GetEntity(entity.GetEntity<AliveEntity>().data.entityId), graphTarget);
	}

	private bool GetIsFinish()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			return playableUnit.IsFinish();
		}
		if (entity == null)
		{
			return false;
		}
		return GraphHelper.GetGraphContinerComplate(EntityManager.GetEntity(entity.GetEntity<AliveEntity>().data.entityId), graphTarget);
	}

	private int GetState()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null)
		{
			return playableUnit.stateStep;
		}
		if (entity == null)
		{
			return 0;
		}
		return GraphHelper.GetGraphContinerState(EntityManager.GetEntity(entity.GetEntity<AliveEntity>().data.entityId), graphTarget);
	}
}
