using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelCurrencyCard : UIControllerBase
{
	private GMAddItemView m_gmAddItemView;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRoot;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_btnAddGameObject;

	[AutoBind("./CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtAmount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_txtAmount.SetTextSafely(string.Empty);
		m_txtAmount.supportRichText = true;
		m_imgIcon.sprite = null;
		m_imgIcon.SetAlpha(1f);
		if (m_btnAddGameObject != null)
		{
			m_btnAddGameObject.SetActive(value: false);
		}
	}

	public void SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void SetRootBtnClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnRoot", _1);
	}

	public void SetAmountText(string _1)
	{
		m_txtAmount.SetTextSafely(_1);
	}

	public void SetIcon(ConfigDataItemInfo _1)
	{
		if (_1 != null)
		{
			SetIcon(_1.ItemIcon);
			return;
		}
		Debug.LogWarning("TravelCurrencyCard SetIcon failed! itemInfo is null");
		m_imgIcon.sprite = null;
		m_imgIcon.SetAlpha(0f);
	}

	public void SetIcon(string _1)
	{
		Sprite sprite = AssetUtility.GetSprite(_1);
		m_imgIcon.sprite = sprite;
		m_imgIcon.SetAlpha((sprite == null) ? 0f : 1f);
	}

	public void ShowGMAddItemView(int _1)
	{
	}
}
