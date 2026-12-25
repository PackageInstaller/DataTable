using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WishJewelryUIController : UIControllerBase
{
	private List<WishJewelryRewardItemUIController> m_rewardList = new List<WishJewelryRewardItemUIController>();

	private List<WishJewelryPoolTabUIController> m_poolTabList = new List<WishJewelryPoolTabUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./Root/Currency1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyCountText;

	[AutoBind("./Root/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyButton;

	[AutoBind("./Root/Currency1/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyAddButton;

	[AutoBind("./Root/Currency1/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyImage;

	[AutoBind("./Root/Currency2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyCountText2;

	[AutoBind("./Root/Currency2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_currencyButton2;

	[AutoBind("./Root/Currency2/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyImage2;

	[AutoBind("./Root/Tip/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_crystalExchangeLeftTime;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_descButton;

	[AutoBind("./Root/RewardRecordButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordButton;

	[AutoBind("./Root/ChangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_changeSelectJewelryButton;

	[AutoBind("./Root/ButtonGroup/SelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectJewelryButton;

	[AutoBind("./Root/ButtonGroup/SelectOneButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_drawOneButton;

	[AutoBind("./Root/ButtonGroup/SelectTenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_drawTenButton;

	[AutoBind("./Root/LeftGroup/UnLockGroup/CheckButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_poolDescButton;

	[AutoBind("./Root/LeftGroup/ToggleList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_poolTabRoot;

	[AutoBind("./Root/ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Prefab/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemObj;

	[AutoBind("./Root/LeftGroup/UnLockGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockPoolText;

	[AutoBind("./Root/QualityImage/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeText;

	[AutoBind("./Root/ChangeButton/TimesGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_changeSelectJewelryLeftTimeText;

	[AutoBind("./Root/ButtonGroup/SelectOneButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_oneButtonCurrencyIcon;

	[AutoBind("./Root/ButtonGroup/SelectTenButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tenButtonCurrencyIcon;

	[AutoBind("./Root/ButtonGroup/SelectOneButton/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_oneButtonCurrencyNeedText;

	[AutoBind("./Root/ButtonGroup/SelectTenButton/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tenButtonCurrencyNeedText;

	[AutoBind("./Root/SummonGiftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_summonGiftButton;

	[AutoBind("./Root/SummonGiftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_summonGiftStateCtrl;

	[AutoBind("./Root/SummonGiftGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_summonGiftRedMark;

	[AutoBind("./Root/GiftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_giftStoreButton;

	public event Action<int> EventOnPoolTabItemClick;

	public event Action<GameObject, int> EventOnRewardItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_poolTabList.Clear();
		foreach (GameObject child in m_poolTabRoot.GetChildren())
		{
			WishJewelryPoolTabUIController wishJewelryPoolTabUIController = GameObjectUtility.AddControllerToGameObject<WishJewelryPoolTabUIController>(child);
			wishJewelryPoolTabUIController.EventOnItemClick += OnPoolTabClick;
			m_poolTabList.Add(wishJewelryPoolTabUIController);
		}
		m_rewardList.Clear();
		foreach (GameObject child2 in m_rewardRoot.GetChildren())
		{
			WishJewelryRewardItemUIController wishJewelryRewardItemUIController = GameObjectUtility.AddControllerToGameObject<WishJewelryRewardItemUIController>(GameObjectInstanteUtil.Instantiate(m_rewardItemObj, child2.transform));
			wishJewelryRewardItemUIController.EventOnItemClick += OnRewardItemClick;
			m_rewardList.Add(wishJewelryRewardItemUIController);
		}
		m_rewardItemObj.SetActiveSafely(p2: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void InitPanel(int p1, List<int> p2)
	{
		for (int i = 0; i < m_poolTabList.Count; i++)
		{
			if (i < p2.Count)
			{
				m_poolTabList.get_Item(i).SetActiveSafely(p2: true);
				m_poolTabList.get_Item(i).Init(p1, p2.get_Item(i));
				m_poolTabList.get_Item(i).EventOnItemClick += OnPoolTabClick;
			}
			else
			{
				m_poolTabList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdatePanel(int p1, int p2, List<int> p3, int p4, int p5)
	{
		foreach (WishJewelryPoolTabUIController poolTab in m_poolTabList)
		{
			if (poolTab.gameObject.activeSelf)
			{
				poolTab.UpdateItem(p2);
			}
		}
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(p2);
		for (int i = 0; i < m_rewardList.Count; i++)
		{
			if (i < p3.Count)
			{
				bool p6 = poolInfo.CurTrackItemId == p3.get_Item(i);
				bool p7 = poolInfo.SelectedCoreItemIds.Contains(p3.get_Item(i));
				m_rewardList.get_Item(i).SetActiveSafely(p2: true);
				m_rewardList.get_Item(i).UpdateItem(p3.get_Item(i));
				m_rewardList.get_Item(i).RefreshItem(p6, p7);
			}
			else
			{
				m_rewardList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		bool flag = WishJewelryUIUtil.HasSelectJewelry(p2);
		bool flag2 = WishJewelryUIUtil.CanSelectJewelry(p2);
		bool flag3 = WishJewelryUIUtil.IsPoolClose(p2);
		CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
		string p8;
		if (flag3)
		{
			p8 = "Got";
		}
		else
		{
			p8 = ((flag || !flag2) ? "Both" : "One");
		}
		buttonStateCtrl.SetToUIStateExtra(p8);
		m_changeSelectJewelryButton.SetActiveSafely(!flag3 & flag);
		m_changeSelectJewelryLeftTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WishJewelryTrackLeftTimeTip), Mathf.Max(1, poolInfo.Config.TrackUpTimes - poolInfo.CurTrackSSRTimes)));
		m_leftTimeText.SetTextSafely(poolInfo.Config.GuaranteeTimes - poolInfo.CurGuaranteedTimes);
		m_unlockPoolText.SetTextSafely($"{p4}/{p5}");
		RefreshCurrency(p1, p2);
		RefreshSummonGiftGroup(p1);
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).ItemId);
		m_oneButtonCurrencyIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_tenButtonCurrencyIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_oneButtonCurrencyNeedText.SetTextSafely($"{configDataItemInfo.ItemName}x{configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).Count}");
		m_tenButtonCurrencyNeedText.SetTextSafely($"{configDataItemInfo.ItemName}x{configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).Count * 5}");
	}

	public void RefreshCurrency(int p1, int p2)
	{
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(p2);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).ItemId);
		m_currencyImage2.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
		{
			m_currencyCountText2.SetTextSafely(GameStaticVar.gamePlayer._0024ckD((CurrencyType)configDataItemInfo.ID).ToString());
		}
		else
		{
			m_currencyCountText2.SetTextSafely(GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType).ToString());
		}
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024Iee(p1);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryOperationalInfo.SingleExtConsumeItems.get_Item(0).ItemId);
		m_currencyImage.sprite = AssetUtility.GetSprite(configDataItemInfo2.ItemIcon);
		if (configDataItemInfo2.ItemType == ItemType.ItemType_Currency)
		{
			m_currencyCountText.SetTextSafely(GameStaticVar.gamePlayer._0024ckD((CurrencyType)configDataItemInfo2.ID).ToString());
		}
		else
		{
			m_currencyCountText.SetTextSafely(GameStaticVar.gamePlayer._0024Sud(configDataItemInfo2.ID, configDataItemInfo2.ItemType).ToString());
		}
		m_crystalExchangeLeftTime.SetTextSafely(WishJewelryUIUtil.GetExtraDrawRemainTime(p1));
	}

	public void RefreshSummonGiftGroup(int p1)
	{
		bool flag = WishJewelryUIUtil.HasGiftItems(p1);
		m_summonGiftButton.SetActiveSafely(flag);
		if (flag)
		{
			bool flag2 = WishJewelryUIUtil.CanClaimGiftItems(p1);
			m_summonGiftStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Completed");
			m_summonGiftRedMark.SetActiveSafely(flag2);
		}
	}

	public void ShowGetAni(int p1, List<WishJewelryRewardItemUIController> p2, List<int> p3, Action p4)
	{
		StopAllCoroutines();
		StartCoroutine(DoShowGetAni(p1, p2, p3, p4));
	}

	private IEnumerator DoShowGetAni(int p1, List<WishJewelryRewardItemUIController> p2, List<int> p3, Action p4)
	{
		if (p2 == null || p2.Count == 0)
		{
			p4?.Invoke();
			yield break;
		}
		List<int> winkIndexList = new List<int>();
		if (p2.Count > p1)
		{
			foreach (WishJewelryRewardItemUIController item in p2)
			{
				if (p3.Contains(item.ItemId))
				{
					winkIndexList.Add(p2.IndexOf(item));
				}
			}
			List<int> list = new List<int>();
			for (int i = 0; i < p2.Count; i++)
			{
				if (!winkIndexList.Contains(i))
				{
					list.Add(i);
				}
			}
			if (list.Count > 1)
			{
				list = GetRandomElements(list, p1 - winkIndexList.Count);
			}
			winkIndexList.AddRange(list);
			winkIndexList.Sort();
		}
		else
		{
			for (int j = 0; j < p2.Count; j++)
			{
				winkIndexList.Add(j);
			}
		}
		for (int index = 0; index < winkIndexList.Count; index++)
		{
			int index2 = winkIndexList.get_Item(index);
			WishJewelryRewardItemUIController itemCtrl = p2.get_Item(index2);
			itemCtrl.SetAniState(p1: true, p3.Contains(itemCtrl.ItemId));
			float safeTime = 0f;
			while (itemCtrl.DuringAniState() && safeTime < 1f)
			{
				safeTime += Time.deltaTime;
				yield return null;
			}
		}
		p4?.Invoke();
	}

	public static List<int> GetRandomElements(List<int> p1, int p2)
	{
		if (p1 == null || p2 <= 0)
		{
			return new List<int>();
		}
		System.Random random = new System.Random();
		int count = p1.Count;
		if (count == 0)
		{
			return new List<int>();
		}
		p2 = Math.Min(p2, count);
		List<int> list = new List<int>(p1);
		for (int i = 0; i < p2; i++)
		{
			int index = random.Next(i, count);
			int value = list.get_Item(i);
			list.set_Item(i, list.get_Item(index));
			list.set_Item(index, value);
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < p2; j++)
		{
			list2.Add(list.get_Item(j));
		}
		list2.Sort();
		return list2;
	}

	public List<WishJewelryRewardItemUIController> GetRewardList()
	{
		List<WishJewelryRewardItemUIController> list = new List<WishJewelryRewardItemUIController>();
		foreach (WishJewelryRewardItemUIController reward in m_rewardList)
		{
			if (reward.gameObject.activeSelf)
			{
				list.Add(reward);
			}
		}
		return list;
	}

	private void OnPoolTabClick(int p1)
	{
		if (EventOnPoolTabItemClick != null)
		{
			EventOnPoolTabItemClick(p1);
		}
	}

	private void OnRewardItemClick(GameObject p1, int p2)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(p1, p2);
		}
	}
}
