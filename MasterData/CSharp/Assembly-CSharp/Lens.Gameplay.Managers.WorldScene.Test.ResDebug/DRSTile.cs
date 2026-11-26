using System.Collections.Generic;
using Unity.Mathematics;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DRSTile : DRSResCacheBase
{
	public int2 SelfIndex;

	public List<DRSObject> Objects = new List<DRSObject>();

	public DRSLevel Level { get; set; }

	public DRSTree Tree { get; set; }

	public void AddObject(DRSObject obj)
	{
		if (Objects.Count <= 0)
		{
			WorldBounds = obj.WorldBounds;
		}
		else
		{
			WorldBounds.Encapsulate(obj.WorldBounds);
		}
		obj.Parent = this;
		Children.Add(obj);
		Objects.Add(obj);
		AppendCache(obj);
	}
}
