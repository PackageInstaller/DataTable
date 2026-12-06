using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class OugiButton : SkillButton
{
	public UI2DSprite uiSprite_ring;

	public Transform uiTrans_feedback;

	public UIWidget widget;

	public Transform[] ougiEffectList = new Transform[4];

	public Transform trans_nguiPic;

	private bool isCd;

	private bool isRpEnough;

	private DCombater _currDc;

	private float checkTime;

	public override void Init(Skill in_skill, Buddy in_skillOwnerBuddy)
	{
		base.Init(in_skill, in_skillOwnerBuddy);
		if (in_skill != null && in_skill.Data != null && in_skillOwnerBuddy != null && !(in_skillOwnerBuddy.BindChar == null))
		{
			_currDc = Singleton<DCombatManager>.Get().GetCombater(in_skillOwnerBuddy.BindChar.RemoteSerial);
			DCombatSkill combatSkill = _currDc.GetCombatSkill(in_skill);
			InitBase(in_skillOwnerBuddy);
			UpdateSkillCd(combatSkill);
			RefreshRpState(_currDc);
		}
	}

	private void InitBase(Buddy ownBuddy)
	{
		int num = Convert.ToInt32(ownBuddy.BindChar.Data.element_type);
		Color elementColor = CommonColor.GetElementColor(num);
		uiLabel_cd.color = elementColor;
		uiSprite_ring.color = CommonColor.GetElementColor2(num);
		GLMisc.SetText(uiLabel_cd, string.Empty);
		elementColor.a = 155f / 255f;
		uiSprite_cd.color = elementColor;
		uiSprite_cd.fillAmount = 1f;
		for (int i = 0; i < ougiEffectList.Length; i++)
		{
			if (i + 1 == num)
			{
				GLMisc.SetActive(ougiEffectList[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(ougiEffectList[i], in_enable: false);
			}
		}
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
		if (curUsageCount >= 1)
		{
			CloseCdUI();
		}
		else
		{
			GLMisc.SetActive(uiSprite_cd, in_enable: true);
			uiSprite_cd.fillAmount = 1f - num2;
		}
		UpdateSkillCd(dcSkill);
		return num2 == 0f;
	}

	public override void CdEnd(DCombatSkill dcSkill)
	{
	}

	private void UpdateSkillCd(DCombatSkill dcSkill)
	{
		double num = Math.Round(Convert.ToDouble(dcSkill.CurCD), 1);
		if (num <= 0.0)
		{
			GLMisc.SetText(uiLabel_cd, string.Empty);
			isCd = false;
		}
		else
		{
			isCd = true;
			GLMisc.SetText(uiLabel_cd, num.ToString());
		}
		SetPanelAlpha();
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

	public override void CloseCdUI()
	{
	}

	public override void RefreshRpState(DCombater dc)
	{
		if (dc != null)
		{
			uiSprite_ring.fillAmount = ((dc.MaxRp > 0) ? ((float)dc.Rp / (float)dc.MaxRp) : 0f);
			bool flag = MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Guide);
			if (dc.Rp >= dc.MaxRp && !flag)
			{
				isRpEnough = true;
				Color color = uiSprite_ring.color;
				color.a = 160f / 255f;
				GLMisc.SetActive(uiSprite_ring, in_enable: false);
				GLMisc.SetActive(uiObj_active, in_enable: true);
			}
			else
			{
				isRpEnough = false;
				Color color2 = uiSprite_ring.color;
				color2.a = 1f;
				uiSprite_ring.color = color2;
				GLMisc.SetActive(uiSprite_ring, in_enable: true);
				GLMisc.SetActive(uiObj_active, in_enable: false);
			}
			SetPanelAlpha();
		}
	}

	public override void Feedback()
	{
		base.Feedback();
	}

	private void SetPanelAlpha()
	{
		if (!(widget == null))
		{
			if (isCd || !isRpEnough)
			{
				widget.alpha = 0.9f;
			}
			else
			{
				widget.alpha = 1f;
			}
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
