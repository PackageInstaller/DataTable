using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Azur.Gameplay.UI;

public class CellWishListItem : UIModule
{
	private const string Txt_Name = "txt_name";

	private const string Txt_Need = "txt_need";

	private const string Img_Icon = "img_icon";

	private const string Img_BgIcon = "img_bgicon";

	private const string Toggle_Fold = "toggle_fold";

	private const string List_Material = "list_material";

	private const string Active_Selection = "active_selection";

	private const string Active_Btn_Trace = "active_btn_trace";

	private const string Active_Btn_Untrace = "active_btn_untrace";

	private const string Active_Foldout = "active_foldout";

	private const string Active_Complete = "active_complete";

	private const string Acitve_LayoutElement = "acitve_layoutElement";

	private const string Anim_wishItem = "anim_wishItem";

	private const string LayOutElement_Height = "layOutElement_Height";

	private const string ListStar = "listStar";

	private const string OnClick_Back = "OnClick_Back";

	private const string OnClick_Remove = "OnClick_Remove";

	private const string OnClick_Tomake = "OnClick_Tomake";

	private const string OnClick_Trace = "OnClick_Trace";

	private const string OnClick_Untrace = "OnClick_Untrace";

	private int enoughNum;

	private bool isNotInit;

	private bool isFoldout;

	private bool isLayoutElementActive;

	private bool isRemoving;

	public float lastFoldTime;

	private HomeModule_Wish.WishItem wishItem;

	private TableComponent<CellWishMaterial> tableWishMaterial;

	private Animation m_anim_wishItem;

	private LayoutElement m_layOutElement_Height;

	private LList m_listStar;

	private LList m_listMaterial;

	private bool materialListDirty;

	public Action<uint> OnClickItem;

	public Action<uint> OnSetSelectLog;

	public Func<uint, bool> OnGetSelectLog;

	public Action<uint> OnRemoveItem;

	public Action<uint> OnMakeItem;

	public Action<uint> OnTraceItem;

	public Action<uint> OnUntraceItem;

	private bool bNavMaterial;

	private int navMaterialIndex;

	private CellWishMaterial lastFocusCell;

	private UIInputActionBinding m_InputBinding;

	public bool IsNavMaterial => bNavMaterial;

	private UIInputActionBinding InputBinding
	{
		get
		{
			if (m_InputBinding == null)
			{
				m_InputBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
			}
			return m_InputBinding;
		}
	}

	public override void Created()
	{
		tableWishMaterial = AddComponent<TableComponent<CellWishMaterial>>();
		m_listMaterial = bind.Get<LList>("list_material");
		m_listMaterial.onAddHandler = OnAddMaterialItem;
		bind.SetAction("OnClick_Back", () =>
		{
			OnClickItem?.Invoke(wishItem.uid);
		});
		bind.SetAction("OnClick_Remove", OnClickBtnRemove);
		bind.SetAction("OnClick_Tomake", OnClickBtnTomake);
		bind.SetAction("OnClick_Trace", OnClickBtnTrace);
		bind.SetAction("OnClick_Untrace", OnClickBtnUntrace);
		bind.SetBool("active_selection", val: false);
		m_anim_wishItem = bind.GetComponent<Animation>("anim_wishItem");
		m_layOutElement_Height = bind.GetComponent<LayoutElement>("layOutElement_Height");
		m_listStar = bind.GetComponent<LList>("listStar");
		enoughNum = int.MaxValue;
		isFoldout = false;
	}

