using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class StoreSkinPanel : StoreNormalPanel<StoreSkinWareItem, SkinWareItemData>, IStore
{
	public bool m_bStartAutoRefresh;

	public LoopScrollRect m_loopscrollrc;

	private List<SkinWareItemData> m_itemdts = new List<SkinWareItemData>(32);

	[AutoBind("./ItemListScrollView/Viewport/Content/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesRoot;

	[AutoBind("./ItemListScrollView/Viewport/Content/LineGroup/Line", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goshelvesItem;

	[AutoBind("./ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitemRoot;

	[AutoBind("./ItemListScrollView/Viewport/Content/SkinItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goitem;

	[AutoBind("./BGImages/WheelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_tweenAnimator;

	[AutoBind("./ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollrc;

	public int filterTabId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Create(m_goshelvesRoot, m_goshelvesItem, m_scrollrc.gameObject, m_goitemRoot, m_goitem, 4, 20, OnItemCreated);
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
				component.constraintCount = 4;
			}
			CreateeGeer(new Animator[1] { m_tweenAnimator }, m_loopscrollrc);
		}
		else
		{
			CreateeGeer(new Animator[1] { m_tweenAnimator }, m_scrollrc);
		}
	}

	private void OnItemCreated(GameObject _1, bool _1)
	{
		if (_1)
		{
			StoreSkinWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreSkinWareItem>(_1);
			_1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int num) =>
			{
				FillItem(ctrl, num);
			};
		}
	}

	public void FillItem(StoreSkinWareItem _1, int _1)
	{
		if (_1 >= 0 && _1 < m_itemdts.Count)
		{
			_1.FillItem(m_itemdts.get_Item(_1));
		}
	}

	public void UpdateContent(int _1 = 0)
	{
		filterTabId = _1;
		gameObject.SetActiveSafely(_1: true);
		UpdateView();
	}

	public override void OnRefresh()
	{
		base.OnRefresh();
		UpdateView();
	}

	public static bool IsValidSkinGood(FixedStoreItem _1)
	{
		if (string.IsNullOrEmpty(_1.Cfg.ShowEndTimeStr))
		{
			return true;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1._0024kHb().ItemId);
		if (configDataItemInfo == null)
		{
			return false;
		}
		if (configDataItemInfo.FunType != ItemFunType.ItemFunType_AddCharacterSkin || configDataItemInfo.FunParams.Count == 0)
		{
			return false;
		}
		int num = configDataItemInfo.FunParams.get_Item(0);
		if (ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num) == null)
		{
			return false;
		}
		return StoreGoldPanel.IsShouldShow(_1);
	}

	public static void UpdateRedPoint(int _1 = -1)
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD(5);
		if (fixedStore == null)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_STORE_SKIN, 0);
			return;
		}
		foreach (int validSkinStoreItemId in GetValidSkinStoreItemIds())
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(validSkinStoreItemId);
			if (fixedStoreItem == null || string.IsNullOrEmpty(fixedStoreItem.Cfg.NewStateEndTimeStr))
			{
				continue;
			}
			ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(fixedStoreItem);
			int subTabIndex = characterSkinInfo.SubTabIndex;
			string text = Singleton<RedPointSystem>.Instance._0024ppb(RedPointSystem.E_UIList.E_MAIN_STORE_SKIN_ITEM, subTabIndex, fixedStoreItem._0024JHb());
			DateTime result;
			if (GameStaticVar.gamePlayer._0024nhD(characterSkinInfo.ID))
			{
				Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
			}
			else if (DateTime.TryParse(fixedStoreItem.Cfg.NewStateEndTimeStr, out result))
			{
				int _2;
				if (_1 >= 0 && characterSkinInfo.SubTabIndex == _1)
				{
					Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
					GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_CharacterSkinShop, fixedStoreItem._0024JHb());
					GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_CharacterSkinShop, fixedStoreItem._0024JHb(), (int)result.Ticks);
				}
				else if (!GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_CharacterSkinShop, fixedStoreItem._0024JHb(), out _2) || _2 != (int)result.Ticks)
				{
					Singleton<RedPointSystem>.Instance._0024Lpb(text, 1);
				}
				else
				{
					Singleton<RedPointSystem>.Instance._0024Lpb(text, 0);
				}
			}
		}
	}

	public void UpdateView()
	{
		UpdateRedPoint(filterTabId);
		List<SkinWareItemData> skinItemData = GetSkinItemData(filterTabId);
		skinItemData.Sort((SkinWareItemData skinWareItemData, SkinWareItemData skinWareItemData2) =>
		{
			bool flag = skinWareItemData.GoldItemDt.sellout || PlayerContext.GamePlayer._0024MhD(skinWareItemData.ItemCfg.ID);
			bool flag2 = skinWareItemData2.GoldItemDt.sellout || PlayerContext.GamePlayer._0024MhD(skinWareItemData2.ItemCfg.ID);
			if (flag && !flag2)
			{
				return 1;
			}
			if (!flag & flag2)
			{
				return -1;
			}
			int num2 = skinWareItemData.GoldItemDt.itemfix.Cfg.UISort - skinWareItemData2.GoldItemDt.itemfix.Cfg.UISort;
			if (num2 != 0)
			{
				return num2;
			}
			double totalSeconds = (skinWareItemData.EndShowTime - skinWareItemData2.EndShowTime).TotalSeconds;
			if (totalSeconds == 0.0)
			{
				return skinWareItemData.GoldItemDt.storeitemIdx - skinWareItemData2.GoldItemDt.storeitemIdx;
			}
			return (totalSeconds > 0.0) ? 1 : (-1);
		});
		FillShelve(skinItemData.Count);
		useCurrency.Clear();
		for (int num = 0; num < skinItemData.Count; num++)
		{
			if (!useCurrency.Contains(skinItemData.get_Item(num).GoldItemDt.currencyType))
			{
				useCurrency.Add(skinItemData.get_Item(num).GoldItemDt.currencyType);
			}
		}
		m_itemdts = skinItemData;
		m_loopscrollrc.totalCount = m_itemdts.Count;
		m_loopscrollrc.RefillCells();
		if (OnStoreChange != null)
		{
			OnStoreChange(this);
		}
		m_bStartAutoRefresh = false;
	}

	private static IEnumerable<int> GetValidSkinStoreItemIds()
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD(5);
		if (fixedStore == null)
		{
			return Enumerable.Empty<int>();
		}
		return from fixedStoreItem in fixedStore._0024Hib().Where(IsValidSkinGood)
			select fixedStoreItem._0024JHb();
	}

	private static ConfigDataCharacterSkinInfo GetCharacterSkinInfo(FixedStoreItem _1)
	{
		if (GameStaticVar.gamePlayer._0024nOD(5) == null)
		{
			return null;
		}
		ConfigDataCharacterSkinInfo result = null;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1._0024kHb().ItemId);
		if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0)
		{
			int num = configDataItemInfo.FunParams.get_Item(0);
			result = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num);
		}
		return result;
	}

	private List<SkinWareItemData> GetSkinItemData(int _1 = 0)
	{
		List<SkinWareItemData> list = new List<SkinWareItemData>();
		FixedStore fixedStore = PlayerContext.GamePlayer._0024nOD(5);
		if (fixedStore == null)
		{
			return list;
		}
		DateTime dateTime = PlayerContext.GamePlayer._0024Jpd();
		int num = 0;
		foreach (int validSkinStoreItemId in GetValidSkinStoreItemIds())
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(validSkinStoreItemId);
			ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(fixedStoreItem);
			if (characterSkinInfo != null && characterSkinInfo.SubTabIndex == _1)
			{
				list.Add(new SkinWareItemData
				{
					GoldItemDt = new GoldWareItemData
					{
						currencyType = fixedStoreItem._0024KHb(),
						info = fixedStoreItem._0024kHb(),
						price = fixedStoreItem._0024lHb(dateTime),
						storeitemId = fixedStoreItem._0024JHb(),
						storeitemIdx = num++,
						showrefresh = fixedStoreItem._0024vHb(),
						refreshTime = fixedStoreItem._0024VHb(),
						limittimes = fixedStoreItem._0024rHb(),
						maxtimes = fixedStoreItem._0024RHb(),
						refreshType = fixedStoreItem.RefreshType,
						resetParam = fixedStoreItem.ResetParam,
						lockedType = fixedStoreItem.LockType,
						lockParam1 = fixedStoreItem._0024Aib(),
						lockLevel = fixedStoreItem._0024bib(),
						normalprice = fixedStoreItem._0024QHb(),
						hasdiscount = fixedStoreItem._0024nHb(dateTime),
						itemfix = fixedStoreItem
					},
					ItemCfg = characterSkinInfo,
					EndShowTime = fixedStoreItem.ShowEndTime
				});
			}
		}
		return list;
	}

	public static bool HasAnyValidGoods(int _1 = 0)
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD(5);
		if (fixedStore == null)
		{
			return false;
		}
		foreach (int validSkinStoreItemId in GetValidSkinStoreItemIds())
		{
			ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(fixedStore._0024Iib(validSkinStoreItemId));
			if (characterSkinInfo != null && characterSkinInfo.SubTabIndex == _1)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasValidGoods(int _1, ref string _1)
	{
		return false;
	}

	public StoreId GetStoreID()
	{
		return StoreId.StoreId_SkinHero;
	}

	public int GoodsCount()
	{
		return m_itemdts.Count;
	}

	public override void Update()
	{
		base.Update();
		for (int i = 0; i < m_itemdts.Count; i++)
		{
			if (m_itemdts.get_Item(i).IsWaitRefresh && !m_bStartAutoRefresh)
			{
				m_bStartAutoRefresh = true;
				StartCoroutine(AutoRefreshCoroutine());
			}
		}
	}

	private IEnumerator AutoRefreshCoroutine()
	{
		yield return new WaitForSeconds(1f);
		UpdateView();
		m_bStartAutoRefresh = false;
	}
}
