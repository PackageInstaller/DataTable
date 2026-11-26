using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public static class TDWorldInteractExtend
{
	public static IReadOnlyList<int> Relateduds(this TDWorldInteract td)
	{
		return td.relatedHuds;
	}
}
