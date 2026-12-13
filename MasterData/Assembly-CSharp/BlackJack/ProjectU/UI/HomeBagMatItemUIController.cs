using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeBagMatItemUIController : UIControllerBase
{
	public Action<HomeBagMatItemUIController> OnClick;

	public BagItem m_bagItem;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public void ShowItem(BagItem _1)
	{
		m_bagItem = _1;
		UIUtility.SetItemIcon(m_iconImage, _1.m_itemId, _1.m_type);
		int num = GameStaticVar.gamePlayer._0024GHD(_1.m_type, _1.m_itemId);
		if (m_bagItem.m_count < num)
		{
			m_numText.text = m_bagItem.m_count + "/" + GameStaticVar.gamePlayer._0024GHD(_1.m_type, _1.m_itemId);
		}
		else
		{
			string text = $"<color=#FF0000FF>{m_bagItem.m_count}</color>/{num}";
			m_numText.text = text;
		}
		m_nameText.text = ConfigDataUtils._0024MGb(m_bagItem.ItemConfig.ItemNameStrKey);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (OnClick != null)
		{
			OnClick(this);
		}
	}
}
