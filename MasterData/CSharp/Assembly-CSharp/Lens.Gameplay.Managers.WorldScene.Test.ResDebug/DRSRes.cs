using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSRes
{
	public string Name = "";

	public Bounds WorldBounds = new Bounds(Vector3.zero, Vector3.zero);

	public long ResSize;

	public int TreeId = -1;

	public ModuleMask ModuleMask = new ModuleMask();

	public float MB => DebugUtils.ByteToMB(ResSize);
}
