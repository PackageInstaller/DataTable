using System;
using Lens.Gameplay.Story.Identity;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct AddedComponentRecord
{
	public PathSeg[] nodePath;

	public bool hasAnimator;

	public bool hasStoryAnimancerControl;

	public bool hasConfigAnimancerComponent;
}
