using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassPurchaseItemUIController : UIControllerBase
{
	protected int m_giftId;

	protected int m_battlePassId;

	protected ConfigDataBattlePassActivationShowInfo m_giftShowInfo;

	protected bool m_isAdvanceActivation;

	protected string m_normalActivationNameStrKey;

	protected GameObject m_spine;

	protected GameObjectPool<BattlePassRewardPreviewItemUIController> m_objectPool = new GameObjectPool<BattlePassRewardPreviewItemUIController>();

	protected const string m_purchaseButtonCashState = "Cash";

	protected const string m_purchaseButtonCouponState = "Coupon";

	[AutoBind("./Detail/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconRoot;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/CostButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/CostButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_purchaseButtonStateCtrl;

	[AutoBind("./Detail/CostButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_purchaseButton;

	[AutoBind("./Detail/GottenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gottenGroup;

	[AutoBind("./Detail/GetScrollView /Viewport/Content", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_content;

	[AutoBind("./Detail/GetScrollView /Viewport/Content/Item01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_descItem;

	public ConfigDataGiftStoreItemInfo GiftConfig { get; set; }

	public event Action<UIControllerBase> EventOnBattlePassItemPurchaseButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_purchaseButton", OnBattlePassItemPurchaseButtonClick);
		if (null != m_descItem)
		{
			GameObjectUtility.AddControllerToGameObject<BattlePassRewardPreviewItemUIController>(m_descItem);
			m_descItem.SetActiveSafely(_1: false);
			m_objectPool.Setup(m_descItem, m_content);
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (m_spine != null)
		{
			UnityEngine.Object.Destroy(m_spine);
			m_spine = null;
		}
	}

	public void UpdateItem(int _1, ConfigDataBattlePassActivationShowInfo _1, bool _1, int _1)
	{
		m_giftId = _1;
		m_battlePassId = _1;
		m_giftShowInfo = _1;
		m_isAdvanceActivation = _1;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		GiftConfig = configDataGiftStoreItemInfo;
		if (m_spine != null)
		{
			UnityEngine.Object.Destroy(m_spine);
			m_spine = null;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1.Icon);
		if (asset != null)
		{
			m_spine = UnityEngine.Object.Instantiate(asset, m_iconRoot);
			m_spine.transform.localPosition = Vector3.zero;
			m_spine.transform.localScale = Vector3.one;
		}
		m_nameText.text = ConfigDataUtils._0024MGb(_1.NameStrKey);
		UpdateBoughtGroup();
		UpdateShowItems();
	}

	protected virtual void UpdateBoughtGroup()
	{
		if (!BattlePassUtil.IsActivationBought(m_giftId) && !BattlePassUtil.IsAdvancePassActivated(BattlePassUtil.GetCurBattlePassId()))
		{
			string realMoneySymbol = BattlePassUtil.GetRealMoneySymbol(m_giftId);
			double showPrice = BattlePassUtil.GetShowPrice(m_giftId);
			m_gottenGroup.SetActiveSafely(_1: false);
			m_purchaseButton.SetActiveSafely(_1: true);
			m_purchaseButtonStateCtrl.SetToUIStateExtra("Cash");
			m_valueText.text = string.Format("{0}{1}", realMoneySymbol, showPrice.ToString("0.##"));
		}
		else
		{
			m_gottenGroup.SetActiveSafely(_1: true);
			m_purchaseButton.SetActiveSafely(_1: false);
		}
	}

	protected virtual void UpdateShowItems()
	{
		List<ItemInfo> list = new List<ItemInfo>();
		list.AddRange(m_giftShowInfo.AdvanceActivitionReward);
		m_objectPool.Deactive();
		for (int i = 0; i < list.Count; i++)
		{
			bool  = false;
			BattlePassRewardPreviewItemUIController battlePassRewardPreviewItemUIController = m_objectPool.Allocate(out );
			if ()
			{
				battlePassRewardPreviewItemUIController.Init();
			}
			battlePassRewardPreviewItemUIController.UpdateItem(list.get_Item(i));
		}
	}

	public void RefreshItem()
	{
		if (m_giftId > 0 && m_giftShowInfo != null)
		{
			UpdateItem(m_giftId, m_giftShowInfo, m_isAdvanceActivation, m_battlePassId);
		}
	}

	public void RegisterPurchaseButtonClickEvent(Action<UIControllerBase> _1)
	{
		EventOnBattlePassItemPurchaseButtonClick += _1;
	}

	protected void OnBattlePassItemPurchaseButtonClick(UIControllerBase _1)
	{
		if (EventOnBattlePassItemPurchaseButtonClick != null)
		{
			EventOnBattlePassItemPurchaseButtonClick(_1);
		}
	}
}
