using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置 EntityScene 状态", 0)]
[Category("WorldNodes/Functions/Entity")]
[Description("设置 EntityScene 状态")]
public class EntitySetSceneState : WorldFlowNode
{
	[Name("EntityScene Type", 0)]
	public ValueInput<Lens.Gameplay.Modules.BigWorld.EEntityScene> m_SceneType;

	[Name("目标EntityId列表", 0)]
	public ValueInput<List<int>> m_EntityIdList;

	[Name("设置阵营", 0)]
	public ValueInput<ECampType> m_Camp;

	private FlowOutput m_SuccessOutput;

	protected override void RegisterPorts()
	{
		AddFlowInput("设置", OnInput);
		m_SceneType = AddValueInput<Lens.Gameplay.Modules.BigWorld.EEntityScene>("SceneType");
		m_EntityIdList = AddValueInput<List<int>>("目标EntityID列表");
		m_Camp = AddValueInput<ECampType>("设置阵营");
		m_SuccessOutput = AddFlowOutput("成功");
	}

	protected void OnInput(Flow flow)
	{
		Sync(m_EntityIdList.value, m_SceneType.value);
		for (int i = 0; i < m_EntityIdList.value.Count; i++)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(m_EntityIdList.value.get_Item(i));
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is MonsterEntity monsterEntity)
			{
				switch (m_SceneType.value)
				{
				case Lens.Gameplay.Modules.BigWorld.EEntityScene.BattlePerform:
					monsterEntity.CutToBattlePerform();
					break;
				case Lens.Gameplay.Modules.BigWorld.EEntityScene.World:
					monsterEntity.CutOutBattlePerform();
					break;
				}
				if (m_Camp.value != ECampType.None)
				{
					monsterEntity.data?.SetCampType(m_Camp.value);
				}
			}
		}
		m_SuccessOutput.Call(flow);
	}

	private void Sync(List<int> entityIdList, Lens.Gameplay.Modules.BigWorld.EEntityScene cSceneType)
	{
		if (entityIdList == null || entityIdList.Count == 0)
		{
			return;
		}
		Protocal.Cs.EEntityScene scene = Protocal.Cs.EEntityScene.None;
		switch (cSceneType)
		{
		case Lens.Gameplay.Modules.BigWorld.EEntityScene.World:
			scene = Protocal.Cs.EEntityScene.World;
			break;
		case Lens.Gameplay.Modules.BigWorld.EEntityScene.BattlePerform:
			scene = Protocal.Cs.EEntityScene.BattlePerform;
			break;
		}
		CSMonsterScene cSMonsterScene = ProtoFactory.Get<CSMonsterScene>();
		foreach (int entityId in entityIdList)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(entityId);
			if (entityHandle != null && entityHandle.entity != null && entityHandle.entity is MonsterEntity monsterEntity)
			{
				MonsterSceneInfo monsterSceneInfo = ProtoFactory.Get<MonsterSceneInfo>();
				monsterSceneInfo.tarId = monsterEntity.data.UUID;
				monsterSceneInfo.scene = scene;
				cSMonsterScene.infos.Add(monsterSceneInfo);
			}
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMonsterSceneChange, cSMonsterScene);
	}
}
