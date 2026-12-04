using System;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattleStoreSwitchBDSlot : AUIItemView
{
	public MonoBattleStoreSwitchBDSlot monoData;

	private Action<int, int> onSelectBD;

	private Action<int> onClickSwitch;

	private UIButton btn_self;

	private bool isInit;

	private int m_index;

	private int m_bdId;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattleStoreSwitchBDSlot>();
			btn_self = monoData.goBd.GetComponent<UIButton>();
		}
		if (!isInit)
		{
			isInit = true;
			btn_self.onClick.AddListener(OnClickPurchase);
		}
	}

	protected override void OnClear()
	{
		base.OnClear();
		onSelectBD = null;
		onClickSwitch = null;
		if (isInit)
		{
			isInit = false;
			btn_self.onClick.RemoveListener(OnClickPurchase);
		}
	}

	private void OnClickBD()
	{
		onSelectBD?.Invoke(m_index, m_bdId);
	}

	private void OnClickPurchase()
	{
		onClickSwitch?.Invoke(m_index);
	}

	public void ShowEmpty()
	{
		SetSelected(isSelected: false);
	}

	public void SetCallback(Action<int, int> onSelectBD, Action<int> onClickSwitch)
	{
		this.onSelectBD = onSelectBD;
		this.onClickSwitch = onClickSwitch;
	}

	public void ShowItemView(int index, int bdId, int roleBaseId)
	{
		m_index = index;
		m_bdId = bdId;
		PassiveSkillGroup cfg = null;
		if (bdId != 0)
		{
			cfg = PbConfigManager.GetTables().TbPassiveSkillGroup.Get(bdId);
		}
		DrawBDInfo(cfg, roleBaseId);
		SetSelected(isSelected: false);
	}

	public void SetSelected(bool isSelected)
	{
		UIUtils.SetActive(monoData.goSelect, isSelected);
	}

	private void DrawBDInfo(PassiveSkillGroup cfg, int roleBaseId)
	{
		ulong text = (ulong)((!cfg.SkillGroupName.ContainsKey(roleBaseId)) ? cfg.SkillGroupName.get_Item(0) : cfg.SkillGroupName.get_Item(roleBaseId));
		monoData.txtName.SetText(text);
		UIUtils.SetImageAsync(cfg.SkillGroupIconID, monoData.imgIcon);
		EItemQuality gradeLevel = (EItemQuality)cfg.GradeLevel;
		monoData.imgQualityBg.color = UIUtils.GetQualityColor(gradeLevel, false);
		SetQualityImg(monoData.imgQuality, cfg.GradeLevel);
		if (!(monoData.listTag != null))
		{
			return;
		}
		monoData.listTag.BeginPreloadedItemsUsage();
		for (int i = 0; i < cfg.ShowTag.Count; i++)
		{
			if (PbConfigManager.GetTables().TbSkillPassiveTag.Get(cfg.ShowTag.get_Item(i)) != null)
			{
				GameObject nextPreloadedItem = monoData.listTag.GetNextPreloadedItem();
				if (nextPreloadedItem != null)
				{
					nextPreloadedItem.GetComponent<InGameCommonBDTag>().ShowItemView(cfg.ShowTag.get_Item(i));
				}
			}
		}
		monoData.listTag.FinishPreloadedItemsUsage();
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
