using System;
using Lens.Gameplay.Story.Identity;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct EnabledStateRecord
{
	public PathSeg[] componentPath;

	public string componentType;

	public int nthComp;

	public bool isEnabled;
}
