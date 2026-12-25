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

	public void SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void SetRootBtnClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnRoot", p1);
	}

	public void SetAmountText(string p1)
	{
		m_txtAmount.SetTextSafely(p1);
	}

	public void SetIcon(ConfigDataItemInfo p1)
	{
		if (p1 != null)
		{
			SetIcon(p1.ItemIcon);
			return;
		}
		Debug.LogWarning("TravelCurrencyCard SetIcon failed! itemInfo is null");
		m_imgIcon.sprite = null;
		m_imgIcon.SetAlpha(0f);
	}

	public void SetIcon(string p1)
	{
		Sprite sprite = AssetUtility.GetSprite(p1);
		m_imgIcon.sprite = sprite;
		m_imgIcon.SetAlpha((sprite == null) ? 0f : 1f);
	}

	public void ShowGMAddItemView(int p1)
	{
	}
}
