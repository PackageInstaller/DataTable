using System;
using UnityEngine;
using VLB;

public static class KBKMBFLLLPN
{
	private const float JIJOMPPJNCL = 0.001f;

	public static int KGPBCLILMLK()
	{
		return ABJKDDBOLND(Config.Instance.sharedMeshSides, Config.Instance.sharedMeshSegments, KFKCBMFECLH: true, Config.Instance.useSinglePassShader);
	}

	public static int ABJKDDBOLND(int GAJNAPNGDON, int EGLAEJMFOOC, bool KFKCBMFECLH, bool MHOHCEKHOOC)
	{
		int num = GAJNAPNGDON * (EGLAEJMFOOC + 1) * 2 * 3;
		if (KFKCBMFECLH)
		{
			num += GAJNAPNGDON * 3;
		}
		if (MHOHCEKHOOC)
		{
			num *= 2;
		}
		return num;
	}

	public static Mesh IEHJGFOHALL(float EMGOKCODKEE, float HPIEDBKLIGL, int GAJNAPNGDON, int EGLAEJMFOOC, bool LADEAMDNBOM, bool MHOHCEKHOOC)
	{
		return FFODPPPAKHA(EMGOKCODKEE, 0f, HPIEDBKLIGL, GAJNAPNGDON, EGLAEJMFOOC, LADEAMDNBOM, MHOHCEKHOOC);
	}

	public static int PIEOIGLDDDB()
	{
		return HMKCHENANCL(Config.Instance.sharedMeshSides, Config.Instance.sharedMeshSegments, KFKCBMFECLH: true, Config.Instance.useSinglePassShader);
	}

	public static Mesh FFODPPPAKHA(float EMGOKCODKEE, float ODCAPJLCFOO, float HPIEDBKLIGL, int GAJNAPNGDON, int EGLAEJMFOOC, bool LADEAMDNBOM, bool MHOHCEKHOOC)
	{
		float cNPFDIJNJIL = EMGOKCODKEE * Mathf.Tan(HPIEDBKLIGL * ((float)Math.PI / 180f) * 0.5f);
		return CECCCPIENGI(EMGOKCODKEE, ODCAPJLCFOO, cNPFDIJNJIL, GAJNAPNGDON, EGLAEJMFOOC, LADEAMDNBOM, MHOHCEKHOOC);
	}

	public static int HMKCHENANCL(int GAJNAPNGDON, int EGLAEJMFOOC, bool KFKCBMFECLH, bool MHOHCEKHOOC)
	{
		int num = GAJNAPNGDON * (EGLAEJMFOOC + 2);
		if (KFKCBMFECLH)
		{
			num += GAJNAPNGDON + 1;
		}
		if (MHOHCEKHOOC)
		{
			num *= 2;
		}
		return num;
	}

