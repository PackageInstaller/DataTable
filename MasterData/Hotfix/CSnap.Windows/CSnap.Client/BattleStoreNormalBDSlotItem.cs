using System;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattleStoreNormalBDSlotItem : AUIItemView
{
	private const string RefreshAniName = "Ani_BattleStoreSwitchBDSlot_Re";

	public MonoBattleStoreNormalBDSlotItem monoData;

	private Animation ani_self;

	private UIButton btn_self;

	private int m_index;

	private int m_bdId;

	private Action<int, int> onClickCallback;

	public int BDId => m_bdId;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleStoreNormalBDSlotItem>();
			ani_self = gameObject.GetComponent<Animation>();
			btn_self = gameObject.GetComponent<UIButton>();
		}
		btn_self.onClick.AddListener(OnClickBD);
	}

	protected override void OnClose()
	{
		base.OnClose();
		ResetAniStat();
	}

	protected override void OnClear()
	{
		base.OnClear();
		onClickCallback = null;
		btn_self.onClick.RemoveListener(OnClickBD);
	}

	private void OnClickBD()
	{
		onClickCallback?.Invoke(m_index, m_bdId);
	}

	public void ShowEmpty()
	{
		btn_self.isGrey = true;
		m_index = 0;
		m_bdId = 0;
		UIUtils.SetActive(monoData.goEmpty, flag: true);
		UIUtils.SetActive(monoData.goNormal, flag: false);
		SetSelected(isSelected: false);
	}

	public void SetCallback(Action<int, int> callback)
	{
		onClickCallback = callback;
	}

	public void ShowItemView(int index, int bdId, int roleBaseId, bool isNew = false)
	{
		if (m_bdId == bdId)
		{
			if (ani_self != null && !ani_self.isPlaying)
			{
				ResetAniStat();
			}
			return;
		}
		UIUtils.SetActive(monoData.goEmpty, flag: false);
		UIUtils.SetActive(monoData.goEmpty, flag: false);
		UIUtils.SetActive(monoData.goNormal, flag: true);
		m_index = index;
		m_bdId = bdId;
		PassiveSkillGroup cfg = null;
		if (bdId != 0)
		{
			cfg = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		}
		DrawBDInfo(cfg, roleBaseId);
		SetSelected(isSelected: false);
		if (ani_self != null)
		{
			ResetAniStat();
			if (isNew)
			{
				ani_self.get_Item("Ani_BattleStoreSwitchBDSlot_Re").time = 0f;
				ani_self.Play();
			}
		}
	}

	public void SetPreorderTag(bool isPreorder)
	{
		if (m_bdId > 0)
		{
			UIUtils.SetActive(monoData.goBuy, isPreorder);
		}
		else
		{
			UIUtils.SetActive(monoData.goBuy, flag: false);
		}
	}

	public void SetSelected(bool isSelected)
	{
		monoData.canvasGroupSelect.alpha = (isSelected ? 1 : 0);
	}

	private void DrawBDInfo(PassiveSkillGroup cfg, int roleBaseId)
	{
		if (cfg == null)
		{
			ShowEmpty();
		}
		btn_self.isGrey = false;
		ulong text = (ulong)((!cfg.SkillGroupName.ContainsKey(roleBaseId)) ? cfg.SkillGroupName.get_Item(0) : cfg.SkillGroupName.get_Item(roleBaseId));
		monoData.txtName.SetText(text);
		UIUtils.SetImageAsync(cfg.SkillGroupIconID, monoData.imgIcon);
		EItemQuality gradeLevel = (EItemQuality)cfg.GradeLevel;
		monoData.imgQualityBg.color = UIUtils.GetQualityColor(gradeLevel, false);
		SetQualityImg(monoData.imgQuality, cfg.GradeLevel);
	}

	private void ResetAniStat()
	{
		ani_self.get_Item("Ani_BattleStoreSwitchBDSlot_Re").enabled = true;
		ani_self.get_Item("Ani_BattleStoreSwitchBDSlot_Re").time = 1f;
		ani_self.Sample();
	}

	private void SetQualityImg(Image padd, int quality)
	{
		Sprite sprite = AssetFacadeAdapter.LoadSprite(quality switch
		{
			5 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item5.png", 
			4 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item4.png", 
			3 => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item3.png", 
			_ => "Assets/GameRes/UI/Battle/Atlas/Store/IconStoreBD/" + "Icon_StoreBD_Item2.png", 
		});
		if (sprite != null)
		{
			padd.sprite = sprite;
		}
	}
}
