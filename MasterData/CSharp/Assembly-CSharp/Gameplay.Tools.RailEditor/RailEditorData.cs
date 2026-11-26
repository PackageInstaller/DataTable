using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailEditorData
{
	public int ID;

	public List<ControlPointEditorData> controlPoints;

	public string description;

	public string effectPath;

	public string mark;

	public RailRangeMode railRangeMode;

	public bool showAssistLine;

	public bool showGenerateObjects;

	public List<RailGeneratedObjectConfig> objectConfigs;

	[SerializeReference]
	public List<RailLineEditorConfigBase> lineConfigs;

	public List<RailPlayableDisplayConfig> playableDisplayConfigs;
}