	public static Mesh CECCCPIENGI(float EMGOKCODKEE, float ODCAPJLCFOO, float CNPFDIJNJIL, int GAJNAPNGDON, int EGLAEJMFOOC, bool LADEAMDNBOM, bool MHOHCEKHOOC)
	{
		Mesh mesh = new Mesh();
		bool flag = LADEAMDNBOM && ODCAPJLCFOO > 0f;
		ODCAPJLCFOO = Mathf.Max(ODCAPJLCFOO, 0.001f);
		int num = GAJNAPNGDON * (EGLAEJMFOOC + 2);
		int num2 = num;
		if (flag)
		{
			num2 += GAJNAPNGDON + 1;
		}
		float num3 = HIIICIOBKJO(GAJNAPNGDON);
		Vector3[] array = new Vector3[num2];
		for (int i = 0; i < GAJNAPNGDON; i++)
		{
			float f = num3 + (float)Math.PI * 2f * (float)i / (float)GAJNAPNGDON;
			float num4 = Mathf.Cos(f);
			float num5 = Mathf.Sin(f);
			for (int j = 0; j < EGLAEJMFOOC + 2; j++)
			{
				float num6 = (float)j / (float)(EGLAEJMFOOC + 1);
				float num7 = Mathf.Lerp(ODCAPJLCFOO, CNPFDIJNJIL, num6);
				array[i + j * GAJNAPNGDON] = new Vector3(num7 * num4, num7 * num5, num6 * EMGOKCODKEE);
			}
		}
		if (flag)
		{
			int num8 = num;
			array[num8] = Vector3.zero;
			num8++;
			for (int k = 0; k < GAJNAPNGDON; k++)
			{
				float f2 = num3 + (float)Math.PI * 2f * (float)k / (float)GAJNAPNGDON;
				float num9 = Mathf.Cos(f2);
				float num10 = Mathf.Sin(f2);
				array[num8] = new Vector3(ODCAPJLCFOO * num9, ODCAPJLCFOO * num10, 0f);
				num8++;
			}
		}
		if (!MHOHCEKHOOC)
		{
			mesh.vertices = array;
		}
		else
		{
			Vector3[] array2 = new Vector3[array.Length * 2];
			array.CopyTo(array2, 0);
			array.CopyTo(array2, array.Length);
			mesh.vertices = array2;
		}
		Vector2[] array3 = new Vector2[num2];
		int num11 = 0;
		for (int l = 0; l < num; l++)
		{
			array3[num11++] = Vector2.zero;
		}
		if (flag)
		{
			for (int m = 0; m < GAJNAPNGDON + 1; m++)
			{
				array3[num11++] = new Vector2(1f, 0f);
			}
		}
		if (!MHOHCEKHOOC)
		{
			mesh.uv = array3;
		}
		else
		{
			Vector2[] array4 = new Vector2[array3.Length * 2];
			array3.CopyTo(array4, 0);
			array3.CopyTo(array4, array3.Length);
			for (int n = 0; n < array3.Length; n++)
			{
				Vector2 vector = array4[n + array3.Length];
				array4[n + array3.Length] = new Vector2(vector.x, 1f);
			}
			mesh.uv = array4;
		}
		int num12 = GAJNAPNGDON * 2 * Mathf.Max(EGLAEJMFOOC + 1, 1) * 3;
		if (flag)
		{
			num12 += GAJNAPNGDON * 3;
		}
		int[] array5 = new int[num12];
		int num13 = 0;
		for (int num14 = 0; num14 < GAJNAPNGDON; num14++)
		{
			int num15 = num14 + 1;
			if (num15 == GAJNAPNGDON)
			{
				num15 = 0;
			}
			for (int num16 = 0; num16 < EGLAEJMFOOC + 1; num16++)
			{
				int num17 = num16 * GAJNAPNGDON;
				array5[num13++] = num17 + num14;
				array5[num13++] = num17 + num15;
				array5[num13++] = num17 + num14 + GAJNAPNGDON;
				array5[num13++] = num17 + num15 + GAJNAPNGDON;
				array5[num13++] = num17 + num14 + GAJNAPNGDON;
				array5[num13++] = num17 + num15;
			}
		}
		if (flag)
		{
			for (int num18 = 0; num18 < GAJNAPNGDON - 1; num18++)
			{
				array5[num13++] = num;
				array5[num13++] = num + num18 + 2;
				array5[num13++] = num + num18 + 1;
			}
			array5[num13++] = num;
			array5[num13++] = num + 1;
			array5[num13++] = num + GAJNAPNGDON;
		}
		if (!MHOHCEKHOOC)
		{
			mesh.triangles = array5;
		}
		else
		{
			int[] array6 = new int[array5.Length * 2];
			array5.CopyTo(array6, 0);
			for (int num19 = 0; num19 < array5.Length; num19 += 3)
			{
				array6[array5.Length + num19] = array5[num19] + num2;
				array6[array5.Length + num19 + 1] = array5[num19 + 2] + num2;
				array6[array5.Length + num19 + 2] = array5[num19 + 1] + num2;
			}
			mesh.triangles = array6;
		}
		Bounds bounds = new Bounds(new Vector3(0f, 0f, EMGOKCODKEE * 0.5f), new Vector3(Mathf.Max(ODCAPJLCFOO, CNPFDIJNJIL) * 2f, Mathf.Max(ODCAPJLCFOO, CNPFDIJNJIL) * 2f, EMGOKCODKEE));
		mesh.bounds = bounds;
		return mesh;
	}

	private static float HIIICIOBKJO(int GAJNAPNGDON)
	{
		if (GAJNAPNGDON != 4)
		{
			return 0f;
		}
		return (float)Math.PI / 4f;
	}
}
