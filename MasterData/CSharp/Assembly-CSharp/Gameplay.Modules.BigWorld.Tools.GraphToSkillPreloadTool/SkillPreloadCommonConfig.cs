using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Tools.GraphToSkillPreloadTool;

public class SkillPreloadCommonConfig : ScriptableObject
{
	public List<SkillPreloadConfig> Graphs = new List<SkillPreloadConfig>();

	private Dictionary<string, SkillPreloadConfig> m_graphs = new Dictionary<string, SkillPreloadConfig>(128);

	public void Init()
	{
		for (int i = 0; i < Graphs.Count; i++)
		{
			if (!m_graphs.ContainsKey(Graphs.get_Item(i).GraphName))
			{
				m_graphs.Add(Graphs.get_Item(i).GraphName, Graphs.get_Item(i));
			}
		}
	}

	public SkillPreloadConfig GetPreloadConfig(string graphaPath)
	{
		if (m_graphs.TryGetValue(graphaPath, out var value))
		{
			return value;
		}
		return null;
	}
}
