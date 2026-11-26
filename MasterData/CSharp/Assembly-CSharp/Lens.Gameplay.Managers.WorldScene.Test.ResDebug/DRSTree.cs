using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSTree
{
	public DRSLevel Level;

	public long ResSize;

	public List<DRSTree> Children = new List<DRSTree>();

	public List<DRSTile> Tiles = new List<DRSTile>();
}
