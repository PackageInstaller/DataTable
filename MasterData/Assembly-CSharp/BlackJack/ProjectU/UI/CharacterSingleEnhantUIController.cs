using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSingleEnhantUIController : UIControllerBase
{
	public Action EventOnClick;

	public ConfigDataEnchantmentScrollInfo m_enchantmentScrollInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_enhantBtn;

	[AutoBind("./StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_qualityImage;

	public void ShowView(ConfigDataEnchantmentScrollInfo p1)
	{
		m_enchantmentScrollInfo = p1;
		CommonUIStateController component = m_enhantBtn.GetComponent<CommonUIStateController>();
		if (p1 == null)
		{
			component.SetToUIStateExtra("Empty");
			m_qualityImage.SetToUIStateExtra("N");
			m_qualityImage.SetActiveSafely(p2: false);
			return;
		}
		component.SetToUIStateExtra("Equip");
		m_iconImage.sprite = AssetUtility.GetSprite(p1.Icon);
		Rarity rarity = p1.Rarity;
		string p2 = "N";
		switch (rarity)
		{
		case Rarity.Rarity_N:
			p2 = "N";
			break;
		case Rarity.Rarity_R:
			p2 = "R";
			break;
		case Rarity.Rarity_SR:
			p2 = "SR";
			break;
		case Rarity.Rarity_SSR:
			p2 = "SSR";
			break;
		}
		m_qualityImage.SetToUIStateExtra(p2);
	}

	protected override void OnBindFiledsCompleted()
	{
		m_enhantBtn.onClick.AddListener(OnEnhantCb);
	}

	private void OnEnhantCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick();
		}
	}
}
