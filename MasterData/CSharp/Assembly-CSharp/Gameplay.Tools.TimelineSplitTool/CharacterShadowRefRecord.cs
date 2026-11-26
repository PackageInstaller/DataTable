using System;
using System.Collections.Generic;

namespace Gameplay.Tools.TimelineSplitTool;

[Serializable]
public class CharacterShadowRefRecord
{
	public string componentPath;

	public List<CharacterShadowEntry> entries;
}
