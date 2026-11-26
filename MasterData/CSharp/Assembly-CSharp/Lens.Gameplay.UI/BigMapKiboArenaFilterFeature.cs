using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.MapManager;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Module;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

internal sealed class BigMapKiboArenaFilterFeature
{
	private const string MODULE_MAP_KIBO_ARENA_FILTER_ROOT_NAME = "moduleMapKiboArenaFilterRootName";

	private const string MODULE_MAP_KIBO_ARENA_FILTER_MODULE = "moduleMapKiboArenaFilterRoot";

	private const string ON_CLICK_KIBO_ARENA_FILTER = "onClick_KiboArena";

	private readonly PageBigMap.BigMapFeatureContext m_Context;

	private LDynamicModule m_ModuleMapKiboArenaFilterRootName;

	private LDynamicModule m_ModuleMapKiboArenaFilterModule;

	private LButtonBinderWrap<UnityAction> m_OnClickKiboArenaFilter;

	private bool m_KiboArenaFilterModuleIsRegister;

	public BigMapKiboArenaFilterFeature(PageBigMap.BigMapFeatureContext context)
	{
		m_Context = context;
	}

	public void BindComponents()
	{
		m_ModuleMapKiboArenaFilterRootName = m_Context.GetDynamicModule("moduleMapKiboArenaFilterRootName");
		m_ModuleMapKiboArenaFilterModule = m_Context.GetDynamicModule("moduleMapKiboArenaFilterRoot");
		m_OnClickKiboArenaFilter = m_Context.CreateLButtonBinderWrap("onClick_KiboArena");
	}

	public void BindActions()
	{
		m_OnClickKiboArenaFilter.Add = OpenKiboArenaFilterModule;
	}

	private void OpenKiboArenaFilterModule()
	{
		m_ModuleMapKiboArenaFilterModule.RegisterModule(m_Context.Owner, "ModuleMapKiboArenaFilter", "UI/Pages/map/bigMap/moduleMapKiboArenaFilter", ELPrefabLoadType.ForceSync, (ModuleMapKiboArenaFilter module) =>
		{
			module.ShowKiboArenaFilterPage(m_Context.MapData);
			m_KiboArenaFilterModuleIsRegister = true;
		});
		AudioManager.Play("Play_SFX_System_UI_General_LeftPanel_Open");
	}

	public void OpenKiboArenaFilterModuleByDuelId(int duelId, bool switchArea = false)
	{
		m_ModuleMapKiboArenaFilterModule.RegisterModule(m_Context.Owner, "ModuleMapKiboArenaFilter", "UI/Pages/map/bigMap/moduleMapKiboArenaFilter", ELPrefabLoadType.ForceSync, (ModuleMapKiboArenaFilter module) =>
		{
			module.ShowKiboArenaFilterPageByDuelId(m_Context.MapData, duelId, switchArea);
			m_KiboArenaFilterModuleIsRegister = true;
		});
		AudioManager.Play("Play_SFX_System_UI_General_LeftPanel_Open");
	}

	public bool IsKiboArenaFilterModuleOn()
	{
		if (!m_KiboArenaFilterModuleIsRegister)
		{
			return false;
		}
		LDynamicModule.Module currentModule = m_ModuleMapKiboArenaFilterModule.GetCurrentModule();
		if (currentModule.go != null)
		{
			return currentModule.go.activeSelf;
		}
		return false;
	}

	public ModuleMapKiboArenaFilter GetFilterModule()
	{
		if (!m_KiboArenaFilterModuleIsRegister)
		{
			return null;
		}
		return m_ModuleMapKiboArenaFilterModule.GetCurrentUIModule() as ModuleMapKiboArenaFilter;
	}

	public void HideKiboArenaFilterModule()
	{
		(m_ModuleMapKiboArenaFilterModule.GetCurrentUIModule() as ModuleMapKiboArenaFilter)?.HideKiboArenaFilterPage();
		AudioManager.Play("Play_SFX_System_UI_General_LeftPanel_Open");
	}

	public void RefreshKiboArenaMarksByFilter()
	{
		if (m_Context.MapData != null)
		{
			(m_ModuleMapKiboArenaFilterModule.GetCurrentUIModule() as ModuleMapKiboArenaFilter)?.ShowKiboArenaFilterPage(m_Context.MapData);
		}
	}

	public void RefresKiboArenaMarksItem()
	{
		if (m_Context.MapData == null)
		{
			return;
		}
		int curArenaLevel = (m_ModuleMapKiboArenaFilterModule.GetCurrentUIModule() as ModuleMapKiboArenaFilter).curArenaLevel;
		List<MapNodeBase> nodeList = m_Context.GetNodeList(mapSievingType.kiboduelGroup);
		if (nodeList != null)
		{
			foreach (MapNodeBase item in nodeList)
			{
				if (item is MapKiboDuelGroupNode mapKiboDuelGroupNode)
				{
					bool flag = mapKiboDuelGroupNode.CheckShowByAreaLevel(m_Context.MapData, curArenaLevel);
					mapKiboDuelGroupNode.SetShow(flag);
					if (flag)
					{
						mapKiboDuelGroupNode.RefreshPosByMapData(m_Context.MapData);
					}
				}
			}
		}
		m_Context.RefreshOverlapMarkIconSuppression();
	}

	public void TriggerKiboDuelNodeClick(int Id, int duelId, bool click = true)
	{
		List<MapNodeBase> nodeList = m_Context.GetNodeList(mapSievingType.kiboduelGroup);
		if (nodeList == null || nodeList.Count == 0)
		{
			return;
		}
		MapKiboDuelGroupNode mapKiboDuelGroupNode = null;
		foreach (MapNodeBase item in nodeList)
		{
			if (item is MapKiboDuelGroupNode mapKiboDuelGroupNode2 && mapKiboDuelGroupNode2.param == Id && mapKiboDuelGroupNode2.isSelectByKiboDuel)
			{
				mapKiboDuelGroupNode = mapKiboDuelGroupNode2;
				mapKiboDuelGroupNode.selectedDuelId = duelId;
				break;
			}
		}
		if (mapKiboDuelGroupNode != null)
		{
			if (click)
			{
				m_Context.CheckSurroundingNodes(mapKiboDuelGroupNode, fromClick: true);
				return;
			}
			m_Context.FocusAreaCenter(new float[3]
			{
				mapKiboDuelGroupNode.configPos.x,
				mapKiboDuelGroupNode.configPos.y,
				mapKiboDuelGroupNode.configPos.z
			});
			m_Context.ClearStaticNodeChoose();
			GetFilterModule()?.ClearNpcSelection();
		}
	}
}
