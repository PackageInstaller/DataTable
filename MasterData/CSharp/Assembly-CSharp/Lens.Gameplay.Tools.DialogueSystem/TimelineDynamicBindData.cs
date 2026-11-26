using System;

namespace Lens.Gameplay.Tools.DialogueSystem;

[Serializable]
public class TimelineDynamicBindData
{
	public string path;

	public int scriptType;

	public string actorPath;

	public string nodePath;

	public bool useProxy;

	public int intParam1;
}
