using System;
using Lens.Gameplay.Story.Identity;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct RemovedComponentRecord
{
	public PathSeg[] nodePath;

	public string componentType;

	public int nthComp;
}
