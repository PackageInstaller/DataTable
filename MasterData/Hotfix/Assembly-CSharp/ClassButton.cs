using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class ClassButton : SkillButton
{
	public UI2DSprite sprite_partBg;

	public UI2DSprite sprite_part;

	public UIWidget widget;

	public Transform trans_nguiPic;

	private DCombater _currDc;

	private float checkTime;

	public override void Init(Skill in_skill, Buddy in_skillOwnerBuddy)
	{
		base.Init(in_skill, in_skillOwnerBuddy);
		GLMisc.SetText(uiLabel_cd, string.Empty);
		_currDc = Singleton<DCombatManager>.Get().GetCombater(in_skillOwnerBuddy.BindChar.RemoteSerial);
		DCombatSkill combatSkill = _currDc.GetCombatSkill(in_skill);
		SetSkillBase(combatSkill);
		SetSkillUseCount(combatSkill);
		UpdateSkillCd(combatSkill);
	}

	public override bool UpdateSkillButtonCdStatus(float in_cdStartTime, DCombatSkill dcSkill)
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
		SetSkillUseCount(dcSkill);
		UpdateSkillCd(dcSkill);
		if (curUsageCount >= maxUsageCount)
		{
			CloseCdUI();
			return true;
		}
		GLMisc.SetActive(uiSprite_cd, in_enable: true);
		uiSprite_cd.fillAmount = num2;
		return num2 == 0f;
	}

	public override void CdEnd(DCombatSkill dcSkill)
	{
		UpdateSkillCd(dcSkill);
		SetSkillUseCount(dcSkill);
		GLMisc.SetActive(uiSprite_cd, in_enable: false);
	}

	private void UpdateSkillCd(DCombatSkill dcSkill)
	{
		double num = Math.Round(Convert.ToDouble(dcSkill.CurCD), 1);
		if (num <= 0.0)
		{
			GLMisc.SetText(uiLabel_cd, string.Empty);
		}
		else
		{
			GLMisc.SetText(uiLabel_cd, num.ToString());
		}
		SetPanelAlpha(dcSkill.CurUsageCount == 0);
	}

	public override void CloseCdUI()
	{
		GLMisc.SetActive(uiSprite_cd, in_enable: false);
		GLMisc.SetText(uiLabel_cd, string.Empty);
	}

	private void SetSkillBase(DCombatSkill dcSkill)
	{
		int maxUsageCount = dcSkill.MaxUsageCount;
		Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().Combat.GetSprite("pic_cdskill" + maxUsageCount);
		GLMisc.SetUI2DSprite(sprite_partBg, sprite);
		GLMisc.SetUI2DSprite(sprite_part, sprite);
		Color elementColor = CommonColor.GetElementColor(Convert.ToInt32(dcSkill.dCombater.Data.element_type));
		GLMisc.SetColor(sprite_part, elementColor);
		GLMisc.SetColor(uiLabel_cd, elementColor);
		GLMisc.SetColor(sprite_partBg, elementColor, 94);
		GLMisc.SetColor(uiSprite_cd, elementColor, 210);
	}

	private void SetSkillUseCount(DCombatSkill dcSkill)
	{
		int curUsageCount = dcSkill.CurUsageCount;
		int maxUsageCount = dcSkill.MaxUsageCount;
		sprite_part.fillAmount = (float)curUsageCount / (float)maxUsageCount;
	}

	private void SetPanelAlpha(bool notClick)
	{
		if (!(widget == null))
		{
			if (notClick)
			{
				widget.alpha = 0.7f;
			}
			else
			{
				widget.alpha = 1f;
			}
		}
	}

	private void Update()
	{
		checkTime += Time.unscaledDeltaTime;
		if (checkTime >= 0.1f)
		{
			checkTime = 0f;
			CheckHideSelf();
		}
	}

	private void CheckHideSelf()
	{
		if (_currDc != null)
		{
			List<DCombatBuff> buffOfAlias = _currDc.GetBuffOfAlias("SkillButton_Cloaking");
			if (buffOfAlias != null && buffOfAlias.Count > 0)
			{
				GLMisc.SetActive(trans_nguiPic, in_enable: false);
				return;
			}
		}
		GLMisc.SetActive(trans_nguiPic, in_enable: true);
	}
}
