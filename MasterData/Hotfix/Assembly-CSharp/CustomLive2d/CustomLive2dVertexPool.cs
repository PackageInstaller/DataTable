using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CustomLive2d;

[Serializable]
public class CustomLive2dVertexPool
{
	[Serializable]
	public struct VertexBlock
	{
		[SerializeField]
		public Vector2[] Vertices;
	}

	[StructLayout(LayoutKind.Explicit)]
	private struct HNLHOELHFBI
	{
		[FieldOffset(0)]
		public float EJGKDHBPJHO;

		[FieldOffset(0)]
		public int MPLIAOHHMHE;
	}

	[SerializeField]
	public VertexBlock[] Blocks;

	[SerializeField]
	public int[] FrameVertexIndices;

	public Vector2[] CJOLDHAGNHI(int PMPFKPHJBBP)
	{
		if (FrameVertexIndices == null || PMPFKPHJBBP < 0 || PMPFKPHJBBP >= FrameVertexIndices.Length)
		{
			throw new InvalidOperationException("Live2D vertex pool frame index is invalid.");
		}
		int num = FrameVertexIndices[PMPFKPHJBBP];
		if (num == -1)
		{
			return null;
		}
		if (num < 0 || Blocks == null || num >= Blocks.Length || Blocks[num].Vertices == null)
		{
			throw new InvalidOperationException("Live2D vertex pool block index is invalid.");
		}
		return Blocks[num].Vertices;
	}

	public static CustomLive2dVertexPool CPHAJOBJLKL(int EKBHLHACOJD, Func<int, Vector2[]> OKKFCABJKBL)
	{
		if (EKBHLHACOJD < 0)
		{
			throw new ArgumentOutOfRangeException("frameCount");
		}
		if (OKKFCABJKBL == null)
		{
			throw new ArgumentNullException("getVertices");
		}
		List<VertexBlock> list = new List<VertexBlock>();
		Dictionary<uint, List<int>> dictionary = new Dictionary<uint, List<int>>();
		int[] array = new int[EKBHLHACOJD];
		for (int i = 0; i < EKBHLHACOJD; i++)
		{
			Vector2[] array2 = OKKFCABJKBL(i);
			if (array2 == null)
			{
				array[i] = -1;
				continue;
			}
			uint key = PEFPDJCNDHM(array2);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = new List<int>();
				dictionary.Add(key, value);
			}
			int num = -1;
			for (int j = 0; j < value.Count; j++)
			{
				int num2 = value.get_Item(j);
				if (IGPDPMJOEKC(list.get_Item(num2).Vertices, array2))
				{
					num = num2;
					break;
				}
			}
			if (num < 0)
			{
				num = list.Count;
				list.Add(new VertexBlock
				{
					Vertices = (Vector2[])array2.Clone()
				});
				value.Add(num);
			}
			array[i] = num;
		}
		return new CustomLive2dVertexPool
		{
			Blocks = list.ToArray(),
			FrameVertexIndices = array
		};
	}

	private static int ANMNAAMEFJK(float IMBDBDFDNLH)
	{
		HNLHOELHFBI hNLHOELHFBI = new HNLHOELHFBI
		{
			EJGKDHBPJHO = IMBDBDFDNLH
		};
		return hNLHOELHFBI.MPLIAOHHMHE;
	}

	public CustomLive2dVertexPool()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static uint PEFPDJCNDHM(Vector2[] JDEPPHKMMHG)
	{
		uint num = 2166136261u;
		num = (num ^ (uint)JDEPPHKMMHG.Length) * 16777619;
		for (int i = 0; i < JDEPPHKMMHG.Length; i++)
		{
			num = (num ^ (uint)ANMNAAMEFJK(JDEPPHKMMHG[i].x)) * 16777619;
			num = (num ^ (uint)ANMNAAMEFJK(JDEPPHKMMHG[i].y)) * 16777619;
		}
		return num;
	}

	private static bool IGPDPMJOEKC(Vector2[] MDANKFBCFDK, Vector2[] KOKKONFAHHP)
	{
		if (MDANKFBCFDK.Length != KOKKONFAHHP.Length)
		{
			return false;
		}
		for (int i = 0; i < MDANKFBCFDK.Length; i++)
		{
			if (ANMNAAMEFJK(MDANKFBCFDK[i].x) != ANMNAAMEFJK(KOKKONFAHHP[i].x) || ANMNAAMEFJK(MDANKFBCFDK[i].y) != ANMNAAMEFJK(KOKKONFAHHP[i].y))
			{
				return false;
			}
		}
		return true;
	}
}
