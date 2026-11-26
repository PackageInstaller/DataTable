using System;
using System.Collections.Generic;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class SkinnedMeshRefRecord
{
	public string componentPath;

	public string rootBonePath;

	public List<string> bonePaths;
}
