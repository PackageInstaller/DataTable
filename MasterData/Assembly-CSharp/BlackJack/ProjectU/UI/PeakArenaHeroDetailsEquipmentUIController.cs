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
		m_selectObj.SetActiveSafely(_1: false);
		m_starGroup.SetActiveSafely(_1: false);
	}

	public void ShowEquipment(CharacterEquipInfo _1, StaticActor _1)
	{
		m_equipInfo = _1;
		if (_1 != null)
		{
			ConfigDataCharacterEquipRarityInfo confEquipRarityInfo = CharacterUtil.GetConfEquipRarityInfo(_1);
			m_icon.sprite = ((confEquipRarityInfo != null) ? AssetUtility.GetSprite(confEquipRarityInfo.Icon) : null);
			m_rootStateCtrl.SetToUIStateExtra("Equip", true, false);
			SetQuality(Rarity.Rarity_N);
		}
		else
		{
			SetQuality(Rarity.Rarity_N);
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
		}
	}

	public void ShowOrnament(CharacterEquipInfo _1, StaticActor _1)
	{
		m_equipInfo = _1;
		if (_1 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1.ScrollId);
			if (configDataEnchantmentScrollInfo != null)
			{
				m_icon.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
				m_rootStateCtrl.SetToUIStateExtra("Equip", true, false);
				SetQuality(configDataEnchantmentScrollInfo.Rarity);
			}
			else
			{
				SetQuality(Rarity.Rarity_N);
				m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
			}
		}
		else
		{
			SetQuality(Rarity.Rarity_N);
			m_rootStateCtrl.SetToUIStateExtra("Empty", true, false);
		}
	}

	private void SetQuality(Rarity _1)
	{
		switch (_1)
		{
		case Rarity.Rarity_N:
			m_qualityStateCtrl.SetToUIStateExtra("N", true, false);
			break;
		case Rarity.Rarity_R:
			m_qualityStateCtrl.SetToUIStateExtra("R", true, false);
			break;
		case Rarity.Rarity_SR:
			m_qualityStateCtrl.SetToUIStateExtra("SR", true, false);
			break;
		case Rarity.Rarity_SSR:
			m_qualityStateCtrl.SetToUIStateExtra("SSR", true, false);
			break;
		default:
			m_qualityStateCtrl.SetToUIStateExtra("N", true, false);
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
