using System;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class BrokenReferenceRecord
{
	public string prefabName;

	public string componentPath;

	public string componentTypeName;

	public string fieldName;

	public string targetPath;

	public string targetTypeName;
}
