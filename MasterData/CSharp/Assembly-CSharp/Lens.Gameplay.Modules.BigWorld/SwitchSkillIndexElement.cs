using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class SwitchSkillIndexElement : BaseElement
{
	private ConfigTSwitchSkillIndexElementParams m_switchSkillIndexConfig;

	private SkillProperty.Skill originalSkill;

	private SkillProperty.Skill targetSkill;

	private bool showSwitchDuration => m_switchSkillIndexConfig.setSkillCDOnFree;

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
		if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f)
		{
			free = true;
			return false;
		}
		return true;
	}

	public override void Execute()
	{
		if (p_executor.entity is AliveEntity)
		{
			SwitchSkill();
			CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
			e.intArg = (int)m_switchSkillIndexConfig.skillSlot;
			ExternalManager.DispatchEvent(EExternalEventType.RefreshSkillIcon, e);
			ClassManager.Free(e);
			if (showSwitchDuration)
			{
				SwitchSkillNoticeArgs switchSkillNoticeArgs = ClassManager.Get<SwitchSkillNoticeArgs>();
				switchSkillNoticeArgs.switchSkillState = ESwitchSkillState.Start;
				switchSkillNoticeArgs.skillSlot = (int)m_switchSkillIndexConfig.skillSlot;
				(p_executor.entity as AliveEntity)?.GetPlayer()?.entity.DispatchUIEvent(EUIEventType.SwitchSkillNotice, switchSkillNoticeArgs);
			}
		}
		base.Execute();
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		if (p_executor.entity is AliveEntity)
		{
			SwitchSkill();
		}
	}

	private void SwitchSkill()
	{
		if (m_switchSkillIndexConfig.switchOriginalSkill)
		{
			SwitchSkill((int)m_switchSkillIndexConfig.skillSlot, m_switchSkillIndexConfig.skillID, m_switchSkillIndexConfig.subSkillIndex, !forever && showSwitchDuration, out originalSkill, out targetSkill);
		}
		else
		{
			SwitchSkillIndex(m_switchSkillIndexConfig.skillID, m_switchSkillIndexConfig.subSkillIndex, !forever && showSwitchDuration);
			targetSkill = GetSkillPlayer(m_switchSkillIndexConfig.skillID);
			originalSkill = targetSkill;
		}
		if (targetSkill == null)
		{
			MJLog.LogError($"SwitchSkillIndexElement 目标技能 {m_switchSkillIndexConfig.skillID} 为空");
		}
		else if (m_switchSkillIndexConfig.overrideSkillCDOnExecute)
		{
			MyFloat myFloat = m_switchSkillIndexConfig.customSkillCDOnExecute.ToFloat() / 1000.ToFloat();
			SkillCDManager.SetSkillCoolTime(p_executeData, targetSkill.id, myFloat);
		}
	}

	private void SwitchSkill(int slot, int skillID, int skillIndex, bool inTimer, out SkillProperty.Skill original, out SkillProperty.Skill target)
	{
		original = null;
		target = null;
		if (p_executor.entity is AliveEntity { data: { skillProperty: not null } data })
		{
			original = data.skillProperty.GetBaseSkillBySlot(slot);
			target = data.skillProperty.GetSkill(skillID);
			data.skillProperty.ChangeSkillBySlot(slot, target);
			SwitchSkillIndex(skillID, skillIndex, inTimer);
		}
	}

	private SkillProperty.Skill GetSkillPlayer(int skillID)
	{
		if (p_executor.entity is AliveEntity { data: var data })
		{
			if (data == null || data.skillProperty == null)
			{
				return null;
			}
			return data.skillProperty.GetSkill(skillID);
		}
		return null;
	}

	public void SwitchSkillIndex(int skillID, int index, bool inTimer)
	{
		if (index >= 0 && p_executor.entity is AliveEntity { data: { skillProperty: not null } data })
		{
			SkillProperty.Skill skill = data.skillProperty.GetSkill(skillID);
			if (skill != null)
			{
				skill.skillPlayer.SwitchSkillIndex(index);
				data.skillProperty.SetInTimerBySlot(data.skillProperty.GetSlotBySkillID(skillID), inTimer);
			}
		}
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		ParseBase(m_switchSkillIndexConfig = param.ReadAs<ConfigTSwitchSkillIndexElementParams>(), source, verifyInfo);
		isLasting = true;
		forever = m_switchSkillIndexConfig.duration < 0;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = (float)m_switchSkillIndexConfig.duration / 1000f;
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (!forever && showSwitchDuration)
		{
			using (SwitchSkillNoticeArgs switchSkillNoticeArgs = ClassManager.Get<SwitchSkillNoticeArgs>())
			{
				float skillFill = (forever ? 1f : ((float)((endTime - TimeManager.localTime) / (m_switchSkillIndexConfig.duration.ToFloat() / 1000.ToFloat()))));
				switchSkillNoticeArgs.switchSkillState = ESwitchSkillState.Update;
				switchSkillNoticeArgs.skillFill = skillFill;
				switchSkillNoticeArgs.skillSlot = (int)m_switchSkillIndexConfig.skillSlot;
				(p_executor.entity as AliveEntity)?.GetPlayer()?.entity.DispatchUIEvent(EUIEventType.SwitchSkillNotice, switchSkillNoticeArgs);
			}
		}
	}

	protected override void OnRemoteReset_Internal()
	{
		base.OnRemoteReset_Internal();
		ResetSkill();
	}

	private void ResetSkill()
	{
		if (p_executed)
		{
			if (m_switchSkillIndexConfig.switchOriginalSkill)
			{
				SwitchSkill((int)m_switchSkillIndexConfig.skillSlot, originalSkill.id, 0, inTimer: false, out var _, out var _);
			}
			SwitchSkillIndex(m_switchSkillIndexConfig.skillID, 0, inTimer: false);
			if (m_switchSkillIndexConfig.setSkillCDOnFree)
			{
				MyFloat myFloat = (m_switchSkillIndexConfig.useCustomSkillCDOnFree ? (m_switchSkillIndexConfig.customSkillCDOnFree.ToFloat() / 1000.ToFloat()) : (originalSkill.config.coolDown.ToFloat() / 1000.ToFloat()));
				SkillCDManager.SetSkillCoolTime(p_executeData, originalSkill.id, myFloat);
			}
		}
	}

	protected override void OnReset_Internal()
	{
		ResetSkill();
		CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
		e.intArg = (int)m_switchSkillIndexConfig.skillSlot;
		ExternalManager.DispatchEvent(EExternalEventType.RefreshSkillIcon, e);
		ClassManager.Free(e);
		if (showSwitchDuration)
		{
			SwitchSkillNoticeArgs switchSkillNoticeArgs = ClassManager.Get<SwitchSkillNoticeArgs>();
			switchSkillNoticeArgs.switchSkillState = ESwitchSkillState.End;
			switchSkillNoticeArgs.skillSlot = (int)m_switchSkillIndexConfig.skillSlot;
			(p_executor.entity as AliveEntity)?.GetPlayer()?.entity.DispatchUIEvent(EUIEventType.SwitchSkillNotice, switchSkillNoticeArgs);
		}
		originalSkill = null;
		targetSkill = null;
	}
}
