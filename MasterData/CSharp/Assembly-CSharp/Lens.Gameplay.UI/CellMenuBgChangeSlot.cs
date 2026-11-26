using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMenuBgChangeSlot : UIModule
{
	protected const string IMG_RES = "img_res";

	protected const string TXT_INDEX = "txt_index";

	protected const string ACTIVE_EMPTY = "activeEmpty";

	protected const string TXT_INDEX_MOVE = "txt_indexMove";

	protected const string ACTIVE_MOVE = "activeMove";

	protected const string ACTIVE_DEL = "activeDel";

	protected const string ON_CLICK_DEL = "onClick_del";

	protected const string ON_CLICK = "onClick";

	protected const string ON_DRAG_BEGIN = "onDragBegin";

	protected const string ON_DRAG = "onDrag";

	protected const string ON_DRAG_END = "onDragEnd";

	protected const string ACTIVE_COM = "activeCom";

	protected const string ACTIVE_HIGH = "activeHigh";

	protected const string IMG_RES_MOVE = "img_resMove";

	protected LImageBinderWrap<string> m_imgRes;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	protected GameObjectBinderWrapBool m_activeEmpty;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndexMove;

	protected GameObjectBinderWrapBool m_activeMove;

	protected GameObjectBinderWrapBool m_activeDel;

	protected LButtonBinderWrap<UnityAction> m_onClickDel;

	protected LDragButtonBinderWrap<UnityAction> m_onClick;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBegin;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDrag;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragEnd;

	protected GameObjectBinderWrapBool m_activeCom;

	protected GameObjectBinderWrapBool m_activeHigh;

	protected LImageBinderWrap<string> m_imgResMove;

	private int m_slotIndex = -1;

	private int m_escBackgroundTableId;

	private string m_iconResPath = string.Empty;

	private bool m_moveOverlayVisible;

	private LDragButton m_slotDragButton;

	private IModuleMenuBgChangeSlotDrag m_slotDragModule;

	private bool m_slotDragHandlersRegistered;

	private UnityAction<Vector2> m_onSlotDragBeginFwd;

	private UnityAction<Vector2> m_onSlotDragFwd;

	private UnityAction<Vector2> m_onSlotDragEndFwd;

	private Action<int, int> m_onDelCallback;

	private bool m_removeClickRegistered;

	private UnityAction m_onRemoveFromCarouselSlot;

	public int SlotIndex => m_slotIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRes = new LImageBinderWrap<string>("img_res", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("activeEmpty", bind);
		m_txtIndexMove = new LTextMeshProUGUIBinderWrap<string>("txt_indexMove", bind);
		m_activeMove = new GameObjectBinderWrapBool("activeMove", bind);
		m_activeDel = new GameObjectBinderWrapBool("activeDel", bind);
		m_onClickDel = new LButtonBinderWrap<UnityAction>("onClick_del", bind);
		m_onClick = new LDragButtonBinderWrap<UnityAction>("onClick", bind);
		m_onDragBegin = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragBegin", bind);
		m_onDrag = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDrag", bind);
		m_onDragEnd = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragEnd", bind);
		m_activeCom = new GameObjectBinderWrapBool("activeCom", bind);
		m_activeHigh = new GameObjectBinderWrapBool("activeHigh", bind);
		m_imgResMove = new LImageBinderWrap<string>("img_resMove", bind);
	}

	public override void Created()
	{
	}

	private LDragButton TryResolveOnClickDragButton()
	{
		if (gameObject == null)
		{
			return null;
		}
		if (bind?.uiBinding != null)
		{
			Component bindComponent = bind.uiBinding.GetBindComponent("onClick");
			if (bindComponent != null)
			{
				if (bindComponent is LDragButton result)
				{
					return result;
				}
				LDragButton component = bindComponent.gameObject.GetComponent<LDragButton>();
				if (component != null)
				{
					return component;
				}
			}
		}
		return gameObject.GetComponentInChildren<LDragButton>(includeInactive: true);
	}

	public void RegisterSlotDragIfAvailable(IModuleMenuBgChangeSlotDrag module)
	{
		m_slotDragModule = module;
		if (module is ModuleMenuBgChangeCommon moduleMenuBgChangeCommon)
		{
			moduleMenuBgChangeCommon.EnsureScrollAreaGamepadInputRegistered();
		}
		if (m_slotDragButton == null)
		{
			m_slotDragButton = TryResolveOnClickDragButton();
		}
		if (m_slotDragButton == null)
		{
			return;
		}
		m_slotDragButton.dragCancelClick = true;
		if (!m_slotDragHandlersRegistered)
		{
			if (m_onSlotDragBeginFwd == null)
			{
				m_onSlotDragBeginFwd = OnSlotDragBeginForwarded;
			}
			if (m_onSlotDragFwd == null)
			{
				m_onSlotDragFwd = OnSlotDragForwarded;
			}
			if (m_onSlotDragEndFwd == null)
			{
				m_onSlotDragEndFwd = OnSlotDragEndForwarded;
			}
			m_onDragBegin.Add = m_onSlotDragBeginFwd;
			m_onDrag.Add = m_onSlotDragFwd;
			m_onDragEnd.Add = m_onSlotDragEndFwd;
			m_slotDragHandlersRegistered = true;
		}
	}

	public void ConfigureHeroSoulSharedDrag(GameObject dragRootGo, RectTransform dragParentRect)
	{
		if (m_slotDragButton == null)
		{
			m_slotDragButton = TryResolveOnClickDragButton();
		}
		if (!(m_slotDragButton == null))
		{
			m_slotDragButton.moveWithDrag = true;
			m_slotDragButton.moveSelf = false;
			if (dragRootGo != null)
			{
				m_slotDragButton.dragObj = dragRootGo;
			}
			if (dragParentRect != null)
			{
				m_slotDragButton.DragObjParent = dragParentRect;
			}
			m_slotDragButton.blockRayCastWhenDrag = true;
			m_slotDragButton.dragCancelClick = true;
		}
	}

	private void OnSlotDragBeginForwarded(Vector2 screenPos)
	{
		if (m_slotIndex >= 0)
		{
			m_slotDragModule?.OnHeroSoulSlotDragBegin(m_slotIndex, screenPos);
		}
	}

	private void OnSlotDragForwarded(Vector2 screenPos)
	{
		if (m_slotIndex >= 0)
		{
			m_slotDragModule?.OnHeroSoulSlotDrag(m_slotIndex, screenPos);
		}
	}

	private void OnSlotDragEndForwarded(Vector2 screenPos)
	{
		if (m_slotIndex >= 0)
		{
			m_slotDragModule?.OnHeroSoulSlotDragEnd(m_slotIndex, screenPos);
		}
	}

	public void SetDelCallback(Action<int, int> callback)
	{
		m_onDelCallback = callback;
		if (m_onRemoveFromCarouselSlot == null)
		{
			m_onRemoveFromCarouselSlot = OnRemoveFromCarouselSlot;
		}
		if (m_slotDragButton == null)
		{
			m_slotDragButton = TryResolveOnClickDragButton();
		}
		m_onClick.Remove = m_onRemoveFromCarouselSlot;
		m_onClick.Add = m_onRemoveFromCarouselSlot;
		if (!m_removeClickRegistered)
		{
			m_onClickDel.Add = m_onRemoveFromCarouselSlot;
			m_removeClickRegistered = true;
		}
	}

	private void OnRemoveFromCarouselSlot()
	{
		if (m_slotIndex >= 0 && m_escBackgroundTableId > 0)
		{
			m_onDelCallback?.Invoke(m_slotIndex, m_escBackgroundTableId);
		}
	}

	public override void OnClose()
	{
		if (m_slotDragHandlersRegistered && m_onSlotDragBeginFwd != null)
		{
			m_onDragBegin.Remove = m_onSlotDragBeginFwd;
			m_onDrag.Remove = m_onSlotDragFwd;
			m_onDragEnd.Remove = m_onSlotDragEndFwd;
			m_slotDragHandlersRegistered = false;
		}
		if (m_removeClickRegistered && m_onRemoveFromCarouselSlot != null)
		{
			m_onClick.Remove = m_onRemoveFromCarouselSlot;
			m_onClickDel.Remove = m_onRemoveFromCarouselSlot;
			m_removeClickRegistered = false;
		}
		m_slotDragModule = null;
		m_slotDragButton = null;
		base.OnClose();
	}

	public void RefreshFromTableId(int slotIndex, int tableId)
	{
		if (slotIndex < 0 || slotIndex >= 5)
		{
			return;
		}
		m_slotIndex = slotIndex;
		m_escBackgroundTableId = tableId;
		m_moveOverlayVisible = false;
		m_activeMove.Value = false;
		if (tableId <= 0)
		{
			ApplyEmptySlotVisual(slotIndex);
			RefreshDragButtonInteractable(hasItem: false);
			return;
		}
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(tableId, showErrorTips: false);
		if (data.id != tableId)
		{
			ApplyEmptySlotVisual(slotIndex);
			RefreshDragButtonInteractable(hasItem: false);
		}
		else
		{
			ApplyFilledSlotVisual(data);
			RefreshDragButtonInteractable(hasItem: true);
		}
	}

	private void RefreshDragButtonInteractable(bool hasItem)
	{
		if (m_slotDragButton == null)
		{
			m_slotDragButton = TryResolveOnClickDragButton();
		}
		if (m_slotDragButton != null)
		{
			m_slotDragButton.interactable = hasItem;
		}
	}

	private void ApplyEmptySlotVisual(int slotIndex)
	{
		m_iconResPath = string.Empty;
		m_imgRes.Value = string.Empty;
		m_imgResMove.Value = string.Empty;
		m_activeEmpty.Value = true;
		m_activeCom.Value = false;
		RefreshDelVisibility();
	}

	private void ApplyFilledSlotVisual(TDEscBackground row)
	{
		m_iconResPath = ModuleMenuBgChangeCommon.GetEscBackgroundResIconPath(row);
		m_imgRes.Value = m_iconResPath;
		m_imgResMove.Value = m_iconResPath;
		m_activeEmpty.Value = false;
		m_activeCom.Value = true;
		RefreshDelVisibility();
	}

	private void RefreshDelVisibility()
	{
		m_activeDel.Value = m_escBackgroundTableId > 0 && !m_moveOverlayVisible;
	}

	public void SetMoveOverlayVisible(bool visible)
	{
		m_moveOverlayVisible = visible;
		m_activeMove.Value = visible;
		m_activeEmpty.Value = visible;
		RefreshDelVisibility();
	}

	public string GetIconResPath()
	{
		return m_iconResPath ?? string.Empty;
	}

	public void SetSlotHighlightVisible(bool visible)
	{
		m_activeHigh.Value = visible;
	}
}
