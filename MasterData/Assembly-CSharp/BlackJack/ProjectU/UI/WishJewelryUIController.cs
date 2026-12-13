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
		m_rewardItemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void InitPanel(int _1, List<int> _1)
	{
		for (int i = 0; i < m_poolTabList.Count; i++)
		{
			if (i < _1.Count)
			{
				m_poolTabList.get_Item(i).SetActiveSafely(_1: true);
				m_poolTabList.get_Item(i).Init(_1, _1.get_Item(i));
				m_poolTabList.get_Item(i).EventOnItemClick += OnPoolTabClick;
			}
			else
			{
				m_poolTabList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdatePanel(int _1, int _1, List<int> _1, int _1, int _1)
	{
		foreach (WishJewelryPoolTabUIController poolTab in m_poolTabList)
		{
			if (poolTab.gameObject.activeSelf)
			{
				poolTab.UpdateItem(_1);
			}
		}
		WishJewelryPoolInfo poolInfo = WishJewelryUIUtil.GetPoolInfo(_1);
		for (int i = 0; i < m_rewardList.Count; i++)
		{
			if (i < _1.Count)
			{
				bool flag = poolInfo.CurTrackItemId == _1.get_Item(i);
				bool flag2 = poolInfo.SelectedCoreItemIds.Contains(_1.get_Item(i));
				m_rewardList.get_Item(i).SetActiveSafely(_1: true);
				m_rewardList.get_Item(i).UpdateItem(_1.get_Item(i));
				m_rewardList.get_Item(i).RefreshItem(flag, flag2);
			}
			else
			{
				m_rewardList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		bool flag3 = WishJewelryUIUtil.HasSelectJewelry(_1);
		bool flag4 = WishJewelryUIUtil.CanSelectJewelry(_1);
		bool flag5 = WishJewelryUIUtil.IsPoolClose(_1);
		CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
		string text;
		if (flag5)
		{
			text = "Got";
		}
		else
		{
			text = ((flag3 || !flag4) ? "Both" : "One");
		}
		buttonStateCtrl.SetToUIStateExtra(text);
		m_changeSelectJewelryButton.SetActiveSafely(!flag5 & flag3);
		m_changeSelectJewelryLeftTimeText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_WishJewelryTrackLeftTimeTip), Mathf.Max(1, poolInfo.Config.TrackUpTimes - poolInfo.CurTrackSSRTimes)));
		m_leftTimeText.SetTextSafely(poolInfo.Config.GuaranteeTimes - poolInfo.CurGuaranteedTimes);
		m_unlockPoolText.SetTextSafely($"{_1}/{_1}");
		RefreshCurrency(_1, _1);
		RefreshSummonGiftGroup(_1);
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).ItemId);
		m_oneButtonCurrencyIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_tenButtonCurrencyIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_oneButtonCurrencyNeedText.SetTextSafely($"{configDataItemInfo.ItemName}x{configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).Count}");
		m_tenButtonCurrencyNeedText.SetTextSafely($"{configDataItemInfo.ItemName}x{configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).Count * 5}");
	}

	public void RefreshCurrency(int _1, int _1)
	{
		ConfigDataWishJewelryPoolInfo configDataWishJewelryPoolInfo = ConfigDataLoader.Instance.GetConfigDataWishJewelryPoolInfo(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryPoolInfo.SingleConsumeItems.get_Item(0).ItemId);
		m_currencyImage2.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Currency)
		{
			m_currencyCountText2.SetTextSafely(GameStaticVar.gamePlayer._0024ajD((CurrencyType)configDataItemInfo.ID).ToString());
		}
		else
		{
			m_currencyCountText2.SetTextSafely(GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType).ToString());
		}
		ConfigDataWishJewelryOperationalInfo configDataWishJewelryOperationalInfo = GameStaticVar.gamePlayer._0024ade(_1);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataWishJewelryOperationalInfo.SingleExtConsumeItems.get_Item(0).ItemId);
		m_currencyImage.sprite = AssetUtility.GetSprite(configDataItemInfo2.ItemIcon);
		if (configDataItemInfo2.ItemType == ItemType.ItemType_Currency)
		{
			m_currencyCountText.SetTextSafely(GameStaticVar.gamePlayer._0024ajD((CurrencyType)configDataItemInfo2.ID).ToString());
		}
		else
		{
			m_currencyCountText.SetTextSafely(GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo2.ID, configDataItemInfo2.ItemType).ToString());
		}
		m_crystalExchangeLeftTime.SetTextSafely(WishJewelryUIUtil.GetExtraDrawRemainTime(_1));
	}

	public void RefreshSummonGiftGroup(int _1)
	{
		bool flag = WishJewelryUIUtil.HasGiftItems(_1);
		m_summonGiftButton.SetActiveSafely(flag);
		if (flag)
		{
			bool flag2 = WishJewelryUIUtil.CanClaimGiftItems(_1);
			m_summonGiftStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Completed");
			m_summonGiftRedMark.SetActiveSafely(flag2);
		}
	}

	public void ShowGetAni(int _1, List<WishJewelryRewardItemUIController> _1, List<int> _1, Action _1)
	{
		StopAllCoroutines();
		StartCoroutine(DoShowGetAni(_1, _1, _1, _1));
	}

	private IEnumerator DoShowGetAni(int _1, List<WishJewelryRewardItemUIController> _1, List<int> _1, Action _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1?.Invoke();
			yield break;
		}
		List<int> winkIndexList = new List<int>();
		if (_1.Count > _1)
		{
			foreach (WishJewelryRewardItemUIController item in _1)
			{
				if (_1.Contains(item.ItemId))
				{
					winkIndexList.Add(_1.IndexOf(item));
				}
			}
			List<int> list = new List<int>();
			for (int i = 0; i < _1.Count; i++)
			{
				if (!winkIndexList.Contains(i))
				{
					list.Add(i);
				}
			}
			if (list.Count > 1)
			{
				list = GetRandomElements(list, _1 - winkIndexList.Count);
			}
			winkIndexList.AddRange(list);
			winkIndexList.Sort();
		}
		else
		{
			for (int j = 0; j < _1.Count; j++)
			{
				winkIndexList.Add(j);
			}
		}
		for (int index = 0; index < winkIndexList.Count; index++)
		{
			int index2 = winkIndexList.get_Item(index);
			WishJewelryRewardItemUIController itemCtrl = _1.get_Item(index2);
			itemCtrl.SetAniState(_1: true, _1.Contains(itemCtrl.ItemId));
			float safeTime = 0f;
			while (itemCtrl.DuringAniState() && safeTime < 1f)
			{
				safeTime += Time.deltaTime;
				yield return null;
			}
		}
		_1?.Invoke();
	}

	public static List<int> GetRandomElements(List<int> _1, int _1)
	{
		if (_1 == null || _1 <= 0)
		{
			return new List<int>();
		}
		System.Random random = new System.Random();
		int count = _1.Count;
		if (count == 0)
		{
			return new List<int>();
		}
		_1 = Math.Min(_1, count);
		List<int> list = new List<int>(_1);
		for (int i = 0; i < _1; i++)
		{
			int index = random.Next(i, count);
			int value = list.get_Item(i);
			list.set_Item(i, list.get_Item(index));
			list.set_Item(index, value);
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < _1; j++)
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

	private void OnPoolTabClick(int _1)
	{
		if (EventOnPoolTabItemClick != null)
		{
			EventOnPoolTabItemClick(_1);
		}
	}

	private void OnRewardItemClick(GameObject _1, int _1)
	{
		if (EventOnRewardItemClick != null)
		{
			EventOnRewardItemClick(_1, _1);
		}
	}
}
