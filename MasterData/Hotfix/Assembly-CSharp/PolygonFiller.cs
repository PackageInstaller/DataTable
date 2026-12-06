using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PolygonFiller : MonoBehaviour
{
	public enum NPKFOJFOFLL
	{
		Greedy,
		Scanline,
		Optimized
	}

	public class JJPLKEJIMCC
	{
		public Vector2 OEKBDIEELED;

		public float FGCMPAFPBJP;

		public float KABDNJFGKME;

		public List<Vector2Int> DOFGKEBPGCE = new List<Vector2Int>();

		public JJPLKEJIMCC(float FGCMPAFPBJP, float KABDNJFGKME, Vector2 OEKBDIEELED)
		{
			this.FGCMPAFPBJP = FGCMPAFPBJP;
			this.KABDNJFGKME = KABDNJFGKME;
			this.OEKBDIEELED = OEKBDIEELED;
		}
	}

	public class IFPLKLPGLAH
	{
		public Vector2Int OPADFCOKLIM;

		public bool NFAPDMAILMP;

		public bool OPDMJBGCOEP;

		public Vector2 NMKNAJPAIIM;

		public IFPLKLPGLAH(Vector2Int HIBJHKBGELE, Vector2 MJKKFAGFKPA, bool NIKLLLOMOAG)
		{
			OPADFCOKLIM = HIBJHKBGELE;
			NMKNAJPAIIM = MJKKFAGFKPA;
			NFAPDMAILMP = NIKLLLOMOAG;
			OPDMJBGCOEP = false;
		}
	}

	private float FMMAHNKCEEA = 1f;

	private float BAJNPKNIPKO = 1f;

	private float KLCPEBDGJAM = 100f;

	private string MLLFNEMKFHL = "FilledBox_";

	[SerializeField]
	[Header("合并设置")]
	private bool enableMerge = true;

	[SerializeField]
	private NPKFOJFOFLL mergeAlgorithm;

	[SerializeField]
	private int maxMergeSize = 100;

	[SerializeField]
	private float mergeThreshold = 0.95f;

	[Header("边界安全")]
	[SerializeField]
	private bool ensureFullInside = true;

	[SerializeField]
	private float safetyMargin = 0.01f;

	private List<GameObject> CNMBJBMNFKP = new List<GameObject>();

	private List<JJPLKEJIMCC> BDFENGABKGA = new List<JJPLKEJIMCC>();

	private JJPLKEJIMCC JNOLHOGAHCH(IFPLKLPGLAH[,] JCMPGFFGENB, int KHBJPMGNHOC, int PHCOPNJPPOE, Vector2 KIPGBLGJBJP)
	{
		int length = JCMPGFFGENB.GetLength(0);
		int length2 = JCMPGFFGENB.GetLength(1);
		if (KHBJPMGNHOC < 0 || KHBJPMGNHOC >= length || PHCOPNJPPOE < 0 || PHCOPNJPPOE >= length2)
		{
			Debug.LogWarning($"起始点({KHBJPMGNHOC}, {PHCOPNJPPOE})超出网格范围({length}, {length2})");
			return null;
		}
		if (JCMPGFFGENB[KHBJPMGNHOC, PHCOPNJPPOE] == null || !JCMPGFFGENB[KHBJPMGNHOC, PHCOPNJPPOE].NFAPDMAILMP || JCMPGFFGENB[KHBJPMGNHOC, PHCOPNJPPOE].OPDMJBGCOEP)
		{
			return null;
		}
		int num = 1;
		int num2 = 1;
		for (int i = 1; KHBJPMGNHOC + i < length; i++)
		{
			int num3 = KHBJPMGNHOC + i;
			if (num3 >= length || num3 < 0 || JCMPGFFGENB[num3, PHCOPNJPPOE] == null || !JCMPGFFGENB[num3, PHCOPNJPPOE].NFAPDMAILMP || JCMPGFFGENB[num3, PHCOPNJPPOE].OPDMJBGCOEP)
			{
				break;
			}
			num = i + 1;
		}
		for (int j = 1; PHCOPNJPPOE + j < length2; j++)
		{
			bool flag = true;
			int num4 = PHCOPNJPPOE + j;
			for (int k = 0; k < num; k++)
			{
				int num5 = KHBJPMGNHOC + k;
				if (num5 >= length || num5 < 0 || num4 >= length2 || num4 < 0)
				{
					flag = false;
					break;
				}
				if (JCMPGFFGENB[num5, num4] == null || !JCMPGFFGENB[num5, num4].NFAPDMAILMP || JCMPGFFGENB[num5, num4].OPDMJBGCOEP)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			num2 = j + 1;
		}
		if (num <= 0 || num2 <= 0)
		{
			Debug.LogWarning($"无效区域尺寸：宽度{num}, 深度{num2}");
			return null;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		for (int l = 0; l < num; l++)
		{
			for (int m = 0; m < num2; m++)
			{
				int num6 = KHBJPMGNHOC + l;
				int num7 = PHCOPNJPPOE + m;
				if (num6 < 0 || num6 >= length || num7 < 0 || num7 >= length2)
				{
					Debug.LogError($"尝试记录越界单元格({num6}, {num7})，网格尺寸({length}, {length2})");
				}
				else
				{
					list.Add(new Vector2Int(num6, num7));
				}
			}
		}
		if (list.Count == 0)
		{
			Debug.LogWarning("区域没有有效单元格");
			return null;
		}
		return new JJPLKEJIMCC(OEKBDIEELED: new Vector2(KIPGBLGJBJP.x + ((float)KHBJPMGNHOC + (float)num / 2f) * FMMAHNKCEEA, KIPGBLGJBJP.y + ((float)PHCOPNJPPOE + (float)num2 / 2f) * BAJNPKNIPKO), FGCMPAFPBJP: (float)num * FMMAHNKCEEA, KABDNJFGKME: (float)num2 * BAJNPKNIPKO)
		{
			DOFGKEBPGCE = list
		};
	}

	private bool GMHBAFFDEFC(JJPLKEJIMCC FMBEBDBNGBD, JJPLKEJIMCC PENBAOKPBEI)
	{
		Vector2Int vector2Int = MICGIOECCPO(FMBEBDBNGBD);
		Vector2Int vector2Int2 = NFBLANBHOIO(FMBEBDBNGBD);
		Vector2Int vector2Int3 = MICGIOECCPO(PENBAOKPBEI);
		Vector2Int vector2Int4 = NFBLANBHOIO(PENBAOKPBEI);
		bool num = (vector2Int2.x + 1 == vector2Int3.x || vector2Int4.x + 1 == vector2Int.x) && vector2Int.y <= vector2Int4.y && vector2Int2.y >= vector2Int3.y;
		bool flag = (vector2Int2.y + 1 == vector2Int3.y || vector2Int4.y + 1 == vector2Int.y) && vector2Int.x <= vector2Int4.x && vector2Int2.x >= vector2Int3.x;
		return num | flag;
	}

	private IFPLKLPGLAH[,] BMGANLGPHGO(List<Vector3> KAEMPIDEFDO, Vector2 KIPGBLGJBJP, Vector2 KCOBHCJELJM)
	{
		int num = Mathf.FloorToInt((KCOBHCJELJM.x - KIPGBLGJBJP.x) / FMMAHNKCEEA);
		int num2 = Mathf.FloorToInt((KCOBHCJELJM.y - KIPGBLGJBJP.y) / BAJNPKNIPKO);
		IFPLKLPGLAH[,] array = new IFPLKLPGLAH[num, num2];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Vector2 vector = new Vector2(KIPGBLGJBJP.x + (float)i * FMMAHNKCEEA + FMMAHNKCEEA / 2f, KIPGBLGJBJP.y + (float)j * BAJNPKNIPKO + BAJNPKNIPKO / 2f);
				bool nIKLLLOMOAG = OJMPEPJKKLA(vector, KAEMPIDEFDO);
				array[i, j] = new IFPLKLPGLAH(new Vector2Int(i, j), vector, nIKLLLOMOAG);
			}
		}
		return array;
	}

	private void DNNALCHNIBP(List<Vector3> KAEMPIDEFDO, out Vector2 KIPGBLGJBJP, out Vector2 KCOBHCJELJM)
	{
		KIPGBLGJBJP = new Vector2(float.MaxValue, float.MaxValue);
		KCOBHCJELJM = new Vector2(float.MinValue, float.MinValue);
		foreach (Vector3 item in KAEMPIDEFDO)
		{
			if (item.x < KIPGBLGJBJP.x)
			{
				KIPGBLGJBJP.x = item.x;
			}
			if (item.z < KIPGBLGJBJP.y)
			{
				KIPGBLGJBJP.y = item.z;
			}
			if (item.x > KCOBHCJELJM.x)
			{
				KCOBHCJELJM.x = item.x;
			}
			if (item.z > KCOBHCJELJM.y)
			{
				KCOBHCJELJM.y = item.z;
			}
		}
	}

	private List<JJPLKEJIMCC> KLIMHFNMOHC(IFPLKLPGLAH[,] JCMPGFFGENB, Vector2 KIPGBLGJBJP)
	{
		List<JJPLKEJIMCC> list = KNGEOMEPHHP(JCMPGFFGENB, KIPGBLGJBJP);
		bool flag;
		do
		{
			flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				for (int j = i + 1; j < list.Count; j++)
				{
					if (KFCMLLCLKKD(list.get_Item(i), list.get_Item(j), JCMPGFFGENB))
					{
						list.set_Item(i, CPDEDDDNDMN(list.get_Item(i), list.get_Item(j), KIPGBLGJBJP));
						list.RemoveAt(j);
						flag = true;
						j--;
					}
				}
			}
		}
		while (flag && list.Count > 1);
		return list;
	}

	private List<JJPLKEJIMCC> MIDFCPIFKAO(IFPLKLPGLAH[,] JCMPGFFGENB, Vector2 KIPGBLGJBJP)
	{
		List<JJPLKEJIMCC> result = new List<JJPLKEJIMCC>();
		switch (mergeAlgorithm)
		{
		case NPKFOJFOFLL.Greedy:
			result = KNGEOMEPHHP(JCMPGFFGENB, KIPGBLGJBJP);
			break;
		case NPKFOJFOFLL.Scanline:
			result = MHFGMHCOMJK(JCMPGFFGENB, KIPGBLGJBJP);
			break;
		case NPKFOJFOFLL.Optimized:
			result = KLIMHFNMOHC(JCMPGFFGENB, KIPGBLGJBJP);
			break;
		}
		return result;
	}

	private void JCONGPJCAPF(Transform HPJNLNJFDIB)
	{
		for (int i = 0; i < BDFENGABKGA.Count; i++)
		{
			JJPLKEJIMCC jJPLKEJIMCC = BDFENGABKGA.get_Item(i);
			ECMCBDILAMH(jJPLKEJIMCC.OEKBDIEELED, jJPLKEJIMCC.FGCMPAFPBJP, jJPLKEJIMCC.KABDNJFGKME, HPJNLNJFDIB, i);
		}
	}

	private Vector2Int NFBLANBHOIO(JJPLKEJIMCC OFFJPDGKNDL)
	{
		if (OFFJPDGKNDL.DOFGKEBPGCE.Count == 0)
		{
			return Vector2Int.zero;
		}
		Vector2Int result = OFFJPDGKNDL.DOFGKEBPGCE.get_Item(0);
		foreach (Vector2Int item in OFFJPDGKNDL.DOFGKEBPGCE)
		{
			result.x = Mathf.Max(result.x, item.x);
			result.y = Mathf.Max(result.y, item.y);
		}
		return result;
	}

	private JJPLKEJIMCC CPDEDDDNDMN(JJPLKEJIMCC FMBEBDBNGBD, JJPLKEJIMCC PENBAOKPBEI, Vector2 KIPGBLGJBJP)
	{
		Vector2Int vector2Int = MICGIOECCPO(FMBEBDBNGBD);
		Vector2Int vector2Int2 = NFBLANBHOIO(FMBEBDBNGBD);
		Vector2Int vector2Int3 = MICGIOECCPO(PENBAOKPBEI);
		Vector2Int vector2Int4 = NFBLANBHOIO(PENBAOKPBEI);
		Vector2Int vector2Int5 = new Vector2Int(Mathf.Min(vector2Int.x, vector2Int3.x), Mathf.Min(vector2Int.y, vector2Int3.y));
		Vector2Int vector2Int6 = new Vector2Int(Mathf.Max(vector2Int2.x, vector2Int4.x), Mathf.Max(vector2Int2.y, vector2Int4.y));
		int num = vector2Int6.x - vector2Int5.x + 1;
		int num2 = vector2Int6.y - vector2Int5.y + 1;
		List<Vector2Int> list = new List<Vector2Int>();
		list.AddRange(FMBEBDBNGBD.DOFGKEBPGCE);
		list.AddRange(PENBAOKPBEI.DOFGKEBPGCE);
		return new JJPLKEJIMCC(OEKBDIEELED: new Vector2(KIPGBLGJBJP.x + ((float)vector2Int5.x + (float)num / 2f) * FMMAHNKCEEA, KIPGBLGJBJP.y + ((float)vector2Int5.y + (float)num2 / 2f) * BAJNPKNIPKO), FGCMPAFPBJP: (float)num * FMMAHNKCEEA, KABDNJFGKME: (float)num2 * BAJNPKNIPKO)
		{
			DOFGKEBPGCE = list
		};
	}

	private void GOLLAPGMFDH(Vector3 ANDDEMIPBPJ, Transform NMMILDIJDLE, int JFDBEBMJNEE)
	{
		GameObject gameObject = new GameObject($"{MLLFNEMKFHL}{JFDBEBMJNEE}");
		gameObject.transform.parent = NMMILDIJDLE;
		gameObject.transform.localPosition = ANDDEMIPBPJ;
		gameObject.transform.localRotation = Quaternion.identity;
		NavMeshModifierVolume navMeshModifierVolume = gameObject.AddComponent<NavMeshModifierVolume>();
		navMeshModifierVolume.MICLJJNHJEA = new Vector3(FMMAHNKCEEA, KLCPEBDGJAM, BAJNPKNIPKO);
		navMeshModifierVolume.OEKBDIEELED = Vector3.zero;
		navMeshModifierVolume.FHPEIBHNCNJ = 1;
		CNMBJBMNFKP.Add(gameObject);
	}

	private int PCHDOBHOFGO(IFPLKLPGLAH[,] JCMPGFFGENB, int KHBJPMGNHOC, int PHCOPNJPPOE, int OFAEOJHGKOL, int MENDHHJJFCJ, int NKAEECCMBGO, int LNLMDDNINPO)
	{
		if (JCMPGFFGENB == null || NKAEECCMBGO <= 0 || LNLMDDNINPO <= 0)
		{
			return 0;
		}
		if (KHBJPMGNHOC < 0 || KHBJPMGNHOC >= NKAEECCMBGO || PHCOPNJPPOE < 0 || PHCOPNJPPOE >= LNLMDDNINPO)
		{
			return 0;
		}
		int num = Mathf.Min(OFAEOJHGKOL, NKAEECCMBGO - KHBJPMGNHOC);
		int num2 = Mathf.Min(MENDHHJJFCJ, LNLMDDNINPO - PHCOPNJPPOE);
		if (num <= 0 || num2 <= 0)
		{
			return 0;
		}
		for (int num3 = num; num3 >= 1; num3--)
		{
			bool flag = true;
			for (int i = 0; i < num2; i++)
			{
				int num4 = PHCOPNJPPOE + i;
				if (num4 < 0 || num4 >= LNLMDDNINPO)
				{
					flag = false;
					break;
				}
				for (int j = 0; j < num3; j++)
				{
					int num5 = KHBJPMGNHOC + j;
					if (num5 < 0 || num5 >= NKAEECCMBGO)
					{
						flag = false;
						break;
					}
					IFPLKLPGLAH iFPLKLPGLAH = JCMPGFFGENB[num5, num4];
					if (iFPLKLPGLAH == null || !iFPLKLPGLAH.NFAPDMAILMP || iFPLKLPGLAH.OPDMJBGCOEP)
					{
						flag = false;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
			}
			if (flag)
			{
				return num3;
			}
		}
		return 0;
	}

	public void MCAJDBKABIB(List<Vector3> KAEMPIDEFDO, Transform HPJNLNJFDIB, float GNPBLFGJKDM)
	{
		if (KAEMPIDEFDO != null && KAEMPIDEFDO.Count >= 3 && !(HPJNLNJFDIB == null))
		{
			BAJNPKNIPKO = GNPBLFGJKDM;
			FMMAHNKCEEA = GNPBLFGJKDM;
			MGAILJPCLJE(HPJNLNJFDIB);
			CNMBJBMNFKP.Clear();
			BDFENGABKGA.Clear();
			List<Vector3> kAEMPIDEFDO = LPGJEMGMPAC(KAEMPIDEFDO, HPJNLNJFDIB);
			DNNALCHNIBP(kAEMPIDEFDO, out var KIPGBLGJBJP, out var KCOBHCJELJM);
			IFPLKLPGLAH[,] array = BMGANLGPHGO(kAEMPIDEFDO, KIPGBLGJBJP, KCOBHCJELJM);
			Debug.LogError($"多边形边界：{array.LongLength} - {array.Length}");
			if (enableMerge)
			{
				BDFENGABKGA = MIDFCPIFKAO(array, KIPGBLGJBJP);
				JCONGPJCAPF(HPJNLNJFDIB);
			}
			else
			{
				FIBOMNGPBPG(array, KIPGBLGJBJP, HPJNLNJFDIB);
			}
			Debug.Log($"填充完成！生成 {CNMBJBMNFKP.Count} 个长方体。");
			if (enableMerge && BDFENGABKGA.Count > 0)
			{
				int num = HHMCGDELCKJ(array);
				Debug.Log($"合并前：{num} 个单元格，合并后：{BDFENGABKGA.Count} 个区域，减少 {(1f - (float)BDFENGABKGA.Count / (float)num) * 100f:F1}%");
			}
		}
	}

	private List<Vector3> LPGJEMGMPAC(List<Vector3> OBJHPBPDPCP, Transform NMMILDIJDLE)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 item2 in OBJHPBPDPCP)
		{
			Vector3 item = NMMILDIJDLE.InverseTransformPoint(item2);
			list.Add(item);
		}
		return list;
	}

	private JJPLKEJIMCC OEPBKCELCPB(IFPLKLPGLAH[,] JCMPGFFGENB, int KHBJPMGNHOC, int PHCOPNJPPOE, int DKOKGJJDPBC, Vector2 KIPGBLGJBJP)
	{
		int length = JCMPGFFGENB.GetLength(0);
		int length2 = JCMPGFFGENB.GetLength(1);
		if (KHBJPMGNHOC < 0 || KHBJPMGNHOC >= length || PHCOPNJPPOE < 0 || PHCOPNJPPOE >= length2)
		{
			Debug.LogWarning($"起始点({KHBJPMGNHOC}, {PHCOPNJPPOE})超出网格范围({length}, {length2})");
			return null;
		}
		DKOKGJJDPBC = Mathf.Min(DKOKGJJDPBC, length - KHBJPMGNHOC);
		if (DKOKGJJDPBC <= 0)
		{
			Debug.LogWarning($"区域宽度{DKOKGJJDPBC}无效");
			return null;
		}
		int num = 1;
		bool flag = true;
		while (flag && PHCOPNJPPOE + num < length2)
		{
			int num2 = PHCOPNJPPOE + num;
			for (int i = KHBJPMGNHOC; i < KHBJPMGNHOC + DKOKGJJDPBC && i < length; i++)
			{
				if (i < 0 || i >= length || num2 < 0 || num2 >= length2)
				{
					flag = false;
					break;
				}
				if (JCMPGFFGENB[i, num2] == null || !JCMPGFFGENB[i, num2].NFAPDMAILMP || JCMPGFFGENB[i, num2].OPDMJBGCOEP)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		if (num <= 0)
		{
			Debug.LogWarning($"区域深度{num}无效");
			return null;
		}
		List<Vector2Int> list = new List<Vector2Int>();
		for (int j = KHBJPMGNHOC; j < KHBJPMGNHOC + DKOKGJJDPBC && j < length; j++)
		{
			for (int k = PHCOPNJPPOE; k < PHCOPNJPPOE + num && k < length2; k++)
			{
				if (j < 0 || j >= length || k < 0 || k >= length2)
				{
					Debug.LogError($"尝试访问越界单元格({j}, {k})，网格尺寸({length}, {length2})");
				}
				else if (JCMPGFFGENB[j, k] != null)
				{
					JCMPGFFGENB[j, k].OPDMJBGCOEP = true;
					list.Add(new Vector2Int(j, k));
				}
			}
		}
		if (list.Count == 0)
		{
			Debug.LogWarning("没有有效单元格可标记");
			return null;
		}
		return new JJPLKEJIMCC(OEKBDIEELED: new Vector2(KIPGBLGJBJP.x + ((float)KHBJPMGNHOC + (float)DKOKGJJDPBC / 2f) * FMMAHNKCEEA, KIPGBLGJBJP.y + ((float)PHCOPNJPPOE + (float)num / 2f) * BAJNPKNIPKO), FGCMPAFPBJP: (float)DKOKGJJDPBC * FMMAHNKCEEA, KABDNJFGKME: (float)num * BAJNPKNIPKO)
		{
			DOFGKEBPGCE = list
		};
	}

	private void ECMCBDILAMH(Vector2 NEMECLFODNO, float FGCMPAFPBJP, float KABDNJFGKME, Transform NMMILDIJDLE, int JFDBEBMJNEE)
	{
		Vector3 localPosition = new Vector3(NEMECLFODNO.x, KLCPEBDGJAM / 2f, NEMECLFODNO.y);
		GameObject gameObject = new GameObject($"{MLLFNEMKFHL}Merged_{JFDBEBMJNEE}");
		gameObject.transform.parent = NMMILDIJDLE;
		gameObject.transform.localPosition = localPosition;
		gameObject.transform.localRotation = Quaternion.identity;
		NavMeshModifierVolume navMeshModifierVolume = gameObject.AddComponent<NavMeshModifierVolume>();
		navMeshModifierVolume.MICLJJNHJEA = new Vector3(FGCMPAFPBJP, KLCPEBDGJAM, KABDNJFGKME);
		navMeshModifierVolume.OEKBDIEELED = Vector3.zero;
		navMeshModifierVolume.FHPEIBHNCNJ = 1;
		CNMBJBMNFKP.Add(gameObject);
	}

	private void FIBOMNGPBPG(IFPLKLPGLAH[,] JCMPGFFGENB, Vector2 KIPGBLGJBJP, Transform HPJNLNJFDIB)
	{
		int length = JCMPGFFGENB.GetLength(0);
		int length2 = JCMPGFFGENB.GetLength(1);
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (JCMPGFFGENB[i, j] != null && JCMPGFFGENB[i, j].NFAPDMAILMP)
				{
					Vector2 nMKNAJPAIIM = JCMPGFFGENB[i, j].NMKNAJPAIIM;
					GOLLAPGMFDH(new Vector3(nMKNAJPAIIM.x, (float)length2 / 2f, nMKNAJPAIIM.y), HPJNLNJFDIB, num++);
				}
			}
		}
	}

	private bool KGLOMFIIOEI(Vector2 PLBJLNMMDCI, List<Vector3> KAEMPIDEFDO)
	{
		int num = 0;
		int count = KAEMPIDEFDO.Count;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector = new Vector2(KAEMPIDEFDO.get_Item(i).x, KAEMPIDEFDO.get_Item(i).z);
			Vector2 vector2 = new Vector2(KAEMPIDEFDO.get_Item((i + 1) % count).x, KAEMPIDEFDO.get_Item((i + 1) % count).z);
			if (vector.y > PLBJLNMMDCI.y != vector2.y > PLBJLNMMDCI.y && PLBJLNMMDCI.x < (vector2.x - vector.x) * (PLBJLNMMDCI.y - vector.y) / (vector2.y - vector.y) + vector.x)
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	private List<JJPLKEJIMCC> KNGEOMEPHHP(IFPLKLPGLAH[,] JCMPGFFGENB, Vector2 KIPGBLGJBJP)
	{
		List<JJPLKEJIMCC> list = new List<JJPLKEJIMCC>();
		int length = JCMPGFFGENB.GetLength(0);
		int length2 = JCMPGFFGENB.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (JCMPGFFGENB[i, j] != null)
				{
					JCMPGFFGENB[i, j].OPDMJBGCOEP = false;
				}
			}
		}
		for (int k = 0; k < length; k++)
		{
			for (int l = 0; l < length2; l++)
			{
				if (JCMPGFFGENB[k, l] == null || !JCMPGFFGENB[k, l].NFAPDMAILMP || JCMPGFFGENB[k, l].OPDMJBGCOEP)
				{
					continue;
				}
				JJPLKEJIMCC jJPLKEJIMCC = JNOLHOGAHCH(JCMPGFFGENB, k, l, KIPGBLGJBJP);
				if (jJPLKEJIMCC == null)
				{
					continue;
				}
				list.Add(jJPLKEJIMCC);
				foreach (Vector2Int item in jJPLKEJIMCC.DOFGKEBPGCE)
				{
					if (item.x >= 0 && item.x < length && item.y >= 0 && item.y < length2 && JCMPGFFGENB[item.x, item.y] != null)
					{
						JCMPGFFGENB[item.x, item.y].OPDMJBGCOEP = true;
					}
				}
			}
		}
		return list;
	}

	private Vector2Int MICGIOECCPO(JJPLKEJIMCC OFFJPDGKNDL)
	{
		if (OFFJPDGKNDL.DOFGKEBPGCE.Count == 0)
		{
			return Vector2Int.zero;
		}
		Vector2Int result = OFFJPDGKNDL.DOFGKEBPGCE.get_Item(0);
		foreach (Vector2Int item in OFFJPDGKNDL.DOFGKEBPGCE)
		{
			result.x = Mathf.Min(result.x, item.x);
			result.y = Mathf.Min(result.y, item.y);
		}
		return result;
	}

	private int HHMCGDELCKJ(IFPLKLPGLAH[,] JCMPGFFGENB)
	{
		int num = 0;
		int length = JCMPGFFGENB.GetLength(0);
		int length2 = JCMPGFFGENB.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (JCMPGFFGENB[i, j] != null && JCMPGFFGENB[i, j].NFAPDMAILMP)
				{
					num++;
				}
			}
		}
		return num;
	}

	private bool KFCMLLCLKKD(JJPLKEJIMCC FMBEBDBNGBD, JJPLKEJIMCC PENBAOKPBEI, IFPLKLPGLAH[,] JCMPGFFGENB)
	{
		if (!GMHBAFFDEFC(FMBEBDBNGBD, PENBAOKPBEI))
		{
			return false;
		}
		Vector2Int vector2Int = MICGIOECCPO(FMBEBDBNGBD);
		Vector2Int vector2Int2 = NFBLANBHOIO(FMBEBDBNGBD);
		Vector2Int vector2Int3 = MICGIOECCPO(PENBAOKPBEI);
		Vector2Int vector2Int4 = NFBLANBHOIO(PENBAOKPBEI);
		Vector2Int vector2Int5 = new Vector2Int(Mathf.Min(vector2Int.x, vector2Int3.x), Mathf.Min(vector2Int.y, vector2Int3.y));
		Vector2Int vector2Int6 = new Vector2Int(Mathf.Max(vector2Int2.x, vector2Int4.x), Mathf.Max(vector2Int2.y, vector2Int4.y));
		for (int i = vector2Int5.x; i <= vector2Int6.x; i++)
		{
			for (int j = vector2Int5.y; j <= vector2Int6.y; j++)
			{
				if (i >= 0 && i < JCMPGFFGENB.GetLength(0) && j >= 0 && j < JCMPGFFGENB.GetLength(1))
				{
					if (JCMPGFFGENB[i, j] == null || !JCMPGFFGENB[i, j].NFAPDMAILMP)
					{
						return false;
					}
					continue;
				}
				return false;
			}
		}
		return true;
	}

	private bool OJMPEPJKKLA(Vector2 IHFMPHNAPJB, List<Vector3> KAEMPIDEFDO)
	{
		if (!KGLOMFIIOEI(IHFMPHNAPJB, KAEMPIDEFDO))
		{
			return false;
		}
		if (ensureFullInside)
		{
			Vector2[] array = new Vector2[4]
			{
				IHFMPHNAPJB + new Vector2((0f - FMMAHNKCEEA) / 2f + safetyMargin, (0f - BAJNPKNIPKO) / 2f + safetyMargin),
				IHFMPHNAPJB + new Vector2(FMMAHNKCEEA / 2f - safetyMargin, (0f - BAJNPKNIPKO) / 2f + safetyMargin),
				IHFMPHNAPJB + new Vector2(FMMAHNKCEEA / 2f - safetyMargin, BAJNPKNIPKO / 2f - safetyMargin),
				IHFMPHNAPJB + new Vector2((0f - FMMAHNKCEEA) / 2f + safetyMargin, BAJNPKNIPKO / 2f - safetyMargin)
			};
			foreach (Vector2 pLBJLNMMDCI in array)
			{
				if (!KGLOMFIIOEI(pLBJLNMMDCI, KAEMPIDEFDO))
				{
					return false;
				}
			}
		}
		return true;
	}

	private List<JJPLKEJIMCC> MHFGMHCOMJK(IFPLKLPGLAH[,] JCMPGFFGENB, Vector2 KIPGBLGJBJP)
	{
		List<JJPLKEJIMCC> list = new List<JJPLKEJIMCC>();
		int length = JCMPGFFGENB.GetLength(0);
		int length2 = JCMPGFFGENB.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				if (JCMPGFFGENB[i, j] != null)
				{
					JCMPGFFGENB[i, j].OPDMJBGCOEP = false;
				}
			}
		}
		for (int k = 0; k < length2; k++)
		{
			int num = -1;
			for (int l = 0; l < length; l++)
			{
				if (JCMPGFFGENB[l, k] == null || !JCMPGFFGENB[l, k].NFAPDMAILMP || JCMPGFFGENB[l, k].OPDMJBGCOEP)
				{
					if (num != -1)
					{
						int dKOKGJJDPBC = l - num;
						JJPLKEJIMCC jJPLKEJIMCC = OEPBKCELCPB(JCMPGFFGENB, num, k, dKOKGJJDPBC, KIPGBLGJBJP);
						if (jJPLKEJIMCC != null)
						{
							list.Add(jJPLKEJIMCC);
						}
						num = -1;
					}
				}
				else if (num == -1)
				{
					num = l;
				}
			}
			if (num != -1)
			{
				int dKOKGJJDPBC2 = length - num;
				JJPLKEJIMCC jJPLKEJIMCC2 = OEPBKCELCPB(JCMPGFFGENB, num, k, dKOKGJJDPBC2, KIPGBLGJBJP);
				if (jJPLKEJIMCC2 != null)
				{
					list.Add(jJPLKEJIMCC2);
				}
			}
		}
		return list;
	}

	private void MGAILJPCLJE(Transform NMMILDIJDLE)
	{
		for (int num = NMMILDIJDLE.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(NMMILDIJDLE.GetChild(num).gameObject);
		}
	}
}
