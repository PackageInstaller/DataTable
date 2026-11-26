using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("跟随控制点变化的主控制点ID配置")]
public class RailLineMainControlPointIdConfig : RailLineEditorConfigBase
{
	public List<ControlPointMainControlPointIdEntry> MainControlPointIds = new List<ControlPointMainControlPointIdEntry>();

	[NonSerialized]
	private List<RailEditorControlPoints> m_ControlPoints;

	[NonSerialized]
	private bool m_IsInitializing;

	public override List<int> GetSingleDisplayIndices()
	{
		List<int> list = new List<int>();
		if (MainControlPointIds != null)
		{
			foreach (ControlPointMainControlPointIdEntry mainControlPointId in MainControlPointIds)
			{
				if (mainControlPointId != null)
				{
					list.Add(mainControlPointId.ControlPointId);
				}
			}
		}
		return list;
	}
}
