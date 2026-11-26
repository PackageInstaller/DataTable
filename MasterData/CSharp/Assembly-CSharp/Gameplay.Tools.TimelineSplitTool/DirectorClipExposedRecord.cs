using System;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class DirectorClipExposedRecord
{
	public const string PlatformPc = "pc";

	public const string PlatformMobile = "mobile";

	public string timelineName;

	public string platform;

	public string trackName;

	public string clipName;

	public string nodePath;

	public string fieldName;
}
