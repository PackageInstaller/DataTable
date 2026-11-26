using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("使用玩法子物件添加元素", 0)]
[Color("93FB7A")]
[Category("世界/玩法流程")]
[Description("根据玩法子对象id或tag查找玩法子物件，使用玩法子物件对应实体作为施加者，为角色实体添加元素")]
public class InjectElementByPlayableObjectNode : BasePlayableObjNode
{
	public enum EInjectElementTarget
	{
		MainControl,
		AllFormationHero
	}

	[Name("元素id", 0)]
	public BBParameter<int> elementConfigId;

	[Name("技能id", 0)]
	public BBParameter<int> skillId;

	[Name("目标", 0)]
	public EInjectElementTarget target;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("In", OnInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnInput(Flow flow)
	{
		InjectElement();
		m_FlowOutput.Call(flow);
	}

	private void InjectElement()
	{
		if ((elementConfigId?.value ?? 0) > 0)
		{
			if (target == EInjectElementTarget.MainControl)
			{
				InjectElementToEntity(EntityManager.ControllingEntity);
			}
			else
			{
				InjectElementToAllFormationHeroes();
			}
		}
	}

	private void InjectElementToAllFormationHeroes()
	{
		Dictionary<int, FormationHero> dictionary = AzurWorld.playerMgr?.myPlayerData?.formationHeroes;
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<int, FormationHero> item in dictionary)
		{
			FormationHero value = item.Value;
			if (value != null && value.heroEntityId > 0)
			{
				InjectElementToEntity(EntityManager.GetHero(value.heroEntityId));
			}
		}
	}

	private void InjectElementToEntity(EntityHandle targetHandle)
	{
		AliveEntity aliveEntity = targetHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			int entityId = aliveEntity.data.entityId;
			if (entityId > 0 && !EntityManager.IsEntityDead(entityId) && GetPlayableObjectBase() is PlayableObjectSpawner playableObject && playableObject.TryGetWorldEntity(out var entityHandle) && entityHandle.IsValid() && entityHandle.entity.data is AliveData aliveData)
			{
				AliveElementSystem.InjectElement(elementConfigId.value, skillId?.value ?? 0, aliveData.entityId, entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
				{
					relatedIndex = 0uL,
					skillVerifyType = SkillVerifyType.SkillVerifyTypeMapItem,
					source_id = 12L,
					opTime = (ulong)TimeUtility.NowMillisecond
				}, null, aliveData.entityId, null, 0, 0uL);
			}
		}
	}
}
