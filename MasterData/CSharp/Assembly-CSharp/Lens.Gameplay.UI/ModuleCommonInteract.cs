using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleCommonInteract : UIModule, IModuleEventSystem<EInteractButtonEvent>, IUISystem
{
	protected const string ACTIVE_LONG_BUTTON_LIST = "active_longButtonList";

	protected const string ACTIVE_SHORT_BUTTON_LIST = "active_shortButtonList";

	protected const string LONG_BUTTON_LIST = "longButtonList";

	protected const string SHORT_BUTTON_LIST = "shortButtonList";

	protected const string SIZE_LINE = "size_line";

	protected const string ACTIVE_ROOT = "active_root";

	protected const string POS_NODE_RECT = "pos_NodeRect";

	protected GameObjectBinderWrapBool m_activeLongButtonList;

	protected GameObjectBinderWrapBool m_activeShortButtonList;

	protected LListBinderModuleWrap<CellInteractItem> m_longButtonList;

	protected LListBinderModuleWrap<CellInteractItem> m_shortButtonList;

	protected RectTransformBinderWrapVector2 m_sizeLine;

	protected GameObjectBinderWrapBool m_activeRoot;

	protected RectTransformBinderWrapVector2 m_posNodeRect;

	protected const string ANIMATION_ROOT = "AnimationRoot";

	protected const string NODE_LINE_STATUS_CTRL = "NodeLineStatusCtrl";

	protected Animation m_animationRoot;

	protected LStatusCtrl m_nodeLineStatusCtrl;

	private int m_type = 1;

	private int m_selectedIndex;

	private int m_pressingIndex = -1;

	private float m_longPressElapsed;

	private bool m_bEnableInput = true;

	private bool m_bVisible = true;

	private bool m_bShortItemStyle;

	public bool m_isPC = !AppConfigManager.IsMobilePlatformForUI;

	private LListBinderModuleWrap<CellInteractItem> m_curListBind;

	private List<InteractItemData> m_data;

	private Action<int> m_clickcallBack;

	private Action<int> m_OnSelCallback;

	private TimerComponent m_timer;

	private RectTransform m_sizeLineLower;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animationRoot = bind.GetComponent<Animation>("AnimationRoot");
		m_nodeLineStatusCtrl = bind.GetComponent<LStatusCtrl>("NodeLineStatusCtrl");
		m_activeLongButtonList = new GameObjectBinderWrapBool("active_longButtonList", bind);
		m_activeShortButtonList = new GameObjectBinderWrapBool("active_shortButtonList", bind);
		m_longButtonList = new LListBinderModuleWrap<CellInteractItem>("longButtonList", bind, this);
		m_shortButtonList = new LListBinderModuleWrap<CellInteractItem>("shortButtonList", bind, this);
		m_sizeLine = new RectTransformBinderWrapVector2("size_line", bind);
		m_activeRoot = new GameObjectBinderWrapBool("active_root", bind);
		m_posNodeRect = new RectTransformBinderWrapVector2("pos_NodeRect", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_longButtonList.Dispose();
		m_shortButtonList.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		if (m_isPC && m_nodeLineStatusCtrl != null)
		{
			m_nodeLineStatusCtrl.Bind(bind);
		}
		m_shortButtonList.SetOnAddAction(List_OnRefresh);
		m_longButtonList.SetOnAddAction(List_OnRefresh);
		m_shortButtonList.SetOnDeleteAction(List_OnDeletion);
		m_longButtonList.SetOnDeleteAction(List_OnDeletion);
		InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.ECommonInteractMouseScroll, Event_OnInput_MouseScrollWheelHandle);
		InputManager.AddKeyListener(EInputKeyType.EUp, Event_OnInput_Up);
		InputManager.AddKeyListener(EInputKeyType.EDown, Event_OnInput_Down);
		InputManager.AddKeyListener(EInputKeyType.ECommonInteractUp, Event_OnInput_Gamepad_Up);
		InputManager.AddKeyListener(EInputKeyType.ECommonInteractDown, Event_OnInput_Gamepad_Down);
		InputManager.AddKeyListener(EInputKeyType.ECommonConfirm, Event_OnInput_Gamepad_Confirm);
	}

	public override void Destroy()
	{
		InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.ECommonInteractMouseScroll, Event_OnInput_MouseScrollWheelHandle);
		InputManager.RemoveKeyListener(EInputKeyType.EInteract, Event_OnInput_MainInteraction);
		InputManager.RemoveKeyListener(EInputKeyType.EUp, Event_OnInput_Up);
		InputManager.RemoveKeyListener(EInputKeyType.EDown, Event_OnInput_Down);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonInteractUp, Event_OnInput_Gamepad_Up);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonInteractDown, Event_OnInput_Gamepad_Down);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonInteractConfirm, Event_OnInput_MainInteraction);
		InputManager.RemoveKeyListener(EInputKeyType.ECommonConfirm, Event_OnInput_Gamepad_Confirm);
		CancelLongPress(completed: false);
		if (m_sizeLineLower != null)
		{
			UnityEngine.Object.Destroy(m_sizeLineLower.gameObject);
			m_sizeLineLower = null;
		}
		base.Destroy();
	}

	private static int FindDividerIndex(List<InteractItemData> data)
	{
		if (data == null)
		{
			return -1;
		}
		for (int i = 0; i < data.Count - 1; i++)
		{
			if (data.get_Item(i).showDividingLineAfter)
			{
				return i;
			}
		}
		return -1;
	}

	private void RefreshSizeLine(List<InteractItemData> data)
	{
		int num = data?.Count ?? 0;
		int num2 = FindDividerIndex(data);
		if (num2 < 0)
		{
			m_sizeLine.Value = new Vector2(1f, 68f * (float)(num - 1));
			if (m_sizeLineLower != null)
			{
				m_sizeLineLower.gameObject.SetActive(value: false);
			}
			return;
		}
		m_sizeLine.Value = new Vector2(1f, 68f * (float)num2);
		RectTransform rectTransform = m_sizeLine.bindData.obj as RectTransform;
		if (rectTransform == null)
		{
			if (m_sizeLineLower != null)
			{
				m_sizeLineLower.gameObject.SetActive(value: false);
			}
			return;
		}
		RectTransform rectTransform2 = EnsureLowerSizeLine(rectTransform);
		if (!(rectTransform2 == null))
		{
			int num3 = num - num2 - 1;
			rectTransform2.gameObject.SetActive(num3 > 1);
			rectTransform2.sizeDelta = new Vector2(rectTransform2.sizeDelta.x, 68f * (float)(num3 - 1));
			float num4 = 0f - (68f * (float)(num2 + 1) + 32f);
			rectTransform2.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, rectTransform.anchoredPosition.y + num4);
		}
	}

	private RectTransform EnsureLowerSizeLine(RectTransform source)
	{
		if (m_sizeLineLower != null)
		{
			return m_sizeLineLower;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(source.gameObject, source.parent);
		gameObject.name = "size_line_lower";
		if (!gameObject.TryGetComponent<LayoutElement>(out var component))
		{
			component = gameObject.AddComponent<LayoutElement>();
		}
		component.ignoreLayout = true;
		m_sizeLineLower = gameObject.GetComponent<RectTransform>();
		return m_sizeLineLower;
	}

	public void setData(int type, int selIndex, List<InteractItemData> data, Action<int> clickcallBack)
	{
		m_type = type;
		m_selectedIndex = selIndex;
		m_data = data;
		m_clickcallBack = clickcallBack;
		m_bShortItemStyle = type == 1 || type == 3;
		if (m_bShortItemStyle)
		{
			m_longButtonList.Count = 0;
			m_curListBind = m_shortButtonList;
			if (m_isPC && m_nodeLineStatusCtrl != null)
			{
				m_nodeLineStatusCtrl.ChangeStatus(1);
			}
		}
		else
		{
			m_shortButtonList.Count = 0;
			m_curListBind = m_longButtonList;
			if (m_isPC && m_nodeLineStatusCtrl != null)
			{
				m_nodeLineStatusCtrl.ChangeStatus(0);
			}
		}
		RefreshSizeLine(data);
		m_activeShortButtonList.Value = m_bShortItemStyle;
		m_activeLongButtonList.Value = !m_bShortItemStyle;
		m_curListBind.Count = data.Count;
		int type2 = m_type;
		if (type2 == 2 || type2 == 5)
		{
			InputManager.RemoveKeyListener(EInputKeyType.EInteract, Event_OnInput_MainInteraction);
			InputManager.AddKeyListener(EInputKeyType.ECommonInteractConfirm, Event_OnInput_MainInteraction);
		}
		else
		{
			InputManager.RemoveKeyListener(EInputKeyType.ECommonInteractConfirm, Event_OnInput_MainInteraction);
			InputManager.AddKeyListener(EInputKeyType.EInteract, Event_OnInput_MainInteraction);
		}
	}

	public void SetHoverCb(Action<int> hoverCb)
	{
		m_OnSelCallback = hoverCb;
	}

	public void SetEnbableInput(bool bEnableInput)
	{
		m_bEnableInput = bEnableInput;
	}

	public void SetVisible(bool bVisble)
	{
		m_bVisible = bVisble;
		m_activeRoot.Value = bVisble;
	}

	public bool TrySetFirstItemPosition(Vector2 localPosition)
	{
		RectTransform rectTransform = GetCellByIndex(0)?.gameObject.transform as RectTransform;
		RectTransform rectTransform2 = gameObject.transform as RectTransform;
		RectTransform rectTransform3 = rectTransform2?.parent as RectTransform;
		if (rectTransform == null || rectTransform2 == null || rectTransform3 == null)
		{
			return false;
		}
		Vector3 vector = rectTransform3.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.center));
		Vector3 vector2 = rectTransform3.InverseTransformPoint(rectTransform2.TransformPoint(localPosition));
		rectTransform2.anchoredPosition += new Vector2(vector2.x - vector.x, vector2.y - vector.y);
		rectTransform3.InverseTransformPoint(rectTransform.TransformPoint(rectTransform.rect.center));
		return true;
	}

	public bool TryGetFirstItemScreenPosition(Camera uiCamera, out Vector2 screenPosition)
	{
		RectTransform rectTransform = GetCellByIndex(0)?.gameObject.transform as RectTransform;
		if (rectTransform == null)
		{
			screenPosition = default;
			return false;
		}
		screenPosition = RectTransformUtility.WorldToScreenPoint(uiCamera, rectTransform.TransformPoint(rectTransform.rect.center));
		return true;
	}

	public void refreshRedDot(int index, bool bShow)
	{
		GetCellByIndex(index)?.setRedDot(bShow);
	}

	private void List_OnDeletion(GameObject go, int index, bool isAn, CellInteractItem cell)
	{
	}

	private void List_OnRefresh(GameObject go, int index, bool isAn, CellInteractItem cell)
	{
		if (cell != null && index >= 0)
		{
			cell.RefreshUI(m_bShortItemStyle, m_type, index, m_data.Count, m_data.get_Item(index), m_selectedIndex == index);
		}
	}

	private CellInteractItem GetCellByIndex(int index)
	{
		if (m_curListBind.ModuleTable == null)
		{
			return null;
		}
		if (!m_curListBind.ModuleTable.TryGetCell(index, out var cell))
		{
			return null;
		}
		return cell;
	}

	private void TriggerInteract(int index)
	{
		CellInteractItem cellByIndex = GetCellByIndex(index);
		if (cellByIndex != null && !cellByIndex.IsIconReady)
		{
			return;
		}
		if (m_data != null && index >= 0 && index < m_data.Count)
		{
			InteractItemData interactItemData = m_data.get_Item(index);
			if (interactItemData != null && !interactItemData.CanClick)
			{
				if (interactItemData.lockSystemId > 0)
				{
					AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(interactItemData.lockSystemId);
				}
				return;
			}
		}
		if (cellByIndex != null)
		{
			cellByIndex.PlayOutAnim(bOut: true);
			if (m_type == 2)
			{
				m_animationRoot.Play("anim_common_Interact_out");
				SetEnbableInput(bEnableInput: false);
				m_timer.AddTimerOnce("clickTimer", (float _) =>
				{
					m_clickcallBack?.Invoke(index);
					SetEnbableInput(bEnableInput: true);
				}, 0.5f);
			}
			else
			{
				m_clickcallBack?.Invoke(index);
			}
		}
		else
		{
			m_clickcallBack?.Invoke(index);
		}
	}

	private void SetCellSelectState(int index, bool bSelected)
	{
		CellInteractItem cellByIndex = GetCellByIndex(index);
		if (cellByIndex != null)
		{
			cellByIndex.RefreshSelectState(bSelected);
			cellByIndex.PlaySelAnim(bSelected);
		}
	}

	private void SwitchSelectState(int oldIndex, int newIndex)
	{
		if (oldIndex != newIndex)
		{
			SetCellSelectState(oldIndex, bSelected: false);
			SetCellSelectState(newIndex, bSelected: true);
		}
	}

	public void OnModuleEvent(UIEntity sender, EInteractButtonEvent eve, BaseModuleEventArgs args)
	{
		if (m_bEnableInput && m_bVisible)
		{
			switch (eve)
			{
			case EInteractButtonEvent.Click:
				OnClick_Interact(args as InteractEventArgs);
				break;
			case EInteractButtonEvent.ButtonDown:
				OnButtonDown_Interact(args as InteractEventArgs);
				break;
			case EInteractButtonEvent.ButtonUp:
				OnButtonUp_Interact(args as InteractEventArgs);
				break;
			case EInteractButtonEvent.PointEnter:
				OnPointEnter_Interact(args as InteractEventArgs);
				break;
			case EInteractButtonEvent.PointLeave:
				OnPointLeave_Interact(args as InteractEventArgs);
				break;
			}
		}
	}

	private void OnClick_Interact(InteractEventArgs agrs)
	{
		if (!m_isPC)
		{
			m_selectedIndex = agrs.index;
		}
		TriggerInteract(agrs.index);
	}

	private void OnButtonDown_Interact(InteractEventArgs agrs)
	{
		if (agrs != null && m_pressingIndex < 0)
		{
			StartLongPressFlow(agrs.index);
		}
	}

	private void OnButtonUp_Interact(InteractEventArgs agrs)
	{
		if (agrs != null && m_pressingIndex == agrs.index)
		{
			CancelLongPress(completed: false);
		}
	}

	private void HandleLongPress(int index)
	{
		GetCellByIndex(index)?.StopLongPressVisual(completed: true);
		TriggerInteract(index);
	}

	private void OnPointEnter_Interact(InteractEventArgs agrs)
	{
		if (m_isPC && m_data.Count > 1)
		{
			int selectedIndex = m_selectedIndex;
			m_selectedIndex = agrs.index;
			SwitchSelectState(selectedIndex, m_selectedIndex);
			m_OnSelCallback?.Invoke(m_selectedIndex);
		}
	}

	private void OnPointLeave_Interact(InteractEventArgs agrs)
	{
	}

	private void Event_OnInput_Down(bool isPress)
	{
		if (m_bEnableInput && m_bVisible && !AppConfigManager.IsMobilePlatformForUI && m_type != 3 && m_type != 1 && isPress && m_pressingIndex < 0 && m_data != null && m_data.Count > 1)
		{
			int selectedIndex = m_selectedIndex;
			if (m_selectedIndex < m_data.Count - 1)
			{
				m_selectedIndex++;
			}
			else
			{
				m_selectedIndex = 0;
			}
			if (selectedIndex != m_selectedIndex)
			{
				SwitchSelectState(selectedIndex, m_selectedIndex);
			}
			m_OnSelCallback?.Invoke(m_selectedIndex);
		}
	}

	private void Event_OnInput_Up(bool isPress)
	{
		if (m_bEnableInput && m_bVisible && !AppConfigManager.IsMobilePlatformForUI && m_type != 3 && m_type != 1 && isPress && m_pressingIndex < 0 && m_data != null && m_data.Count > 1)
		{
			int selectedIndex = m_selectedIndex;
			if (m_selectedIndex > 0)
			{
				m_selectedIndex--;
			}
			else
			{
				m_selectedIndex = m_data.Count - 1;
			}
			if (selectedIndex != m_selectedIndex)
			{
				SwitchSelectState(selectedIndex, m_selectedIndex);
			}
			m_OnSelCallback?.Invoke(m_selectedIndex);
		}
	}

	private void Event_OnInput_MouseScrollWheelHandle(float dv)
	{
		if (!m_bEnableInput || !m_bVisible || AppConfigManager.IsMobilePlatformForUI || m_data == null || m_data.Count <= 1 || m_type == 5 || m_pressingIndex >= 0)
		{
			return;
		}
		int selectedIndex = m_selectedIndex;
		if (dv > 0f)
		{
			if (selectedIndex > 0)
			{
				m_selectedIndex--;
			}
		}
		else if (dv < 0f && selectedIndex < m_data.Count - 1)
		{
			m_selectedIndex++;
		}
		if (selectedIndex != m_selectedIndex)
		{
			SwitchSelectState(selectedIndex, m_selectedIndex);
		}
		m_OnSelCallback?.Invoke(m_selectedIndex);
	}

	private void Event_OnInput_MainInteraction(bool isPress)
	{
		if (!m_bEnableInput || !m_bVisible || m_type == 3 || (AppConfigManager.IsMobilePlatformForUI && !InputManager.IsEnableGamePad))
		{
			return;
		}
		if (isPress)
		{
			if (IsSelectedItemLongPressType())
			{
				StartKeyboardLongPress();
			}
			else
			{
				TriggerInteract(m_selectedIndex);
			}
		}
		else
		{
			CancelLongPress(completed: false);
		}
	}

	private bool IsSelectedItemLongPressType()
	{
		if (m_data == null || m_selectedIndex < 0 || m_selectedIndex >= m_data.Count)
		{
			return false;
		}
		return m_data.get_Item(m_selectedIndex)?.bPress ?? false;
	}

	private bool CanLongPressSelectedItem()
	{
		if (!m_bEnableInput || !m_bVisible)
		{
			return false;
		}
		if (!m_isPC && !InputManager.IsEnableGamePad)
		{
			return false;
		}
		if (m_data == null || m_selectedIndex < 0 || m_selectedIndex >= m_data.Count)
		{
			return false;
		}
		InteractItemData interactItemData = m_data.get_Item(m_selectedIndex);
		if (interactItemData == null || interactItemData.interactType == -1 || !interactItemData.CanClick || !interactItemData.bPress)
		{
			return false;
		}
		return true;
	}

	private void StartKeyboardLongPress()
	{
		if (CanLongPressSelectedItem() && m_pressingIndex < 0)
		{
			StartLongPressFlow(m_selectedIndex);
		}
	}

	private void StartLongPressFlow(int index)
	{
		if (index < 0)
		{
			return;
		}
		CellInteractItem cellByIndex = GetCellByIndex(index);
		if (cellByIndex != null && cellByIndex.IsIconReady)
		{
			m_pressingIndex = index;
			m_longPressElapsed = 0f;
			cellByIndex.StopLongPressVisual(completed: false);
			cellByIndex.BeginLongPressVisual();
			m_timer.RemoveTimer("LongPressTimer");
			m_timer.AddTimer("LongPressTimer", (float _) =>
			{
				TickLongPress();
			}, 0.02f);
		}
	}

	private void TickLongPress()
	{
		if (m_pressingIndex >= 0)
		{
			m_longPressElapsed += 0.02f;
			float longPressPercent = Mathf.Clamp01(m_longPressElapsed / 0.4f);
			GetCellByIndex(m_pressingIndex)?.SetLongPressPercent(longPressPercent);
			if (!(m_longPressElapsed < 0.4f))
			{
				int pressingIndex = m_pressingIndex;
				CancelLongPress(completed: true);
				HandleLongPress(pressingIndex);
			}
		}
	}

	private void CancelLongPress(bool completed)
	{
		m_timer?.RemoveTimer("LongPressTimer");
		int index = ((m_pressingIndex >= 0) ? m_pressingIndex : m_selectedIndex);
		GetCellByIndex(index)?.StopLongPressVisual(completed);
		m_pressingIndex = -1;
		m_longPressElapsed = 0f;
	}

	private bool IsStickNavigateIgnored()
	{
		if (m_type != 1)
		{
			return false;
		}
		Gamepad current = Gamepad.current;
		if (current == null)
		{
			return false;
		}
		if (!current.dpad.up.isPressed)
		{
			return !current.dpad.down.isPressed;
		}
		return false;
	}

	private void Event_OnInput_Gamepad_Down(bool isPress)
	{
		if (m_bEnableInput && m_bVisible && isPress && !IsStickNavigateIgnored() && m_pressingIndex < 0 && m_data != null && m_data.Count > 1)
		{
			int selectedIndex = m_selectedIndex;
			if (m_selectedIndex < m_data.Count - 1)
			{
				m_selectedIndex++;
			}
			if (selectedIndex != m_selectedIndex)
			{
				SwitchSelectState(selectedIndex, m_selectedIndex);
			}
			m_OnSelCallback?.Invoke(m_selectedIndex);
		}
	}

	private void Event_OnInput_Gamepad_Up(bool isPress)
	{
		if (m_bEnableInput && m_bVisible && isPress && !IsStickNavigateIgnored() && m_pressingIndex < 0 && m_data != null && m_data.Count > 1)
		{
			int selectedIndex = m_selectedIndex;
			if (m_selectedIndex > 0)
			{
				m_selectedIndex--;
			}
			if (selectedIndex != m_selectedIndex)
			{
				SwitchSelectState(selectedIndex, m_selectedIndex);
			}
			m_OnSelCallback?.Invoke(m_selectedIndex);
		}
	}

	private void Event_OnInput_Gamepad_Confirm(bool isPress)
	{
		if (m_bEnableInput && m_bVisible && m_type == 3 && (!AppConfigManager.IsMobilePlatformForUI || InputManager.IsEnableGamePad) && isPress)
		{
			TriggerInteract(m_selectedIndex);
		}
	}
}
