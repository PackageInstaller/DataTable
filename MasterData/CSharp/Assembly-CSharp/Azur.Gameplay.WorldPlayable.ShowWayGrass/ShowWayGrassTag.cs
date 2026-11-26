using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.WorldPlayable.ShowWayGrass;

[Serializable]
public class ShowWayGrassTag
{
	[Name("草的Tag", 0)]
	public string grass;

	[Name("光线的Tag", 0)]
	public string light;

	[Name("触发范围的Tag", 0)]
	public string target;
}
