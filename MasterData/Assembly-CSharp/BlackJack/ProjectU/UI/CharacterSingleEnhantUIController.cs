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

	public void ShowView(ConfigDataEnchantmentScrollInfo _1)
	{
		m_enchantmentScrollInfo = _1;
		CommonUIStateController component = m_enhantBtn.GetComponent<CommonUIStateController>();
		if (_1 == null)
		{
			component.SetToUIStateExtra("Empty");
			m_qualityImage.SetToUIStateExtra("N");
			m_qualityImage.SetActiveSafely(_1: false);
			return;
		}
		component.SetToUIStateExtra("Equip");
		m_iconImage.sprite = AssetUtility.GetSprite(_1.Icon);
		Rarity rarity = _1.Rarity;
		string text = "N";
		switch (rarity)
		{
		case Rarity.Rarity_N:
			text = "N";
			break;
		case Rarity.Rarity_R:
			text = "R";
			break;
		case Rarity.Rarity_SR:
			text = "SR";
			break;
		case Rarity.Rarity_SSR:
			text = "SSR";
			break;
		}
		m_qualityImage.SetToUIStateExtra(text);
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
