using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoRing/Action")]
[Description("加载奇波擂台Npc AI节点")]
[Name("加载Npc AI节点", 0)]
public class KiboRingNpcAi : ActionTask
{
	public bool isDestory;

	[Name("敌方Npc AI配置", 0)]
	public BBParameter<string> aiPath;

	public BBParameter<int> npcEntityId;

	public BBParameter<object> npcEntity;

	private EntityHandle npc;

	protected override string info
	{
		get
		{
			if (!isDestory)
			{
				return "生成敌方Npc AI节点";
			}
			return "销毁敌方Npc AI节点";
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
			aiPath.value = "Config/Battle/BehaviorTree/ast_battleKiboRing_npc.asset";
		}
		npcEntity.value = EntityManager.GetEntity(npcEntityId.value);
		AliveEntity aliveEntity = (npcEntity.value as EntityHandle).GetEntity<AliveEntity>();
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
		GraphManager.StoreOne(npc, aiPath.value.GetHashCode(), aiPath.value, () =>
		{
			BehaviourTree graph = GraphManager.Get(aiPath.value) as BehaviourTree;
			LoadBehaviourTree(graph);
		}, ExternalManager.ELoadMode.Sync);
	}

	private void LoadBehaviourTree(BehaviourTree graph)
	{
		npc.GetEntity<KiBoNpcEntity>().AddTempAiPath(aiPath.value.GetHashCode());
		if (graph == null)
		{
			LogManager.LogError("奇波npc AI加载从路径[" + aiPath.value + "]加载行为树失败");
			return;
		}
		BehaviourTreeOwner behaviourTreeOwner = npc.GetEntity<KiBoNpcEntity>().data.transform.gameObject.AddComponent<BehaviourTreeOwner>();
		behaviourTreeOwner.updateMode = Graph.UpdateMode.Manual;
		behaviourTreeOwner.graph = graph;
		behaviourTreeOwner.entityHandle = npc;
		npc.GetEntity<KiBoNpcEntity>().ai = behaviourTreeOwner;
		behaviourTreeOwner.firstActivation = GraphOwner.FirstActivation.OnStart;
		behaviourTreeOwner.disableAction = GraphOwner.DisableAction.PauseBehaviour;
		behaviourTreeOwner.Initialize();
		EndAction();
	}
}
