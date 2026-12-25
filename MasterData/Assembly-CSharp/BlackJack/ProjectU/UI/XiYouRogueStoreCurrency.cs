using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueStoreCurrency : UIControllerBase
{
	public Action<int> ActionOnCurrencyClick;

	private int m_currencyItemId;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coinIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_coinCount;

	[AutoBind("./ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickAreaButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickAreaButton.onClick.AddListener(OnCurrencyClickCb);
	}

	public void ShowItem(int p1, int p2)
	{
		m_currencyItemId = p1;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			Debug.LogError("itemConf == null:" + p1);
			return;
		}
		m_coinIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_coinCount.text = p2.ToString();
	}

	private void OnCurrencyClickCb()
	{
		if (ActionOnCurrencyClick != null)
		{
			ActionOnCurrencyClick(m_currencyItemId);
		}
	}
}
