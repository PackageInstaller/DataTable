using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class GuideMoveStateElement : BaseElement
{
	private GuideMoveType m_guideMoveType;

	private bool m_allowUseSkill;

	private bool m_allowMove;

	private bool m_isPlayAnim;

	private string m_stateName;

	private bool m_isCanSelected;

	private List<int> elements;

	private ConfigArray<UObjectId> elementData;

	private List<ulong> childElements = new List<ulong>(4);

	private ConfigTGuideMoveElementParams m_elementParams;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		childElements.Clear();
		base.Execute();
		if (executor.IsValid() && m_guideMoveType == GuideMoveType.GuideJump)
		{
			executor.GetEntity<AliveEntity>().state?.globalData.SetGuideJumpStateId(uniqueId);
			executor.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.GuideJump);
		}
		ExecuteInjectElements();
	}

	private void ExecuteInjectElements()
	{
		for (int i = 0; i < elementData.Count; i++)
		{
			IElement element = ParseChild(elementData[i]);
			element.SetExecutor(p_attacker, p_executor, p_source);
			element.Parse(ConfigUObjectTable.GetConfigObject(elementData[i]), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), CreateRelatedVerifyInfo());
			childElements.Add(element.uniqueId);
			element.snapshot = snapshot;
			element.snapshotKey = snapshotKey;
			element.inheritSnapshot = true;
			element.parentUniqueId = uniqueId;
			p_executor.entity.Execute(element);
		}
	}

	[BlackList]
	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ConfigTGuideMoveElementParams configTGuideMoveElementParams = (m_elementParams = param.ReadAs<ConfigTGuideMoveElementParams>());
		ParseBase(configTGuideMoveElementParams, source, verifyInfo);
		ConfigTGuideMoveElementParams configTGuideMoveElementParams2 = configTGuideMoveElementParams;
		isLasting = true;
		m_guideMoveType = configTGuideMoveElementParams2.guideMoveType;
		m_allowUseSkill = configTGuideMoveElementParams2.allowUseSkill;
		m_allowMove = configTGuideMoveElementParams2.allowMove;
		m_isPlayAnim = configTGuideMoveElementParams2.isPlayAnim;
		m_stateName = configTGuideMoveElementParams2.stateName;
		m_isCanSelected = configTGuideMoveElementParams2.isCanSelected;
		inheritType = configTGuideMoveElementParams2.inheritType;
		elementData = configTGuideMoveElementParams2.injectElementDataList;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_elementParams.duration) / 1000.ToFloat();
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		if (p_executor != null && p_executor.IsValid())
		{
			if (m_guideMoveType == GuideMoveType.GuideJump)
			{
				p_executor.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
			}
			foreach (ulong childElement in childElements)
			{
				AliveElementSystem.FreeElementByUniqueID(childElement, p_executor.entity.data.entityId);
			}
		}
		childElements.Clear();
		m_elementParams = default;
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
	}
}
