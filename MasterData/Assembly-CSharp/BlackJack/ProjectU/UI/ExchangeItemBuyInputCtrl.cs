using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ExchangeItemBuyInputCtrl : UIControllerBase
{
	public int mInputCount;

	public int m_maxCount;

	public Action<int> OnBuyOperation;

	private int m_remainCount;

	private ExchangeBuyButtonCtrl m_buyState;

	[AutoBind("./DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemDes;

	[AutoBind("./ButtonGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBuy;

	[AutoBind("./ButtonGroup/InputField", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_inputCount;

	[AutoBind("./ButtonGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSub;

	[AutoBind("./ButtonGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnAdd;

	[AutoBind("./ButtonGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnMax;

	[AutoBind("./ButtonGroup/CancelButotn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnCancel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyState = GameObjectUtility.AddControllerToGameObject<ExchangeBuyButtonCtrl>(m_btnBuy.gameObject);
		m_btnBuy.onClick.AddListener(OnGoldItemBuy);
		m_btnSub.onClick.AddListener(OnSub);
		m_btnAdd.onClick.AddListener(OnAdd);
		m_btnMax.onClick.AddListener(OnMax);
		m_inputCount.onEndEdit.AddListener(OnInputEnd);
		m_inputCount.onValueChanged.AddListener(OnInputChange);
		if (m_txtItemDes is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_txtItemDes).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	public void Show(int p1, ItemUIInfo p2, int p3 = 0)
	{
		m_remainCount = p1;
		m_maxCount = p3;
		string desc = p2.m_desc;
		if (m_txtItemDes is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_txtItemDes).SetContentText(desc);
		}
		else
		{
			m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(desc);
		}
		mInputCount = MaxCount(1);
		m_inputCount.text = mInputCount.ToString();
		UpdatePrice();
	}

	public void OnGoldItemBuy()
	{
		if (OnBuyOperation != null)
		{
			OnBuyOperation(mInputCount);
		}
	}

	public void OnInputEnd(string p1)
	{
		if (int.TryParse(p1, out var result))
		{
			if (result <= 0)
			{
				result = 1;
			}
			else
			{
				mInputCount = MaxCount(result);
			}
			m_inputCount.text = mInputCount.ToString();
			UpdatePrice();
		}
	}

	public void OnInputChange(string p1)
	{
	}

	public void OnAdd()
	{
		mInputCount = MaxCount(mInputCount + 1);
		m_inputCount.text = mInputCount.ToString();
		UpdatePrice();
	}

	public void OnSub()
	{
		if (mInputCount > 1)
		{
			mInputCount--;
			m_inputCount.text = mInputCount.ToString();
			UpdatePrice();
		}
	}

	public void OnMax()
	{
		mInputCount = MaxCount(int.MaxValue);
		m_inputCount.text = mInputCount.ToString();
		UpdatePrice();
	}

	public void UpdatePrice()
	{
		_ = GameManager.Instance.PlayerContext;
		m_buyState.ShowBuyState2(m_maxCount > 0);
	}

	public int MaxCount(int p1)
	{
		return Math.Min(m_remainCount, Math.Max(1, Math.Min(m_maxCount, p1)));
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		UIUtility.OnContentLinkTextClick(p1, p2, m_txtItemDes.gameObject);
	}
}