	public void SetItem(HomeModule_Wish.WishItem wishItem, Action<uint> setState, Func<uint, bool> getState, bool playInitAnimation = true)
	{
		enoughNum = int.MaxValue;
		this.wishItem = wishItem;
		OnSetSelectLog = setState;
		OnGetSelectLog = getState;
		bind.Get<LImage>("img_bgicon").LoadSprite($"UI/Atlas/BSCommon/tex_homecommontip_bg_quality_{wishItem.rarity}.png");
		bind.Get<LImage>("img_icon").LoadSprite(wishItem.icon);
		bind.SetString("txt_name", wishItem.GetName());
		bind.SetBool("active_btn_trace", !wishItem.trace);
		bind.SetBool("active_btn_untrace", wishItem.trace);
		int totalCount = 0;
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData((int)this.wishItem.productId);
		if (data.id != 0 && data.rewardId != null)
		{
			List<int> resultList = new List<int>();
			data.rewardId.ToListInt(ref resultList);
			int itemType = resultList.get_Item(0);
			int itemId = resultList.get_Item(1);
			totalCount = AzurWorld.ItemMgr.GetItemShowStarNum(itemType, itemId);
		}
		m_listStar.totalCount = totalCount;
		m_listStar.ReloadData();
		materialListDirty = true;
		m_listMaterial.totalCount = 0;
		RefreshMaterialNum();
		isNotInit = false;
		isFoldout = false;
		isLayoutElementActive = false;
		isRemoving = false;
		m_anim_wishItem.Stop();
		CompleteItemInAnim();
		m_anim_wishItem.Play("anim_wishlist_item_init");
		m_anim_wishItem.Sample();
	}

	private void RefreshMaterialNum()
	{
		for (int i = 0; i < wishItem.material.Count; i++)
		{
			HomeModule_Wish.ProductMaterial productMaterial = wishItem.material.get_Item(i);
			LuaTable luaTable = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", productMaterial.type, productMaterial.id);
			RefreshNum(luaTable.Get<int>("num") / productMaterial.num);
		}
	}

	private void RefreshMaterialList()
	{
		if (materialListDirty)
		{
			materialListDirty = false;
			m_listMaterial.totalCount = wishItem.material.Count;
			m_listMaterial.ReloadData();
		}
	}

	private void OnAddMaterialItem(GameObject go, int index, bool _)
	{
		if (index >= 0 && index < wishItem.material.Count)
		{
			CellWishMaterial cellWishMaterial = tableWishMaterial.Spawn(go, index);
			HomeModule_Wish.ProductMaterial productMaterial = wishItem.material.get_Item(index);
			cellWishMaterial.SetItem(productMaterial.id, productMaterial.type, productMaterial.num, (int)wishItem.count);
			if (productMaterial.group > 0)
			{
				cellWishMaterial.SetGroup(wishItem.uid, productMaterial.group);
			}
			RefreshNum(cellWishMaterial.enoughCount);
		}
	}

	private void RefreshNum(int newNum)
	{
		int num = Math.Min(newNum, enoughNum);
		if (num != enoughNum)
		{
			enoughNum = num;
			uint count = wishItem.count;
			if (num < count)
			{
				bind.SetString("txt_need", $"<color=#f45757>{DataNumUtil.GetNumString(num)}</color>/{DataNumUtil.GetNumString(count)}");
				bind.SetBool("active_complete", val: false);
			}
			else
			{
				bind.SetString("txt_need", $"{DataNumUtil.GetNumString(num)}/{DataNumUtil.GetNumString(count)}");
				bind.SetBool("active_complete", val: true);
			}
		}
	}

	public void SetSelected(bool selected)
	{
		bind.SetBool("active_selection", selected);
	}

	private void ShowGamepadTips()
	{
		List<UIInputActionBinding.BindAreaConfig> list = InputBinding?.m_BindingAreaConfigs;
		if (list != null && list.Count > 0)
		{
			list.get_Item(0).InitIconBindConfigs();
		}
	}

	private void HideGamepadTips()
	{
		List<UIInputActionBinding.BindAreaConfig> list = InputBinding?.m_BindingAreaConfigs;
		if (list != null && list.Count > 0)
		{
			list.get_Item(0).ClearIconBindConfigs();
		}
	}

