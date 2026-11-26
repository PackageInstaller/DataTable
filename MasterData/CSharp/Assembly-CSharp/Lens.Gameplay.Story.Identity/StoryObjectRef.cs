using System;

namespace Lens.Gameplay.Story.Identity;

[Serializable]
public struct StoryObjectRef
{
	public long ownerId;

	public PathSeg[] localPath;

	public bool IsValid => ownerId != 0;
}
