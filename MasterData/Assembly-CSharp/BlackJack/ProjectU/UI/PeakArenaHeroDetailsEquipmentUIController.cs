using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PeakArenaHeroDetailsEquipmentUIController : UIControllerBase
{
	public Action<PeakArenaHeroDetailsEquipmentUIController> EventOnItemClick;

	private CharacterEquipInfo m_equipInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityStateCtrl;

	public CharacterEquipInfo equipInfo => m_equipInfo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotBtn.onClick.RemoveAllListeners();
		m_slotBtn.onClick.AddListener(OnSlotBtnClick);
		m_selectObj.SetActiveSafely(p2: false);
		m_starGroup.SetActiveSafely(p2: false);
	}

	public void ShowEquipment(CharacterEquipInfo p1, StaticActor p2)
	{
		m_equipInfo = p1;
		if (p1 != null)
		{
			ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(p1);
			m_icon.sprite = ((confEquipRarityInfo != null) ? AssetUtility.GetSprite(confEquipRarityInfo.Icon) : null);
			m_rootStateCtrl.SetToUIStateExtra("Equip", p2: true, p3: false);
			SetQuality(Rarity.Rarity_N);
		}
		else
		{
			SetQuality(Rarity.Rarity_N);
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
	}

	public void ShowOrnament(CharacterEquipInfo p1, StaticActor p2)
	{
		m_equipInfo = p1;
		if (p1 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1.ScrollId);
			if (configDataEnchantmentScrollInfo != null)
			{
				m_icon.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
				m_rootStateCtrl.SetToUIStateExtra("Equip", p2: true, p3: false);
				SetQuality(configDataEnchantmentScrollInfo.Rarity);
			}
			else
			{
				SetQuality(Rarity.Rarity_N);
				m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
			}
		}
		else
		{
			SetQuality(Rarity.Rarity_N);
			m_rootStateCtrl.SetToUIStateExtra("Empty", p2: true, p3: false);
		}
	}

	private void SetQuality(Rarity p1)
	{
		switch (p1)
		{
		case Rarity.Rarity_N:
			m_qualityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		case Rarity.Rarity_R:
			m_qualityStateCtrl.SetToUIStateExtra("R", p2: true, p3: false);
			break;
		case Rarity.Rarity_SR:
			m_qualityStateCtrl.SetToUIStateExtra("SR", p2: true, p3: false);
			break;
		case Rarity.Rarity_SSR:
			m_qualityStateCtrl.SetToUIStateExtra("SSR", p2: true, p3: false);
			break;
		default:
			m_qualityStateCtrl.SetToUIStateExtra("N", p2: true, p3: false);
			break;
		}
	}

	private void OnSlotBtnClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
