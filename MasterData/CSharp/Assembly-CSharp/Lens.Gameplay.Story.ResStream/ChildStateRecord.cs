using System;
using Lens.Gameplay.Story.Identity;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct ChildStateRecord
{
	public PathSeg[] childPath;

	public bool isDestroy;

	public bool isActive;
}
