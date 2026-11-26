using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_DropDown : ModuleSetItemBase
{
	protected const string TYPE8_TEXT = "type8Text";

	protected const string TYPE8_TEXT_CANVAS_ORDER = "type8TextCanvasOrder";

	protected const string DROPDOWN_CANVAS_ORDER = "dropdownCanvasOrder";

	protected const string NONE_CANVAS_ORDER = "noneCanvasOrder";

	protected const string GRID_DROP_CANVAS_ORDER = "grid_dropCanvasOrder";

	protected const string DROPDOWN_TOGGLE = "dropdownToggle";

	protected const string DROPDOWN = "dropdown";

	protected const string CELL_CHOICE_ITEM_LIST = "cellChoiceItemList";

	protected const string ON_CLICK_TYPE8_BTN = "onClick_type8Btn";

	protected LTextMeshProUGUIBinderWrap<string> m_type8Text;

	protected CanvasBinderWrapInt m_type8TextCanvasOrder;

	protected CanvasBinderWrapInt m_dropdownCanvasOrder;

	protected CanvasBinderWrapInt m_noneCanvasOrder;

	protected CanvasBinderWrapInt m_gridDropCanvasOrder;

	protected LToggleBinderWrapBool m_dropdownToggle;

	protected GameObjectBinderWrapBool m_dropdown;

	protected LGridViewBinderModuleWrap<CellSetListItem> m_cellChoiceItemList;

	protected LButtonBinderWrap<UnityAction> m_onClickType8Btn;

	protected const string DROP_VIEW_PORT = "dropViewPort";

	protected const string DROP_RECT = "dropRect";

	protected const string GRID_DROP = "grid_drop";

	protected const string TYPE8_TEXT_CANVAS = "type8TextCanvas";

	protected const string NONE_CANVAS = "noneCanvas";

	protected const string TXT_TEXT = "text";

	protected RectTransform m_dropViewPort;

	protected RectTransform m_dropRect;

	protected RectTransform m_gridDrop;

	protected Canvas m_type8TextCanvas;

	protected Canvas m_noneCanvas;

	protected LTextMeshProUGUI m_text;

	private SettingItemOptionInt settingItemOptionInt;

	private List<SettingUIOption> optionList = new List<SettingUIOption>();

	private bool m_isOnDropdownContent;

	private const string NAV_AREA_DROPDOWN = "Drop";

	public override void BindComponent()
	{
		base.BindComponent();
		m_dropViewPort = bind.GetComponent<RectTransform>("dropViewPort");
		m_dropRect = bind.GetComponent<RectTransform>("dropRect");
		m_gridDrop = bind.GetComponent<RectTransform>("grid_drop");
		m_type8TextCanvas = bind.GetComponent<Canvas>("type8TextCanvas");
		m_noneCanvas = bind.GetComponent<Canvas>("noneCanvas");
		m_text = bind.GetComponent<LTextMeshProUGUI>("text");
		m_type8Text = new LTextMeshProUGUIBinderWrap<string>("type8Text", bind);
		m_type8TextCanvasOrder = new CanvasBinderWrapInt("type8TextCanvasOrder", bind);
		m_dropdownCanvasOrder = new CanvasBinderWrapInt("dropdownCanvasOrder", bind);
		m_noneCanvasOrder = new CanvasBinderWrapInt("noneCanvasOrder", bind);
		m_gridDropCanvasOrder = new CanvasBinderWrapInt("grid_dropCanvasOrder", bind);
		m_dropdownToggle = new LToggleBinderWrapBool("dropdownToggle", bind);
		m_dropdown = new GameObjectBinderWrapBool("dropdown", bind);
		m_cellChoiceItemList = new LGridViewBinderModuleWrap<CellSetListItem>("cellChoiceItemList", bind, this);
		m_onClickType8Btn = new LButtonBinderWrap<UnityAction>("onClick_type8Btn", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellChoiceItemList.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_cellChoiceItemList.SetOnAddAction((GameObject go, int index, bool b, CellSetListItem item) =>
		{
			if (index >= 0 && index < optionList.Count)
			{
				int valueOrTemp = settingItemOptionInt.GetValueOrTemp();
				item.InitData(optionList.get_Item(index), valueOrTemp, OnClickCallback, index == optionList.Count - 1);
			}
		});
		m_onClickType8Btn.Add = OnClickDropDown;
	}

	public override void OnClose()
	{
		SetEscCheckEnable(isEnabled: false);
		ShowDropDown(isShow: false);
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.CloseDropDown, OnClickClose);
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.CloseDropDown);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void OnClickClose(ESetItemEvent e, VarList v)
	{
		SetEscCheckEnable(isEnabled: false, isDeferred: true);
		ShowDropDown(isShow: false);
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.CloseDropDown, OnClickClose);
	}

	private void OnClickDropDown()
	{
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.OpenDropDown);
		EventAdapter<ESetItemEvent>.GetInstance().RegisterEvent(ESetItemEvent.CloseDropDown, OnClickClose);
		ShowDropDown(isShow: true);
		RefreshShow();
		m_isOnDropdownContent = true;
		UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_dropRect.gameObject, isActive: true);
		SetEscCheckEnable(isEnabled: true);
	}

	private void ShowDropDown(bool isShow)
	{
		bool flag = m_dropdownToggle.Value != isShow;
		m_dropdownToggle.Value = isShow;
		if (m_noneCanvas != null)
		{
			m_noneCanvas.overrideSorting = isShow;
		}
		if (m_type8TextCanvas != null)
		{
			m_type8TextCanvas.overrideSorting = isShow;
		}
		if (flag && !isShow)
		{
			m_isOnDropdownContent = isShow;
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_dropRect.gameObject, isShow);
		}
		if ((bool)m_text)
		{
			m_text.maskable = !isShow;
			m_text.RecalculateMasking();
			m_text.RecalculateClipping();
		}
		if (flag)
		{
			AudioManager.Play("Play_SFX_System_UI_General_Drop_" + (isShow ? "Open" : "Close"));
		}
	}

	private void OnClickCallback(int index)
	{
		SetEscCheckEnable(isEnabled: false);
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.CloseDropDown);
		ShowDropDown(isShow: false);
		settingItemOptionInt.SetValueByUI(index);
		RefreshShow();
	}

	public override void InitShow()
	{
		ShowDropDown(isShow: false);
		if (settingItem is SettingItemOptionInt settingItemOptionInt)
		{
			this.settingItemOptionInt = settingItemOptionInt;
			m_dropdownCanvasOrder.Value = 50;
			m_noneCanvasOrder.Value = 50;
			m_type8TextCanvasOrder.Value = 51;
			m_gridDropCanvasOrder.Value = 51;
			m_dropdown.Value = true;
		}
		else
		{
			Debug.LogError($"数据类型错误{configId}");
		}
	}

	public override void RefreshShow()
	{
		if (settingItemOptionInt == null)
		{
			return;
		}
		optionList = settingItemOptionInt.GetOptions();
		m_cellChoiceItemList.Count = optionList.Count;
		int cur = settingItemOptionInt.GetValueOrTemp();
		SettingUIOption settingUIOption = optionList.Find((SettingUIOption x) => x.index == cur);
		string value = ((settingUIOption.lang != null) ? settingUIOption.lang.value : settingUIOption.name);
		m_type8Text.Value = value;
		int num = Math.Min(optionList.Count, 5);
		m_dropRect?.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (num + 1) * 71 + 5);
		m_dropViewPort?.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num * 71 - 10);
		m_gridDrop?.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num * 71 + 5);
		foreach (KeyValuePair<GameObject, CellSetListItem> cell in m_cellChoiceItemList.GetCells())
		{
			cell.Value?.SetSelect(cur);
		}
	}

	public override bool IsGamepadSelectable()
	{
		return true;
	}

	public override void OnGamepadClick()
	{
		base.OnGamepadClick();
		OnClickDropDown();
	}

	public override void OnGamepadDeselected()
	{
		if (!m_isOnDropdownContent)
		{
			base.OnGamepadDeselected();
		}
	}

	private void SetEscCheckEnable(bool isEnabled, bool isDeferred = false)
	{
		if (!m_navigationBinding || m_navigationBinding.FindAreaByName("Drop") == null)
		{
			return;
		}
		if (WorldProxy.IsInitDone() && WorldProxy.GetInstance().AllModuleInited)
		{
			if (isEnabled)
			{
				m_navigationBinding.OnNavAreaChangeDelegate += OnNavAreaChange;
			}
			else
			{
				m_navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChange;
			}
			return;
		}
		string areaName = UIPageAreaStateMachine.BuildModuleRuntimeAreaName("ModuleSetItemBase", "Drop", isTempModuleArea: true);
		if (isEnabled)
		{
			UIPageAreaStateMachine.instance.AddKeyListener(GetParentPageName(), areaName, EInputKeyType.EBack, OnGamepadBack);
		}
		else if (isDeferred)
		{
			UIPageAreaStateMachine.instance.RemoveKeyListenerDeferred(GetParentPageName(), areaName, EInputKeyType.EBack, OnGamepadBack);
		}
		else
		{
			UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), areaName, EInputKeyType.EBack, OnGamepadBack);
		}
	}

	private void OnNavAreaChange(string newAreaName)
	{
		if (!string.Equals(newAreaName, "Drop", StringComparison.OrdinalIgnoreCase))
		{
			OnClickClose(ESetItemEvent.CloseDropDown, null);
		}
	}

	private void OnGamepadBack(bool isPress)
	{
		OnClickClose(ESetItemEvent.CloseDropDown, null);
	}
}
