#define LOG_PUBLISH
using System;
using CSnap.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CSnap.Client;

[DisallowMultipleComponent]
public class AudioUIExtend : UIComponentBase, IPointerClickHandler, IEventSystemHandler
{
	public UIComponentType componentType;

	private uint m_playingId;

	public bool enableAudio;

	public UIAudioType enableAudioType;

	public string enableAudioKey;

	public bool disableInterrupt;

	public bool disableAudio;

	public UIAudioType disableAudioType;

	public string disableAudioKey;

	public bool clickAudio;

	public ButtonAudioType clickAudioType;

	public string clickAudioKey;

	public bool isDisable;

	public bool disableClickAudio;

	public UIAudioType disableClickAudioType;

	public string disableClickAudioKey;

	public bool pressAudio;

	public UIAudioType pressAudioType;

	public string pressAudioKey;

	public bool beginDragAudio;

	public UIAudioType beginDragAudioType;

	public string beginDragAudioKey;

	public bool endDragAudio;

	public UIAudioType endDragAudioType;

	public string endDragAudioKey;

	public UIAudioType dragEnterType;

	public string dragEnterAudioKey;

	public UIAudioType dragAudioType;

	public string dragAudioKey;

	private float scrollValue;

	private bool isVertical;

	public bool setInterval;

	public float scrollInterval = 0.05f;

	public UIAudioType scrollItemType;

	public string scrollItemAudioKey;

	public bool toggleOnAudio;

	public UIAudioType toggleOnAudioType;

	public string toggleOnAudioKey;

	public bool toggleOffAudio;

	public UIAudioType toggleOffAudioType;

	public string toggleOffAudioKey;

	public bool dropDownAudio;

	public UIAudioType dropDownAudioType;

	public string dropDownAudioKey;

	public bool dropUpAudio;

	public UIAudioType dropUpAudioType;

	public string dropUpAudioKey;

	public override void Init()
	{
		GetAudioKey();
		switch (componentType)
		{
		case UIComponentType.LongPressButton:
			InitPressBtn();
			break;
		case UIComponentType.DragButtom:
			InitDragBtn();
			break;
		case UIComponentType.DragGrid:
			InitDragGrid();
			break;
		case UIComponentType.Toggle:
			InitToggle();
			break;
		case UIComponentType.ScrollView:
			InitScrollView();
			break;
		case UIComponentType.DropDown:
			InitDropDown();
			break;
		case UIComponentType.ScrollItem:
			break;
		}
	}

	protected override void OnEnable()
	{
		if (enableAudio)
		{
			PlayEnableAudio();
		}
	}

	protected override void OnDisable()
	{
		if (disableInterrupt && m_playingId != 0)
		{
			AudioManager.Instance.StopPlayingID(m_playingId);
		}
		if (disableAudio)
		{
			PlayDisableAudio();
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (clickAudio && !(this == null))
		{
			PlayClickAudio();
		}
	}

	public void InitPressBtn()
	{
		LongPressButton component = transform.GetComponent<LongPressButton>();
		if (component == null)
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<LongPressButton>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
		else if (pressAudio)
		{
			component.OnLongPressEvent.AddListener(PlayPressAudio);
		}
	}

	public void InitDragBtn()
	{
		DragItemButton component = transform.GetComponent<DragItemButton>();
		if (component == null)
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<DragItemButton>组件，AudioUIExtend的类型选错了，请检查prefab！");
			return;
		}
		if (beginDragAudio)
		{
			component.OnDragBegin.AddListener(PlayDragBeginAudio);
		}
		if (endDragAudio)
		{
			component.OnDragEnd.AddListener(PlayDragEndAudio);
		}
		component.canDrag = true;
	}

	public void InitDragGrid()
	{
		DragGrid component = transform.GetComponent<DragGrid>();
		if (component == null)
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<DragGrid>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
		else
		{
			component.OnDragInto.AddListener(PlayDragEnter);
		}
	}

	public void InitToggle()
	{
		UIToggleEx component = transform.GetComponent<UIToggleEx>();
		if (component != null)
		{
			if (toggleOnAudio || toggleOffAudio)
			{
				component.onValueChanged.AddListener(PlayToggleAudio);
			}
			return;
		}
		UIToggle component2 = transform.GetComponent<UIToggle>();
		if (component2 != null)
		{
			if (toggleOnAudio || toggleOffAudio)
			{
				component2.onValueChanged.AddListener(PlayToggleAudio);
			}
		}
		else
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<UIToggle>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
	}