	public void SetFoldout(bool foldout, bool layoutElementActive = true, bool playAnimation = true)
	{
		if (isNotInit && isFoldout == foldout && isLayoutElementActive == layoutElementActive)
		{
			return;
		}
		if (!isNotInit)
		{
			if (foldout)
			{
				m_layOutElement_Height.minHeight = 130f;
			}
			bind.SetBool("active_foldout", foldout);
			bind.SetBool("acitve_layoutElement", layoutElementActive);
			bind.SetBool("toggle_fold", foldout);
			if ((isFoldout != foldout) & playAnimation)
			{
				CompleteItemInAnim();
				m_anim_wishItem.Play(foldout ? "anim_wishlist_itemmaterial_open" : "anim_wishlist_itemmaterial_close");
			}
			else
			{
				AnimationState animationState = m_anim_wishItem.get_Item(foldout ? "anim_wishlist_itemmaterial_open" : "anim_wishlist_itemmaterial_close");
				animationState.normalizedTime = 1f;
				animationState.enabled = true;
				animationState.weight = 1f;
				m_anim_wishItem.Sample();
				animationState.enabled = false;
			}
			isNotInit = true;
		}
		else
		{
			if (foldout)
			{
				bind.SetBool("acitve_layoutElement", layoutElementActive);
				bind.SetBool("active_foldout", foldout);
			}
			else
			{
				bind.SetBool("acitve_layoutElement", layoutElementActive);
			}
			bind.SetBool("toggle_fold", foldout);
			if (isFoldout != foldout)
			{
				if (playAnimation)
				{
					CompleteItemInAnim();
					m_anim_wishItem.Play(foldout ? "anim_wishlist_itemmaterial_open" : "anim_wishlist_itemmaterial_close");
				}
				else
				{
					AnimationState animationState2 = m_anim_wishItem.get_Item(foldout ? "anim_wishlist_itemmaterial_open" : "anim_wishlist_itemmaterial_close");
					animationState2.normalizedTime = 1f;
					animationState2.enabled = true;
					animationState2.weight = 1f;
					m_anim_wishItem.Sample();
					animationState2.enabled = false;
				}
			}
		}
		isFoldout = foldout;
		isLayoutElementActive = layoutElementActive;
		ResetNavigateMaterial();
		if (foldout)
		{
			RefreshMaterialList();
		}
	}

	public void SetRemoving(bool removing)
	{
		if (isRemoving != removing)
		{
			isRemoving = removing;
			if (removing)
			{
				m_anim_wishItem.Stop();
				m_anim_wishItem.Play("anim_wishlist_item_remove");
			}
			else
			{
				m_anim_wishItem.Stop();
				m_anim_wishItem.Play("anim_wishlist_item_init");
				m_anim_wishItem.Sample();
			}
		}
	}

	private void CompleteItemInAnim()
	{
		AnimationState animationState = m_anim_wishItem.get_Item("anim_wishlist_item_in");
		if (!(animationState == null))
		{
			m_anim_wishItem.Stop();
			m_anim_wishItem.Play("anim_wishlist_item_in");
			animationState.time = animationState.length;
			m_anim_wishItem.Sample();
			m_anim_wishItem.Stop();
		}
	}

	public bool GetIsFoldout()
	{
		return isFoldout;
	}

	public float GetFoldoutAnimLength(bool foldout)
	{
		if (m_anim_wishItem == null)
		{
			return 0f;
		}
		AnimationState animationState = m_anim_wishItem.get_Item(foldout ? "anim_wishlist_itemmaterial_open" : "anim_wishlist_itemmaterial_close");
		if (!(animationState != null))
		{
			return 0f;
		}
		return animationState.length;
	}

	public void ToggleFoldout()
	{
		SetFoldout(!isFoldout);
	}

	public void ResetNavigateMaterial()
	{
		bNavMaterial = false;
		navMaterialIndex = 0;
		SetCellFocus(null);
	}

	public void SetNavMaterialState(bool isNavigating, int materialIndex)
	{
		if (!isNavigating || wishItem == null || wishItem.material == null || wishItem.material.Count == 0)
		{
			if (bNavMaterial)
			{
				ShowGamepadTips();
			}
			ResetNavigateMaterial();
			return;
		}
		bNavMaterial = true;
		navMaterialIndex = Mathf.Clamp(materialIndex, 0, wishItem.material.Count - 1);
		HideGamepadTips();
		if (tableWishMaterial.TryGetCell(navMaterialIndex, out var cell))
		{
			SetCellFocus(cell);
		}
		else
		{
			SetCellFocus(null);
		}
	}

