using UnityEngine;

namespace Lens.Framework.Managers;

public struct AtlasRegin
{
	public int id;

	public RectInt rect;

	public bool isValid => id > 0;

	public AtlasRegin(int id, RectInt rect)
	{
		this.id = id;
		this.rect = rect;
	}

	public Rect ToRect()
	{
		return new Rect(rect.x, rect.y, rect.width, rect.height);
	}

	public bool Contains(Vector2Int target)
	{
		return Contains(target.x, target.y);
	}

	public bool Contains(int width, int height)
	{
		if (rect.width >= width)
		{
			return rect.height >= height;
		}
		return false;
	}
}