	public void InitScrollView()
	{
		ScrollRect component2;
		if (transform.TryGetComponent<UILoopScrollRect>(out var component))
		{
			scrollValue = 0f;
			isVertical = component.vertical;
			component.onValueChanged.AddListener(PlayScrollAudio);
		}
		else if (transform.TryGetComponent<ScrollRect>(out component2))
		{
			scrollValue = 0f;
			isVertical = component2.vertical;
			component2.onValueChanged.AddListener(PlayScrollAudio);
		}
		else
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<ScrollRect>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
	}

	public void InitDropDown()
	{
		ComDropdownItem component2;
		if (transform.TryGetComponent<UIDropDown>(out var component))
		{
			if (dropDownAudio || dropUpAudio)
			{
				component.onDropListChanged.AddListener(PlayDropClick);
			}
		}
		else if (transform.TryGetComponent<ComDropdownItem>(out component2))
		{
			if (dropDownAudio || dropUpAudio)
			{
				component2.onDropListChanged.AddListener(PlayDropClick);
			}
		}
		else
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<UIDropDown>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
	}

	protected override void OnDestroy()
	{
		switch (componentType)
		{
		case UIComponentType.LongPressButton:
			RemovePressBtn();
			break;
		case UIComponentType.DragButtom:
			RemoveDragBtn();
			break;
		case UIComponentType.DragGrid:
			RemoveDragGrid();
			break;
		case UIComponentType.Toggle:
			RemoveToggle();
			break;
		case UIComponentType.ScrollView:
			RemoveScrollView();
			break;
		case UIComponentType.DropDown:
			RemoveDropDown();
			break;
		}
		base.OnDestroy();
	}

	private void RemovePressBtn()
	{
		LongPressButton component = transform.GetComponent<LongPressButton>();
		if (component == null)
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<LongPressButton>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
		else if (pressAudio)
		{
			component.OnLongPressEvent.RemoveListener(PlayPressAudio);
		}
	}

