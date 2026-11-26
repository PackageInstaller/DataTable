using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public struct DRTree
{
	public long ResSize;

	public Bounds WorldBounds;

	public DRRange ChildrenRange;

	public DRRange TileRange;

	public DRRange ObjRange;

	public DRRange ResRange;
}
