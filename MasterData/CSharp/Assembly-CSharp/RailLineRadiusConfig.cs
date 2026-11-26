using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("跟随控制点变化的范围配置")]
[ControlPointFieldSync("radius", "radius")]
public class RailLineRadiusConfig : RailLineEditorConfigBase
{
	public List<ControlPointRadiusEntry> Radiuses = new List<ControlPointRadiusEntry>();

	[NonSerialized]
	private List<RailEditorControlPoints> m_ControlPoints;

	[NonSerialized]
	private bool m_IsInitializing;

	public override List<int> GetSingleDisplayIndices()
	{
		List<int> list = new List<int>();
		if (Radiuses != null)
		{
			foreach (ControlPointRadiusEntry radiuse in Radiuses)
			{
				if (radiuse != null)
				{
					list.Add(radiuse.ControlPointId);
				}
			}
		}
		return list;
	}
}