	private void RemoveDragBtn()
	{
		DragItemButton component = transform.GetComponent<DragItemButton>();
		if (component == null)
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<dragBtn>组件，AudioUIExtend的类型选错了，请检查prefab！");
			return;
		}
		if (beginDragAudio)
		{
			component.OnDragBegin.RemoveListener(PlayDragBeginAudio);
		}
		if (endDragAudio)
		{
			component.OnDragEnd.RemoveListener(PlayDragEndAudio);
		}
	}

	private void RemoveDragGrid()
	{
		DragGrid component = transform.GetComponent<DragGrid>();
		if (component == null)
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<DragGrid>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
		else
		{
			component.OnDragInto.RemoveListener(PlayDragEnter);
		}
	}

	private void RemoveToggle()
	{
		UIToggleEx component = transform.GetComponent<UIToggleEx>();
		if (component != null)
		{
			if (toggleOnAudio || toggleOffAudio)
			{
				component.onValueChanged.RemoveListener(PlayToggleAudio);
			}
			return;
		}
		UIToggle component2 = transform.GetComponent<UIToggle>();
		if (component2 != null)
		{
			if (toggleOnAudio || toggleOffAudio)
			{
				component2.onValueChanged.RemoveListener(PlayToggleAudio);
			}
		}
		else
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<UIToggle>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
	}

	private void RemoveScrollView()
	{
		ScrollRect component2;
		if (transform.TryGetComponent<UILoopScrollRect>(out var component))
		{
			component.onValueChanged.RemoveListener(PlayScrollAudio);
		}
		else if (transform.TryGetComponent<ScrollRect>(out component2))
		{
			component2.onValueChanged.RemoveListener(PlayScrollAudio);
		}
		else
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<ScrollRect>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
	}

	private void RemoveDropDown()
	{
		ComDropdownItem component2;
		if (transform.TryGetComponent<UIDropDown>(out var component))
		{
			if (dropDownAudio || dropUpAudio)
			{
				component.onDropListChanged.RemoveListener(PlayDropClick);
			}
		}
		else if (transform.TryGetComponent<ComDropdownItem>(out component2))
		{
			if (dropDownAudio || dropUpAudio)
			{
				component2.onDropListChanged.RemoveListener(PlayDropClick);
			}
		}
		else
		{
			Debug.LogError("当前节点：" + transform.name + " 没有添加<UIDropDown>组件，AudioUIExtend的类型选错了，请检查prefab！");
		}
	}

	private void GetAudioKey()
	{
		if (enableAudio)
		{
			GetEnableAudioKey();
		}
		if (disableAudio)
		{
			GetDisableAudioKey();
		}
		if (componentType == UIComponentType.Transform)
		{
			return;
		}
		if (clickAudio)
		{
			GetClickAudioKey();
		}
		if (disableClickAudio)
		{
			GetDisableClickAudioKey();
		}
		switch (componentType)
		{
		case UIComponentType.LongPressButton:
			if (pressAudio)
			{
				GetPressAudioKey();
			}
			break;
		case UIComponentType.DragButtom:
			GetDragBtnAudioKey();
			break;
		case UIComponentType.DragGrid:
			GetDragGridKey();
			break;
		case UIComponentType.Toggle:
			GetToggleAudioKey();
			break;
		case UIComponentType.ScrollView:
			GetScrollAudioKey();
			break;
		case UIComponentType.ScrollItem:
			GetScrollItemAudioKey();
			break;
		case UIComponentType.DropDown:
			GetDropDownAudioKey();
			break;
		}
	}

	public void GetEnableAudioKey()
	{
		UIAudioType uIAudioType = enableAudioType;
		if (uIAudioType != UIAudioType.None && uIAudioType != UIAudioType.Other)
		{
			enableAudioKey = "play_ui_entertype_small";
		}
	}

	public void GetDisableAudioKey()
	{
		UIAudioType uIAudioType = disableAudioType;
		if (uIAudioType != UIAudioType.None && uIAudioType != UIAudioType.Other)
		{
			disableAudioKey = "play_ui_exitaudiokey_small";
		}
	}

	public void GetClickAudioKey()
	{
		switch (clickAudioType)
		{
		case ButtonAudioType.Normal:
			clickAudioKey = "play_ui_clickaudiotype_normal";
			break;
		case ButtonAudioType.Confirm:
			clickAudioKey = "play_ui_clickaudiotype_confirm";
			break;
		case ButtonAudioType.Cancel:
			clickAudioKey = "play_ui_clickaudiotype_cancel";
			break;
		default:
			CSnapLogInstance.Error($"Object[{gameObject.name}], Can not find ButtonAudioType <color=#78ffa4>'' {clickAudioType.ToString()} ''</color>");
			break;
		case ButtonAudioType.Other:
			break;
		}
	}

	public void GetDisableClickAudioKey()
	{
		switch (disableClickAudioType)
		{
		case UIAudioType.Normal:
			disableClickAudioKey = "play_ui_disableclickaudiotype_normal";
			break;
		default:
			CSnapLogInstance.Error($"Object[{gameObject.name}], Can not find DisableClickAudioType <color=#78ffa4>'' {disableClickAudioType.ToString()} ''</color>");
			break;
		case UIAudioType.None:
		case UIAudioType.Other:
			break;
		}
	}

	public void GetPressAudioKey()
	{
		if (pressAudioType != UIAudioType.None)
		{
			switch (pressAudioType)
			{
			case UIAudioType.Normal:
				pressAudioKey = "play_ui_pressaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find PressAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, pressAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
	}

	public void GetDragBtnAudioKey()
	{
		if (beginDragAudio)
		{
			switch (beginDragAudioType)
			{
			case UIAudioType.Normal:
				beginDragAudioKey = "play_ui_begindragaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find BeginDragAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, beginDragAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
		if (endDragAudio)
		{
			switch (endDragAudioType)
			{
			case UIAudioType.Normal:
				endDragAudioKey = "play_ui_enddragaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find EndDragAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, endDragAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
	}

	public void GetDragGridKey()
	{
		switch (dragEnterType)
		{
		case UIAudioType.Normal:
			dragEnterAudioKey = "play_ui_dragentertype_normal";
			break;
		default:
			CSnapLogInstance.Error(string.Format("Object[{0}], Can not find DragEnterType <color=#78ffa4>'' {0} ''</color>", gameObject.name, dragEnterType.ToString()));
			break;
		case UIAudioType.None:
		case UIAudioType.Other:
			break;
		}
	}

	public void GetToggleAudioKey()
	{
		if (toggleOnAudio)
		{
			switch (toggleOnAudioType)
			{
			case UIAudioType.Normal:
				toggleOnAudioKey = "play_ui_toggleonaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find ToggleOnAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, toggleOnAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
		if (toggleOffAudio)
		{
			switch (toggleOffAudioType)
			{
			case UIAudioType.Normal:
				toggleOffAudioKey = "play_ui_toggleoffaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find ToggleOffAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, toggleOffAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
	}

	public void GetScrollAudioKey()
	{
		switch (dragAudioType)
		{
		case UIAudioType.Normal:
			dragAudioKey = "play_ui_dragaudiotype_normal";
			break;
		default:
			CSnapLogInstance.Error(string.Format("Object[{0}], Can not find DragAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, dragAudioType.ToString()));
			break;
		case UIAudioType.None:
		case UIAudioType.Other:
			break;
		}
	}

	public void GetScrollItemAudioKey()
	{
		switch (scrollItemType)
		{
		case UIAudioType.Normal:
			scrollItemAudioKey = "play_ui_scrollitemaudiotype_normal";
			break;
		default:
			CSnapLogInstance.Error(string.Format("Object[{0}], Can not find ScrollItemType <color=#78ffa4>'' {0} ''</color>", gameObject.name, scrollItemType.ToString()));
			break;
		case UIAudioType.None:
		case UIAudioType.Other:
			break;
		}
	}

	public void GetDropDownAudioKey()
	{
		if (dropDownAudio)
		{
			switch (dropDownAudioType)
			{
			case UIAudioType.Normal:
				dropDownAudioKey = "play_ui_dropdownaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find DropDownAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, dropDownAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
		if (dropUpAudio)
		{
			switch (dropUpAudioType)
			{
			case UIAudioType.Normal:
				dropUpAudioKey = "play_ui_dropupaudiotype_normal";
				break;
			default:
				CSnapLogInstance.Error(string.Format("Object[{0}], Can not find DropUpAudioType <color=#78ffa4>'' {0} ''</color>", gameObject.name, dropUpAudioType.ToString()));
				break;
			case UIAudioType.None:
			case UIAudioType.Other:
				break;
			}
		}
	}

	private void PlayEnableAudio()
	{
		if (!string.IsNullOrEmpty(enableAudioKey) && enableAudioType != UIAudioType.None)
		{
			m_playingId = AudioManager.Instance.PostVFXEvent(enableAudioKey);
		}
	}

	private void PlayDisableAudio()
	{
		if (!string.IsNullOrEmpty(disableAudioKey) && disableAudioType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(disableAudioKey);
		}
	}

	private void PlayClickAudio()
	{
		if (isDisable && disableClickAudio)
		{
			if (!string.IsNullOrEmpty(disableClickAudioKey) && disableClickAudioType != UIAudioType.None)
			{
				AudioManager.Instance.PostVFXEvent(disableClickAudioKey);
			}
		}
		else if (!string.IsNullOrEmpty(clickAudioKey) && clickAudioType != ButtonAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(clickAudioKey);
		}
	}

	private void PlayPressAudio()
	{
		if (!string.IsNullOrEmpty(pressAudioKey) && pressAudioType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(pressAudioKey);
		}
	}

	private void PlayDragBeginAudio(BaseEventData arg0)
	{
		if (beginDragAudio && !string.IsNullOrEmpty(beginDragAudioKey) && beginDragAudioType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(beginDragAudioKey);
		}
	}

	private void PlayDragEndAudio(BaseEventData arg0)
	{
		if (endDragAudio && !string.IsNullOrEmpty(endDragAudioKey) && endDragAudioType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(endDragAudioKey);
		}
	}

	private void PlayDragEnter(GameObject arg0)
	{
		if (!string.IsNullOrEmpty(dragEnterAudioKey) && dragEnterType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(dragEnterAudioKey);
		}
	}

	private void PlayScrollAudio(Vector2 arg0)
	{
		float num = (isVertical ? arg0.y : arg0.x);
		if (!(System.Math.Abs(num - scrollValue) < scrollInterval))
		{
			scrollValue = num;
			if (!string.IsNullOrEmpty(dragAudioKey) && dragAudioType != UIAudioType.None)
			{
				AudioManager.Instance.PostVFXEvent(dragAudioKey);
			}
		}
	}

	private void PlayToggleAudio(bool isOn)
	{
		if (isOn)
		{
			if (!string.IsNullOrEmpty(toggleOnAudioKey) && toggleOnAudioType != UIAudioType.None)
			{
				AudioManager.Instance.PostVFXEvent(toggleOnAudioKey);
			}
		}
		else if (toggleOffAudio && !string.IsNullOrEmpty(toggleOffAudioKey) && toggleOffAudioType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(toggleOffAudioKey);
		}
	}

	public void PlayDropClick(bool isShow)
	{
		if (isShow)
		{
			if (dropDownAudio && !string.IsNullOrEmpty(dropDownAudioKey) && dropDownAudioType != UIAudioType.None)
			{
				AudioManager.Instance.PostVFXEvent(dropDownAudioKey);
			}
		}
		else if (dropUpAudio && !string.IsNullOrEmpty(dropUpAudioKey) && dropUpAudioType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(dropUpAudioKey);
		}
	}

	public void SetClickAudioKey(string key, bool enable = true)
	{
		clickAudioType = ButtonAudioType.Other;
		clickAudioKey = key;
		clickAudio = enable;
	}

	public void SetButtonDisable(bool disable = true)
	{
		isDisable = disable;
	}

	public void PlayScrollItemAudio()
	{
		if (!string.IsNullOrEmpty(scrollItemAudioKey) && scrollItemType != UIAudioType.None)
		{
			AudioManager.Instance.PostVFXEvent(scrollItemAudioKey);
		}
	}
}
