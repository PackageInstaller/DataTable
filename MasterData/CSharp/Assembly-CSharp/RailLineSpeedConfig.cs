using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;

[Serializable]
[ConfigPrefix("跟随控制点变化的速度配置")]
[ControlPointFieldSync("speed", "speed")]
public class RailLineSpeedConfig : RailLineEditorConfigBase
{
	public List<ControlPointSpeedEntry> Speeds = new List<ControlPointSpeedEntry>();

	[NonSerialized]
	private List<RailEditorControlPoints> m_ControlPoints;

	[NonSerialized]
	private bool m_IsInitializing;

	public override List<int> GetSingleDisplayIndices()
	{
		List<int> list = new List<int>();
		if (Speeds != null)
		{
			foreach (ControlPointSpeedEntry speed in Speeds)
			{
				if (speed != null)
				{
					list.Add(speed.ControlPointId);
				}
			}
		}
		return list;
	}
}
