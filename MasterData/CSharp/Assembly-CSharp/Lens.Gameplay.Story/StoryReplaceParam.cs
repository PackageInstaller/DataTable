using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryReplaceParam
{
	[SerializeField]
	public List<StoryReplaceItem> replaceItems = new List<StoryReplaceItem>();
}
