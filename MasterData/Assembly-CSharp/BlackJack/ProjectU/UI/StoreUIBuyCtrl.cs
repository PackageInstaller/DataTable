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

public class StoreUIBuyCtrl : UIControllerBase
{
	public Func<int, int, bool> OnBuyConfirm;

	public Action m_onCloseCallbackAction;

	private ItemInfo mItemInfo;

	public int m_storeItemId;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyButton;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelButton;

	[AutoBind("./Detail/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./Detail/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueTxt;

	[AutoBind("./Detail/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itempivot;

	[AutoBind("./Detail/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyicon;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_closeButton", OnClose);
		SetButtonClickListener("m_cancelButton", OnClose);
		SetButtonClickListener("m_buyButton", OnBuy);
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void OnBuy(UIControllerBase _1)
	{
		bool flag = true;
		if (OnBuyConfirm != null)
		{
			flag = OnBuyConfirm(m_storeItemId, -1);
		}
		if (flag)
		{
			OnClose(_1);
		}
	}

	private void OnClose(UIControllerBase _1)
	{
		m_commonUIState.SetToUIStateExtra("Close");
		if (m_onCloseCallbackAction != null)
		{
			m_onCloseCallbackAction();
		}
	}

	public void ShowStoreItem(FixedStoreItem _1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_storeItemId = _1._0024mHb();
		mItemInfo = _1._0024MHb();
		DateTime dateTime = PlayerContext.GamePlayer._0024NTd();
		m_valueTxt.text = _1._0024NHb(dateTime).ToString();
		string text = BagItemHelper._0024kLB(ItemType.ItemType_Currency, (int)_1._0024nHb());
		if (!string.IsNullOrEmpty(text))
		{
			m_currencyicon.sprite = AssetUtility.GetSprite(text);
		}
		if (mItemInfo != null)
		{
			m_nameTxt.text = UIUtility.GetItemName(mItemInfo.ItemId, mItemInfo.ItemType);
			m_descTxt.text = UnderscoreLinkText.ReplaceLink(UIUtility.GetItemDesc(mItemInfo.ItemId, mItemInfo.ItemType));
			CreateItem().SetItemInfo(mItemInfo.ItemType, mItemInfo.ItemId, mItemInfo.Count.ToString());
		}
	}

	public void ShowRandomStoreItem(RandomStoreItem _1, int _1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_storeItemId = _1;
		mItemInfo = _1._0024ykb();
		PlayerContext.GamePlayer._0024NTd();
		m_valueTxt.text = _1._0024Xkb().ToString();
		string text = BagItemHelper._0024kLB(ItemType.ItemType_Currency, (int)_1._0024xkb());
		if (!string.IsNullOrEmpty(text))
		{
			m_currencyicon.sprite = AssetUtility.GetSprite(text);
		}
		if (mItemInfo != null)
		{
			m_nameTxt.text = UIUtility.GetItemName(mItemInfo.ItemId, mItemInfo.ItemType);
			m_descTxt.text = UnderscoreLinkText.ReplaceLink(UIUtility.GetItemDesc(mItemInfo.ItemId, mItemInfo.ItemType));
			CreateItem().SetItemInfo(mItemInfo.ItemType, mItemInfo.ItemId, mItemInfo.Count.ToString());
		}
	}

	private CommonItemIconUIController CreateItem()
	{
		CommonItemIconUIController commonItemIconUIController = m_itempivot.GetComponentInChildren<CommonItemIconUIController>();
		if (commonItemIconUIController == null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_itempivot, worldPositionStays: false);
			commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		}
		return commonItemIconUIController;
	}
}
