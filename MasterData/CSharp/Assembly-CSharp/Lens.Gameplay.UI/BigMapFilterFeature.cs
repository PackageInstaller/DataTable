using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.MapManager;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Map;
using Lens.Gameplay.UI.Module;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

internal sealed class BigMapFilterFeature
{
	private const string FILTER_BTN_ACTIVE = "filterBtnActive";

	private const string GO_BTN_TASK = "go_btnTask";

	private const string FILTER_BTN_ACTIVE_SW = "filterBtnActive_sw";

	private const string MODULE_MAP_FILTER_ROOT_NAME = "moduleMapFilterRootName";

	private const string MODULE_MAP_FILTER_MODULE = "moduleMapFilterRoot";

	private const string GO_BEN_TASK_SW = "go_benTask_sw";

	private const string ON_CLICK_FILTER = "onClick_filter";

	private const string ON_CLICK_FILTER_SW = "onClick_filter_sw";

	private const string MODULE_MAP_FILTER = "moduleMapFilter";

	private const string FilterRightPanelOpenSfx = "Play_SFX_System_UI_General_RightPanel_Open";

	private const string FilterRightPanelCloseSfx = "Play_SFX_System_UI_General_RightPanel_Close";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private GameObjectBinderWrapBool m_FilterBtnActive;

	private GameObjectBinderWrapBool m_GoBtnTask;

	private GameObjectBinderWrapBool m_FilterBtnActiveSw;

	private LDynamicModule m_ModuleMapFilterRootName;

	private LDynamicModule m_ModuleMapFilterModule;

	private GameObjectBinderWrapBool m_GoBenTaskSw;

	private LButtonBinderWrap<UnityAction> m_OnClickFilter;

	private LButtonBinderWrap<UnityAction> m_OnClickFilterSw;

	private GameObjectBinderWrapBool m_ModuleMapFilter;

	private bool m_FilterModuleIsRegister;

	public bool isModuleOpened;

	public BigMapFilterFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_FilterBtnActive = m_Context.CreateGameObjectBinderWrapBool("filterBtnActive");
		m_GoBtnTask = m_Context.CreateGameObjectBinderWrapBool("go_btnTask");
		m_FilterBtnActiveSw = m_Context.CreateGameObjectBinderWrapBool("filterBtnActive_sw");
		m_ModuleMapFilterRootName = m_Context.GetDynamicModule("moduleMapFilterRootName");
		m_ModuleMapFilterModule = m_Context.GetDynamicModule("moduleMapFilterRoot");
		m_GoBenTaskSw = m_Context.CreateGameObjectBinderWrapBool("go_benTask_sw");
		m_OnClickFilter = m_Context.CreateLButtonBinderWrap("onClick_filter");
		m_OnClickFilterSw = m_Context.CreateLButtonBinderWrap("onClick_filter_sw");
		m_ModuleMapFilter = m_Context.CreateGameObjectBinderWrapBool("moduleMapFilter");
	}

	public void BindActions()
	{
		m_OnClickFilter.Add = OpenFilterModule;
		m_OnClickFilterSw.Add = OpenFilterModule;
	}

	public void SetFilterButtonActive(bool active)
	{
		m_FilterBtnActive.Value = active;
		m_FilterBtnActiveSw.Value = active;
	}

	private void OpenFilterModule()
	{
		m_ModuleMapFilterModule.RegisterModule(m_Context.Owner, "ModuleMapFilter", "UI/Pages/map/bigMap/moduleMapFilter", ELPrefabLoadType.ForceSync, (ModuleMapFilter module) =>
		{
			module.ShowFilterPage(m_Context.MapData);
			m_FilterModuleIsRegister = true;
			isModuleOpened = true;
			m_Context.Owner.RefreshGamepadInputActionBinding();
			m_Context.Owner.RefreshBottomInfo();
		});
		AudioManager.Play("Play_SFX_System_UI_General_RightPanel_Open");
	}

	public bool IsFilterModuleOn()
	{
		if (!m_FilterModuleIsRegister)
		{
			return false;
		}
		LDynamicModule.Module currentModule = m_ModuleMapFilterModule.GetCurrentModule();
		if (currentModule.go != null)
		{
			return currentModule.go.activeSelf;
		}
		return false;
	}

	public void HideFilterModule()
	{
		(m_ModuleMapFilterModule.GetCurrentUIModule() as ModuleMapFilter)?.HideFilterPage();
		AudioManager.Play("Play_SFX_System_UI_General_RightPanel_Close");
		isModuleOpened = false;
		m_Context.Owner.RefreshGamepadInputActionBinding();
		m_Context.Owner.RefreshBottomInfo();
	}

	public void RefreshMarksByFilter(Dictionary<float, bool> filters)
	{
		if (m_Context.MapData == null || filters == null)
		{
			return;
		}
		foreach (KeyValuePair<float, bool> filter in filters)
		{
			mapSievingType type = (mapSievingType)filter.Key;
			mapSievingType filterRealType = m_Context.GetFilterRealType(type);
			m_Context.MapData.SetFilter(MapBuilderData.GetFilterStorageKey(filter.Key), filter.Value);
			List<MapNodeBase> nodeList = m_Context.GetNodeList(filterRealType);
			if (nodeList == null)
			{
				continue;
			}
			foreach (MapNodeBase item in nodeList)
			{
				if (item.trans != null && item.type == (int)filter.Key)
				{
					item.RefreshState(m_Context.MapData);
				}
			}
		}
		m_Context.RefreshOverlapMarkIconSuppression();
		if (m_Context.MapPointModule != null)
		{
			m_Context.MapPointModule.RefreshSelfMarkState(m_Context.MapData.GetFilter(), isReverse: true);
		}
	}

	public void OnRefreshWorldMarkFilter(object data)
	{
		if (data == null)
		{
			return;
		}
		try
		{
			if (!(data is LuaTable luaTable))
			{
				return;
			}
			LuaTable luaTable2 = luaTable.Get<LuaTable>("targetParam");
			if (luaTable2 == null)
			{
				return;
			}
			int type = luaTable2.Get<int>(1);
			int num = luaTable2.Get<int>(2);
			List<MapNodeBase> nodeList = m_Context.GetNodeList((mapSievingType)type);
			if (nodeList == null)
			{
				return;
			}
			foreach (MapNodeBase item in nodeList)
			{
				if (item.id == num)
				{
					m_Context.TriggerMapNode(item);
					break;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[OnRefreshWorldMarkFilter] 处理失败: " + ex.Message);
		}
	}

	public bool CheckIsCurrentCellChecked()
	{
		if (!(m_ModuleMapFilterModule.GetCurrentUIModule() is ModuleMapFilter moduleMapFilter))
		{
			return false;
		}
		return moduleMapFilter.CheckIsCurrentCellChecked();
	}
}
