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

	public void UpdateView(BagItem p1, int p2)
	{
		m_info = p1;
		UIUtility.SetItemRarityIcon(m_quailtyImage, p1.m_itemId, p1.m_type);
		UIUtility.SetItemIcon(m_iconImage, p1.m_itemId, p1.m_type);
		m_countText.text = p2.ToString();
		if (p1.ItemConfig != null && !string.IsNullOrEmpty(p1.ItemConfig.SpecialTagIcon))
		{
			m_profTagImage.enabled = true;
			m_profTagImage.sprite = AssetUtility.GetSprite(p1.ItemConfig.SpecialTagIcon);
		}
		else
		{
			m_profTagImage.enabled = false;
		}
		m_btn.onClick.AddListener(OnClicked);
	}

	public void SetEnabled(bool p1)
	{
		m_isEnabled = p1;
		m_mainStateCtrl.SetToUIStateExtra(p1 ? "Normal" : "Gray");
	}

	public void OnClicked()
	{
		if (m_isEnabled && actionOnClick != null)
		{
			actionOnClick(this);
		}
	}
}
