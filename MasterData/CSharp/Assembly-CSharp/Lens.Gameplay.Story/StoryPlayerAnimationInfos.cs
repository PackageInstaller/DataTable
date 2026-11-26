using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryPlayerAnimationInfos
{
	public List<string> BaseAnimationNames = new List<string>();

	public List<string> MaleAnimationPaths = new List<string>();

	public List<string> FemaleAnimationPaths = new List<string>();

	public List<int> BaseAnimationIdx = new List<int>();
}