	public void SetCellFocus(CellWishMaterial cell)
	{
		if (lastFocusCell != null)
		{
			lastFocusCell.OnUILoseFocus();
		}
		cell?.OnUIGetFocus();
		lastFocusCell = cell;
	}

	private void OnClickBtnRemove()
	{
		OnSetSelectLog?.Invoke(wishItem.uid);
		OnRemoveItem?.Invoke(wishItem.uid);
	}

	private void OnClickBtnTomake()
	{
		OnSetSelectLog?.Invoke(wishItem.uid);
		OnMakeItem?.Invoke(wishItem.uid);
	}

	private void OnClickBtnTrace()
	{
		OnSetSelectLog?.Invoke(wishItem.uid);
		OnTraceItem?.Invoke(wishItem.uid);
	}

	private void OnClickBtnUntrace()
	{
		OnSetSelectLog?.Invoke(wishItem.uid);
		OnUntraceItem?.Invoke(wishItem.uid);
	}

	public void OnUINavigate(Vector2 axis)
	{
		if (!(Mathf.Abs(axis.x) > 0f) || !OnGetSelectLog(wishItem.uid) || !bNavMaterial)
		{
			return;
		}
		int num = ((axis.x > 0f) ? 1 : (-1));
		int num2 = wishItem.material.Count - 1;
		int num3 = (navMaterialIndex + num + num2 + 1) % (num2 + 1);
		if (num3 != navMaterialIndex)
		{
			CellWishMaterial cell = null;
			if (tableWishMaterial.TryGetCell(num3, out cell))
			{
				navMaterialIndex = num3;
				SetCellFocus(cell);
			}
		}
	}

	public void OnUISubmit(bool bPress)
	{
		if (!bPress || !OnGetSelectLog(wishItem.uid))
		{
			return;
		}
		if (bNavMaterial)
		{
			CellWishMaterial cell = null;
			if (tableWishMaterial.TryGetCell(navMaterialIndex, out cell))
			{
				cell.OnUISubmit(bPress);
			}
		}
		else if (wishItem.trace)
		{
			OnClickBtnUntrace();
		}
		else
		{
			OnClickBtnTrace();
		}
	}

	public void OnUIBack(bool bPress)
	{
		if (OnGetSelectLog(wishItem.uid) && bNavMaterial)
		{
			bNavMaterial = false;
			ResetNavigateMaterial();
			ShowGamepadTips();
		}
	}

	public void OnPageWishlistRemove(bool bPress)
	{
		if (bPress && !bNavMaterial && OnGetSelectLog(wishItem.uid))
		{
			OnClickBtnRemove();
		}
	}

	public void OnPageWishlistTomake(bool bPress)
	{
		if (bPress && !bNavMaterial && OnGetSelectLog(wishItem.uid))
		{
			OnClickBtnTomake();
		}
	}

	public void OnPageWishlistToggleFold(bool bPress)
	{
		if (bPress && !bNavMaterial)
		{
			ToggleFoldout();
		}
	}

	public void OnPageWishlistToggleMaterial(bool bPress)
	{
		if (bPress && !bNavMaterial && OnGetSelectLog(wishItem.uid) && isFoldout)
		{
			bNavMaterial = true;
			CellWishMaterial cell = null;
			if (tableWishMaterial.TryGetCell(navMaterialIndex, out cell))
			{
				SetCellFocus(cell);
			}
			HideGamepadTips();
		}
	}

	public void OnUIGetFocus()
	{
		SetSelected(selected: true);
		if (bNavMaterial)
		{
			CellWishMaterial cell = null;
			if (tableWishMaterial.TryGetCell(navMaterialIndex, out cell))
			{
				cell.OnUIGetFocus();
			}
			HideGamepadTips();
		}
		else
		{
			ShowGamepadTips();
		}
	}

	public void OnUILoseFocus()
	{
		SetSelected(selected: false);
		HideGamepadTips();
		if (bNavMaterial)
		{
			CellWishMaterial cell = null;
			if (tableWishMaterial.TryGetCell(navMaterialIndex, out cell))
			{
				cell.OnUILoseFocus();
			}
		}
	}
}
