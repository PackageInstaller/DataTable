using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("加载敌方AI节点")]
[Name("加载敌方AI节点", 0)]
public class EnemyKiBoCreateAINode : ActionTask
{
	public bool isDestory;

	[Name("敌方出怪AI配置", 0)]
	public BBParameter<string> aiPath;

	[Name("敌方AI节点的挂载单位", 0)]
	public BBParameter<object> enemyPlayer;

	protected override string info
	{
		get
		{
			if (!isDestory)
			{
				return "生成敌方petAI节点";
			}
			return "销毁敌方petAI节点";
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
		if (string.IsNullOrEmpty(aiPath.value))
		{
			aiPath.value = "Config/Battle/BehaviorTree/ast_battleExampleTree.asset";
		}
		AliveEntity aliveEntity = (enemyPlayer.value as EntityHandle).GetEntity<AliveEntity>();
		if (isDestory)
		{
			if (aliveEntity != null && aliveEntity.ai != null)
			{
				BehaviourTreeOwner ai = aliveEntity.ai;
				ai.StopBehaviour();
				Object.DestroyImmediate(ai);
			}
			EndAction();
		}
		else
		{
			LoadAI();
		}
	}

	private void LoadAI()
	{
		GraphManager.StoreOne(enemyPlayer.value as EntityHandle, aiPath.value.GetHashCode(), aiPath.value, () =>
		{
			BehaviourTree graph = GraphManager.Get(aiPath.value) as BehaviourTree;
			LoadBehaviourTree(graph);
		}, ExternalManager.ELoadMode.Sync);
	}

	private void LoadBehaviourTree(BehaviourTree graph)
	{
		(enemyPlayer.value as EntityHandle).GetEntity<PlayerEntity>().data.AddTempAiPath(aiPath.value.GetHashCode());
		if (graph == null)
		{
			LogManager.LogError("奇波敌方AI加载从路径[" + aiPath.value + "]加载行为树失败");
			return;
		}
		BehaviourTreeOwner behaviourTreeOwner = (enemyPlayer.value as EntityHandle).GetEntity<AliveEntity>().data.transform.gameObject.AddComponent<BehaviourTreeOwner>();
		behaviourTreeOwner.updateMode = Graph.UpdateMode.Manual;
		behaviourTreeOwner.graph = graph;
		behaviourTreeOwner.entityHandle = enemyPlayer.value as EntityHandle;
		(enemyPlayer.value as EntityHandle).GetEntity<AliveEntity>().ai = behaviourTreeOwner;
		behaviourTreeOwner.firstActivation = GraphOwner.FirstActivation.Async;
		behaviourTreeOwner.disableAction = GraphOwner.DisableAction.PauseBehaviour;
		behaviourTreeOwner.Initialize();
		EndAction();
	}
}
