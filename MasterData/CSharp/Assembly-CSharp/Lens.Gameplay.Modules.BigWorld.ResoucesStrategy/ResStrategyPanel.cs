using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyPanel : MonoBehaviour
{
	[Header("UI References")]
	public Transform GroupContainer;

	public GameObject GroupPrefab;

	public Button RefreshButton;

	private Dictionary<ResModule, ResStrategyGroup> groups = new Dictionary<ResModule, ResStrategyGroup>();

	private void Start()
	{
		if (RefreshButton != null)
		{
			RefreshButton.onClick.AddListener(RefreshAll);
		}
	}

	public void Initialize()
	{
		if (GroupContainer == null)
		{
			Debug.LogError("ResStrategyPanel: GroupContainer is null!");
			return;
		}
		if (GroupPrefab == null)
		{
			Debug.LogError("ResStrategyPanel: GroupPrefab is null!");
			return;
		}
		ClearGroups();
		ResModule[] allModuleTypes = ResStrategyMgr.GetAllModuleTypes();
		foreach (ResModule resModule in allModuleTypes)
		{
			ResStrategyModule module = ResStrategyMgr.GetModule(resModule);
			if (module != null && module.m_Propertires != null && module.m_Propertires.Count != 0)
			{
				CreateGroup(resModule, module);
			}
		}
	}

	private void CreateGroup(ResModule moduleType, ResStrategyModule module)
	{
		if (!(GroupContainer == null) && !(GroupPrefab == null))
		{
			GameObject gameObject = Object.Instantiate(GroupPrefab, GroupContainer);
			ResStrategyGroup component = gameObject.GetComponent<ResStrategyGroup>();
			if (component == null)
			{
				Debug.LogError($"ResStrategyPanel: GroupPrefab must have ResStrategyGroup component! Module: {moduleType}");
				Object.DestroyImmediate(gameObject);
			}
			else
			{
				component.Initialize(moduleType, module);
				groups.set_Item(moduleType, component);
			}
		}
	}

	public void RefreshAll()
	{
		foreach (KeyValuePair<ResModule, ResStrategyGroup> group in groups)
		{
			if (group.Value != null)
			{
				group.Value.Refresh();
			}
		}
	}

	private void ClearGroups()
	{
		foreach (KeyValuePair<ResModule, ResStrategyGroup> group in groups)
		{
			if (group.Value != null)
			{
				Object.DestroyImmediate(group.Value.gameObject);
			}
		}
		groups.Clear();
	}

	private void OnDestroy()
	{
		ClearGroups();
	}
}
