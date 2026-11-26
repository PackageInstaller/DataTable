using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageWishlist")]
public class PageWishlist : Page, IEscSystem, IUISystem, ICheckable
{
	private sealed class PageWishItemData
	{
		public HomeModule_Wish.WishItem wishData;

		public bool isFoldout;

		public bool isLayoutElementActive;

		public bool isFoldoutClosing;

		public bool isRemoving;

		public bool isNavMaterial;

		public int navMaterialIndex;

		public bool needsInitAnimation = true;

		public bool playFoldoutAnimation;

		public uint uid => wishData.uid;

		public bool trace => wishData.trace;

		public uint productId => wishData.productId;

		public List<HomeModule_Wish.ProductMaterial> material => wishData.material;

		public PageWishItemData(HomeModule_Wish.WishItem sourceWishData)
		{
			wishData = CopyWishItem(sourceWishData);
		}
	}

	private const string Txt_Title = "txt_title";

	private const string List_Wish = "list_wish";

	private const string Rect_View = "rect_view";

	private const string Active_Empty = "Active_Empty";

	private const string Click_Close = "Click_Close";

	private const string Click_BG = "Click_BG";

	private const string Anim_pageWish = "anim_pageWish";

	private const string ScrollRect_List = "scrollRect_List";

	private uint selectUID;

	private uint topUID;

	private List<PageWishItemData> wishList;

	private TableComponent<CellWishListItem> tableWishItems;

	private LTableView listWishTableView;

	private Animation m_anim_PageWish;

	private TimerComponent m_Timer;

	private float lastClickTime;

	private bool bBindedInput;

	private float lastNavTime;

	private static HomeModule_Wish.WishItem CopyWishItem(HomeModule_Wish.WishItem sourceWishData)
	{
		return new HomeModule_Wish.WishItem
		{
			uid = sourceWishData.uid,
			productId = sourceWishData.productId,
			trace = sourceWishData.trace,
			count = sourceWishData.count,
			selects = ((sourceWishData.selects == null) ? null : ((uint[])sourceWishData.selects.Clone())),
			itemId = sourceWishData.itemId,
			name = sourceWishData.name,
			icon = sourceWishData.icon,
			rarity = sourceWishData.rarity,
			success = sourceWishData.success,
			luaName = sourceWishData.luaName,
			material = ((sourceWishData.material == null) ? null : sourceWishData.material.Select((HomeModule_Wish.ProductMaterial material) => new HomeModule_Wish.ProductMaterial
			{
				type = material.type,
				id = material.id,
				num = material.num,
				group = material.group
			}).ToList())
		};
	}

