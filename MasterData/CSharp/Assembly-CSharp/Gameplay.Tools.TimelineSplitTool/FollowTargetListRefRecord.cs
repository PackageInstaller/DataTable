using System;
using System.Collections.Generic;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class FollowTargetListRefRecord
{
	public string componentPath;

	public List<FollowTargetListEntry> entries;
}
