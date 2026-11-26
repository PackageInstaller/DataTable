using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[CreateAssetMenu(menuName = "CreateCustomAsset/RailEditor/RailEditorConfig")]
public class RailEditorConfig : ScriptableObject
{
	public RailGroupEditorData railGroups = new RailGroupEditorData();

	public static RailGroupEditorData CreateDefaultRailEditorGroup()
	{
		RailEditorData item = new RailEditorData
		{
			ID = 0,
			description = "Default Rail",
			effectPath = string.Empty,
			mark = string.Empty,
			showAssistLine = true,
			showGenerateObjects = true,
			objectConfigs = new List<RailGeneratedObjectConfig>(),
			lineConfigs = new List<RailLineEditorConfigBase>(),
			controlPoints = new List<ControlPointEditorData>
			{
				MakeControlPointEditor(0, new Vector3(0f, 0f, 0f)),
				MakeControlPointEditor(1, new Vector3(0f, 0f, 1f)),
				MakeControlPointEditor(2, new Vector3(0f, 0f, 2f))
			}
		};
		return new RailGroupEditorData
		{
			ID = 0,
			rails = new List<RailEditorData> { item }
		};
	}

	private static ControlPointEditorData MakeControlPointEditor(int id, Vector3 pos)
	{
		return new ControlPointEditorData
		{
			ID = id,
			bindData = new List<RailBindEditorData>()
		};
	}
}
