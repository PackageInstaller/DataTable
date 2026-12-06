using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GridLinesCtrl : MonoBehaviour
{
	public Material material;

	public float LineWidth = 0.02f;

	private static Vector4[] MKEMAJFGGCH = new Vector4[4]
	{
		new Vector4(1f, 0f, 1f, 0f),
		new Vector4(0f, 1f, 0f, 1f),
		new Vector4(-1f, 0f, -1f, 0f),
		new Vector4(0f, -1f, 0f, -1f)
	};

	public void GPNFPMLCOFO(float IBAGNFOHOND, float AILKGMJMCAD = 0f)
	{
		if (AILKGMJMCAD != 0f)
		{
			LineWidth = AILKGMJMCAD;
		}
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictionary3 = new Dictionary<int, List<int>>();
		Dictionary<int, List<int>> dictionary4 = new Dictionary<int, List<int>>();
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		if (pJMCJFAEDFP == null)
		{
			return;
		}
		foreach (uint item in pJMCJFAEDFP.NDLMDKEGECG)
		{
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(item);
			if (!nCNLJOAEJGK.LJENIPPOOHC)
			{
				int num = nCNLJOAEJGK.HMAFMFPMMAA;
				int num2 = nCNLJOAEJGK.PDJKLHDPGMC;
				Dictionary<int, List<int>> eLPCHDDGFPI = (nCNLJOAEJGK.BEKHOLNEJPB ? dictionary3 : dictionary);
				Dictionary<int, List<int>> eLPCHDDGFPI2 = (nCNLJOAEJGK.BEKHOLNEJPB ? dictionary4 : dictionary2);
				FCGBNKFGHFM(num2, num, eLPCHDDGFPI);
				FCGBNKFGHFM(num2 + 1, num, eLPCHDDGFPI);
				FCGBNKFGHFM(num, num2, eLPCHDDGFPI2);
				FCGBNKFGHFM(num + 1, num2, eLPCHDDGFPI2);
			}
		}
		FPIGBKBJPGN(dictionary, out var GIMNCPGIFJL);
		FPIGBKBJPGN(dictionary2, out var GIMNCPGIFJL2);
		FPIGBKBJPGN(dictionary3, out var GIMNCPGIFJL3);
		FPIGBKBJPGN(dictionary4, out var GIMNCPGIFJL4);
		int num3 = GIMNCPGIFJL.Count + GIMNCPGIFJL2.Count + GIMNCPGIFJL3.Count + GIMNCPGIFJL4.Count;
		Vector3[] array = new Vector3[num3 * 4];
		Vector2[] array2 = new Vector2[num3 * 4];
		int[] array3 = new int[num3 * 6];
		int num4 = 0;
		JDGBIJKOHON(num4, GIMNCPGIFJL, IBAGNFOHOND, LineWidth, OFMPMPDPAKI: true, BMMNEMMONEP: false, array, array2, array3);
		num4 += GIMNCPGIFJL.Count;
		JDGBIJKOHON(num4, GIMNCPGIFJL2, IBAGNFOHOND, LineWidth, OFMPMPDPAKI: false, BMMNEMMONEP: false, array, array2, array3);
		num4 += GIMNCPGIFJL2.Count;
		JDGBIJKOHON(num4, GIMNCPGIFJL3, IBAGNFOHOND, LineWidth, OFMPMPDPAKI: true, BMMNEMMONEP: true, array, array2, array3);
		num4 += GIMNCPGIFJL3.Count;
		JDGBIJKOHON(num4, GIMNCPGIFJL4, IBAGNFOHOND, LineWidth, OFMPMPDPAKI: false, BMMNEMMONEP: true, array, array2, array3);
		MeshFilter meshFilter = GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.material = material;
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.uv = array2;
		mesh.triangles = array3;
		meshFilter.mesh = mesh;
	}

	private void FCGBNKFGHFM(int OGDJMLEPNMA, int PAIJFGEMCOB, Dictionary<int, List<int>> ELPCHDDGFPI)
	{
		if (ELPCHDDGFPI.TryGetValue(OGDJMLEPNMA, out var value))
		{
			value.Add(PAIJFGEMCOB);
			return;
		}
		ELPCHDDGFPI.Add(OGDJMLEPNMA, new List<int> { PAIJFGEMCOB });
	}

	public void JDGBIJKOHON(int ECONBPMHHLK, List<Vector3Int> JPFCMHEDDEJ, float IBAGNFOHOND, float AILKGMJMCAD, bool OFMPMPDPAKI, bool BMMNEMMONEP, Vector3[] JDEPPHKMMHG, Vector2[] KBNNPDPJIGB, int[] IGAIOFCCAMM)
	{
		float y = (BMMNEMMONEP ? OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC() : 0f);
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			int num = ECONBPMHHLK + i;
			Vector3 vector = JPFCMHEDDEJ.get_Item(i);
			Vector3 vector2 = (OFMPMPDPAKI ? new Vector3(vector.y * IBAGNFOHOND, y, vector.x * IBAGNFOHOND - 0.5f * AILKGMJMCAD) : new Vector3(vector.x * IBAGNFOHOND - 0.5f * AILKGMJMCAD, y, vector.y * IBAGNFOHOND));
			Vector3 vector3 = (OFMPMPDPAKI ? new Vector3((vector.z - vector.y) * IBAGNFOHOND, 0f, AILKGMJMCAD) : new Vector3(AILKGMJMCAD, 0f, (vector.z - vector.y) * IBAGNFOHOND));
			JDEPPHKMMHG[num * 4] = new Vector3(vector2.x, vector2.y, vector2.z);
			JDEPPHKMMHG[num * 4 + 1] = new Vector3(vector2.x + vector3.x, vector2.y, vector2.z);
			JDEPPHKMMHG[num * 4 + 2] = new Vector3(vector2.x + vector3.x, vector2.y, vector2.z + vector3.z);
			JDEPPHKMMHG[num * 4 + 3] = new Vector3(vector2.x, vector2.y, vector2.z + vector3.z);
			KBNNPDPJIGB[num * 4] = new Vector2(0f, 0f);
			KBNNPDPJIGB[num * 4 + 1] = new Vector2(1f, 0f);
			KBNNPDPJIGB[num * 4 + 2] = new Vector2(1f, 1f);
			KBNNPDPJIGB[num * 4 + 3] = new Vector2(0f, 1f);
			IGAIOFCCAMM[num * 6] = num * 4;
			IGAIOFCCAMM[num * 6 + 1] = num * 4 + 3;
			IGAIOFCCAMM[num * 6 + 2] = num * 4 + 1;
			IGAIOFCCAMM[num * 6 + 3] = num * 4 + 2;
			IGAIOFCCAMM[num * 6 + 4] = num * 4 + 1;
			IGAIOFCCAMM[num * 6 + 5] = num * 4 + 3;
		}
	}

	public void GPNFPMLCOFO(float KKLLNAOJDIL, float IBAGNFOHOND, float AILKGMJMCAD)
	{
		MeshFilter meshFilter = GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.material = material;
		int num = Mathf.CeilToInt(KKLLNAOJDIL / IBAGNFOHOND) * 4;
		Vector3[] array = new Vector3[num * 4];
		Vector3[] array2 = new Vector3[num * 4];
		Vector2[] array3 = new Vector2[num * 4];
		int[] array4 = new int[num * 6];
		Vector4[] array5 = new Vector4[2]
		{
			new Vector4(AILKGMJMCAD * 0.5f, KKLLNAOJDIL, (0f - AILKGMJMCAD) * 0.5f, 0f - KKLLNAOJDIL),
			new Vector4(KKLLNAOJDIL, AILKGMJMCAD * 0.5f, 0f - KKLLNAOJDIL, (0f - AILKGMJMCAD) * 0.5f)
		};
		for (int i = 0; i < num; i++)
		{
			int num2 = i / 4;
			int num3 = i % 4;
			int num4 = i % 2;
			array2[i * 4] = new Vector3(0f, 0f, -1f);
			array2[i * 4 + 1] = new Vector3(0f, 0f, -1f);
			array2[i * 4 + 2] = new Vector3(0f, 0f, -1f);
			array2[i * 4 + 3] = new Vector3(0f, 0f, -1f);
			array4[i * 6] = i * 4;
			array4[i * 6 + 1] = i * 4 + 3;
			array4[i * 6 + 2] = i * 4 + 1;
			array4[i * 6 + 3] = i * 4 + 2;
			array4[i * 6 + 4] = i * 4 + 1;
			array4[i * 6 + 5] = i * 4 + 3;
			Vector4 vector = array5[num4] + MKEMAJFGGCH[num3] * IBAGNFOHOND * (0.5f + (float)num2);
			float w = vector.w;
			float z = vector.z;
			float y = vector.y;
			float x = vector.x;
			array[i * 4] = new Vector3(w, 0f, z);
			array[i * 4 + 1] = new Vector3(y, 0f, z);
			array[i * 4 + 2] = new Vector3(y, 0f, x);
			array[i * 4 + 3] = new Vector3(w, 0f, x);
			float x2 = 0.5f * (1f + w / KKLLNAOJDIL);
			float y2 = 0.5f * (1f + z / KKLLNAOJDIL);
			float x3 = 0.5f * (1f + y / KKLLNAOJDIL);
			float y3 = 0.5f * (1f + x / KKLLNAOJDIL);
			array3[i * 4] = new Vector2(x2, y2);
			array3[i * 4 + 1] = new Vector2(x3, y2);
			array3[i * 4 + 2] = new Vector2(x3, y3);
			array3[i * 4 + 3] = new Vector2(x2, y3);
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = array2;
		mesh.uv = array3;
		mesh.triangles = array4;
		meshFilter.mesh = mesh;
	}

	private void FPIGBKBJPGN(Dictionary<int, List<int>> ELPCHDDGFPI, out List<Vector3Int> GIMNCPGIFJL)
	{
		GIMNCPGIFJL = new List<Vector3Int>();
		foreach (int key in ELPCHDDGFPI.Keys)
		{
			List<int> list = ELPCHDDGFPI.get_Item(key);
			list.Sort();
			int y = list.get_Item(0);
			int num = list.get_Item(0) + 1;
			for (int i = 1; i < list.Count; i++)
			{
				int num2 = list.get_Item(i);
				if (num2 == num)
				{
					num++;
					continue;
				}
				GIMNCPGIFJL.Add(new Vector3Int(key, y, num));
				y = num2;
				num = num2 + 1;
			}
			GIMNCPGIFJL.Add(new Vector3Int(key, y, num));
		}
	}
}
