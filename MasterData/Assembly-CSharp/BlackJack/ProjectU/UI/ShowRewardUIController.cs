using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ShowRewardUIController : UIControllerBase
{
	private List<BagItem> m_listItems = new List<BagItem>();

	private bool m_canItemClick = true;

	private List<BagItem> m_bagCache = new List<BagItem>();

	private GameObjectPool<RewardItemWithTagUIController> m_smallItemPool = new GameObjectPool<RewardItemWithTagUIController>();

	private GameObjectPoolIns m_pointObjPool = new GameObjectPoolIns();

	[AutoBind("./ClickButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clickBtnText;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./ExtraRwardPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_extraRwardPanelObj;

	[AutoBind("./ItemGroup/ItemScrollView/Viewport/PointList/PiontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_pointImage;

	[AutoBind("./ItemGroup/ItemScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointListObj;

	[AutoBind("./ItemGroup/ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_contentObj;

	[AutoBind("./ItemGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./ItemGroup/ItemScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ItemGroup/SmallItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_smallGroup;

	[AutoBind("./ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemReturnTip;

	public event Action EventOnCloseCb;

	public UIProcess CreateUIProcess(bool p1 = false)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "ShowFirst" : "ShowNormal", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void PlayRewardState(bool p1, bool p2, Action p3 = null)
	{
		m_panelState.SetToUIStateExtra(p2 ? "ShowFirst" : "ShowNormal", p1, p3: true, (bool flag) =>
		{
			if (p3 != null)
			{
				p3();
			}
		});
	}

	public void CleanInfo()
	{
		m_smallGroup.SetActiveSafely(p2: false);
		m_loopScrollView.SetActiveSafely(p2: false);
	}

	public void UpdateRewardBg(List<BagItem> p1)
	{
		m_smallGroup.SetActiveSafely(p2: false);
		m_loopScrollView.SetActiveSafely(p2: false);
		if (p1.Count <= 5)
		{
			m_smallGroup.SetActiveSafely(p2: true);
		}
		else
		{
			m_loopScrollView.SetActiveSafely(p2: true);
		}
	}

	public void UpdateReward(List<BagItem> p1, bool p2, bool p3)
	{
		if (p1 == null)
		{
			Debug.LogError("in ShowRewardUIController, UpdateReward error!");
			return;
		}
		m_canItemClick = p2;
		m_listItems.Clear();
		m_listItems.AddRange(p1);
		if (p3)
		{
			m_listItems.Sort(SortBagItems);
		}
		if (p1.Count <= 5)
		{
			ShowSmallItems(m_listItems);
		}
		else
		{
			ShowBigItems(m_listItems);
		}
	}

	public void UpdateModeType(string p1)
	{
		m_itemReturnTip.SetActiveSafely(p2: false);
		if (p1 == "ItemReturn")
		{
			m_itemReturnTip.SetActiveSafely(p2: true);
		}
	}

	private int SortBagItems(BagItem p1, BagItem p2)
	{
		Rarity itemRarity = UIUtility.GetItemRarity(p1.m_itemId, p1.m_type);
		Rarity itemRarity2 = UIUtility.GetItemRarity(p2.m_itemId, p2.m_type);
		int num = ((p1.ItemConfig != null) ? p1.ItemConfig.RewardSortIndex : 0);
		int num2 = ((p2.ItemConfig != null) ? p2.ItemConfig.RewardSortIndex : 0);
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		IRewardItem rewardItem = p1 as IRewardItem;
		IRewardItem rewardItem2 = p2 as IRewardItem;
		if (rewardItem != null && rewardItem.RwdState == RewardItemWithTagUIController.ERewardState.ExtraReward)
		{
			num4 = (int)rewardItem.RwdState;
		}
		if (rewardItem2 != null && rewardItem2.RwdState == RewardItemWithTagUIController.ERewardState.ExtraReward)
		{
			num5 = (int)rewardItem2.RwdState;
		}
		int num6 = num2 - num;
		int num7 = itemRarity2 - itemRarity;
		int result = p1.m_itemId - p2.m_itemId;
		num3 = num4 - num5;
		int num8 = 0;
		if (num3 != 0)
		{
			return num3;
		}
		if (num6 != 0)
		{
			return num6;
		}
		if (num7 != 0)
		{
			return num7;
		}
		return result;
	}

	private void ShowSmallItems(List<BagItem> p1)
	{
		m_smallGroup.SetActiveSafely(p2: true);
		m_smallItemPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			RewardItemWithTagUIController rewardItemWithTagUIController = m_smallItemPool.Allocate(out var _);
			rewardItemWithTagUIController.Init();
			BagItem bagItem = p1.get_Item(i);
			if (bagItem.m_type == ItemType.ItemType_Soul)
			{
				rewardItemWithTagUIController.SetItemInfo(bagItem, bagItem.m_count > 1);
			}
			else
			{
				rewardItemWithTagUIController.SetItemInfo(bagItem, bagItem.m_count > 0);
			}
			rewardItemWithTagUIController.ItemCtrl.RegisterDefaultItemClick();
			rewardItemWithTagUIController.ItemCtrl.SetEnableItemClick(m_canItemClick);
			int num = i % 5;
			if (num == 0 || num == 2 || num == 4)
			{
				rewardItemWithTagUIController.ItemCtrl.ShowListUpState(p1: true);
			}
			else
			{
				rewardItemWithTagUIController.ItemCtrl.ShowListUpState(p1: false);
			}
		}
	}

	private void ShowBigItems(List<BagItem> p1)
	{
		m_loopScrollView.SetActiveSafely(p2: true);
		m_pointObjPool.Deactive();
		int count = p1.Count;
		if (p1.Count <= 10)
		{
			count = 10;
		}
		else
		{
			count = ((p1.Count % 5 == 0) ? p1.Count : (p1.Count / 5 * 5 + 5));
		}
		m_bagCache = p1;
		m_loopScrollView.totalCount = count;
		m_loopScrollView.RefillCells();
		m_loopScrollView.normalizedPosition = Vector2.one;
		m_loopScrollView.enabled = true;
		if (p1.Count <= 10)
		{
			m_loopScrollView.enabled = false;
		}
		UpdatePointScrollViewRect();
	}

	public void SetCloseBtnActive(bool p1)
	{
		m_clickButton.SetActiveSafely(p1);
	}

	public void SetCloseBtnTextActive(bool p1)
	{
		m_clickBtnText.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_clickButton.onClick.AddListener(OnCloseCb);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath);
		m_smallItemPool.Setup(asset, m_smallGroup);
		InitLoopScrollViewRect();
		m_pointListObj.SetActiveSafely(p2: true);
		m_pointImage.SetActiveSafely(p2: false);
		m_pointObjPool.Setup(m_pointImage.gameObject, m_pointListObj);
		m_loopScrollView.onValueChanged.AddListener((Vector2 p1) =>
		{
			RectTransform component = m_pointListObj.GetComponent<RectTransform>();
			RectTransform component2 = m_contentObj.GetComponent<RectTransform>();
			component.anchoredPosition = component2.anchoredPosition;
		});
	}

	private void InitLoopScrollViewRect()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_extraRwardPanelObj.transform, worldPositionStays: false);
		gameObject.SetActiveSafely(p2: false);
		m_listItemPool.GetPoolInfoByName("bagItem").prefab = gameObject;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		RewardItemWithTagUIController component = p2.gameObject.GetComponent<RewardItemWithTagUIController>();
		component.Init();
		component.ItemCtrl.RegisterDefaultItemClick();
		component.ItemCtrl.SetEnableItemClick(m_canItemClick);
		component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
	}

	private void OnBagItemNeedFill(UIControllerBase p1)
	{
		RewardItemWithTagUIController rewardItemWithTagUIController = p1 as RewardItemWithTagUIController;
		if (rewardItemWithTagUIController == null)
		{
			return;
		}
		int itemIndex = rewardItemWithTagUIController.ScrollItemCtrl.ItemIndex;
		int num = itemIndex % 5;
		if (num == 0 || num == 2 || num == 4)
		{
			rewardItemWithTagUIController.ItemCtrl.ShowListUpState(p1: true);
		}
		else
		{
			rewardItemWithTagUIController.ItemCtrl.ShowListUpState(p1: false);
		}
		if (itemIndex < m_bagCache.Count)
		{
			BagItem bagItem = m_bagCache.get_Item(itemIndex);
			if (bagItem.m_type == ItemType.ItemType_Soul)
			{
				rewardItemWithTagUIController.SetItemInfo(bagItem, bagItem.m_count > 1);
				rewardItemWithTagUIController.SetQuality(bagItem.ItemConfig.Rarity);
			}
			else
			{
				rewardItemWithTagUIController.SetItemInfo(bagItem, bagItem.m_count > 0);
			}
		}
		else
		{
			rewardItemWithTagUIController.ItemCtrl.SetNoItemInfo();
			rewardItemWithTagUIController.ItemCtrl.SetNoItemState(p1: false);
		}
	}

	private void UpdatePointScrollViewRect()
	{
		int num = m_bagCache.Count / 5;
		if (m_bagCache.Count % 5 != 0)
		{
			num++;
		}
		num--;
		int num2 = ((num * 6 >= 18) ? 18 : (num * 6));
		m_pointObjPool.Deactive();
		for (int i = 0; i < num2; i++)
		{
			m_pointObjPool.Allocate(out var _);
		}
		RectTransform component = m_pointListObj.GetComponent<RectTransform>();
		RectTransform component2 = m_contentObj.GetComponent<RectTransform>();
		component.anchoredPosition = component2.anchoredPosition;
	}

	private void OnCloseCb()
	{
		if (EventOnCloseCb != null)
		{
			EventOnCloseCb();
		}
	}
}
