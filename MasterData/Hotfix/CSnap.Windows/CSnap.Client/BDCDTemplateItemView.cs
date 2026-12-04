using System;
using System.Collections.Generic;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BDCDTemplateItemView : UIListTemplateBase
{
	[SerializeField]
	[Header("瞬时BD触发时间")]
	private float TriggerLifeTime = 0.6f;

	[SerializeField]
	public int bdId;

	[SerializeField]
	public int passiveSkillId;

	[SerializeField]
	public UIButton button;

	[SerializeField]
	public Image icon;

	[SerializeField]
	public Image img_cd;

	[SerializeField]
	public UITextMeshPro txt_num;

	[SerializeField]
	public UITextMeshPro txt_remainTime;

	private PassiveSkillBase m_skillBase;

	private EPassiveSkillCDType m_cdType;

	private float m_maxDuration;

	private float m_duration;

	private int cur_num = 1;

	private bool isRemove;

	public bool IsRemove => isRemove;

	public void BindEvent(Action<PointerEventData> onPointerDown, Action<PointerEventData> onPointerUp)
	{
		button.onPointerDown = onPointerDown;
		button.onPointerUp = onPointerUp;
		img_cd.fillAmount = 0f;
		SetNum(1, force: true);
		SetCD(0f, force: true);
		txt_remainTime.text = string.Empty;
	}

	public void InitItem(PassiveSkillBase skillBase)
	{
		isRemove = false;
		m_skillBase = skillBase;
		List<int> dynamicIcon = skillBase.GetCfg().DynamicIcon;
		if (dynamicIcon.Count != 2)
		{
			return;
		}
		m_cdType = (EPassiveSkillCDType)dynamicIcon.get_Item(0);
		bdId = dynamicIcon.get_Item(1);
		passiveSkillId = skillBase.SkillID;
		m_maxDuration = 0f;
		m_duration = 0f;
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		if (passiveSkillGroup == null)
		{
			return;
		}
		int skillGroupIconID = passiveSkillGroup.SkillGroupIconID;
		if (skillGroupIconID > 0)
		{
			UIUtils.SetImageAsync(skillGroupIconID, icon);
		}
		int passiveSkillStack = skillBase.GetPassiveSkillStack();
		SetNum(passiveSkillStack, force: true);
		SetCD(0f, force: true);
		switch (m_cdType)
		{
		case EPassiveSkillCDType.Trigger:
			m_maxDuration = TriggerLifeTime;
			m_duration = TriggerLifeTime;
			img_cd.fillAmount = 0f;
			txt_remainTime.text = string.Empty;
			break;
		case EPassiveSkillCDType.TikeTime:
			if (m_skillBase.GetCfg().SkillType > 0)
			{
				m_maxDuration = m_skillBase.GetPassiveSkillMaxDuration();
				m_duration = m_skillBase.GetPassiveSkillDuration();
				if (m_duration == 0f)
				{
					img_cd.fillAmount = 0f;
				}
				else
				{
					img_cd.fillAmount = m_duration / m_maxDuration;
				}
				txt_remainTime.text = string.Empty;
			}
			break;
		case EPassiveSkillCDType.CD:
			m_maxDuration = m_skillBase.CDTime;
			m_duration = m_skillBase.GetRemainCD();
			SetCD(m_duration, force: true);
			if (m_duration == 0f)
			{
				img_cd.fillAmount = 0f;
			}
			else
			{
				img_cd.fillAmount = m_duration / m_maxDuration;
			}
			break;
		}
	}

	public void UpdataItem(PassiveSkillBase skillBase)
	{
		if (skillBase == null && m_cdType != EPassiveSkillCDType.Trigger)
		{
			isRemove = true;
			return;
		}
		m_skillBase = skillBase;
		int passiveSkillStack = m_skillBase.GetPassiveSkillStack();
		SetNum(passiveSkillStack);
		switch (m_cdType)
		{
		case EPassiveSkillCDType.Trigger:
			m_duration -= Time.deltaTime;
			if (m_duration <= 0f)
			{
				isRemove = true;
			}
			break;
		case EPassiveSkillCDType.TikeTime:
			if (m_skillBase.GetCfg().SkillType > 0)
			{
				m_maxDuration = m_skillBase.GetPassiveSkillMaxDuration();
				m_duration = m_skillBase.GetPassiveSkillDuration();
				if (m_duration <= 0f || m_maxDuration == 0f)
				{
					isRemove = true;
				}
				else
				{
					img_cd.fillAmount = m_duration / m_maxDuration;
				}
			}
			break;
		case EPassiveSkillCDType.CD:
		{
			float remainCD = m_skillBase.GetRemainCD();
			SetCD(remainCD);
			m_duration = remainCD;
			if (m_duration == 0f)
			{
				img_cd.fillAmount = 0f;
			}
			else
			{
				img_cd.fillAmount = m_duration / m_maxDuration;
			}
			break;
		}
		}
	}

	private void SetNum(int num, bool force = false)
	{
		if (txt_num != null && ((cur_num != num) | force))
		{
			cur_num = num;
			if (cur_num > 1)
			{
				txt_num.SetText(IntToStringCache.ToStringCached(cur_num));
			}
			else
			{
				txt_num.text = string.Empty;
			}
		}
	}

	private void SetCD(float cd, bool force = false)
	{
	}
}
