using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI.Utility;

public static class ImageFlipUVUtility
{
	private static readonly int[] FLIP_X_Y_ORDERS = new int[4] { 2, 3, 0, 1 };

	private static readonly int[] FLIP_X_ORDERS = new int[4] { 3, 2, 1, 0 };

	private static readonly int[] FLIP_Y_ORDERS = new int[4] { 1, 0, 3, 2 };

	private static readonly int[] FLIPED_XY_BLOCK_INDICES = new int[9] { 8, 7, 6, 5, 4, 3, 2, 1, 0 };

	private static readonly int[] FLIPED_X_BLOCK_INDICES = new int[9] { 6, 7, 8, 3, 4, 5, 0, 1, 2 };

	private static readonly int[] FLIPED_Y_BLOCK_INDICES = new int[9] { 2, 1, 0, 5, 4, 3, 8, 7, 6 };

	private static readonly int[] NORMAL_BLOCK_INDICES = new int[9] { 0, 1, 2, 3, 4, 5, 6, 7, 8 };

	private static readonly List<Vector2> TempVec2List = new List<Vector2>();

	public static void CorrectMeshFlippedUV(Mesh mesh, bool flipVertical, bool flipHorizontal)
	{
		if (!flipHorizontal && !flipVertical)
		{
			return;
		}
		Vector2[] uv = mesh.uv;
		if (uv != null && uv.Length != 0)
		{
			int[] orders;
			int[] flipBlockIndices;
			if (flipHorizontal & flipVertical)
			{
				orders = FLIP_X_Y_ORDERS;
				flipBlockIndices = FLIPED_XY_BLOCK_INDICES;
			}
			else if (flipVertical)
			{
				orders = FLIP_Y_ORDERS;
				flipBlockIndices = FLIPED_Y_BLOCK_INDICES;
			}
			else
			{
				orders = FLIP_X_ORDERS;
				flipBlockIndices = FLIPED_X_BLOCK_INDICES;
			}
			if (TrySortV2By(uv, orders, flipBlockIndices, out var result))
			{
				mesh.uv = result;
			}
			else
			{
				mesh.uv = MirrorUv(uv, flipVertical, flipHorizontal);
			}
		}
	}

	private static Vector2[] MirrorUv(Vector2[] source, bool flipVertical, bool flipHorizontal)
	{
		Vector2[] array = (Vector2[])source.Clone();
		float x = array[0].x;
		float x2 = array[0].x;
		float y = array[0].y;
		float y2 = array[0].y;
		for (int i = 1; i < array.Length; i++)
		{
			Vector2 vector = array[i];
			if (vector.x < x)
			{
				x = vector.x;
			}
			if (vector.x > x2)
			{
				x2 = vector.x;
			}
			if (vector.y < y)
			{
				y = vector.y;
			}
			if (vector.y > y2)
			{
				y2 = vector.y;
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (flipHorizontal)
			{
				array[j].x = x + x2 - array[j].x;
			}
			if (flipVertical)
			{
				array[j].y = y + y2 - array[j].y;
			}
		}
		return array;
	}

	private static bool TrySortV2By(Vector2[] source, IReadOnlyList<int> orders, IReadOnlyList<int> flipBlockIndices, out Vector2[] result)
	{
		result = null;
		if (source.Length > 36 || source.Length % 4 != 0)
		{
			return false;
		}
		TempVec2List.Clear();
		int num = source.Length / 4;
		IReadOnlyList<int> readOnlyList;
		if (num <= 1)
		{
			IReadOnlyList<int> nORMAL_BLOCK_INDICES = NORMAL_BLOCK_INDICES;
			readOnlyList = nORMAL_BLOCK_INDICES;
		}
		else
		{
			readOnlyList = flipBlockIndices;
		}
		IReadOnlyList<int> readOnlyList2 = readOnlyList;
		for (int i = 0; i < num; i++)
		{
			int num2;
			if (num < 9 && i > 3)
			{
				if (i + 1 >= readOnlyList2.Count)
				{
					return false;
				}
				num2 = readOnlyList2.get_Item(i + 1) * 4;
			}
			else
			{
				if (i >= readOnlyList2.Count)
				{
					return false;
				}
				num2 = readOnlyList2.get_Item(i) * 4;
			}
			for (int j = 0; j < 4; j++)
			{
				int num3 = num2 + orders.get_Item(j);
				if (num < 9 && num3 > 16)
				{
					num3 -= 4;
				}
				if ((uint)num3 >= (uint)source.Length)
				{
					return false;
				}
				TempVec2List.Add(source[num3]);
			}
		}
		if (TempVec2List.Count != source.Length)
		{
			return false;
		}
		result = TempVec2List.ToArray();
		return true;
	}
}
