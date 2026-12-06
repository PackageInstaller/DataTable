using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class SkillButton : ButtonBase
{
	public GameObject uiObj_active;

	[Header("技能通用")]
	public UI2DSprite uiSprite_skillIcon;

	public UI2DSprite uiSprite_cd;

	public UILabel uiLabel_cd;

	public SkillType skillType;

	public int DisableKey = -1;

	public GameObject uObj_disable;

	public UI2DSprite uiSprite_disableCd;

	public UILabel uiLabel_disableCd;

	public GameObject uObj_content;

	public GameObject[] arrObj_effect;

	protected Skill _skill;

	private int _skillTrueId;

	public Skill BindSkill => _skill;

	public int SkillTrueId => _skillTrueId;

	protected override void DoClick(bool isPressed)
	{
		if (isPressed)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatKeyPress>()?.Invoke(0, (int)button);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__CombatKeyRelease>()?.Invoke(0, (int)button);
		}
	}

	private void LateUpdate()
	{
		if (DisableKey == -1 || uObj_disable == null || uiSprite_disableCd == null || uiLabel_disableCd == null || uObj_content == null || !MonoSingleton<DCombatFramePlayer>.Valid())
		{
			return;
		}
		float num = 0f;
		float num2 = 1f;
		if (DisableKey == 0)
		{
			num = MonoSingleton<DCombatFramePlayer>.Get().DisableTimeClassSkill;
			num2 = MonoSingleton<DCombatFramePlayer>.Get().DisableTimeClassSkillMax;
		}
		else if (DisableKey == 5)
		{
			num = MonoSingleton<DCombatFramePlayer>.Get().DisableTimeOugiSkill;
			num2 = MonoSingleton<DCombatFramePlayer>.Get().DisableTimeOugiSkillMax;
		}
		else if (DisableKey == 4)
		{
			num = MonoSingleton<DCombatFramePlayer>.Get().DisableTimeSwitchSkill;
			num2 = MonoSingleton<DCombatFramePlayer>.Get().DisableTimeSwitchSkillMax;
		}
		if (num == 0f)
		{
			GLMisc.SetActive(uObj_content, in_enable: true);
			GLMisc.SetActive(uObj_disable, in_enable: false);
			return;
		}
		GLMisc.SetActive(uObj_content, in_enable: false);
		GLMisc.SetActive(uObj_disable, in_enable: true);
		if (num < 0f)
		{
			uiLabel_disableCd.text = "";
			uiSprite_disableCd.fillAmount = 0f;
			return;
		}
		double num3 = Math.Round(Convert.ToDouble(num), 1);
		uiLabel_disableCd.text = num3.ToString();
		if (num2 > 0f)
		{
			uiSprite_disableCd.fillAmount = Mathf.Clamp01(num / num2);
		}
	}

	public virtual void Init(Skill in_skill, Buddy in_skillOwnerBuddy)
	{
		if (in_skill != null && in_skill.Data != null && in_skillOwnerBuddy != null && !(in_skillOwnerBuddy.BindChar == null))
		{
			_skill = in_skill;
			_skillTrueId = UI_LevelControl.GetSkillTrueId(in_skillOwnerBuddy.BindChar.RemoteSerial, in_skill.Data.ID);
			uiSprite_skillIcon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Skill.GetSprite(_skill.Data.icon);
			uiSprite_cd.fillAmount = 0f;
		}
	}

	public virtual bool UpdateSkillButtonCdStatus(float in_cdStartTime, DCombatSkill dcSkill)
	{
		float curCD = dcSkill.CurCD;
		float num = (float)dcSkill.MaxCD * 0.001f;
		float num2 = curCD / num;
		int curUsageCount = dcSkill.CurUsageCount;
		int maxUsageCount = dcSkill.MaxUsageCount;
		if (in_cdStartTime > 0f && num > 0f)
		{
			Mathf.Clamp01((num - curCD) / num / (float)maxUsageCount + (float)curUsageCount / (float)maxUsageCount);
			num2 = Mathf.Clamp01(curCD / num);
		}
		if (curUsageCount >= 1)
		{
			CloseCdUI();
		}
		else
		{
			GLMisc.SetActive(uiSprite_cd, in_enable: true);
			uiSprite_cd.fillAmount = num2;
		}
		return num2 == 0f;
	}

	public virtual void CdEnd(DCombatSkill dcSkill)
	{
		uiSprite_cd.fillAmount = 0f;
	}

	public virtual void CloseCdUI()
	{
		uiSprite_cd.fillAmount = 0f;
	}

	public virtual void RefreshRpState(DCombater dc)
	{
	}

	public virtual void Feedback()
	{
	}

	public override void Show(bool enabled, bool withAnim)
	{
		base.Show(enabled, withAnim);
		if (arrObj_effect == null)
		{
			return;
		}
		for (int i = 0; i < arrObj_effect.Length; i++)
		{
			if (enabled)
			{
				Misc.SetLayer(arrObj_effect[i], 8);
			}
			else
			{
				Misc.SetLayer(arrObj_effect[i], 31);
			}
		}
	}
}
