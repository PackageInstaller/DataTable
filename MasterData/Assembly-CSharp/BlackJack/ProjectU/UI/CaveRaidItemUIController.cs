using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./Quailty", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_quailtyImage;

	[AutoBind("./ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	[AutoBind("./ProfTagImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_profTagImage;

	public Action<CaveRaidItemUIController> actionOnClick;

	private bool m_isEnabled;

	private BagItem m_info;

	public BagItem itemInfo => m_info;

	public void UpdateView(BagItem _1, int _1)
	{
		m_info = _1;
		UIUtility.SetItemRarityIcon(m_quailtyImage, _1.m_itemId, _1.m_type);
		UIUtility.SetItemIcon(m_iconImage, _1.m_itemId, _1.m_type);
		m_countText.text = _1.ToString();
		if (_1.ItemConfig != null && !string.IsNullOrEmpty(_1.ItemConfig.SpecialTagIcon))
		{
			m_profTagImage.enabled = true;
			m_profTagImage.sprite = AssetUtility.GetSprite(_1.ItemConfig.SpecialTagIcon);
		}
		else
		{
			m_profTagImage.enabled = false;
		}
		m_btn.onClick.AddListener(OnClicked);
	}

	public void SetEnabled(bool _1)
	{
		m_isEnabled = _1;
		m_mainStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Gray");
	}

	public void OnClicked()
	{
		if (m_isEnabled && actionOnClick != null)
		{
			actionOnClick(this);
		}
	}
}
