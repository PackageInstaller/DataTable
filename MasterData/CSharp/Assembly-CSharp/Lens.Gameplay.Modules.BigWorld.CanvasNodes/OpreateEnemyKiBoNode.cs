using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("操作敌方AI节点")]
[Name("操作敌方AI节点", 0)]
public class OpreateEnemyKiBoNode : ActionTask
{
	public BBParameter<object> enemyPlayerEntity;

	[Name("是否停止", 0)]
	public bool isStop;

	protected override string info
	{
		get
		{
			if (!isStop)
			{
				return "启动敌方AI节点";
			}
			return "停止敌方AI节点";
		}
	}

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
	}

	protected override void OnUpdate()
	{
		AliveEntity aliveEntity = (enemyPlayerEntity.value as EntityHandle)?.GetEntity<AliveEntity>();
		BehaviourTreeOwner behaviourTreeOwner = aliveEntity?.ai;
		if (aliveEntity != null && !(behaviourTreeOwner == null))
		{
			if (isStop)
			{
				behaviourTreeOwner.StopBehaviour();
			}
			else
			{
				behaviourTreeOwner.StartBehaviour();
				behaviourTreeOwner.StartGraph();
			}
			EndAction();
		}
	}
}
