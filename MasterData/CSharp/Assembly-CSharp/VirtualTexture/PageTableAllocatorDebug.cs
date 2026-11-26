using System.Collections.Generic;
using UnityEngine;

namespace VirtualTexture;

public class PageTableAllocatorDebug
{
	private PageTableAllocator allocator;

	private List<uint> allocOrder;

	private HashSet<uint> released;

	public Color StartColor = Color.red;

	public Color EndColor = Color.green;

	public PageTableAllocatorDebug(PageTableAllocator allocator)
	{
		this.allocator = allocator;
		allocOrder = new List<uint>();
		released = new HashSet<uint>();
	}

	public void RecordAlloc(uint vAddress)
	{
		allocOrder.Add(vAddress);
		released.Remove(vAddress);
	}

	public void RecordFree(uint vAddress)
	{
		released.Add(vAddress);
	}

	public Texture2D GenerateDebugTexture(int tableSize)
	{
		Texture2D texture2D = new Texture2D(tableSize, tableSize, TextureFormat.RGBA32, mipChain: false);
		texture2D.filterMode = FilterMode.Point;
		Color[] array = new Color[tableSize * tableSize];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Color.black;
		}
		for (int j = 0; j < allocOrder.Count; j++)
		{
			uint num = allocOrder.get_Item(j);
			AddressBlock block = allocator.GetBlock(num);
			MortonCode.Decode(num, out var x, out var y);
			int num2 = 1 << block.logSize;
			Color color = Color.Lerp(StartColor, EndColor, (float)j / (float)allocOrder.Count);
			Color color2 = (released.Contains(num) ? new Color(0.2f, 0.2f, 0.2f) : color);
			for (int k = 0; k < num2; k++)
			{
				for (int l = 0; l < num2; l++)
				{
					int num3 = (int)x + l;
					int num4 = (int)y + k;
					if (num3 < tableSize && num4 < tableSize)
					{
						array[num4 * tableSize + num3] = color2;
					}
				}
			}
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	private static Vector2Int MortonDecode(uint morton)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 16; i++)
		{
			num |= (int)(((morton >> 2 * i) & 1) << i);
			num2 |= (int)(((morton >> 2 * i + 1) & 1) << i);
		}
		return new Vector2Int(num, num2);
	}
}
