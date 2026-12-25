using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeCurrencyItemUIController : UIControllerBase
{
	public ConfigDataItemInfo ConfItem;

	[AutoBind("./CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coinIcon;

	[AutoBind("./Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text2;

	[AutoBind("./ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickAreaButton;

	public event Action<HomeCurrencyItemUIController> EventOnClick;

	public void ShowItem(int p1)
	{
		ConfItem = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		m_coinIcon.sprite = AssetUtility.GetSprite(ConfItem.ItemIcon);
		int num = GameStaticVar.gamePlayer._0024IID(ConfItem.ItemType, p1);
		int num2 = GameStaticVar.gamePlayer._0024tud(ConfItem.ItemType, p1);
		m_text1.text = num2.ToString();
		m_text2.text = num.ToString();
		if (num2 >= num)
		{
			m_text1.text = string.Format("<color={0}>{1}</color>", "#FF0000FF", num2);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickAreaButton.onClick.AddListener(OnClickCb);
	}

	private void OnClickCb()
	{
		if (EventOnClick != null)
		{
			EventOnClick(this);
		}
	}
}
