using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI.HomeCropEditor;

public class ModuleCropFieldBar : UIModule
{
	private static Dictionary<int, EInputKeyType> m_cellIndex2EInputKeyType = new Dictionary<int, EInputKeyType>
	{
		[0] = EInputKeyType.EMainNumber1,
		[1] = EInputKeyType.EMainNumber2
	};

	private RectTransform m_mobileFarmlandEffectHintNode;

	private RectTransform m_mobileFarmlandEffectHintNodeForGamepad;

	private LTableView m_cellCropFieldBarTableView;

	private TableComponent<CellCropFieldBar> m_cellCropFieldBarTableComponent;

	private ModuleHintTip m_moduleHintTip;

	private Action<uint> m_clickCellCropFieldBarCallback;

	private bool m_hasInitShortcut;

	private int m_selectedCellIndex;

	private bool m_isShortCutShowFarmlandEffectTip;

	private Dictionary<int, InputManager.KeyCallback> m_cellIndex2ShortcutKeyCallback = new Dictionary<int, InputManager.KeyCallback>();

	private void InitBind()
	{
		m_mobileFarmlandEffectHintNode = bind.GetComponent<RectTransform>("mobileFarmlandEffectHintNode");
		m_mobileFarmlandEffectHintNode.ActiveTrans(AppConfigManager.IsMobilePlatformForUI);
		m_mobileFarmlandEffectHintNodeForGamepad = bind.GetComponent<RectTransform>("mobileFarmlandEffectHintNodeForGamepad");
		m_cellCropFieldBarTableView = bind.GetComponent<LTableView>("cellCropFieldBarTableView");
		m_cellCropFieldBarTableView.cellOnUseDelegate = OnAddCellCropFieldBar;
		m_cellCropFieldBarTableComponent = AddComponent<TableComponent<CellCropFieldBar>>();
		m_moduleHintTip = AddModuleMulti<ModuleHintTip, GameObject>(this, bind.GetComponent<UIBinding>("moduleHintTip").gameObject);
		m_moduleHintTip.SetModuleVisibility(isVisible: false);
	}

	private void DisposeBind()
	{
		m_mobileFarmlandEffectHintNode = null;
		m_mobileFarmlandEffectHintNodeForGamepad = null;
		m_cellCropFieldBarTableView = null;
		m_cellCropFieldBarTableComponent = null;
		m_moduleHintTip = null;
	}

	private void InitFields()
	{
		m_clickCellCropFieldBarCallback = null;
		m_hasInitShortcut = false;
		m_selectedCellIndex = 0;
		m_isShortCutShowFarmlandEffectTip = false;
	}

	private void DisposeFields()
	{
		m_clickCellCropFieldBarCallback = null;
		m_hasInitShortcut = false;
		m_selectedCellIndex = -1;
		m_isShortCutShowFarmlandEffectTip = false;
	}

	public void SetClickCellCropFieldBarCallback(Action<uint> callback)
	{
		m_clickCellCropFieldBarCallback = callback;
	}

