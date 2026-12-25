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

public class EquipItemUIController : UIControllerBase
{
	public Action<GameObject, CharacterEquipInfo, StaticActor> m_onClickEquip;

	private CharacterEquipInfo m_equipBagItem;

	private StaticActor m_staticActor;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_button;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_iconImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_qualityImage;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.Inactive, true)]
	protected GameObject m_starGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClickCallBack);
	}

	public override void Clear()
	{
		base.Clear();
		m_onClickEquip = null;
		m_equipBagItem = null;
		m_staticActor = null;
	}

	public void UpdateView(StaticActor p1, CharacterEquipInfo p2)
	{
		m_staticActor = p1;
		m_equipBagItem = p2;
		if (p2 != null)
		{
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p2.ScrollId);
			if (configDataEnchantmentScrollInfo != null)
			{
				m_iconImage.SetActiveSafely(p2: true);
				m_iconImage.sprite = AssetUtility.GetSprite(configDataEnchantmentScrollInfo.Icon);
				switch (configDataEnchantmentScrollInfo.Rarity)
				{
				case Rarity.Rarity_N:
					m_qualityImage.SetToUIStateExtra("N");
					break;
				case Rarity.Rarity_R:
					m_qualityImage.SetToUIStateExtra("R");
					break;
				case Rarity.Rarity_SR:
					m_qualityImage.SetToUIStateExtra("SR");
					break;
				case Rarity.Rarity_SSR:
					m_qualityImage.SetToUIStateExtra("SSR");
					break;
				}
			}
			else
			{
				m_iconImage.SetActiveSafely(p2: false);
				m_qualityImage.SetToUIStateExtra("N");
			}
		}
		else
		{
			m_iconImage.SetActiveSafely(p2: false);
			m_qualityImage.SetToUIStateExtra("N");
		}
	}

	private void OnButtonClickCallBack(UIControllerBase p1)
	{
		if (m_onClickEquip != null && m_equipBagItem != null)
		{
			m_onClickEquip(gameObject, m_equipBagItem, m_staticActor);
		}
	}
}
