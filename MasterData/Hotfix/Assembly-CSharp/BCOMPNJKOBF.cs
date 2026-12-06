using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.Nav;
using UnityEngine;

public static class BCOMPNJKOBF
{
	[CompilerGenerated]
	private sealed class JOJNIEEGJBM
	{
		public NavAreaMapping mapping;

		public JOJNIEEGJBM()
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

		internal Color CPNDNLOENBC(byte area, Vector3 centroid)
		{
			return mapping.JFNMFOGHCHG(area);
		}
	}

	private const int AAIMNBEODMF = 21000;

	public static List<Mesh> LCDPGLOIAGK(MGLMJCEGIAO FCNGLBJAKCO, NavAreaMapping PJAICFJAHNK)
	{
		JOJNIEEGJBM CS_0024_003C_003E8__locals2 = new JOJNIEEGJBM();
		CS_0024_003C_003E8__locals2.mapping = PJAICFJAHNK;
		return LCDPGLOIAGK(FCNGLBJAKCO, (byte area, Vector3 centroid) => CS_0024_003C_003E8__locals2.mapping.JFNMFOGHCHG(area));
	}

	public static void BGEOHDGJPOC(List<Mesh> PPGOGFKMGNE)
	{
		if (PPGOGFKMGNE == null)
		{
			return;
		}
		foreach (Mesh item in PPGOGFKMGNE)
		{
			if (!(item == null))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(item);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(item);
				}
			}
		}
		PPGOGFKMGNE.Clear();
	}

	public static List<Mesh> LCDPGLOIAGK(MGLMJCEGIAO FCNGLBJAKCO, Func<byte, Vector3, Color> BCHFAPLKCOJ)
	{
		List<Mesh> list = new List<Mesh>();
		if (FCNGLBJAKCO.NGNGCAJGBMB(out var JKKEFHKJEFL, out var FCBBIAPGIMF) != EODKCPEHHAO.Ok || FCBBIAPGIMF == 0)
		{
			return list;
		}
		float[] array = new float[JKKEFHKJEFL * 3];
		int[] fLNBPCBHBAI = new int[FCBBIAPGIMF * 3];
		byte[] array2 = new byte[FCBBIAPGIMF];
		if (FCNGLBJAKCO.NOMFEAHNMEC(array, fLNBPCBHBAI, array2) != EODKCPEHHAO.Ok)
		{
			return list;
		}
		for (int i = 0; i < FCBBIAPGIMF; i += 21000)
		{
			int num = Mathf.Min(21000, FCBBIAPGIMF - i);
			Vector3[] array3 = new Vector3[num * 3];
			Color[] array4 = new Color[num * 3];
			int[] array5 = new int[num * 3];
			for (int j = 0; j < num; j++)
			{
				int num2 = i + j;
				Vector3 vector = new Vector3(array[num2 * 3 * 3], array[num2 * 3 * 3 + 1], array[num2 * 3 * 3 + 2]);
				Vector3 vector2 = new Vector3(array[(num2 * 3 + 1) * 3], array[(num2 * 3 + 1) * 3 + 1], array[(num2 * 3 + 1) * 3 + 2]);
				Vector3 vector3 = new Vector3(array[(num2 * 3 + 2) * 3], array[(num2 * 3 + 2) * 3 + 1], array[(num2 * 3 + 2) * 3 + 2]);
				Color color = BCHFAPLKCOJ(array2[num2], (vector + vector2 + vector3) / 3f);
				array3[j * 3] = vector;
				array3[j * 3 + 1] = vector2;
				array3[j * 3 + 2] = vector3;
				array4[j * 3] = color;
				array4[j * 3 + 1] = color;
				array4[j * 3 + 2] = color;
				array5[j * 3] = j * 3;
				array5[j * 3 + 1] = j * 3 + 1;
				array5[j * 3 + 2] = j * 3 + 2;
			}
			Mesh mesh = new Mesh
			{
				name = "RecastDebugMesh_" + i / 21000
			};
			mesh.vertices = array3;
			mesh.colors = array4;
			mesh.triangles = array5;
			mesh.RecalculateNormals();
			list.Add(mesh);
		}
		return list;
	}
}
