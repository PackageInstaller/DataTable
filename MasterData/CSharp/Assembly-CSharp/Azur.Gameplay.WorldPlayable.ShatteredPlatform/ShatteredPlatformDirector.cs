using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

public class ShatteredPlatformDirector : MonoBehaviour
{
	[SerializeField]
	public WorldItemVirtualStatesController controller;

	[SerializeField]
	private List<SpAnimConfigData> animConfig = new List<SpAnimConfigData>();

	private Dictionary<string, string> m_AnimStateMap;

	public WorldItemVirtualStatesController Controller => controller;

	private void Start()
	{
		BuildAnimStateMap();
	}

	private void BuildAnimStateMap()
	{
		m_AnimStateMap = new Dictionary<string, string>();
		if (animConfig == null || animConfig.Count == 0)
		{
			return;
		}
		foreach (SpAnimConfigData item in animConfig)
		{
			if (!string.IsNullOrEmpty(item.stateName))
			{
				m_AnimStateMap.ContainsKey(item.stateName);
				m_AnimStateMap.set_Item(item.stateName, item.autoSwitchStateName);
			}
		}
	}

	public string GetAutoSwitchStateName(string currentState)
	{
		if (m_AnimStateMap != null && m_AnimStateMap.TryGetValue(currentState, out var value))
		{
			return value;
		}
		return string.Empty;
	}

	private void RefreshRefer()
	{
		if (animConfig == null)
		{
			return;
		}
		foreach (SpAnimConfigData item in animConfig)
		{
			if (item != null)
			{
				item.parentDirector = this;
			}
		}
	}
}