	public override void Created()
	{
		tableWishItems = AddComponent<TableComponent<CellWishListItem>>();
		m_Timer = AddComponent<TimerComponent>();
		listWishTableView = bind.Get<LTableView>("list_wish");
		LTableView lTableView = listWishTableView;
		lTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(lTableView.cellOnUseDelegate, new CellOnUseDelegate(OnUseWishItem));
		listWishTableView.cellOnRefreshDelegate = OnRefreshWishItem;
		LTableView lTableView2 = listWishTableView;
		lTableView2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(lTableView2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnUnuseWishItem));
		m_anim_PageWish = bind.GetComponent<Animation>("anim_pageWish");
		bind.SetAction("Click_Close", Close);
		bind.SetAction("Click_BG", Close);
	}

	public bool Check(UIOptions options)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1504))
		{
			return false;
		}
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		UpdateWishListData(refreshTopUID: true);
		if (wishList.Count > 0 && (selectUID == 0 || wishList.FindIndex((PageWishItemData v) => v.uid == selectUID) < 0))
		{
			selectUID = wishList.get_Item(0).uid;
			PageWishItemData pageWishItemData = GetPageWishItemData(selectUID);
			pageWishItemData.isFoldout = true;
			pageWishItemData.isLayoutElementActive = true;
		}
		m_anim_PageWish.Play("anim_wishlist_in");
		RefreshList(isNeedReload: true);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.WishListChange, OnWishListChange);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		BindEvents();
	}

	public override void OnHide()
	{
		base.OnHide();
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.WishListChange, OnWishListChange);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		UnbindEvents();
	}

	private void Close()
	{
		UIManager.Close(name);
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad || !IsNavigatingMaterial())
		{
			UIManager.Close(name);
		}
	}

	private void OnWishListChange(EHomeEvents id, VarList args)
	{
		List<HomeModule_Wish.WishItem> latestWishList = AzurWorld.HomeMgr.WishModule.WishList;
		int num = wishList?.Count ?? 0;
		int num2 = -1;
		if (wishList != null && latestWishList != null && num == latestWishList.Count + 1)
		{
			num2 = wishList.FindIndex((PageWishItemData oldItem) => latestWishList.FindIndex((HomeModule_Wish.WishItem newItem) => newItem.uid == oldItem.uid) == -1);
		}
		uint num3 = selectUID;
		if (latestWishList.Count == 0)
		{
			selectUID = 0u;
		}
		else if (latestWishList.FindIndex((HomeModule_Wish.WishItem p) => p.uid == selectUID) == -1)
		{
			int num4 = wishList.FindIndex((PageWishItemData p) => p.uid == selectUID);
			num4 = ((num4 != -1) ? Mathf.Clamp(num4, 0, latestWishList.Count - 1) : 0);
			selectUID = latestWishList.get_Item(num4).uid;
		}
		UpdateWishListData();
		if (num3 != selectUID && selectUID != 0)
		{
			PageWishItemData pageWishItemData = GetPageWishItemData(selectUID);
			pageWishItemData.isFoldout = true;
			pageWishItemData.isLayoutElementActive = true;
		}
		if (num2 >= 0)
		{
			if (listWishTableView.totalCount == num && TryRemoveItemByIndex(num2))
			{
				listWishTableView.RecalculateFilledSize();
				RefreshList();
			}
			else
			{
				RefreshList(isNeedReload: true);
			}
		}
		else if (wishList.Count != listWishTableView.totalCount)
		{
			RefreshList(isNeedReload: true);
		}
		else
		{
			RefreshList();
		}
	}

	private bool TryRemoveItemByIndex(int index)
	{
		LTableViewCell itemByIndex = listWishTableView.GetItemByIndex(index);
		if (itemByIndex == null)
		{
			return false;
		}
		if (!listWishTableView.RemoveItemByIndex(index))
		{
			return false;
		}
		OnUnuseWishItem(itemByIndex);
		return true;
	}

	private void UpdateWishListData(bool refreshTopUID = false)
	{
		List<HomeModule_Wish.WishItem> list = AzurWorld.HomeMgr.WishModule.WishList;
		List<PageWishItemData> list2 = wishList;
		wishList = new List<PageWishItemData>();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				HomeModule_Wish.WishItem sourceWishData = list.get_Item(i);
				PageWishItemData pageWishItemData = list2?.Find((PageWishItemData pageWishItemData2) => pageWishItemData2.uid == sourceWishData.uid);
				if (pageWishItemData == null)
				{
					pageWishItemData = new PageWishItemData(sourceWishData)
					{
						isFoldout = (sourceWishData.uid == selectUID),
						isLayoutElementActive = (sourceWishData.uid == selectUID)
					};
				}
				else
				{
					pageWishItemData.wishData = CopyWishItem(sourceWishData);
				}
				wishList.Add(pageWishItemData);
			}
		}
		if (refreshTopUID)
		{
			topUID = 0u;
		}
		if (topUID == 0)
		{
			for (int num = 0; num < wishList.Count; num++)
			{
				if (wishList.get_Item(num).trace)
				{
					topUID = wishList.get_Item(num).uid;
					break;
				}
			}
		}
		if (topUID != 0)
		{
			int num2 = wishList.FindIndex((PageWishItemData pageWishItemData2) => pageWishItemData2.uid == topUID);
			if (num2 > 0)
			{
				PageWishItemData item = wishList.get_Item(num2);
				wishList.RemoveAt(num2);
				wishList.Insert(0, item);
			}
		}
	}

	private PageWishItemData GetPageWishItemData(uint uid)
	{
		return wishList?.Find((PageWishItemData item) => item.uid == uid);
	}

	private bool TryGetWishItemData(uint uid, out PageWishItemData pageWishData)
	{
		pageWishData = wishList?.Find((PageWishItemData item) => item.uid == uid);
		return pageWishData != null;
	}

	private string GetFoldoutTimerName(uint uid)
	{
		return $"wishlist_foldout_close_{uid}";
	}

	private string GetRemoveTimerName(uint uid)
	{
		return $"wishlist_remove_{uid}";
	}

	private void SetWishFoldoutState(PageWishItemData pageWishData, bool foldout, bool animate)
	{
		if (pageWishData == null)
		{
			return;
		}
		m_Timer.RemoveTimer(GetFoldoutTimerName(pageWishData.uid));
		pageWishData.isFoldout = foldout;
		pageWishData.isNavMaterial = false;
		pageWishData.navMaterialIndex = 0;
		pageWishData.isFoldoutClosing = false;
		pageWishData.playFoldoutAnimation = animate;
		if (foldout)
		{
			pageWishData.isLayoutElementActive = true;
			return;
		}
		if (!animate)
		{
			pageWishData.isLayoutElementActive = false;
			return;
		}
		pageWishData.isLayoutElementActive = true;
		pageWishData.isFoldoutClosing = true;
		uint uid = pageWishData.uid;
		m_Timer.AddTimerOnce(GetFoldoutTimerName(uid), (float _) =>
		{
			PageWishItemData pageWishItemData = GetPageWishItemData(uid);
			if (pageWishItemData == pageWishData && !pageWishItemData.isFoldout && pageWishItemData.isFoldoutClosing)
			{
				pageWishItemData.isFoldoutClosing = false;
				pageWishItemData.isLayoutElementActive = false;
				RefreshWishView(uid);
			}
		}, 0.15f);
	}

	private void OnUseWishItem(LTableViewCell tableCell, bool _, bool __)
	{
		int id = tableCell.id;
		if (wishList != null && id >= 0 && id < wishList.Count)
		{
			PageWishItemData pageWishItemData = wishList.get_Item(id);
			if (!tableWishItems.TryGetCell(tableCell.GetInstanceID(), out var cell))
			{
				cell = tableWishItems.Spawn(tableCell.gameObject, tableCell.GetInstanceID());
			}
			cell.SetItem(pageWishItemData.wishData, OnSetSelect, OnGetSelect, pageWishItemData.needsInitAnimation);
			pageWishItemData.needsInitAnimation = false;
			ApplyWishViewState(pageWishItemData, cell);
			cell.OnClickItem = OnClickWishItem;
			cell.OnRemoveItem = RemoveWishItem;
			cell.OnMakeItem = MakeWishItem;
			cell.OnTraceItem = (uint uid) =>
			{
				SetTraceWishItem(uid, trace: true);
			};
			cell.OnUntraceItem = (uint uid) =>
			{
				SetTraceWishItem(uid, trace: false);
			};
			listWishTableView.SetTableComponent(bAdd: true, id, cell);
		}
	}

	private void OnUnuseWishItem(LTableViewCell tableCell)
	{
		if (tableWishItems.TryGetCell(tableCell.GetInstanceID(), out var cell))
		{
			cell.OnUILoseFocus();
		}
		listWishTableView.SetTableComponent(bAdd: false, tableCell.id);
	}

	private void OnRefreshWishItem(LTableViewCell tableCell)
	{
		OnUseWishItem(tableCell, _: false, __: false);
	}

	private bool TryGetWishCell(int index, out CellWishListItem cell)
	{
		cell = null;
		if (index < 0 || listWishTableView == null)
		{
			return false;
		}
		cell = listWishTableView.GetCSharpItemById(index) as CellWishListItem;
		return cell != null;
	}

	private void ApplyWishViewState(PageWishItemData wishData, CellWishListItem cell)
	{
		cell.SetFoldout(wishData.isFoldout, wishData.isLayoutElementActive, wishData.playFoldoutAnimation);
		wishData.playFoldoutAnimation = false;
		cell.SetSelected(wishData.uid == selectUID);
		cell.SetNavMaterialState(wishData.isNavMaterial, wishData.navMaterialIndex);
		cell.SetRemoving(wishData.isRemoving);
		if (wishData.uid == selectUID && UIManager.GetTopPage(EUIGroup.Stack) == this)
		{
			cell.OnUIGetFocus();
		}
		else
		{
			cell.OnUILoseFocus();
		}
	}

	private void RefreshWishView(uint uid)
	{
		int num = ((wishList == null) ? (-1) : wishList.FindIndex((PageWishItemData item) => item.uid == uid));
		if (TryGetWishCell(num, out var cell))
		{
			ApplyWishViewState(wishList.get_Item(num), cell);
		}
		else if (num >= 0)
		{
			wishList.get_Item(num).playFoldoutAnimation = false;
		}
	}

	private void RefreshList(bool isNeedReload = false)
	{
		if (isNeedReload)
		{
			listWishTableView.totalCount = wishList.Count;
			listWishTableView.ReloadData(0, fillViewRect: true, refreshImmediately: true);
		}
		else
		{
			for (int i = 0; i < wishList.Count; i++)
			{
				listWishTableView.RefreshItemByIndex(i);
			}
		}
		RefreshListStatus();
	}

	private void RefreshListStatus()
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("HOME_WISHLIST_LIMIT"));
		bind.SetBool("Active_Empty", listWishTableView.totalCount == 0);
		bind.SetString("txt_title", string.Format(TDWordsTable.GetValue("home_wishlist_add_title"), wishList.Count, num));
	}

	private void ScrollCellToView(uint uid)
	{
		int num = wishList.FindIndex((PageWishItemData v) => v.uid == uid);
		if (num >= 0)
		{
			listWishTableView.RecalculateFilledSize();
			listWishTableView.ScrollToShowCell(num, 1000f);
		}
	}

	private bool IsNavigatingMaterial()
	{
		if (TryGetWishItemData(selectUID, out var pageWishData))
		{
			return pageWishData.isNavMaterial;
		}
		return false;
	}

	public void SetSelect(uint id)
	{
		if (selectUID != id)
		{
			uint uid = selectUID;
			selectUID = id;
			RefreshWishView(uid);
			RefreshWishView(selectUID);
		}
	}

	public void OnSetSelect(uint id)
	{
		SetSelect(id);
	}

	public bool OnGetSelect(uint id)
	{
		return selectUID == id;
	}

	protected void BindEvents()
	{
		if (!bBindedInput)
		{
			bBindedInput = true;
			InputManager.SetGamepadUIInputMap("PageWishlist", isEnable: true);
			InputManager.AddAxisListener(InputManager.EInputAxisType.EGamepadUI_Navigate, OnUINavigate);
			InputManager.AddKeyListener(EInputKeyType.ESubmit, OnUISubmit);
			InputManager.AddKeyListener(EInputKeyType.EBack, OnUIBack);
			InputManager.AddKeyListener(EInputKeyType.EPageWishlistRemove, OnPageWishlistRemove);
			InputManager.AddKeyListener(EInputKeyType.EPageWishlistTomake, OnPageWishlistTomake);
			InputManager.AddKeyListener(EInputKeyType.EPageWishlistToggleFold, OnPageWishlistToggleFold);
			InputManager.AddKeyListener(EInputKeyType.EPageWishlistToggleMaterial, OnPageWishlistToggleMaterial);
		}
	}

	protected void UnbindEvents()
	{
		if (bBindedInput)
		{
			bBindedInput = false;
			InputManager.SetGamepadUIInputMap("PageWishlist", isEnable: false);
			InputManager.RemoveAxisListener(InputManager.EInputAxisType.EGamepadUI_Navigate, OnUINavigate);
			InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnUISubmit);
			InputManager.RemoveKeyListener(EInputKeyType.EBack, OnUIBack);
			InputManager.RemoveKeyListener(EInputKeyType.EPageWishlistRemove, OnPageWishlistRemove);
			InputManager.RemoveKeyListener(EInputKeyType.EPageWishlistTomake, OnPageWishlistTomake);
			InputManager.RemoveKeyListener(EInputKeyType.EPageWishlistToggleFold, OnPageWishlistToggleFold);
			InputManager.RemoveKeyListener(EInputKeyType.EPageWishlistToggleMaterial, OnPageWishlistToggleMaterial);
		}
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		OnTopPageChanged();
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		OnTopPageChanged();
	}

	private void OnTopPageChanged()
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == this)
		{
			BindEvents();
			OnUIGetFocus();
		}
		else
		{
			UnbindEvents();
			OnUILostFocus();
		}
	}

	private void OnClickWishItem(uint uid)
	{
		float time = Time.time;
		if (time - lastClickTime < 0.4f)
		{
			return;
		}
		lastClickTime = time;
		if (selectUID == uid)
		{
			PageWishItemData pageWishItemData = GetPageWishItemData(uid);
			if (pageWishItemData == null)
			{
				return;
			}
			SetWishFoldoutState(pageWishItemData, !pageWishItemData.isFoldout, animate: true);
			RefreshWishView(uid);
		}
		else
		{
			if (wishList.FindIndex((PageWishItemData v) => v.uid == uid) < 0)
			{
				return;
			}
			PageWishItemData pageWishItemData2 = GetPageWishItemData(selectUID);
			if (pageWishItemData2 == null)
			{
				return;
			}
			SetWishFoldoutState(pageWishItemData2, foldout: false, animate: true);
			PageWishItemData pageWishItemData3 = GetPageWishItemData(uid);
			if (pageWishItemData3 == null)
			{
				return;
			}
			SetWishFoldoutState(pageWishItemData3, foldout: true, animate: true);
			RefreshWishView(selectUID);
			SetSelect(uid);
			RefreshWishView(uid);
		}
		ScrollCellToView(uid);
	}

	private void SetTraceWishItem(uint uid, bool trace)
	{
		if (TryGetWishItemData(uid, out var _))
		{
			if (trace)
			{
				AzurWorld.HomeMgr.WishModule.TraceWishItem(uid);
				RefreshTaskUI(isShow: true);
			}
			else
			{
				AzurWorld.HomeMgr.WishModule.UntraceWishItem(uid);
				RefreshTaskUI(isShow: false);
			}
		}
	}

	private void RefreshTaskUI(bool isShow)
	{
		VarList varList = VarList.Get();
		varList.AddInt(3);
		varList.AddBool(isShow);
		EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
	}

	private void RemoveWishItem(uint uid)
	{
		if (!TryGetWishItemData(uid, out var pageWishData) || pageWishData.isRemoving)
		{
			return;
		}
		pageWishData.isRemoving = true;
		RefreshWishView(uid);
		uint removeUID = pageWishData.uid;
		m_Timer.RemoveTimer(GetRemoveTimerName(removeUID));
		m_Timer.AddTimerOnce(GetRemoveTimerName(removeUID), (float _) =>
		{
			PageWishItemData pageWishItemData = GetPageWishItemData(removeUID);
			if (pageWishItemData == pageWishData && pageWishItemData.isRemoving)
			{
				pageWishItemData.isRemoving = false;
				RefreshWishView(removeUID);
				AzurWorld.HomeMgr.WishModule.RemoveWishlist(removeUID);
			}
		}, 0.22f);
	}

	private void MakeWishItem(uint uid)
	{
		if (!TryGetWishItemData(uid, out var pageWishData))
		{
			return;
		}
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)pageWishData.wishData.productId);
		if (data == null)
		{
			return;
		}
		bool flag = false;
		if (data.group != null)
		{
			foreach (int item in data.group)
			{
				if (HomeUtil.GetAllBuildGuidByGroupId(item) != null)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			if (UIManager.IsPageOpeningOrOpened("PageHomeBuildingManager"))
			{
				UIManager.ShowOrHide("PageHomeBuildingManager", showOrHide: false);
				UIManager.Open("PageHomeBuildingManager");
			}
			else
			{
				UIManager.Open("PageHomeBuildingManager");
			}
		}
		else if (data.isQuickProduct)
		{
			UIManager.Open("pageProduct_Quick");
		}
	}

	private void OnUINavigate(Vector2 axis)
	{
		float time = Time.time;
		if (axis.x == 0f && axis.y == 0f)
		{
			lastNavTime = 0f;
		}
		else
		{
			if (time - lastNavTime < 0.3f)
			{
				return;
			}
			lastNavTime = time;
			PageWishItemData pageWishData;
			if (Mathf.Abs(axis.y) > 0f)
			{
				if (wishList.Count <= 0)
				{
					return;
				}
				PageWishItemData pageWishItemData = GetPageWishItemData(selectUID);
				if (pageWishItemData == null || pageWishItemData.isNavMaterial)
				{
					return;
				}
				int num = wishList.FindIndex((PageWishItemData p) => p.uid == selectUID);
				if (num == -1)
				{
					num = 0;
				}
				else
				{
					int num2 = ((!(axis.y > 0f)) ? 1 : (-1));
					num = Math.Clamp(num + num2, 0, wishList.Count - 1);
				}
				uint uid = wishList.get_Item(num).uid;
				if (uid != selectUID)
				{
					bool isFoldout = pageWishItemData.isFoldout;
					SetWishFoldoutState(pageWishItemData, foldout: false, animate: true);
					PageWishItemData pageWishItemData2 = GetPageWishItemData(uid);
					if (pageWishItemData2 != null)
					{
						SetWishFoldoutState(pageWishItemData2, isFoldout, isFoldout);
						SetSelect(uid);
						ScrollCellToView(uid);
					}
				}
			}
			else if (Mathf.Abs(axis.x) > 0f && IsNavigatingMaterial() && TryGetWishItemData(selectUID, out pageWishData) && pageWishData.material != null && pageWishData.material.Count != 0)
			{
				PageWishItemData pageWishItemData3 = GetPageWishItemData(selectUID);
				int num3 = pageWishData.material.Count - 1;
				int num4 = ((axis.x > 0f) ? 1 : (-1));
				pageWishItemData3.navMaterialIndex = (pageWishItemData3.navMaterialIndex + num4 + num3 + 1) % (num3 + 1);
				RefreshWishView(selectUID);
			}
		}
	}

	public void OnUIGetFocus()
	{
		if (wishList != null && TryGetWishCell(wishList.FindIndex((PageWishItemData v) => v.uid == selectUID), out var cell))
		{
			cell.OnUIGetFocus();
		}
	}

	public void OnUILostFocus()
	{
		if (wishList != null && TryGetWishCell(wishList.FindIndex((PageWishItemData v) => v.uid == selectUID), out var cell))
		{
			cell.OnUILoseFocus();
		}
	}

	private void OnUISubmit(bool bPress)
	{
		if (!bPress || !TryGetWishItemData(selectUID, out var pageWishData))
		{
			return;
		}
		if (pageWishData.isNavMaterial)
		{
			if (TryGetWishCell(wishList.FindIndex((PageWishItemData v) => v.uid == selectUID), out var cell))
			{
				cell.OnUISubmit(bPress);
			}
		}
		else
		{
			SetTraceWishItem(selectUID, !pageWishData.wishData.trace);
		}
	}

	private void OnUIBack(bool bPress)
	{
		if (TryGetWishItemData(selectUID, out var pageWishData))
		{
			PageWishItemData pageWishItemData = pageWishData;
			if (pageWishItemData.isNavMaterial)
			{
				pageWishItemData.isNavMaterial = false;
				pageWishItemData.navMaterialIndex = 0;
				RefreshWishView(selectUID);
			}
		}
	}

	private void OnPageWishlistRemove(bool bPress)
	{
		if (bPress && TryGetWishItemData(selectUID, out var pageWishData) && !pageWishData.isNavMaterial)
		{
			RemoveWishItem(selectUID);
		}
	}

	private void OnPageWishlistTomake(bool bPress)
	{
		if (bPress && TryGetWishItemData(selectUID, out var pageWishData) && !pageWishData.isNavMaterial)
		{
			MakeWishItem(selectUID);
		}
	}

	private void OnPageWishlistToggleFold(bool bPress)
	{
		if (bPress && TryGetWishItemData(selectUID, out var _))
		{
			PageWishItemData pageWishItemData = GetPageWishItemData(selectUID);
			if (pageWishItemData != null && !pageWishItemData.isNavMaterial)
			{
				SetWishFoldoutState(pageWishItemData, !pageWishItemData.isFoldout, animate: true);
				RefreshWishView(selectUID);
				ScrollCellToView(selectUID);
			}
		}
	}

	private void OnPageWishlistToggleMaterial(bool bPress)
	{
		if (bPress && TryGetWishItemData(selectUID, out var pageWishData))
		{
			PageWishItemData pageWishItemData = pageWishData;
			if (!pageWishItemData.isNavMaterial && pageWishItemData.isFoldout && pageWishData.material != null && pageWishData.material.Count != 0)
			{
				pageWishItemData.isNavMaterial = true;
				pageWishItemData.navMaterialIndex = Mathf.Clamp(pageWishItemData.navMaterialIndex, 0, pageWishData.material.Count - 1);
				RefreshWishView(selectUID);
			}
		}
	}
}
