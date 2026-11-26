using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDHomeBlockExtend
{
	public static void GetBirthInfo(this TDHomeBlock td, out Vector3 birthPos, out Vector3 birthRotEuler)
	{
		td.boxPosition.ToVector3(out birthPos, out birthRotEuler);
	}
}
