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

	private void OnItemCreated(GameObject p1, bool p2)
	{
		if (p2)
		{
			StoreSkinWareItem ctrl = GameObjectUtility.AddControllerToGameObject<StoreSkinWareItem>(p1);
			p1.GetComponent<PoolObject>().EventOnScrollCellIndex += (int p3) =>
			{
				FillItem(ctrl, p3);
			};
		}
	}

	public void FillItem(StoreSkinWareItem p1, int p2)
	{
		if (p2 >= 0 && p2 < m_itemdts.Count)
		{
			p1.FillItem(m_itemdts.get_Item(p2));
		}
	}

	public void UpdateContent(int p1 = 0)
	{
		filterTabId = p1;
		gameObject.SetActiveSafely(p2: true);
		UpdateView();
	}

	public override void OnRefresh()
	{
		base.OnRefresh();
		UpdateView();
	}

	public static bool IsValidSkinGood(FixedStoreItem p1)
	{
		ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(p1);
		if (characterSkinInfo != null && GameStaticVar.gamePlayer._0024ZQe(characterSkinInfo.OwnCharShowInfo.OwnerCharId, characterSkinInfo.ID))
		{
			return false;
		}
		if (string.IsNullOrEmpty(p1.Cfg.ShowEndTimeStr))
		{
			return true;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1._0024Sib().ItemId);
		if (configDataItemInfo == null)
		{
			return false;
		}
		if (configDataItemInfo.FunType != ItemFunType.ItemFunType_AddCharacterSkin || configDataItemInfo.FunParams.Count == 0)
		{
			return false;
		}
		int p2 = configDataItemInfo.FunParams.get_Item(0);
		if (ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p2) == null)
		{
			return false;
		}
		return StoreGoldPanel.IsShouldShow(p1);
	}

	public static void UpdateRedPoint(int p1 = -1)
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(5);
		if (fixedStore == null)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_STORE_SKIN, 0);
			return;
		}
		foreach (int item in from fixedStoreItem2 in fixedStore._0024qIb()
			select fixedStoreItem2._0024sib())
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(item);
			if (fixedStoreItem == null || string.IsNullOrEmpty(fixedStoreItem.Cfg.NewStateEndTimeStr))
			{
				continue;
			}
			ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(fixedStoreItem);
			if (characterSkinInfo == null)
			{
				continue;
			}
			int subTabIndex = characterSkinInfo.SubTabIndex;
			string p2 = Singleton<RedPointSystem>.Instance._0024aqb(RedPointSystem.E_UIList.E_MAIN_STORE_SKIN_ITEM, subTabIndex, fixedStoreItem._0024sib());
			DateTime result;
			if (!IsValidSkinGood(fixedStoreItem) || GameStaticVar.gamePlayer._0024fND(characterSkinInfo.ID))
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p2, 0);
			}
			else if (DateTime.TryParse(fixedStoreItem.Cfg.NewStateEndTimeStr, out result))
			{
				int p3;
				if (p1 >= 0 && characterSkinInfo.SubTabIndex == p1)
				{
					Singleton<RedPointSystem>.Instance._0024WPb(p2, 0);
					GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_CharacterSkinShop, fixedStoreItem._0024sib());
					GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_CharacterSkinShop, fixedStoreItem._0024sib(), (int)result.Ticks);
				}
				else if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_CharacterSkinShop, fixedStoreItem._0024sib(), out p3) || p3 != (int)result.Ticks)
				{
					Singleton<RedPointSystem>.Instance._0024WPb(p2, 1);
				}
				else
				{
					Singleton<RedPointSystem>.Instance._0024WPb(p2, 0);
				}
			}
		}
	}

	public void UpdateView()
	{
		UpdateRedPoint(filterTabId);
		List<SkinWareItemData> skinItemData = GetSkinItemData(filterTabId);
		skinItemData.Sort((SkinWareItemData p1, SkinWareItemData p2) =>
		{
			bool flag = p1.GoldItemDt.sellout || PlayerContext.GamePlayer._0024END(p1.ItemCfg.ID);
			bool flag2 = p2.GoldItemDt.sellout || PlayerContext.GamePlayer._0024END(p2.ItemCfg.ID);
			if (flag && !flag2)
			{
				return 1;
			}
			if (!flag & flag2)
			{
				return -1;
			}
			int num2 = p1.GoldItemDt.itemfix.Cfg.UISort - p2.GoldItemDt.itemfix.Cfg.UISort;
			if (num2 != 0)
			{
				return num2;
			}
			double totalSeconds = (p1.EndShowTime - p2.EndShowTime).TotalSeconds;
			if (totalSeconds == 0.0)
			{
				return p1.GoldItemDt.storeitemIdx - p2.GoldItemDt.storeitemIdx;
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
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(5);
		if (fixedStore == null)
		{
			return Enumerable.Empty<int>();
		}
		return from p1 in fixedStore._0024qIb().Where(IsValidSkinGood)
			select p1._0024sib();
	}

	private static ConfigDataCharacterSkinInfo GetCharacterSkinInfo(FixedStoreItem p1)
	{
		if (GameStaticVar.gamePlayer._0024fvD(5) == null)
		{
			return null;
		}
		ConfigDataCharacterSkinInfo result = null;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1._0024Sib().ItemId);
		if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddCharacterSkin && configDataItemInfo.FunParams.Count > 0)
		{
			int p2 = configDataItemInfo.FunParams.get_Item(0);
			result = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p2);
		}
		return result;
	}

	private List<SkinWareItemData> GetSkinItemData(int p1 = 0)
	{
		List<SkinWareItemData> list = new List<SkinWareItemData>();
		FixedStore fixedStore = PlayerContext.GamePlayer._0024fvD(5);
		if (fixedStore == null)
		{
			return list;
		}
		DateTime p2 = PlayerContext.GamePlayer._0024PUd();
		int num = 0;
		foreach (int validSkinStoreItemId in GetValidSkinStoreItemIds())
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(validSkinStoreItemId);
			ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(fixedStoreItem);
			if (characterSkinInfo != null && characterSkinInfo.SubTabIndex == p1)
			{
				list.Add(new SkinWareItemData
				{
					GoldItemDt = new GoldWareItemData
					{
						currencyType = fixedStoreItem._0024tib(),
						info = fixedStoreItem._0024Sib(),
						price = fixedStoreItem._0024Tib(p2),
						storeitemId = fixedStoreItem._0024sib(),
						storeitemIdx = num++,
						showrefresh = fixedStoreItem._0024DIb(),
						refreshTime = fixedStoreItem._0024eIb(),
						limittimes = fixedStoreItem._0024Zib(),
						maxtimes = fixedStoreItem._0024aIb(),
						refreshType = fixedStoreItem.RefreshType,
						resetParam = fixedStoreItem.ResetParam,
						lockedType = fixedStoreItem.LockType,
						lockParam1 = fixedStoreItem._0024jIb(),
						lockLevel = fixedStoreItem._0024JIb(),
						normalprice = fixedStoreItem._0024zib(),
						hasdiscount = fixedStoreItem._0024Vib(p2),
						itemfix = fixedStoreItem
					},
					ItemCfg = characterSkinInfo,
					EndShowTime = fixedStoreItem.ShowEndTime
				});
			}
		}
		return list;
	}

	public static bool HasAnyValidGoods(int p1 = 0)
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(5);
		if (fixedStore == null)
		{
			return false;
		}
		foreach (int validSkinStoreItemId in GetValidSkinStoreItemIds())
		{
			ConfigDataCharacterSkinInfo characterSkinInfo = GetCharacterSkinInfo(fixedStore._0024rIb(validSkinStoreItemId));
			if (characterSkinInfo != null && characterSkinInfo.SubTabIndex == p1)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasValidGoods(int p1, ref string p2)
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