	private void InitEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.RegisterEvent(EHomeStoreEvent.HomeLevelBaseSync, OnHomeLevelBaseSync);
	}

	private void DisposeEvents()
	{
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnHomeBuildSync);
		EventAdapter<EHomeStoreEvent>.instance.UnregisterEvent(EHomeStoreEvent.HomeLevelBaseSync, OnHomeLevelBaseSync);
	}

	public override void Created()
	{
		InitBind();
		InitFields();
		InitEvents();
		InitCellCropFieldBarTableView();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void Destroy()
	{
		ClearShortcutFlags();
		base.Destroy();
		DisposeBind();
		DisposeFields();
		DisposeEvents();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnPreOpen()
	{
		UpdateFarmlandEffectHintNode();
	}

	public override void OnClose()
	{
		DisposeShortcutKey();
	}

	private void InitShortcutKey()
	{
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			InputManager.AddKeyListener(EInputKeyType.EItemBarPrevItem, OnEventPrevItem);
			InputManager.AddKeyListener(EInputKeyType.EItemBarNextItem, OnEventNextItem);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEditorFarmlandEffectTip, OnEventKeyCodeY);
			return;
		}
		m_cellIndex2ShortcutKeyCallback.Clear();
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			CellCropFieldBar cellCropFieldBar = item;
			int cellIndex = cellCropFieldBar.GetCellIndex();
			EInputKeyType type = m_cellIndex2EInputKeyType.get_Item(cellIndex);
			m_cellIndex2ShortcutKeyCallback.set_Item(cellIndex, (InputManager.KeyCallback)((bool isPress) =>
			{
				if (isPress)
				{
					OnClickCellCropFieldBar(cellIndex);
				}
			}));
			InputManager.AddKeyListener(type, m_cellIndex2ShortcutKeyCallback.get_Item(cellIndex));
			int num = cellIndex + 1;
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, $"MainNumber{num}", 5, cellCropFieldBar.gameObject.GetComponent<RectTransform>(), new Vector3(0f, -115f, 0f), LuaCallMode.Self);
		}
		InputManager.AddKeyListener(EInputKeyType.EItemBarPrevItem, OnEventPrevItem);
		InputManager.AddKeyListener(EInputKeyType.EItemBarNextItem, OnEventNextItem);
		ShortcutGuidePcManager.ShowSingleShortcut(41, isAdd: true, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(42, isAdd: true, isGray: false);
		ShortcutGuidePcManager.SetShortcutActive(41, !m_isShortCutShowFarmlandEffectTip);
		ShortcutGuidePcManager.SetShortcutActive(42, m_isShortCutShowFarmlandEffectTip);
		InputManager.AddLeftInsertKeyListener(EInputKeyType.EHomeEditorFarmlandEffectTip, OnEventKeyCodeY);
	}

	private void DisposeShortcutKey()
	{
		ClearShortcutFlags();
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			InputManager.RemoveKeyListener(EInputKeyType.EItemBarPrevItem, OnEventPrevItem);
			InputManager.RemoveKeyListener(EInputKeyType.EItemBarNextItem, OnEventNextItem);
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEditorFarmlandEffectTip, OnEventKeyCodeY);
			return;
		}
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			int cellIndex = item.GetCellIndex();
			InputManager.RemoveKeyListener(m_cellIndex2EInputKeyType.get_Item(cellIndex), m_cellIndex2ShortcutKeyCallback.get_Item(cellIndex));
		}
		m_cellIndex2ShortcutKeyCallback.Clear();
		InputManager.RemoveKeyListener(EInputKeyType.EItemBarPrevItem, OnEventPrevItem);
		InputManager.RemoveKeyListener(EInputKeyType.EItemBarNextItem, OnEventNextItem);
		ShortcutGuidePcManager.ShowSingleShortcut(41, isAdd: false, isGray: false);
		ShortcutGuidePcManager.ShowSingleShortcut(42, isAdd: false, isGray: false);
		InputManager.RemoveLeftInsertKeyListener(EInputKeyType.EHomeEditorFarmlandEffectTip, OnEventKeyCodeY);
	}

	private void ClearShortcutFlags()
	{
		LuaTable shortCutManager = LuaShitManager.ShortCutManager;
		if (shortCutManager != null)
		{
			shortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		}
	}

	private void InitCellCropFieldBarTableView()
	{
		m_cellCropFieldBarTableView.totalCount = 2;
		m_cellCropFieldBarTableView.ReloadData();
	}

	private void OnAddCellCropFieldBar(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		uint buildId = ((id == 0) ? HomeConst.HomeBuildIdOfDryFarmLand : HomeConst.HomeBuildIdOfFertileFarmLand);
		GameObject go = cell.gameObject;
		CellCropFieldBar cellCropFieldBar = m_cellCropFieldBarTableComponent.Spawn(go, id);
		cellCropFieldBar.SetData(id, buildId, OnClickCellCropFieldBar, OnLongPressCellCropFieldBar);
		cellCropFieldBar.RefreshView();
		if (id == 1)
		{
			OnFinishInitCellCropFieldBarTableView();
		}
	}

	private void OnFinishInitCellCropFieldBarTableView()
	{
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			item.RefreshSelect(item.GetCellIndex() == 0);
		}
		InitShortcutKey();
	}

	private void OnHomeBuildSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			item.RefreshNum();
		}
	}

	private void OnHomeLevelBaseSync(EHomeStoreEvent eHomeStoreEvent, VarList varList)
	{
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			item.RefreshNum();
		}
	}

	public void OnClickCellCropFieldBar(int cellIndex)
	{
		m_selectedCellIndex = cellIndex;
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			item.RefreshSelect(item.GetCellIndex() == cellIndex);
		}
		if (m_isShortCutShowFarmlandEffectTip)
		{
			RefreshModuleHintTip();
		}
		uint obj = ((cellIndex == 0) ? HomeConst.HomeBuildIdOfDryFarmLand : HomeConst.HomeBuildIdOfFertileFarmLand);
		m_clickCellCropFieldBarCallback?.Invoke(obj);
	}

	public void OnLongPressCellCropFieldBar(int cellIndex)
	{
		if (!AppConfigManager.IsMobilePlatformForUI || (m_selectedCellIndex == cellIndex && m_moduleHintTip.GetModuleVisibility()))
		{
			return;
		}
		m_selectedCellIndex = cellIndex;
		foreach (CellCropFieldBar item in m_cellCropFieldBarTableComponent)
		{
			item.RefreshSelect(item.GetCellIndex() == cellIndex);
		}
		RefreshModuleHintTip();
		m_moduleHintTip.SetModuleVisibility(isVisible: true);
	}

	public void OnEventKeyCodeY(bool isPress)
	{
		if (isPress)
		{
			m_isShortCutShowFarmlandEffectTip = !m_isShortCutShowFarmlandEffectTip;
			ShortcutGuidePcManager.SetShortcutActive(41, !m_isShortCutShowFarmlandEffectTip);
			ShortcutGuidePcManager.SetShortcutActive(42, m_isShortCutShowFarmlandEffectTip);
			if (m_isShortCutShowFarmlandEffectTip)
			{
				RefreshModuleHintTip();
			}
			m_moduleHintTip.SetModuleVisibility(m_isShortCutShowFarmlandEffectTip);
		}
	}

	private void RefreshModuleHintTip()
	{
		RectTransform component = m_cellCropFieldBarTableComponent.GetCellByIndex(m_selectedCellIndex).gameObject.GetComponent<RectTransform>();
		m_moduleHintTip.SetData(new ModuleHintTip.SetDataOptions
		{
			targetUIRectTrans = component,
			localPosOffSet = new Vector2(0f, component.sizeDelta.y / 2f),
			topInfoString = TDWordsTable.Get((m_selectedCellIndex == 0) ? "home_landname_dryland" : "home_landname_fertileland"),
			contentString = TDWordsTable.Get((m_selectedCellIndex == 0) ? "home_landdescription_dryland" : "home_landdescription_fertileland")
		});
		m_moduleHintTip.RefreshView();
	}

	public void OnEventPrevItem(bool isPress)
	{
		int count = m_cellCropFieldBarTableComponent.GetCells().Count;
		if (count > 0)
		{
			OnClickCellCropFieldBar((m_selectedCellIndex + count - 1) % count);
		}
	}

	public void OnEventNextItem(bool isPress)
	{
		int count = m_cellCropFieldBarTableComponent.GetCells().Count;
		if (count > 0)
		{
			OnClickCellCropFieldBar((m_selectedCellIndex + 1) % count);
		}
	}

	private void UpdateFarmlandEffectHintNode()
	{
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_mobileFarmlandEffectHintNodeForGamepad.ActiveTrans(InputManager.IsEnableGamePad);
			m_mobileFarmlandEffectHintNode.ActiveTrans(!InputManager.IsEnableGamePad);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		UpdateFarmlandEffectHintNode();
	}
}
