using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace IQIGame.Rendering;

public sealed class BinPacker
{
	public struct Rectangle
	{
		public Vector2Int pos;

		public Vector2Int size;

		public int pageIndex;

		public bool rotated;

		public Vector2Int Center => pos + size / 2;

		public bool Compare(Vector2Int s)
		{
			if (size.x >= s.x)
			{
				return size.y >= s.y;
			}
			return false;
		}
	}

	private struct BoxPage
	{
		public int page;

		public int width;

		public int height;

		private Vector2Int maxSize;

		public Rectangle FreeRight { get; private set; }

		public Rectangle FreeTop { get; private set; }

		public BoxPage(int w, int h, int i)
		{
			page = i;
			width = w;
			height = h;
			maxSize = new Vector2Int(w, h);
			FreeRight = new Rectangle
			{
				pos = Vector2Int.zero,
				size = maxSize
			};
			FreeTop = new Rectangle
			{
				pos = Vector2Int.zero,
				size = maxSize
			};
		}

		public bool PlaceInRight(Vector2Int size, out Rectangle rect)
		{
			rect = default;
			if (!FreeRight.Compare(size))
			{
				return false;
			}
			rect.pos = FreeRight.pos;
			rect.size = size;
			int num = rect.pos.x + rect.size.x;
			int b = rect.pos.y + rect.size.y;
			int x = num;
			int y = Mathf.Min(FreeRight.pos.y, b);
			Vector2Int vector2Int = new Vector2Int(x, y);
			Vector2Int size2 = maxSize - vector2Int;
			FreeRight = new Rectangle
			{
				pos = vector2Int,
				size = size2
			};
			int x2 = 0;
			int y2 = Mathf.Max(FreeTop.pos.y, b);
			Vector2Int vector2Int2 = new Vector2Int(x2, y2);
			Vector2Int size3 = maxSize - vector2Int2;
			FreeTop = new Rectangle
			{
				pos = vector2Int2,
				size = size3
			};
			return true;
		}

		public bool PlaceInTop(Vector2Int size, out Rectangle rect)
		{
			rect = default;
			if (!FreeTop.Compare(size))
			{
				return false;
			}
			rect.pos = FreeTop.pos;
			rect.size = size;
			int num = rect.pos.x + rect.size.x;
			int num2 = rect.pos.y + rect.size.y;
			int x = num;
			int y = Mathf.Max(FreeRight.pos.y, rect.pos.y);
			Vector2Int vector2Int = new Vector2Int(x, y);
			Vector2Int size2 = maxSize - vector2Int;
			FreeRight = new Rectangle
			{
				pos = vector2Int,
				size = size2
			};
			int x2 = 0;
			int y2 = num2;
			Vector2Int vector2Int2 = new Vector2Int(x2, y2);
			Vector2Int size3 = maxSize - vector2Int2;
			FreeTop = new Rectangle
			{
				pos = vector2Int2,
				size = size3
			};
			return true;
		}
	}

	private int width;

	private int height;

	private List<BoxPage> pages = new List<BoxPage>();

	public void Init(int w, int h)
	{
		width = w;
		height = h;
		pages.Clear();
	}

	public Rectangle PackingByBL(Vector2Int size, bool rotate)
	{
		if (size.x > width || size.y > height)
		{
			return default;
		}
		return PackingByBL(0, size, rotate);
	}

	public List<Rectangle> PackingByBL(List<Vector2Int> size, bool rotate)
	{
		size = size.OrderBy(SlimWeight).ToList();
		List<Rectangle> list = new List<Rectangle>();
		for (int i = 0; i < size.Count; i++)
		{
			list.Add(PackingByBL(0, size.get_Item(i), rotate));
		}
		return list;
	}

	public float SlimWeight(Vector2Int rect)
	{
		if (rect.x != 0)
		{
			return (float)rect.y / (float)rect.x;
		}
		return 0f;
	}

	private Rectangle PackingByBL(int pos, Vector2Int size, bool rotate)
	{
		if (pages.Count <= pos)
		{
			pages.Add(new BoxPage(width, height, pos));
		}
		BoxPage box = pages.get_Item(pos);
		if (BLPacking(size, ref box, out var rect, rotated: false))
		{
			pages.set_Item(pos, box);
			return rect;
		}
		if (rotate && BLPacking(new Vector2Int(size.y, size.x), ref box, out var rect2, rotated: true))
		{
			pages.set_Item(pos, box);
			return rect2;
		}
		return PackingByBL(pos + 1, size, rotate);
	}

	private bool BLPacking(Vector2Int size, ref BoxPage box, out Rectangle rect, bool rotated)
	{
		if (box.PlaceInRight(size, out rect))
		{
			rect.pageIndex = box.page;
			rect.rotated = rotated;
			return true;
		}
		if (box.PlaceInTop(size, out rect))
		{
			rect.pageIndex = box.page;
			rect.rotated = rotated;
			return true;
		}
		return false;
	}
}
