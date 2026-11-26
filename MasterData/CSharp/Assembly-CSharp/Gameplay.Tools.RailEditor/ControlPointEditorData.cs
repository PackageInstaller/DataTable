using System;
using System.Collections.Generic;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class ControlPointEditorData
{
	public int ID;

	public List<RailBindEditorData> bindData;
}
