using System;
using System.Linq;
using CSnap.UIFramework;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BossBDItem : AUIItemView
{
	private const string Ani_Item_Select = "Ani_BossBDItem_Select";

	private const string BaseAniName = "Ani_BuffQuality0";

	private const string BaseAniName1 = "Ani_BossBDItem_BuffQuality0";

	private MonoBossBDItem monoData;

	private Animation ani_self;

	private Animation ani_card;

	private Action<int, int, uint> OnSelect;

	private int m_index;

	private int m_bdId;

	private uint m_roleId;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBossBDItem>();
			ani_self = GetComponent<Animation>();
			ani_card = monoData.btnBtnBossBDCard.GetComponent<Animation>();
		}
		monoData.btnBtnBossBDCard.onClick.AddListener(OnClickCard);
	}

	protected override void OnClear()
	{
		base.OnClear();
		monoData.btnBtnBossBDCard.onClick.RemoveListener(OnClickCard);
	}

	public void ShowItemView(int index, int skillID, uint roleID, Action<int, int, uint> callback)
	{
		m_index = index;
		m_bdId = skillID;
		m_roleId = roleID;
		OnSelect = callback;
		DrawBossBDItemViews();
	}

	private void DrawBossBDItemViews()
	{
		if (m_bdId == 0)
		{
			return;
		}
		PassiveSkillGroup passiveSkillGroup = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(m_bdId);
		if (passiveSkillGroup != null)
		{
			int num = passiveSkillGroup.GradeLevel - 1;
			if (num == 1)
			{
				ani_card?.Play("Ani_BossBDItem_BuffQuality0" + num);
			}
			else
			{
				ani_card?.Play("Ani_BuffQuality0" + num);
			}
			if (monoData.imgBDCard != null && passiveSkillGroup.SkillGroupIconID > 0)
			{
				UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, monoData.imgBDCard);
			}
			string value;
			if (passiveSkillGroup.SkillGroupName.Keys.Contains((int)m_roleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item((int)m_roleId), out value);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item(0), out value);
			}
			monoData.txtBDName.SetText(value);
			string value2;
			if (passiveSkillGroup.SkillGroupDetailedDescribe.Keys.Contains((int)m_roleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item((int)m_roleId), out value2);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDetailedDescribe.get_Item(0), out value2);
			}
			monoData.txtBDDes.SetText(value2);
		}
	}

	public void PlaySelectAni()
	{
		ani_self.Stop();
		ani_self.Play("Ani_BossBDItem_Select");
	}

	private void OnClickCard()
	{
		if (m_bdId > 0)
		{
			OnSelect?.Invoke(m_index, m_bdId, m_roleId);
		}
	}
}
