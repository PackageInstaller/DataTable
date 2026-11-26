using System;
using System.Collections.Generic;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailGroupEditorData
{
	public int ID;

	public List<RailEditorData> rails;
}
