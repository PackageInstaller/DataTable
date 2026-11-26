using System.Collections.Generic;

namespace UnityEngine.Rendering.Azur;

public class GIOctreeQuery
{
	private Dictionary<uint, GIOctreeEntry> _map;

	private Vector3 _worldOrigin;

	private int _rootSize;

	private int _leafSize;

	private readonly List<GIOctreeEntry> _queryResult = new List<GIOctreeEntry>(64);

	public void Init(GIOctreeAsset asset)
	{
		_worldOrigin = asset.worldOrigin;
		_rootSize = asset.rootSize;
		_leafSize = asset.leafSize;
		_map = new Dictionary<uint, GIOctreeEntry>(asset.entries.Length);
		GIOctreeEntry[] entries = asset.entries;
		for (int i = 0; i < entries.Length; i++)
		{
			GIOctreeEntry value = entries[i];
			_map.set_Item(value.nodeCode, value);
		}
	}

	public List<GIOctreeEntry> QueryRange(Vector3 center, Vector3 loadDistance)
	{
		_queryResult.Clear();
		Vector3 vector = center - loadDistance - _worldOrigin;
		Vector3 vector2 = center + loadDistance - _worldOrigin;
		int num = Mathf.Max(0, (int)vector.x);
		int num2 = Mathf.Max(0, (int)vector.y);
		int num3 = Mathf.Max(0, (int)vector.z);
		int num4 = Mathf.Min(_rootSize - 1, (int)vector2.x);
		int num5 = Mathf.Min(_rootSize - 1, (int)vector2.y);
		int num6 = Mathf.Min(_rootSize - 1, (int)vector2.z);
		if (num > num4 || num2 > num5 || num3 > num6)
		{
			return _queryResult;
		}
		uint num7 = (uint)(num / _leafSize);
		uint num8 = (uint)(num2 / _leafSize);
		int num9 = num3 / _leafSize;
		uint num10 = (uint)(num4 / _leafSize);
		uint num11 = (uint)(num5 / _leafSize);
		uint num12 = (uint)(num6 / _leafSize);
		for (uint num13 = (uint)num9; num13 <= num12; num13++)
		{
			for (uint num14 = num8; num14 <= num11; num14++)
			{
				for (uint num15 = num7; num15 <= num10; num15++)
				{
					uint key = MortonEncode(num15, num14, num13);
					if (_map.TryGetValue(key, out var value))
					{
						_queryResult.Add(value);
					}
				}
			}
		}
		return _queryResult;
	}

	private static uint MortonEncode(uint x, uint y, uint z)
	{
		return (Part1By2(z) << 2) | (Part1By2(y) << 1) | Part1By2(x);
	}

	private static uint Part1By2(uint n)
	{
		n &= 0x3FF;
		n = (n ^ (n << 16)) & 0xFF0000FFu;
		n = (n ^ (n << 8)) & 0x300F00F;
		n = (n ^ (n << 4)) & 0x30C30C3;
		n = (n ^ (n << 2)) & 0x9249249;
		return n;
	}
}
