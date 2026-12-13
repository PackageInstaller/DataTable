using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreRechargePanel : StoreNormalPanel<StoreRechargeWareItem, IRechargeDataItem>, IStore
{
	public int ItemCount;

	public StoreId CurrentStoreId;

	public ButtonEx[] storeTab = new ButtonEx[2];

	public Transform mTabRoot;

	public Text mtxtActivityStoreTime;

	public GameObject mgoActivityStoreTime;

	public StoreId[] storeType = new StoreId[2]
	{
		StoreId.StoreId_Recharge,
		StoreId.StoreId_RechargeActivity
	};

	public LoopScrollRect m_loopscrollrc;

	private List<IRechargeDataItem> m_validItems = new List<IRechargeDataItem>();

	[AutoBind("./ScrollView/Viewport/ItemGorup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemListRoot;

	[AutoBind("./ScrollView/Viewport/ItemGorup/RechargeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemPrefab;

	[AutoBind("./ScrollView/Viewport/ItemGorup/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesRoot;

	[AutoBind("./ScrollView/Viewport/ItemGorup/LineGroup/LineImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesItem;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollrc;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	[AutoBind("./BGImages/WheelGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator2;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./CoverGroup/NoticBorder", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNotice;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Create(m_goshelvesRoot, m_goshelvesItem, m_scrollrc.gameObject, m_ItemListRoot, m_ItemPrefab, 3, ConfigDataLoader.Instance.GetAllConfigDataRechargeStoreItemInfo().Count, OnItemCreated);
		m_loopscrollrc = m_ItemList.ReplaceByLoopScroll(m_scrollrc);
		if (m_loopscrollrc != null)
		{
			m_scrollrc.enabled = false;
			GridLayoutGroup component = m_loopscrollrc.content.GetComponent<GridLayoutGroup>();
			if (component != null)
			{
				if (m_loopscrollrc.vertical)
				{
					component.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
				}
				else
				{
					component.constraint = GridLayoutGroup.Constraint.FixedRowCount;
				}
				component.constraintCount = 3;
			}
			CreateeGeer(new Animator[2] { m_tweenAnimator, m_tweenAnimator2 }, m_loopscrollrc);
		}
		else
		{
			CreateeGeer(new Animator[2] { m_tweenAnimator, m_tweenAnimator2 }, m_scrollrc);
		}
	}

	public void OnBuy(StoreRechargeWareItem _1)
	{
		if (_1.m_data is RechargeDataItem)
		{
			if (PDSDK.Instance != null && PDSDK.IsLogin)
			{
				GameDoPay.PDSDKRequestRechargeTryVoucher(_1.m_data.CommodityID, 1);
			}
			else
			{
				Debug.LogError("UnValid SDK");
			}
		}
		else if (_1.m_data is RechargeGiftDataItem)
		{
			ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(39);
			if (configDataStoreInfo != null && configDataStoreInfo.ActivityID > 0 && !OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(configDataStoreInfo.ActivityID)))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else
			{
				GameDoPay.GiftStoreBuyReq((_1.m_data as RechargeGiftDataItem).Cfg, 1);
			}
		}
	}

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (_1)
		{
			StoreRechargeWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreRechargeWareItem>(_1);
			ctrl.BuyOperation = OnBuy;
			_1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int num) =>
			{
				FillItem(ctrl, num);
			};
		}
	}

	public void FillItem(StoreRechargeWareItem _1, int _1)
	{
		if (_1 >= 0 && _1 < m_validItems.Count)
		{
			_1.FillItem(m_validItems.get_Item(_1));
		}
	}

	public override void OnRefresh()
	{
		if (gameObject.activeSelf)
		{
			UpdateContent(StoreId.StoreId_None, _1: false);
		}
	}

	public void CreateTabBtn(Transform _1)
	{
		for (int i = 0; i < _1.childCount; i++)
		{
			if (i >= storeTab.Length)
			{
				break;
			}
			StoreId storeTp = storeType[i];
			storeTab[i] = _1.GetChild(i).GetComponent<ButtonEx>();
			storeTab[i].onClick.AddListener(() =>
			{
				OnTabSelectStore(storeTp);
			});
		}
		mTabRoot = _1;
	}

	public void OnTabSelectStore(StoreId _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, (int)_1))
		{
			UpdateContent(_1, _1: true);
		}
	}

	public void RefreshTab()
	{
		int num = 0;
		for (int i = 0; i < storeType.Length; i++)
		{
			if (StoreUITask.IsStoreUnlock(storeType[i]))
			{
				storeTab[i].SetActiveSafely(_1: true);
				bool flag = storeType[i] == CurrentStoreId;
				storeTab[i].GetComponent<CommonUIStateController>().SetToUIStateExtra(flag ? "Select" : "Unselect");
				num++;
			}
			else
			{
				storeTab[i].SetActiveSafely(_1: false);
			}
		}
		if (num <= 1)
		{
			mTabRoot.SetActiveSafely(_1: false);
		}
		else
		{
			mTabRoot.SetActiveSafely(_1: true);
		}
	}

	public void Show(StoreId _1)
	{
		if (StoreUITask.IsStoreUnlock(StoreId.StoreId_RechargeActivity))
		{
			_1 = StoreId.StoreId_RechargeActivity;
		}
		UpdateContent(_1, _1: true);
		if (mTabRoot.gameObject.activeSelf)
		{
			m_uiState.SetToUIStateExtra("Double");
		}
		else
		{
			m_uiState.SetToUIStateExtra("Normal");
		}
	}

	public void UpdateContent(StoreId _1, bool _1)
	{
		if (_1 != StoreId.StoreId_None)
		{
			CurrentStoreId = _1;
		}
		bool flag = StoreUITask.IsStoreUnlock(CurrentStoreId);
		if (flag && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_Shop, (int)CurrentStoreId))
		{
			flag = false;
		}
		if (!flag)
		{
			if (CurrentStoreId == StoreId.StoreId_RechargeActivity)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			CurrentStoreId = StoreId.StoreId_Recharge;
		}
		if (CurrentStoreId == StoreId.StoreId_RechargeActivity)
		{
			m_goNotice.SetActiveSafely(_1: true);
		}
		else
		{
			m_goNotice.SetActiveSafely(_1: false);
		}
		StoreUITask.UpdateRedPoint();
		gameObject.SetActiveSafely(_1: true);
		ItemCount = 0;
		long totalrechargescore = GameStaticVar.gamePlayer._0024GID() / 100;
		m_validItems.Clear();
		if (CurrentStoreId == StoreId.StoreId_Recharge)
		{
			m_validItems = ((IEnumerable<ConfigDataRechargeStoreItemInfo>)(from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataRechargeStoreItemInfo()
				select keyValuePair.Value into configDataRechargeStoreItemInfo
				where totalrechargescore >= configDataRechargeStoreItemInfo.RechargeThred && GameDoPay.CheckGoods(configDataRechargeStoreItemInfo.CommodityID)
				select configDataRechargeStoreItemInfo).ToList()).Select((Func<ConfigDataRechargeStoreItemInfo, IRechargeDataItem>)((ConfigDataRechargeStoreItemInfo cfg) => new RechargeDataItem
			{
				Cfg = cfg
			})).ToList();
		}
		else
		{
			Dictionary<int, ConfigDataGiftStoreItemInfo> allConfigDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo();
			PlayerContext.GetCurrServerTime();
			foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in allConfigDataGiftStoreItemInfo)
			{
				if (item.Value.StoreId == CurrentStoreId && GameDoPay.CheckGoods(item.Value.CommodityID))
				{
					GiftStoreItem storeitem = PlayerContext.GamePlayer._0024lzD(item.Value.ID);
					m_validItems.Add(new RechargeGiftDataItem
					{
						Cfg = item.Value,
						storeitem = storeitem
					});
				}
			}
		}
		m_loopscrollrc.totalCount = m_validItems.Count;
		if (_1)
		{
			m_loopscrollrc.RefillCells();
		}
		else
		{
			Vector2 normalizedPosition = m_loopscrollrc.normalizedPosition;
			m_loopscrollrc.RefillCells(m_loopscrollrc.StartItemIndex);
			m_loopscrollrc.normalizedPosition = normalizedPosition;
		}
		FillShelve(m_validItems.Count);
		ItemCount = m_validItems.Count;
		if (_1)
		{
			m_loopscrollrc.verticalNormalizedPosition = 1f;
		}
		RefreshTab();
		if (OnStoreChange != null)
		{
			OnStoreChange(this);
		}
	}

	public override void Update()
	{
		base.Update();
		if (!(mtxtActivityStoreTime != null))
		{
			return;
		}
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(39);
		if (configDataStoreInfo == null)
		{
			return;
		}
		if (configDataStoreInfo.ActivityID > 0)
		{
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(configDataStoreInfo.ActivityID);
			if (activityInfo != null && activityInfo._0024vIe(PlayerContext.GetCurrServerTime()))
			{
				mtxtActivityStoreTime.text = BattlePassUtil.TimeSpanToString(activityInfo._0024sIe() - PlayerContext.GetCurrServerTime());
				mgoActivityStoreTime.SetActiveSafely(_1: true);
			}
			else
			{
				mgoActivityStoreTime.SetActiveSafely(_1: false);
			}
		}
		else
		{
			mgoActivityStoreTime.SetActiveSafely(_1: false);
		}
	}

	public bool HasValidGoods(int _1, ref string _1)
	{
		return false;
	}

	public StoreId GetStoreID()
	{
		return CurrentStoreId;
	}

	public int GoodsCount()
	{
		return ItemCount;
	}
}
