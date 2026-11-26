using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.Config;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(50)]
public class PartyStateElement : BaseElement
{
	private PartyStateType m_partyStateType;

	private bool m_allowUseSkill;

	private bool m_allowMove;

	private bool m_isPlayAnim;

	private string m_stateName;

	private bool m_isCanSelected;

	private List<int> elements;

	private ConfigArray<UObjectId> elementData;

	private List<ulong> childElements = new List<ulong>(4);

	protected Vector3 m_attackerPosition;

	protected Vector3 m_attackerForward;

	private ConfigTPartyStateElementParams m_elementParams;

	public ConfigTPartyStateElementParams realConfig => m_elementParams;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		childElements.Clear();
		base.Execute();
		_ = p_executeData;
		if (executor.IsValid())
		{
			if (m_partyStateType == PartyStateType.Bubble)
			{
				using PopperPartyStateArgs popperPartyStateArgs = ClassManager.Get<PopperPartyStateArgs>();
				popperPartyStateArgs.uniqueId = uniqueId;
				executor.GetEntity<AliveEntity>().state?.globalData.SetPopperPartyStateArgs(popperPartyStateArgs);
				executor.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.PopperPartyBubble);
			}
			else if (m_partyStateType == PartyStateType.Dizziness)
			{
				using PopperPartyStateArgs popperPartyStateArgs2 = ClassManager.Get<PopperPartyStateArgs>();
				popperPartyStateArgs2.uniqueId = uniqueId;
				executor.GetEntity<AliveEntity>().state?.globalData.SetPopperPartyStateArgs(popperPartyStateArgs2);
				executor.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.PopperPartyDizziness);
			}
			else if (m_partyStateType == PartyStateType.SteppingOnBanana)
			{
				using PopperPartyStateArgs popperPartyStateArgs3 = ClassManager.Get<PopperPartyStateArgs>();
				popperPartyStateArgs3.uniqueId = uniqueId;
				executor.GetEntity<AliveEntity>().state?.globalData.SetPopperPartyStateArgs(popperPartyStateArgs3);
				executor.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.PopperPartySteppingOnBanana);
			}
			else if (m_partyStateType == PartyStateType.Hit)
			{
				HitEffectUtility.ExecuteKnockBack(CreateExecuteKnockBackArgs());
			}
			else if (m_partyStateType == PartyStateType.WindSite)
			{
				using PopperPartyStateArgs popperPartyStateArgs4 = ClassManager.Get<PopperPartyStateArgs>();
				popperPartyStateArgs4.uniqueId = uniqueId;
				executor.GetEntity<AliveEntity>().state?.globalData.SetPopperPartyStateArgs(popperPartyStateArgs4);
				executor.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.PopperPartyWindAir);
				executor.GetEntity<AliveEntity>().state.SetBool(executor.GetEntity<AliveEntity>().state.globalData.PartyWindArea, v: true);
			}
			else if (m_partyStateType == PartyStateType.Bow)
			{
				using PopperPartyBowArgs popperPartyBowArgs = ClassManager.Get<PopperPartyBowArgs>();
				popperPartyBowArgs.uniqueId = uniqueId;
				popperPartyBowArgs.forwardCurve = m_elementParams.forwardCurve.ToAnimationCurve();
				popperPartyBowArgs.heightCurve = m_elementParams.heightCurve.ToAnimationCurve();
				popperPartyBowArgs.horizonCurve = m_elementParams.horizontalCurve.ToAnimationCurve();
				popperPartyBowArgs.direction = attacker?.entity.transform.forward ?? executor.entity.transform.forward;
				executor.GetEntity<AliveEntity>().state?.globalData.SetPopperPartyBowArgs(popperPartyBowArgs);
				executor.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.PopperPartyBow);
			}
			else
			{
				if (!m_allowUseSkill)
				{
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: false);
				}
				if (!m_allowMove)
				{
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: false);
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: false);
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
					executor.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: false);
				}
				if (!m_isCanSelected)
				{
					executor.GetEntity<AliveEntity>().data.banishProperty.SetCanBeSelected(b: false);
					executor.GetEntity<AliveEntity>().data.banishProperty.SetCanBeCollided("PartyStateElement", MixBool.ETriState.False);
				}
				if (m_isPlayAnim)
				{
					executor.GetEntity<AliveEntity>().data.animator.Play(m_stateName);
				}
			}
		}
		ExecuteInjectElements();
	}

	public void SetAttackerCacheInfo(Vector3 attackerPosition, Vector3 attackerForward)
	{
		m_attackerPosition = attackerPosition;
		m_attackerForward = attackerForward;
	}

	private ExecuteKnockBackArgs CreateExecuteKnockBackArgs()
	{
		ExecuteKnockBackArgs executeKnockBackArgs = ClassManager.Get<ExecuteKnockBackArgs>();
		executeKnockBackArgs.SetValue(p_attackerData, p_executeData, p_executor, m_attackerPosition, m_elementParams.entityRotateType, m_elementParams.rotateType, useAttackerCacheInfo: true, m_attackerForward, m_elementParams.displacementRotation, m_elementParams.knockBackId, m_elementParams.knockBackForce, m_elementParams.groundCurveRatio, elementConfigId, 0, m_elementParams.isModifyKnockBackConfig, m_elementParams.airCurveRatio, m_elementParams.isLimitHeight, m_elementParams.limitHeight, m_elementParams.limitFallSpeed, TDamageElementParams.HitType.None, hitIgnoreTimeScale: false, 0uL);
		return executeKnockBackArgs;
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
		ConfigTPartyStateElementParams configTPartyStateElementParams = (m_elementParams = param.ReadAs<ConfigTPartyStateElementParams>());
		ParseBase(configTPartyStateElementParams, source, verifyInfo);
		ConfigTPartyStateElementParams configTPartyStateElementParams2 = configTPartyStateElementParams;
		isLasting = true;
		m_partyStateType = configTPartyStateElementParams2.partyStateType;
		m_allowUseSkill = configTPartyStateElementParams2.allowUseSkill;
		m_allowMove = configTPartyStateElementParams2.allowMove;
		m_isPlayAnim = configTPartyStateElementParams2.isPlayAnim;
		m_stateName = configTPartyStateElementParams2.stateName;
		m_isCanSelected = configTPartyStateElementParams2.isCanSelected;
		inheritType = configTPartyStateElementParams2.inheritType;
		elementData = configTPartyStateElementParams2.injectElementDataList;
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
			switch (m_partyStateType)
			{
			case PartyStateType.Bubble:
			case PartyStateType.Dizziness:
			case PartyStateType.SteppingOnBanana:
			case PartyStateType.Bow:
				p_executor.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
				break;
			case PartyStateType.Hit:
			{
				AliveEntity entity = p_executor.GetEntity<AliveEntity>();
				if (entity.state.GetCurrentStateType() == EFsmStateType.PartyHit)
				{
					entity.state.ChangeState(EFsmStateType.Idle);
				}
				break;
			}
			case PartyStateType.WindSite:
				p_executor.GetEntity<AliveEntity>().state.SetBool(p_executor.GetEntity<AliveEntity>().state.globalData.PartyWindArea, v: false);
				if (p_executor.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.PopperPartyWindAir)
				{
					p_executor.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
				}
				break;
			default:
				if (!m_allowUseSkill)
				{
					p_executor.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
					p_executor.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
					executor.GetEntity<AliveEntity>().data.controlProperty.SetCanPopperPartySkill(canSkill: true);
				}
				if (!m_allowMove)
				{
					p_executor.GetEntity<AliveEntity>().data.controlProperty.SetCanMove(canMove: true);
					p_executor.GetEntity<AliveEntity>().data.controlProperty.SetCanSkillMove(canMove: true);
					p_executor.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
					p_executor.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse: true);
				}
				if (!m_isCanSelected)
				{
					p_executor.GetEntity<AliveEntity>().data.banishProperty.SetCanBeSelected(b: true);
					executor.GetEntity<AliveEntity>().data.banishProperty.SetCanBeCollided("PartyStateElement", MixBool.ETriState.None);
				}
				break;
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
