using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ItemBuyInputCtrl : UIControllerBase
{
	public int mInputCount;

	public FixedStoreItem m_curItemDt;

	public Action<int> OnBuyOperation;

	private BuyButtonCtrl m_buyState;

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

	[AutoBind("./ButtonGroup/RemindGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_remindGroup;

	[AutoBind("./ButtonGroup/RemindGroup/Image", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_nextCurrency;

	[AutoBind("./ButtonGroup/RemindGroup/NumText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nextPrice;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyState = GameObjectUtility.AddControllerToGameObject<BuyButtonCtrl>(m_btnBuy.gameObject);
		m_btnBuy.onClick.AddListener(OnGoldItemBuy);
		m_btnSub.onClick.AddListener(OnSub);
		m_btnAdd.onClick.AddListener(OnAdd);
		m_btnMax.onClick.AddListener(OnMax);
		if (m_txtItemDes is UnderscoreLinkText)
		{
			((UnderscoreLinkText)m_txtItemDes).OnLinkClick.AddListener(OnContentLinkTextClick);
		}
		m_inputCount.onEndEdit.AddListener(OnInputEnd);
		m_inputCount.onValueChanged.AddListener(OnInputChange);
	}

	public void Show(GoldWareItemData _1, ItemUIInfo _1, int _1)
	{
		m_curItemDt = _1.itemfix;
		ShowDesc(_1);
		mInputCount = MaxCount(_1);
		m_inputCount.text = mInputCount.ToString();
		UpdatePrice();
	}

	public void Show(GoldWareItemData _1, BagItem _1, ItemUIInfo _1, int _1)
	{
		m_curItemDt = _1.itemfix;
		ShowDesc(_1);
		mInputCount = MaxCount(_1);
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

	public void OnInputEnd(string _1)
	{
		if (m_curItemDt != null && int.TryParse(_1, out var result))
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

	public void OnInputChange(string _1)
	{
	}

	public void OnAdd()
	{
		if (m_curItemDt != null)
		{
			mInputCount = MaxCount(mInputCount + 1);
			m_inputCount.text = mInputCount.ToString();
			UpdatePrice();
		}
	}

	public void OnSub()
	{
		if (m_curItemDt != null && mInputCount > 1)
		{
			mInputCount--;
			m_inputCount.text = mInputCount.ToString();
			UpdatePrice();
		}
	}

	public void OnMax()
	{
		if (m_curItemDt != null)
		{
			mInputCount = MaxCount(int.MaxValue);
			m_inputCount.text = mInputCount.ToString();
			UpdatePrice();
		}
	}

	public void UpdatePrice()
	{
		if (m_remindGroup != null)
		{
			m_remindGroup.SetActiveSafely(_1: false);
		}
		if (m_curItemDt.LockType == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel || m_curItemDt.LockType == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent || m_curItemDt.LockType == StoreItemUnlockType.StoreItemUnlockType_BuildingLevel)
		{
			m_btnBuy.SetActiveSafely(_1: false);
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = m_curItemDt._0024LHb(mInputCount, projectUPlayerContext.GetCurrServerTime());
		m_buyState.ShowBuyPrice(m_curItemDt._0024KHb(), num);
		UpdateNextPrice(m_curItemDt);
	}

	public int MaxCount(int _1)
	{
		if (m_curItemDt == null)
		{
			return 0;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = m_curItemDt._0024sHb();
		int val = ((m_curItemDt._0024RHb() > 0) ? (m_curItemDt._0024RHb() - m_curItemDt._0024rHb()) : int.MaxValue);
		int num2 = m_curItemDt._0024LHb(1, projectUPlayerContext.GetCurrServerTime());
		if (num2 > 0)
		{
			num = (int)Math.Min(projectUPlayerContext.GamePlayer._0024BeD(m_curItemDt._0024KHb()) / num2, num);
		}
		return Math.Min(val, Math.Max(1, Math.Min(num, _1)));
	}

	private void UpdateNextPrice(FixedStoreItem _1)
	{
		if (_1 != null && m_remindGroup != null && _1._0024mHb())
		{
			int num = _1._0024RHb();
			if (num <= 0 || num - _1._0024rHb() > 1)
			{
				m_remindGroup.SetActiveSafely(_1: true);
				m_nextPrice.SetTextSafely(_1._0024MHb());
				string text = BagItemHelper._0024lKB(ItemType.ItemType_Currency, (int)_1._0024KHb());
				m_nextCurrency.SetSpriteSafely(AssetUtility.GetSprite(text));
			}
		}
	}

	private void ShowDesc(ItemUIInfo _1)
	{
		if (m_txtItemDes != null)
		{
			if (m_txtItemDes is UnderscoreLinkText)
			{
				((UnderscoreLinkText)m_txtItemDes).SetContentText(_1.m_desc);
			}
			else
			{
				m_txtItemDes.text = UnderscoreLinkText.ReplaceLink(_1.m_desc);
			}
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		UIUtility.OnContentLinkTextClick(_1, _1, m_txtItemDes.gameObject);
	}
}
