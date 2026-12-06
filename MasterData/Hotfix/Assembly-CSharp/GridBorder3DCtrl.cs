using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class GridBorder3DCtrl : MonoBehaviour
{
	[Flags]
	public enum NFHBJLEJFLL
	{
		None = 0,
		Up = 1,
		Right = 2,
		Down = 4,
		Left = 8
	}

	public List<Vector2Int> testGrid;

	public float height = 1f;

	public Material material;

	private HashSet<Vector2Int> CJGGMGEDAPJ = new HashSet<Vector2Int>();

	public int smoothSample = 10;

	public float smoothArg = 0.2f;

	private HashSet<Vector2Int> NAIMBPDOCNM = new HashSet<Vector2Int>();

	private HashSet<Vector2Int> BEAFKECEMOP = new HashSet<Vector2Int>();

	private static List<uint> MCNOOCINHDE = new List<uint>();

	private MeshFilter BIEBFNGBLIG;

	private MeshRenderer CCBEAOLAHEG;

	private List<Vector3[]> OMLAFHKCOJG = new List<Vector3[]>();

	private int BNLNEKNHLOM;

	private void PCMDBBOOELI(float GJEKJMKNGHD)
	{
		Dictionary<Vector2Int, NFHBJLEJFLL> dictionary = new Dictionary<Vector2Int, NFHBJLEJFLL>();
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (Vector2Int item in BEAFKECEMOP)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = (Application.isPlaying ? Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(fix64.MEKONCAOKFG(item.x), fix64.MEKONCAOKFG(item.y)) : LevelEditTool.Instance.LMIIDBEPPIF);
			}
			if (!BEAFKECEMOP.Contains(new Vector2Int(item.x, item.y + 1)) && !pJMCJFAEDFP.KOABAJHAPNJ((ushort)item.x, (ushort)(item.y + 1)).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x, item.y + 1), out var value))
				{
					value = NFHBJLEJFLL.None;
				}
				value |= NFHBJLEJFLL.Up;
				dictionary.set_Item(new Vector2Int(item.x, item.y + 1), value);
			}
			if (!BEAFKECEMOP.Contains(new Vector2Int(item.x + 1, item.y)) && !pJMCJFAEDFP.KOABAJHAPNJ((ushort)(item.x + 1), (ushort)item.y).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x + 1, item.y + 1), out var value2))
				{
					value2 = NFHBJLEJFLL.None;
				}
				value2 |= NFHBJLEJFLL.Right;
				dictionary.set_Item(new Vector2Int(item.x + 1, item.y + 1), value2);
			}
			if (!BEAFKECEMOP.Contains(new Vector2Int(item.x, item.y - 1)) && !pJMCJFAEDFP.KOABAJHAPNJ((ushort)item.x, (ushort)(item.y - 1)).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x + 1, item.y), out var value3))
				{
					value3 = NFHBJLEJFLL.None;
				}
				value3 |= NFHBJLEJFLL.Down;
				dictionary.set_Item(new Vector2Int(item.x + 1, item.y), value3);
			}
			if (!BEAFKECEMOP.Contains(new Vector2Int(item.x - 1, item.y)) && !pJMCJFAEDFP.KOABAJHAPNJ((ushort)(item.x - 1), (ushort)item.y).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x, item.y), out var value4))
				{
					value4 = NFHBJLEJFLL.None;
				}
				value4 |= NFHBJLEJFLL.Left;
				dictionary.set_Item(new Vector2Int(item.x, item.y), value4);
			}
		}
		NFHBJLEJFLL nFHBJLEJFLL = NFHBJLEJFLL.None;
		Dictionary<Vector2Int, Vector3> dictionary2 = new Dictionary<Vector2Int, Vector3>();
		while (dictionary.Count > 0)
		{
			List<Vector3> list = new List<Vector3>(Mathf.ClosestPowerOfTwo(dictionary.Count));
			KeyValuePair<Vector2Int, NFHBJLEJFLL> keyValuePair = dictionary.First();
			Vector2Int JJBBPAKODEP = keyValuePair.Key;
			NFHBJLEJFLL value5 = keyValuePair.Value;
			NFHBJLEJFLL jGNAONLKFGJ = NGKLLNEMGID(value5, dictionary, JJBBPAKODEP);
			list.Add(NPGFOFANPKF(JJBBPAKODEP, value5, GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, MGHKCKHPMGA: false));
			nFHBJLEJFLL = LAFGIGMAAPH(ref JJBBPAKODEP, value5);
			jGNAONLKFGJ = nFHBJLEJFLL;
			value5 &= ~nFHBJLEJFLL;
			if (dictionary.ContainsKey(JJBBPAKODEP))
			{
				list.Add(NPGFOFANPKF(JJBBPAKODEP, dictionary.get_Item(JJBBPAKODEP), GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, MGHKCKHPMGA: false));
			}
			else
			{
				list.Add(NPGFOFANPKF(JJBBPAKODEP, nFHBJLEJFLL, GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, MGHKCKHPMGA: false));
			}
			if (value5 == NFHBJLEJFLL.None)
			{
				dictionary.Remove(keyValuePair.Key);
			}
			else
			{
				dictionary.set_Item(keyValuePair.Key, value5);
			}
			while (dictionary.TryGetValue(JJBBPAKODEP, out value5))
			{
				nFHBJLEJFLL = KGJIMFKJCGH(nFHBJLEJFLL);
				Vector2Int key = JJBBPAKODEP;
				if (value5.BEBNEFOFODJ(nFHBJLEJFLL))
				{
					LAFGIGMAAPH(ref JJBBPAKODEP, nFHBJLEJFLL);
				}
				else
				{
					nFHBJLEJFLL = LAFGIGMAAPH(ref JJBBPAKODEP, value5);
				}
				bool flag = dictionary2.ContainsKey(JJBBPAKODEP);
				value5 &= ~nFHBJLEJFLL;
				jGNAONLKFGJ = nFHBJLEJFLL;
				if (dictionary.ContainsKey(JJBBPAKODEP))
				{
					list.Add(NPGFOFANPKF(JJBBPAKODEP, dictionary.get_Item(JJBBPAKODEP), GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, flag));
				}
				else
				{
					list.Add(NPGFOFANPKF(JJBBPAKODEP, nFHBJLEJFLL, GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, flag));
				}
				if (value5 == NFHBJLEJFLL.None)
				{
					dictionary.Remove(key);
				}
				else
				{
					dictionary.set_Item(key, value5);
				}
				if (flag)
				{
					break;
				}
			}
			for (int i = 1; i < list.Count; i++)
			{
				Debug.DrawLine(list.get_Item(i), list.get_Item(i - 1), DebugCenter.JNAOEIEMMII(OMLAFHKCOJG.Count), 10f);
			}
			OMLAFHKCOJG.Add(list.ToArray());
			BNLNEKNHLOM += list.Count - 1;
		}
	}

	private void DLNDBBIBGJH(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		CJGGMGEDAPJ.Add(new Vector2Int(MDLJCPCEJCM, JNMGEKPDOCF));
	}

	public void GPNFPMLCOFO(List<NCNLJOAEJGK> FMDDONDECMJ, float KLCPEBDGJAM)
	{
		CJGGMGEDAPJ.Clear();
		MCNOOCINHDE.Clear();
		height = KLCPEBDGJAM;
		for (int i = 0; i < FMDDONDECMJ.Count; i++)
		{
			if (!MCNOOCINHDE.Contains(FMDDONDECMJ.get_Item(i).GPNEDNDNELJ))
			{
				MCNOOCINHDE.Add(FMDDONDECMJ.get_Item(i).GPNEDNDNELJ);
				DLNDBBIBGJH(FMDDONDECMJ.get_Item(i).HMAFMFPMMAA, FMDDONDECMJ.get_Item(i).PDJKLHDPGMC);
			}
		}
		OOJMCKNLEAC();
	}

	private Vector3 FIJIFEFPFBK(Vector2Int JJBBPAKODEP, NFHBJLEJFLL IKEGEMHHBDA, float MKEMAJFGGCH, Dictionary<Vector2Int, NFHBJLEJFLL> JEIPODLBIJA, NFHBJLEJFLL JGNAONLKFGJ, Dictionary<Vector2Int, Vector3> DMABJMOJHLI, bool MGHKCKHPMGA)
	{
		float num = (float)JJBBPAKODEP.x * 1.8f;
		float y = 3.01f;
		float num2 = (float)JJBBPAKODEP.y * 1.8f;
		if ((DMABJMOJHLI.TryGetValue(JJBBPAKODEP, out var value) && !JEIPODLBIJA.ContainsKey(JJBBPAKODEP)) | MGHKCKHPMGA)
		{
			return value;
		}
		if (!DMABJMOJHLI.ContainsKey(JJBBPAKODEP))
		{
			DMABJMOJHLI.Add(JJBBPAKODEP, default);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Up))
		{
			num2 -= MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Right:
				num -= MKEMAJFGGCH;
				break;
			default:
				num += MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Up:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Right))
		{
			num -= MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Down:
				num2 += MKEMAJFGGCH;
				break;
			default:
				num2 -= MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Right:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Down))
		{
			num2 += MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Left:
				num += MKEMAJFGGCH;
				break;
			default:
				num -= MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Down:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Left))
		{
			num += MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Up:
				num2 -= MKEMAJFGGCH;
				break;
			default:
				num2 += MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Left:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
		return new Vector3(num, y, num2);
	}

	private void GALLKPJGNKE(float GJEKJMKNGHD)
	{
		Dictionary<Vector2Int, NFHBJLEJFLL> dictionary = new Dictionary<Vector2Int, NFHBJLEJFLL>();
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (Vector2Int item in NAIMBPDOCNM)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = (Application.isPlaying ? Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(fix64.MEKONCAOKFG(item.x), fix64.MEKONCAOKFG(item.y)) : LevelEditTool.Instance.LMIIDBEPPIF);
			}
			if (!NAIMBPDOCNM.Contains(new Vector2Int(item.x, item.y + 1)) && pJMCJFAEDFP.KOABAJHAPNJ((ushort)item.x, (ushort)(item.y + 1)).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x, item.y + 1), out var value))
				{
					value = NFHBJLEJFLL.None;
				}
				value |= NFHBJLEJFLL.Up;
				dictionary.set_Item(new Vector2Int(item.x, item.y + 1), value);
			}
			if (!NAIMBPDOCNM.Contains(new Vector2Int(item.x + 1, item.y)) && pJMCJFAEDFP.KOABAJHAPNJ((ushort)(item.x + 1), (ushort)item.y).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x + 1, item.y + 1), out var value2))
				{
					value2 = NFHBJLEJFLL.None;
				}
				value2 |= NFHBJLEJFLL.Right;
				dictionary.set_Item(new Vector2Int(item.x + 1, item.y + 1), value2);
			}
			if (!NAIMBPDOCNM.Contains(new Vector2Int(item.x, item.y - 1)) && pJMCJFAEDFP.KOABAJHAPNJ((ushort)item.x, (ushort)(item.y - 1)).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x + 1, item.y), out var value3))
				{
					value3 = NFHBJLEJFLL.None;
				}
				value3 |= NFHBJLEJFLL.Down;
				dictionary.set_Item(new Vector2Int(item.x + 1, item.y), value3);
			}
			if (!NAIMBPDOCNM.Contains(new Vector2Int(item.x - 1, item.y)) && pJMCJFAEDFP.KOABAJHAPNJ((ushort)(item.x - 1), (ushort)item.y).BEKHOLNEJPB)
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x, item.y), out var value4))
				{
					value4 = NFHBJLEJFLL.None;
				}
				value4 |= NFHBJLEJFLL.Left;
				dictionary.set_Item(new Vector2Int(item.x, item.y), value4);
			}
		}
		NFHBJLEJFLL nFHBJLEJFLL = NFHBJLEJFLL.None;
		Dictionary<Vector2Int, Vector3> dictionary2 = new Dictionary<Vector2Int, Vector3>();
		while (dictionary.Count > 0)
		{
			List<Vector3> list = new List<Vector3>(Mathf.ClosestPowerOfTwo(dictionary.Count));
			KeyValuePair<Vector2Int, NFHBJLEJFLL> keyValuePair = dictionary.First();
			Vector2Int JJBBPAKODEP = keyValuePair.Key;
			NFHBJLEJFLL value5 = keyValuePair.Value;
			NFHBJLEJFLL jGNAONLKFGJ = NGKLLNEMGID(value5, dictionary, JJBBPAKODEP);
			list.Add(FIJIFEFPFBK(JJBBPAKODEP, value5, GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, MGHKCKHPMGA: false));
			nFHBJLEJFLL = LAFGIGMAAPH(ref JJBBPAKODEP, value5);
			jGNAONLKFGJ = nFHBJLEJFLL;
			value5 &= ~nFHBJLEJFLL;
			if (dictionary.ContainsKey(JJBBPAKODEP))
			{
				list.Add(FIJIFEFPFBK(JJBBPAKODEP, dictionary.get_Item(JJBBPAKODEP), GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, MGHKCKHPMGA: false));
			}
			else
			{
				list.Add(FIJIFEFPFBK(JJBBPAKODEP, nFHBJLEJFLL, GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, MGHKCKHPMGA: false));
			}
			if (value5 == NFHBJLEJFLL.None)
			{
				dictionary.Remove(keyValuePair.Key);
			}
			else
			{
				dictionary.set_Item(keyValuePair.Key, value5);
			}
			while (dictionary.TryGetValue(JJBBPAKODEP, out value5))
			{
				nFHBJLEJFLL = KGJIMFKJCGH(nFHBJLEJFLL);
				Vector2Int key = JJBBPAKODEP;
				if (value5.BEBNEFOFODJ(nFHBJLEJFLL))
				{
					LAFGIGMAAPH(ref JJBBPAKODEP, nFHBJLEJFLL);
				}
				else
				{
					nFHBJLEJFLL = LAFGIGMAAPH(ref JJBBPAKODEP, value5);
				}
				bool flag = dictionary2.ContainsKey(JJBBPAKODEP);
				value5 &= ~nFHBJLEJFLL;
				jGNAONLKFGJ = nFHBJLEJFLL;
				if (dictionary.ContainsKey(JJBBPAKODEP))
				{
					list.Add(FIJIFEFPFBK(JJBBPAKODEP, dictionary.get_Item(JJBBPAKODEP), GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, flag));
				}
				else
				{
					list.Add(FIJIFEFPFBK(JJBBPAKODEP, nFHBJLEJFLL, GJEKJMKNGHD, dictionary, jGNAONLKFGJ, dictionary2, flag));
				}
				if (value5 == NFHBJLEJFLL.None)
				{
					dictionary.Remove(key);
					continue;
				}
				dictionary.set_Item(key, value5);
				if (flag)
				{
					break;
				}
			}
			for (int i = 1; i < list.Count; i++)
			{
				Debug.DrawLine(list.get_Item(i), list.get_Item(i - 1), DebugCenter.JNAOEIEMMII(OMLAFHKCOJG.Count), 10f);
			}
			OMLAFHKCOJG.Add(list.ToArray());
			BNLNEKNHLOM += list.Count - 1;
		}
	}

	private void PHHMOJJEGGA(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		NAIMBPDOCNM.Add(new Vector2Int(MDLJCPCEJCM, JNMGEKPDOCF));
	}

	public void GPNFPMLCOFO(List<NCNLJOAEJGK> FMDDONDECMJ)
	{
		GPNFPMLCOFO(FMDDONDECMJ, height);
	}

	public void MACCHNPNHCO(List<NCNLJOAEJGK> GPDLEOIPOPK, List<NCNLJOAEJGK> ELNEPOPALAK, float KLCPEBDGJAM, float ECEMODLIJLI)
	{
		BIEBFNGBLIG = GetComponent<MeshFilter>();
		if (BIEBFNGBLIG == null)
		{
			BIEBFNGBLIG = gameObject.AddComponent<MeshFilter>();
		}
		CCBEAOLAHEG = GetComponent<MeshRenderer>();
		if (CCBEAOLAHEG == null)
		{
			CCBEAOLAHEG = gameObject.AddComponent<MeshRenderer>();
		}
		CCBEAOLAHEG.material = material;
		height = KLCPEBDGJAM;
		NAIMBPDOCNM.Clear();
		BEAFKECEMOP.Clear();
		MCNOOCINHDE.Clear();
		for (int i = 0; i < ELNEPOPALAK.Count; i++)
		{
			if (!MCNOOCINHDE.Contains(ELNEPOPALAK.get_Item(i).GPNEDNDNELJ))
			{
				MCNOOCINHDE.Add(ELNEPOPALAK.get_Item(i).GPNEDNDNELJ);
				NCGJKAGAJMG(ELNEPOPALAK.get_Item(i).HMAFMFPMMAA, ELNEPOPALAK.get_Item(i).PDJKLHDPGMC);
			}
		}
		for (int j = 0; j < GPDLEOIPOPK.Count; j++)
		{
			if (!MCNOOCINHDE.Contains(GPDLEOIPOPK.get_Item(j).GPNEDNDNELJ))
			{
				MCNOOCINHDE.Add(GPDLEOIPOPK.get_Item(j).GPNEDNDNELJ);
				PHHMOJJEGGA(GPDLEOIPOPK.get_Item(j).HMAFMFPMMAA, GPDLEOIPOPK.get_Item(j).PDJKLHDPGMC);
			}
		}
		PCMDBBOOELI(ECEMODLIJLI);
		GALLKPJGNKE(ECEMODLIJLI);
		Vector3[] array = new Vector3[(BNLNEKNHLOM + OMLAFHKCOJG.Count) * 2];
		Vector3[] normals = new Vector3[(BNLNEKNHLOM + OMLAFHKCOJG.Count) * 2];
		Vector2[] array2 = new Vector2[(BNLNEKNHLOM + OMLAFHKCOJG.Count) * 2];
		int[] array3 = new int[BNLNEKNHLOM * 6];
		int num = 0;
		int num2 = 0;
		Vector3 vector = new Vector3(0f, KLCPEBDGJAM, 0f);
		for (int k = 0; k < OMLAFHKCOJG.Count; k++)
		{
			Vector3[] array4 = OMLAFHKCOJG.get_Item(k);
			float num3 = 0f;
			for (int l = 0; l < array4.Length; l++)
			{
				int num4 = num + l * 2;
				array[num4] = array4[l];
				if (l > 0)
				{
					num3 += Vector3.Distance(array4[l], array4[l - 1]);
				}
				array[num4 + 1] = array4[l] + vector;
				array2[num4] = new Vector2(num3 / KLCPEBDGJAM, 0f);
				array2[num4 + 1] = new Vector2(num3 / KLCPEBDGJAM, 1f);
				int num5 = num2 + l * 6;
				if (l < array4.Length - 1)
				{
					array3[num5] = num4;
					array3[num5 + 1] = num4 + 3;
					array3[num5 + 2] = num4 + 1;
					array3[num5 + 3] = num4;
					array3[num5 + 4] = num4 + 2;
					array3[num5 + 5] = num4 + 3;
				}
			}
			num2 += (array4.Length - 1) * 6;
			num += array4.Length * 2;
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = normals;
		mesh.uv = array2;
		mesh.triangles = array3;
		mesh.RecalculateNormals();
		BIEBFNGBLIG.mesh = mesh;
	}

	private Vector3 CDCJCPBBPOF(Vector2Int JCMPGFFGENB)
	{
		return new Vector3((float)JCMPGFFGENB.x * 1.8f, 0f, (float)JCMPGFFGENB.y * 1.8f);
	}

	private Vector3 NPGFOFANPKF(Vector2Int JJBBPAKODEP, NFHBJLEJFLL IKEGEMHHBDA, float MKEMAJFGGCH, Dictionary<Vector2Int, NFHBJLEJFLL> JEIPODLBIJA, NFHBJLEJFLL JGNAONLKFGJ, Dictionary<Vector2Int, Vector3> DMABJMOJHLI, bool MGHKCKHPMGA)
	{
		float num = (float)JJBBPAKODEP.x * 1.8f;
		float y = 0.01f;
		float num2 = (float)JJBBPAKODEP.y * 1.8f;
		if ((DMABJMOJHLI.TryGetValue(JJBBPAKODEP, out var value) && !JEIPODLBIJA.ContainsKey(JJBBPAKODEP)) | MGHKCKHPMGA)
		{
			return value;
		}
		if (!DMABJMOJHLI.ContainsKey(JJBBPAKODEP))
		{
			DMABJMOJHLI.Add(JJBBPAKODEP, default);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Up))
		{
			num2 -= MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Right:
				num -= MKEMAJFGGCH;
				break;
			default:
				num += MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Up:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Right))
		{
			num -= MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Down:
				num2 += MKEMAJFGGCH;
				break;
			default:
				num2 -= MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Right:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Down))
		{
			num2 += MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Left:
				num += MKEMAJFGGCH;
				break;
			default:
				num -= MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Down:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Left))
		{
			num += MKEMAJFGGCH;
			switch (JGNAONLKFGJ)
			{
			case NFHBJLEJFLL.Up:
				num2 -= MKEMAJFGGCH;
				break;
			default:
				num2 += MKEMAJFGGCH;
				break;
			case NFHBJLEJFLL.None:
			case NFHBJLEJFLL.Left:
				break;
			}
			DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
			return new Vector3(num, y, num2);
		}
		DMABJMOJHLI.set_Item(JJBBPAKODEP, new Vector3(num, y, num2));
		return new Vector3(num, y, num2);
	}

	private void OOJMCKNLEAC()
	{
		Dictionary<Vector2Int, NFHBJLEJFLL> dictionary = new Dictionary<Vector2Int, NFHBJLEJFLL>();
		foreach (Vector2Int item in CJGGMGEDAPJ)
		{
			if (!CJGGMGEDAPJ.Contains(new Vector2Int(item.x, item.y + 1)))
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x, item.y + 1), out var value))
				{
					value = NFHBJLEJFLL.None;
				}
				value |= NFHBJLEJFLL.Up;
				dictionary.set_Item(new Vector2Int(item.x, item.y + 1), value);
			}
			if (!CJGGMGEDAPJ.Contains(new Vector2Int(item.x + 1, item.y)))
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x + 1, item.y + 1), out var value2))
				{
					value2 = NFHBJLEJFLL.None;
				}
				value2 |= NFHBJLEJFLL.Right;
				dictionary.set_Item(new Vector2Int(item.x + 1, item.y + 1), value2);
			}
			if (!CJGGMGEDAPJ.Contains(new Vector2Int(item.x, item.y - 1)))
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x + 1, item.y), out var value3))
				{
					value3 = NFHBJLEJFLL.None;
				}
				value3 |= NFHBJLEJFLL.Down;
				dictionary.set_Item(new Vector2Int(item.x + 1, item.y), value3);
			}
			if (!CJGGMGEDAPJ.Contains(new Vector2Int(item.x - 1, item.y)))
			{
				if (!dictionary.TryGetValue(new Vector2Int(item.x, item.y), out var value4))
				{
					value4 = NFHBJLEJFLL.None;
				}
				value4 |= NFHBJLEJFLL.Left;
				dictionary.set_Item(new Vector2Int(item.x, item.y), value4);
			}
		}
		NFHBJLEJFLL nFHBJLEJFLL = NFHBJLEJFLL.None;
		List<Vector3[]> list = new List<Vector3[]>();
		int num = 0;
		while (dictionary.Count > 0)
		{
			List<Vector3> list2 = new List<Vector3>(Mathf.ClosestPowerOfTwo(dictionary.Count));
			KeyValuePair<Vector2Int, NFHBJLEJFLL> keyValuePair = dictionary.First();
			Vector2Int JJBBPAKODEP = keyValuePair.Key;
			list2.Add(CDCJCPBBPOF(JJBBPAKODEP));
			NFHBJLEJFLL value5 = keyValuePair.Value;
			nFHBJLEJFLL = LAFGIGMAAPH(ref JJBBPAKODEP, value5);
			value5 &= ~nFHBJLEJFLL;
			list2.Add(CDCJCPBBPOF(JJBBPAKODEP));
			if (value5 == NFHBJLEJFLL.None)
			{
				dictionary.Remove(keyValuePair.Key);
			}
			else
			{
				dictionary.set_Item(keyValuePair.Key, value5);
			}
			while (dictionary.TryGetValue(JJBBPAKODEP, out value5))
			{
				nFHBJLEJFLL = KGJIMFKJCGH(nFHBJLEJFLL);
				Vector2Int key = JJBBPAKODEP;
				if (value5.BEBNEFOFODJ(nFHBJLEJFLL))
				{
					LAFGIGMAAPH(ref JJBBPAKODEP, nFHBJLEJFLL);
				}
				else
				{
					nFHBJLEJFLL = LAFGIGMAAPH(ref JJBBPAKODEP, value5);
				}
				list2.Add(CDCJCPBBPOF(JJBBPAKODEP));
				value5 &= ~nFHBJLEJFLL;
				if (value5 == NFHBJLEJFLL.None)
				{
					dictionary.Remove(key);
				}
				else
				{
					dictionary.set_Item(key, value5);
				}
			}
			list2 = AJOOKCLJMAP.BFFCPFJKDBG(list2, smoothSample, smoothArg, 0f, EIJJJNEBLLN: true);
			for (int i = 1; i < list2.Count; i++)
			{
				Debug.DrawLine(list2.get_Item(i), list2.get_Item(i - 1), DebugCenter.JNAOEIEMMII(list.Count), 10f);
			}
			list.Add(list2.ToArray());
			num += list2.Count - 1;
		}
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
		Vector3[] array = new Vector3[(num + list.Count) * 2];
		Vector3[] normals = new Vector3[(num + list.Count) * 2];
		Vector2[] array2 = new Vector2[(num + list.Count) * 2];
		int[] array3 = new int[num * 6];
		int num2 = 0;
		int num3 = 0;
		Vector3 vector = new Vector3(0f, height, 0f);
		for (int j = 0; j < list.Count; j++)
		{
			Vector3[] array4 = list.get_Item(j);
			float num4 = array4.Length - 1;
			for (int k = 0; k < array4.Length; k++)
			{
				int num5 = num2 + k * 2;
				array[num5] = array4[k];
				array[num5 + 1] = array4[k] + vector;
				array2[num5] = new Vector2((float)k / num4, 0f);
				array2[num5 + 1] = new Vector2((float)k / num4, 1f);
				int num6 = num3 + k * 6;
				if (k < array4.Length - 1)
				{
					array3[num6] = num5;
					array3[num6 + 1] = num5 + 3;
					array3[num6 + 2] = num5 + 1;
					array3[num6 + 3] = num5;
					array3[num6 + 4] = num5 + 2;
					array3[num6 + 5] = num5 + 3;
				}
			}
			num3 += (array4.Length - 1) * 6;
			num2 += array4.Length * 2;
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = normals;
		mesh.uv = array2;
		mesh.triangles = array3;
		mesh.RecalculateNormals();
		meshFilter.mesh = mesh;
	}

	private NFHBJLEJFLL NGKLLNEMGID(NFHBJLEJFLL IKEGEMHHBDA, Dictionary<Vector2Int, NFHBJLEJFLL> JEIPODLBIJA, Vector2Int NPCCFMGCDCI)
	{
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Up))
		{
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y - 1)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y - 1)) == NFHBJLEJFLL.Left)
			{
				return NFHBJLEJFLL.Left;
			}
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y + 1)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y + 1)) == NFHBJLEJFLL.Right)
			{
				return NFHBJLEJFLL.Right;
			}
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Right))
		{
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x - 1, NPCCFMGCDCI.y)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x - 1, NPCCFMGCDCI.y)) == NFHBJLEJFLL.Up)
			{
				return NFHBJLEJFLL.Up;
			}
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x + 1, NPCCFMGCDCI.y)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x + 1, NPCCFMGCDCI.y)) == NFHBJLEJFLL.Down)
			{
				return NFHBJLEJFLL.Down;
			}
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Down))
		{
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y + 1)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y + 1)) == NFHBJLEJFLL.Right)
			{
				return NFHBJLEJFLL.Right;
			}
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y - 1)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x, NPCCFMGCDCI.y - 1)) == NFHBJLEJFLL.Left)
			{
				return NFHBJLEJFLL.Left;
			}
		}
		if (IKEGEMHHBDA.BEBNEFOFODJ(NFHBJLEJFLL.Left))
		{
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x + 1, NPCCFMGCDCI.y)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x + 1, NPCCFMGCDCI.y)) == NFHBJLEJFLL.Down)
			{
				return NFHBJLEJFLL.Down;
			}
			if (JEIPODLBIJA.ContainsKey(new Vector2Int(NPCCFMGCDCI.x - 1, NPCCFMGCDCI.y)) && JEIPODLBIJA.get_Item(new Vector2Int(NPCCFMGCDCI.x - 1, NPCCFMGCDCI.y)) == NFHBJLEJFLL.Up)
			{
				return NFHBJLEJFLL.Up;
			}
		}
		return NFHBJLEJFLL.None;
	}

	public void GCOIBHGFMOC()
	{
		CJGGMGEDAPJ.Clear();
		OMLAFHKCOJG.Clear();
		BNLNEKNHLOM = 0;
	}

	private void NCGJKAGAJMG(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		BEAFKECEMOP.Add(new Vector2Int(MDLJCPCEJCM, JNMGEKPDOCF));
	}

	private NFHBJLEJFLL LAFGIGMAAPH(ref Vector2Int JJBBPAKODEP, NFHBJLEJFLL PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB.BEBNEFOFODJ(NFHBJLEJFLL.Up))
		{
			JJBBPAKODEP.x++;
			return NFHBJLEJFLL.Up;
		}
		if (PAPJDGEPNMB.BEBNEFOFODJ(NFHBJLEJFLL.Right))
		{
			JJBBPAKODEP.y--;
			return NFHBJLEJFLL.Right;
		}
		if (PAPJDGEPNMB.BEBNEFOFODJ(NFHBJLEJFLL.Down))
		{
			JJBBPAKODEP.x--;
			return NFHBJLEJFLL.Down;
		}
		if (PAPJDGEPNMB.BEBNEFOFODJ(NFHBJLEJFLL.Left))
		{
			JJBBPAKODEP.y++;
			return NFHBJLEJFLL.Left;
		}
		throw new NotSupportedException("错误的数据");
	}

	private NFHBJLEJFLL KGJIMFKJCGH(NFHBJLEJFLL IKEGEMHHBDA)
	{
		return IKEGEMHHBDA switch
		{
			NFHBJLEJFLL.Up => NFHBJLEJFLL.Right, 
			NFHBJLEJFLL.Right => NFHBJLEJFLL.Down, 
			NFHBJLEJFLL.Down => NFHBJLEJFLL.Left, 
			NFHBJLEJFLL.Left => NFHBJLEJFLL.Up, 
			_ => NFHBJLEJFLL.None, 
		};
	}

	private void KOPEFMIMJMK()
	{
		CJGGMGEDAPJ.Clear();
		for (int i = 0; i < testGrid.Count; i++)
		{
			DLNDBBIBGJH(testGrid.get_Item(i).x, testGrid.get_Item(i).y);
		}
		OOJMCKNLEAC();
	}
}
