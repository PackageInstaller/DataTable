using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using GF2.FixedMath;
using UnityEngine;

public class LAPHFPGPNCG : OEOECJDKKGM
{
	private struct HGNMNHFMAFO : IComparable
	{
		public Vector3 PLBJLNMMDCI;

		public float MEEPBPJJGMN;

		public int CompareTo(object BPNAMLNEDMJ)
		{
			HGNMNHFMAFO hGNMNHFMAFO = (HGNMNHFMAFO)BPNAMLNEDMJ;
			float num = MEEPBPJJGMN - hGNMNHFMAFO.MEEPBPJJGMN;
			if (Mathf.Approximately(num, 0f))
			{
				return 0;
			}
			if (!(num > 0f))
			{
				return -1;
			}
			return 1;
		}
	}

	public enum ADMKOEIFFIG
	{
		ShortMove,
		LongMove,
		LongFlash,
		ShortFlash
	}

	[CompilerGenerated]
	private sealed class HDCPELDGHBI
	{
		public Vector3 start;

		public HDCPELDGHBI()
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

		internal int KANIJBLBBPG(Vector3 p, Vector3 q)
		{
			if (!((p - start).magnitude - (q - start).magnitude > 0f))
			{
				return -1;
			}
			return 1;
		}
	}

	public static float HHNOCJNINLE = 0.5f;

	private static List<NCNLJOAEJGK> KEAANHFIODA = new List<NCNLJOAEJGK>(32);

	private static List<Vector3> IJFGAOLEKEH = new List<Vector3>();

	private static List<Vector3> LIFNMEIODNE = new List<Vector3>();

	private static BCMOLLNFFII[] APPDJFDCDHB = new BCMOLLNFFII[4]
	{
		BCMOLLNFFII.Dir_Left,
		BCMOLLNFFII.Dir_Right,
		BCMOLLNFFII.Dir_Back,
		BCMOLLNFFII.Dir_Forward
	};

	public static readonly Dictionary<BCMOLLNFFII, (int dx, int dy)> EDGGMIEOGHG = new Dictionary<BCMOLLNFFII, (int, int)>
	{
		{
			BCMOLLNFFII.Dir_Forward,
			(0, 1)
		},
		{
			BCMOLLNFFII.Dir_Right,
			(1, 0)
		},
		{
			BCMOLLNFFII.Dir_Back,
			(0, -1)
		},
		{
			BCMOLLNFFII.Dir_Left,
			(-1, 0)
		},
		{
			BCMOLLNFFII.Dir_Left_Forward,
			(-1, 1)
		},
		{
			BCMOLLNFFII.Dir_Right_Forward,
			(1, 1)
		},
		{
			BCMOLLNFFII.Dir_Left_Back,
			(-1, -1)
		},
		{
			BCMOLLNFFII.Dir_Right_Back,
			(1, -1)
		}
	};

	public static EJMAAEEBJLB[] FMGIACCOBAN(IList<Vector3> GABGJPAJALJ, float KAPFPJGADNO = 0.5f, float LFICOAHPEOD = 1.2f, float KAOLJABIKJG = 15f, float DPKEBIHFAHM = 20f, float GBOCHNIMIFF = 0.01f, Vector3? GAJDJDECLAK = null)
	{
		Vector3[] array = FOPHKLBLEML(GABGJPAJALJ, KAPFPJGADNO, LFICOAHPEOD, KAOLJABIKJG);
		if (array.Length < 2)
		{
			return Array.Empty<EJMAAEEBJLB>();
		}
		int count = GABGJPAJALJ.Count;
		float[] array2 = new float[count];
		for (int i = 1; i < count - 1; i++)
		{
			Vector3 normalized = (GABGJPAJALJ.get_Item(i) - GABGJPAJALJ.get_Item(i - 1)).normalized;
			Vector3 normalized2 = (GABGJPAJALJ.get_Item(i + 1) - GABGJPAJALJ.get_Item(i)).normalized;
			array2[i] = Vector3.SignedAngle(normalized, normalized2, Vector3.up);
		}
		EJMAAEEBJLB[] array3 = new EJMAAEEBJLB[array.Length];
		float num = 6.25f;
		float[] array4 = new float[array.Length];
		for (int j = 1; j < array.Length; j++)
		{
			array4[j] = array4[j - 1] + Vector3.Distance(array[j], array[j - 1]);
		}
		float num2 = array4[array.Length - 1];
		float num3 = num2 * 0.25f;
		for (int k = 0; k < array.Length; k++)
		{
			Vector3 vector;
			if (k != 0)
			{
				vector = ((k != array.Length - 1) ? (array[k + 1] - array[k - 1]).normalized : (array[k] - array[k - 1]).normalized);
			}
			else
			{
				vector = (array[1] - array[0]).normalized;
			}
			if (vector.sqrMagnitude < 0.0001f)
			{
				vector = Vector3.forward;
			}
			float num4 = 0f;
			for (int l = 1; l < count - 1; l++)
			{
				if (!(Mathf.Abs(array2[l]) <= KAOLJABIKJG))
				{
					float num5 = Mathf.Exp((0f - ((array[k].x - GABGJPAJALJ.get_Item(l).x) * (array[k].x - GABGJPAJALJ.get_Item(l).x) + (array[k].z - GABGJPAJALJ.get_Item(l).z) * (array[k].z - GABGJPAJALJ.get_Item(l).z))) / num);
					float num6 = Mathf.Clamp01(Mathf.Abs(array2[l]) / 120f);
					float num7 = DPKEBIHFAHM * num6 * num5;
					num4 += Mathf.Sign(array2[l]) * num7;
				}
			}
			Vector3 a = Quaternion.Euler(0f, num4, 0f) * vector;
			if (GAJDJDECLAK.HasValue)
			{
				float num8 = num2 - array4[k];
				float num9 = Mathf.Clamp01(1f - num8 / num3);
				if (num9 > 0f)
				{
					a = Vector3.Slerp(a, GAJDJDECLAK.Value, num9);
				}
			}
			Vector3 oPADFCOKLIM = array[k];
			if (oPADFCOKLIM.y < GBOCHNIMIFF)
			{
				oPADFCOKLIM.y = GBOCHNIMIFF;
			}
			array3[k] = new EJMAAEEBJLB
			{
				OPADFCOKLIM = oPADFCOKLIM,
				KJHBGFCCFCE = a.normalized
			};
		}
		return array3;
	}

	public static bool POHCBCPNDAJ(PJMCJFAEDFP MCFCFONAKIL, GEOBAEMHBHB IODBNOAGLBD, NCNLJOAEJGK FOGGPDJOKBP, Vector3 FIBDDINBFMG, bool AIEFNGJIHOA)
	{
		if (FIBDDINBFMG == Vector3.forward)
		{
			if (AIEFNGJIHOA)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)(FOGGPDJOKBP.HMAFMFPMMAA - 1), FOGGPDJOKBP.PDJKLHDPGMC);
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eLeft) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
			else
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)(FOGGPDJOKBP.HMAFMFPMMAA + 1), FOGGPDJOKBP.PDJKLHDPGMC);
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eRight) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
		}
		if (FIBDDINBFMG == Vector3.back)
		{
			if (AIEFNGJIHOA)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)(FOGGPDJOKBP.HMAFMFPMMAA + 1), FOGGPDJOKBP.PDJKLHDPGMC);
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eRight) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
			else
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)(FOGGPDJOKBP.HMAFMFPMMAA - 1), FOGGPDJOKBP.PDJKLHDPGMC);
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eLeft) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
		}
		if (FIBDDINBFMG == Vector3.right)
		{
			if (AIEFNGJIHOA)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(FOGGPDJOKBP.HMAFMFPMMAA, (ushort)(FOGGPDJOKBP.PDJKLHDPGMC + 1));
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eUp) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
			else
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(FOGGPDJOKBP.HMAFMFPMMAA, (ushort)(FOGGPDJOKBP.PDJKLHDPGMC - 1));
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eDown) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
		}
		if (FIBDDINBFMG == Vector3.left)
		{
			if (AIEFNGJIHOA)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(FOGGPDJOKBP.HMAFMFPMMAA, (ushort)(FOGGPDJOKBP.PDJKLHDPGMC - 1));
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eDown) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
			else
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(FOGGPDJOKBP.HMAFMFPMMAA, (ushort)(FOGGPDJOKBP.PDJKLHDPGMC + 1));
				if ((!FOGGPDJOKBP.BEKHOLNEJPB && nCNLJOAEJGK != null && nCNLJOAEJGK.BEKHOLNEJPB) || IODBNOAGLBD.PPPNJMKFDJB(FOGGPDJOKBP.GPNEDNDNELJ, PHIKKEPADGA.eUp) || (nCNLJOAEJGK != null && IODBNOAGLBD.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ)))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool IJBCFCJEOHP(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED)
	{
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		KCKGMGEBCLM(MCFCFONAKIL, list, OEKBDIEELED, 1f);
		for (int i = 0; i < list.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = list.get_Item(i);
			if (nCNLJOAEJGK.GPNEDNDNELJ != OEKBDIEELED.GPNEDNDNELJ && !(OEKBDIEELED.BEKHOLNEJPB ? nCNLJOAEJGK.BEKHOLNEJPB : (!nCNLJOAEJGK.BEKHOLNEJPB)))
			{
				list.Clear();
				global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
				return true;
			}
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		return false;
	}

	public static bool AIEFNGJIHOA(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG, Vector3 KJHBGFCCFCE)
	{
		int num = FGKOBABLIJG.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
		int num2 = FGKOBABLIJG.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA - num2), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC + num));
		int num3 = (OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, IMJEPJKHLDA, nCNLJOAEJGK) ? 2 : 0);
		if (num3 == 0)
		{
			NCNLJOAEJGK fGKOBABLIJG = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA - num2 + num), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC + num + num2));
			num3 = (OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, nCNLJOAEJGK, fGKOBABLIJG) ? 1 : 0);
		}
		NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA + num2), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC - num));
		int num4 = (OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, IMJEPJKHLDA, nCNLJOAEJGK2) ? 2 : 0);
		if (num4 == 0)
		{
			NCNLJOAEJGK fGKOBABLIJG2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA + num2 + num), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC - num + num2));
			num4 = (OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, nCNLJOAEJGK2, fGKOBABLIJG2) ? 1 : 0);
		}
		if (num3 == num4)
		{
			return GLOHNDDICHG.OEOEOIIONHD(new Vector3(num, 0f, num2), KJHBGFCCFCE) < 0f;
		}
		return num3 < num4;
	}

	private static Vector3 EPEEFAAKJJL(IList<Vector3> NGIFFMKPDGO, int JFDBEBMJNEE, float LFICOAHPEOD, float KAOLJABIKJG)
	{
		if (JFDBEBMJNEE <= 0 || JFDBEBMJNEE >= NGIFFMKPDGO.Count - 1)
		{
			return NGIFFMKPDGO.get_Item(JFDBEBMJNEE);
		}
		Vector3 normalized = (NGIFFMKPDGO.get_Item(JFDBEBMJNEE) - NGIFFMKPDGO.get_Item(JFDBEBMJNEE - 1)).normalized;
		Vector3 normalized2 = (NGIFFMKPDGO.get_Item(JFDBEBMJNEE + 1) - NGIFFMKPDGO.get_Item(JFDBEBMJNEE)).normalized;
		float f = Vector3.SignedAngle(normalized, normalized2, Vector3.up);
		if (Mathf.Abs(f) <= KAOLJABIKJG)
		{
			return NGIFFMKPDGO.get_Item(JFDBEBMJNEE);
		}
		Vector3 vector = Vector3.Cross(Vector3.up, normalized).normalized * Mathf.Sign(f);
		float num = Mathf.Clamp01(Mathf.Abs(f) / 120f);
		return NGIFFMKPDGO.get_Item(JFDBEBMJNEE) + vector * LFICOAHPEOD * num;
	}

	public static Vector3[] ALJDBHNNNNI(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, bool OPNIPBFBHLJ, HCEJBJJELAC IODBNOAGLBD, PJMCJFAEDFP MCFCFONAKIL, CCNHLBBPHCM DBIAIFGFHBD, float KKLLNAOJDIL, StageSide ECPLMNIMDGH)
	{
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		List<HGNMNHFMAFO> list2 = global::CBJBMMNFNCJ<List<HGNMNHFMAFO>>.BPNNBLKPKGL();
		List<Vector3> list3 = global::CBJBMMNFNCJ<List<Vector3>>.BPNNBLKPKGL();
		List<Vector3> list4 = global::CBJBMMNFNCJ<List<Vector3>>.BPNNBLKPKGL();
		list2.Clear();
		IJFGAOLEKEH.Clear();
		OEOECJDKKGM.NMINEMCPNMM(CONEILLICCH, JCECOLIPJCB, fix64.MEKONCAOKFG(KKLLNAOJDIL * 2f), MCFCFONAKIL, list);
		float num = OEOECJDKKGM.LCHIKOHPDMJ.AEGDKGKFIEC();
		Vector3 vector = CONEILLICCH;
		vector.y = 0f;
		Vector3 jCECOLIPJCB = JCECOLIPJCB;
		jCECOLIPJCB.y = 0f;
		float num2 = (float)LKPKEOCIFAI.CAHFMCNKGKL.EMLJCGEMFCO;
		float num3 = (float)LKPKEOCIFAI.CAHFMCNKGKL.AFIKPHLNFDD;
		HGNMNHFMAFO oIAPNLFMIFI = default;
		foreach (NCNLJOAEJGK item2 in list)
		{
			list3.Clear();
			list3.Add(new Vector3(item2.DNDDFBCEICN.x - num, 0f, item2.DNDDFBCEICN.z - num));
			list3.Add(new Vector3(item2.DNDDFBCEICN.x + num, 0f, item2.DNDDFBCEICN.z - num));
			list3.Add(new Vector3(item2.DNDDFBCEICN.x + num, 0f, item2.DNDDFBCEICN.z + num));
			list3.Add(new Vector3(item2.DNDDFBCEICN.x - num, 0f, item2.DNDDFBCEICN.z + num));
			AJOOKCLJMAP.BKHBGHMDGAN(vector, jCECOLIPJCB, list3, list4);
			float num4 = (item2.BEKHOLNEJPB ? OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC() : 0f);
			bool flag = true;
			if (OPNIPBFBHLJ)
			{
				if (IODBNOAGLBD.MCFGFBNCNHD(item2.GPNEDNDNELJ))
				{
					num4 += num3;
				}
				flag = false;
			}
			else if (IODBNOAGLBD.IELDPCDONIK(item2.GPNEDNDNELJ) || DBIAIFGFHBD.FNDOPDJKPLK(item2.GPNEDNDNELJ, ECPLMNIMDGH))
			{
				num4 += num2;
				flag = false;
			}
			foreach (Vector3 item3 in list4)
			{
				float num5 = 0f;
				if (flag && IODBNOAGLBD.PPPNJMKFDJB(item2.GPNEDNDNELJ) && IODBNOAGLBD.KBIKDFPICMO(item2.GPNEDNDNELJ, AJOOKCLJMAP.AKDGIOJOCBG(item3 - item2.DNDDFBCEICN), out var PDDNCBMGJHJ))
				{
					num5 = (PDDNCBMGJHJ.FLCALEBFJAH ? 1f : num2);
				}
				oIAPNLFMIFI.PLBJLNMMDCI = new Vector3(item3.x, num4 + num5, item3.z);
				oIAPNLFMIFI.MEEPBPJJGMN = Vector3.Distance(vector, item3);
				AJOOKCLJMAP.DJCNNKIHBNK(list2, oIAPNLFMIFI);
			}
		}
		for (int num6 = list2.Count - 1; num6 > 0; num6--)
		{
			if (Mathf.Abs(list2.get_Item(num6).MEEPBPJJGMN - list2.get_Item(num6 - 1).MEEPBPJJGMN) < 0.1f)
			{
				if (list2.get_Item(num6).PLBJLNMMDCI.y > list2.get_Item(num6 - 1).PLBJLNMMDCI.y)
				{
					list2.RemoveAt(num6 - 1);
				}
				else
				{
					list2.RemoveAt(num6);
				}
			}
		}
		Vector3 vector2 = CONEILLICCH;
		IJFGAOLEKEH.Add(vector2);
		HGNMNHFMAFO item = default;
		item.PLBJLNMMDCI = JCECOLIPJCB;
		item.MEEPBPJJGMN = 0f;
		list2.Add(item);
		Vector3 rhs = JCECOLIPJCB - CONEILLICCH;
		rhs.y = 0f;
		Vector3 normalized = Vector3.Cross(Vector3.up, rhs).normalized;
		for (int i = 0; i < list2.Count; i++)
		{
			if (!(Vector3.Distance(vector2, list2.get_Item(i).PLBJLNMMDCI) > 0.1f))
			{
				continue;
			}
			for (int num7 = IJFGAOLEKEH.Count - 1; num7 > 0; num7--)
			{
				Vector3 vector3 = IJFGAOLEKEH.get_Item(num7) - IJFGAOLEKEH.get_Item(num7 - 1);
				Vector3 to = list2.get_Item(i).PLBJLNMMDCI - IJFGAOLEKEH.get_Item(num7);
				if (!(Vector3.SignedAngle(vector3, to, normalized) < 0f))
				{
					break;
				}
				IJFGAOLEKEH.RemoveAt(num7);
			}
			vector2 = list2.get_Item(i).PLBJLNMMDCI;
			IJFGAOLEKEH.Add(vector2);
		}
		global::CBJBMMNFNCJ<List<HGNMNHFMAFO>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		global::CBJBMMNFNCJ<List<Vector3>>.ReleaseGlobal(list3);
		global::CBJBMMNFNCJ<List<Vector3>>.ReleaseGlobal(list4);
		return IJFGAOLEKEH.ToArray();
	}

	public static bool MFACEHFKONL(int BGFDNEJJOMG, int FELJDGKNPPF, int PJGNGFOCMJI, int MGCLLMDKBCM)
	{
		if (BGFDNEJJOMG == PJGNGFOCMJI && Math.Abs(FELJDGKNPPF - MGCLLMDKBCM) == 1)
		{
			return true;
		}
		if (FELJDGKNPPF == MGCLLMDKBCM && Math.Abs(BGFDNEJJOMG - PJGNGFOCMJI) == 1)
		{
			return true;
		}
		return false;
	}

	private static bool HKOMPAJMKJM(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK OCGEABOCHDJ, NCNLJOAEJGK CPFOHPGIKED)
	{
		if (OCGEABOCHDJ.BEKHOLNEJPB || !CPFOHPGIKED.BEKHOLNEJPB)
		{
			if (OCGEABOCHDJ.BEKHOLNEJPB == CPFOHPGIKED.BEKHOLNEJPB)
			{
				return IODBNOAGLBD.IELDPCDONIK(CPFOHPGIKED.GPNEDNDNELJ);
			}
			return false;
		}
		return true;
	}

	public static NCNLJOAEJGK HKAEIBGLFBN(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK AOFLAPPNEHM, NCNLJOAEJGK MANJADGODGN, BCMOLLNFFII MAFGBGEHLBJ)
	{
		int iMBDBDFDNLH = AOFLAPPNEHM.HMAFMFPMMAA - MANJADGODGN.HMAFMFPMMAA;
		int iMBDBDFDNLH2 = AOFLAPPNEHM.PDJKLHDPGMC - MANJADGODGN.PDJKLHDPGMC;
		return MAFGBGEHLBJ switch
		{
			BCMOLLNFFII.Dir_Back => MCFCFONAKIL.KOABAJHAPNJ((ushort)fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(MANJADGODGN.HMAFMFPMMAA), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH), fix64.EPKHNKHGELH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(180), fix64.Deg2Rad)))), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH2), fix64.GKIGLBAEGCI(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(180), fix64.Deg2Rad)))).MOKLNBFLMFP(), (ushort)fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(MANJADGODGN.PDJKLHDPGMC), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH), fix64.GKIGLBAEGCI(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(180), fix64.Deg2Rad)))), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH2), fix64.EPKHNKHGELH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(180), fix64.Deg2Rad)))).MOKLNBFLMFP()), 
			BCMOLLNFFII.Dir_Left => MCFCFONAKIL.KOABAJHAPNJ((ushort)fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(MANJADGODGN.HMAFMFPMMAA), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH), fix64.EPKHNKHGELH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(90), fix64.Deg2Rad)))), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH2), fix64.GKIGLBAEGCI(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(90), fix64.Deg2Rad)))).MOKLNBFLMFP(), (ushort)fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(MANJADGODGN.PDJKLHDPGMC), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH), fix64.GKIGLBAEGCI(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(90), fix64.Deg2Rad)))), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH2), fix64.EPKHNKHGELH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(90), fix64.Deg2Rad)))).MOKLNBFLMFP()), 
			BCMOLLNFFII.Dir_Right => MCFCFONAKIL.KOABAJHAPNJ((ushort)fix64.LIPKFHHPDOF(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(MANJADGODGN.HMAFMFPMMAA), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH), fix64.EPKHNKHGELH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(-90), fix64.Deg2Rad)))), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH2), fix64.GKIGLBAEGCI(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(-90), fix64.Deg2Rad)))).MOKLNBFLMFP(), (ushort)fix64.PFGINIDOEPH(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(MANJADGODGN.PDJKLHDPGMC), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH), fix64.GKIGLBAEGCI(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(-90), fix64.Deg2Rad)))), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(iMBDBDFDNLH2), fix64.EPKHNKHGELH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(-90), fix64.Deg2Rad)))).MOKLNBFLMFP()), 
			BCMOLLNFFII.Dir_Forward => AOFLAPPNEHM, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public static bool KMICKBIIGBN(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL, HOOKCBGHHLC.MBGFNIEAKDI PMPLKAPKFGI, float KLCPEBDGJAM = 1f)
	{
		bool flag = IMJEPJKHLDA.HIIPEIBDAAI(IEELGIJIDAL);
		OEOECJDKKGM.MAAEMEEONAF(fixV3.MEKONCAOKFG(IMJEPJKHLDA.DNDDFBCEICN), fixV3.MEKONCAOKFG(IEELGIJIDAL.DNDDFBCEICN), MCFCFONAKIL, KEAANHFIODA);
		if (flag)
		{
			foreach (NCNLJOAEJGK kEAANHFIODum in KEAANHFIODA)
			{
				if (MCFCFONAKIL.EFBFMPJJJLE(kEAANHFIODum.GPNEDNDNELJ, IMJEPJKHLDA.DNDDFBCEICN, IEELGIJIDAL.DNDDFBCEICN, IMJEPJKHLDA.BEKHOLNEJPB, PMPLKAPKFGI))
				{
					return true;
				}
			}
		}
		else
		{
			Vector3 cONEILLICCH = IMJEPJKHLDA.DNDDFBCEICN;
			Vector3 jCECOLIPJCB = IEELGIJIDAL.DNDDFBCEICN;
			cONEILLICCH.y = (IMJEPJKHLDA.BEKHOLNEJPB ? OEOECJDKKGM.FHONLPNJDHA : fix64.MEKONCAOKFG(0.01f)).AEGDKGKFIEC() + KLCPEBDGJAM;
			jCECOLIPJCB.y = (IEELGIJIDAL.BEKHOLNEJPB ? OEOECJDKKGM.FHONLPNJDHA : fix64.MEKONCAOKFG(0.01f)).AEGDKGKFIEC() + KLCPEBDGJAM;
			foreach (NCNLJOAEJGK kEAANHFIODum2 in KEAANHFIODA)
			{
				if (MCFCFONAKIL.GKMILDDKFAD(kEAANHFIODum2.GPNEDNDNELJ, cONEILLICCH, jCECOLIPJCB, PMPLKAPKFGI))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static int JBHKONGHDJO(List<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		if (CJGGMGEDAPJ.Count > 1)
		{
			int num = 0;
			for (int i = 1; i < CJGGMGEDAPJ.Count; i++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = CJGGMGEDAPJ.get_Item(i);
				NCNLJOAEJGK nCNLJOAEJGK2 = CJGGMGEDAPJ.get_Item(i - 1);
				num += OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC);
			}
			return num;
		}
		return 0;
	}

	public static bool GNMKPHMABEH(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK AHPBDLGGLLM, NCNLJOAEJGK MELKGBKGDOP)
	{
		if (AHPBDLGGLLM.MFACEHFKONL(MELKGBKGDOP))
		{
			if (IODBNOAGLBD.KBIKDFPICMO(MELKGBKGDOP.GPNEDNDNELJ, GLOHNDDICHG.KPNECDBEKNP(AHPBDLGGLLM.FIKBKOKEOIB - MELKGBKGDOP.FIKBKOKEOIB), out var PDDNCBMGJHJ) && (PDDNCBMGJHJ.MJKKDIJGFNA & PNPHCOMDJDL.eRunOver) != 0)
			{
				return true;
			}
			if (MCFCFONAKIL != null && MCFCFONAKIL.MHOBKGGLGAJ(AHPBDLGGLLM, MELKGBKGDOP))
			{
				return true;
			}
		}
		return false;
	}

	public static Vector3 NFEJFJNKAIG(uint HBHJPAJAFIH)
	{
		ushort num = OEOECJDKKGM.MGPCLHCKCHA(HBHJPAJAFIH);
		return ECODGCKNFCL(new Vector3((int)OEOECJDKKGM.PNLPOAPCPPF(HBHJPAJAFIH), 0f, (int)num));
	}

	private static int BLBACPNCBEA(IReadOnlyList<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		int num = 0;
		for (int i = 2; i < CJGGMGEDAPJ.Count; i++)
		{
			int num2 = CJGGMGEDAPJ.get_Item(i - 1).HMAFMFPMMAA - CJGGMGEDAPJ.get_Item(i - 2).HMAFMFPMMAA;
			int num3 = CJGGMGEDAPJ.get_Item(i - 1).PDJKLHDPGMC - CJGGMGEDAPJ.get_Item(i - 2).PDJKLHDPGMC;
			int num4 = CJGGMGEDAPJ.get_Item(i).HMAFMFPMMAA - CJGGMGEDAPJ.get_Item(i - 1).HMAFMFPMMAA;
			int num5 = CJGGMGEDAPJ.get_Item(i).PDJKLHDPGMC - CJGGMGEDAPJ.get_Item(i - 1).PDJKLHDPGMC;
			if (num2 * num5 != num4 * num3)
			{
				num++;
			}
		}
		return num;
	}

	public static Vector3 ECODGCKNFCL(Vector3 OAIDLDDMEKA)
	{
		return 1.8f * OAIDLDDMEKA + new Vector3(OEOECJDKKGM.LCHIKOHPDMJ.AEGDKGKFIEC(), 0f, OEOECJDKKGM.LCHIKOHPDMJ.AEGDKGKFIEC());
	}

	public static Vector3[] FOPHKLBLEML(IList<Vector3> GABGJPAJALJ, float KAPFPJGADNO = 0.5f, float LFICOAHPEOD = 1.2f, float KAOLJABIKJG = 15f)
	{
		if (GABGJPAJALJ == null || GABGJPAJALJ.Count < 2)
		{
			LIFNMEIODNE.Clear();
			return LIFNMEIODNE.ToArray();
		}
		int count = GABGJPAJALJ.Count;
		LIFNMEIODNE.Clear();
		if (count == 2)
		{
			float num = Vector3.Distance(GABGJPAJALJ.get_Item(0), GABGJPAJALJ.get_Item(1));
			int num2 = Mathf.Max(1, Mathf.CeilToInt(num / KAPFPJGADNO));
			for (int i = 0; i <= num2; i++)
			{
				LIFNMEIODNE.Add(Vector3.Lerp(GABGJPAJALJ.get_Item(0), GABGJPAJALJ.get_Item(1), (float)i / (float)num2));
			}
			return LIFNMEIODNE.ToArray();
		}
		Vector3[] array = new Vector3[count];
		for (int j = 0; j < count; j++)
		{
			array[j] = EPEEFAAKJJL(GABGJPAJALJ, j, LFICOAHPEOD, KAOLJABIKJG);
		}
		for (int k = 0; k < count - 1; k++)
		{
			Vector3 iDFFHLDMBCL = array[Mathf.Max(0, k - 1)];
			Vector3 dHJCDCCAMOA = array[k];
			Vector3 mMDAOCFNNBE = array[k + 1];
			Vector3 gLNHIDAOGFN = array[Mathf.Min(count - 1, k + 2)];
			float num3 = Vector3.Distance(GABGJPAJALJ.get_Item(k), GABGJPAJALJ.get_Item(k + 1));
			int num4 = Mathf.Max(1, Mathf.CeilToInt(num3 / KAPFPJGADNO));
			for (int l = 0; l < num4; l++)
			{
				float gIANBBJADPH = (float)l / (float)num4;
				LIFNMEIODNE.Add(PGOLCFEFOBF(iDFFHLDMBCL, dHJCDCCAMOA, mMDAOCFNNBE, gLNHIDAOGFN, gIANBBJADPH));
			}
		}
		LIFNMEIODNE.Add(array[count - 1]);
		return LIFNMEIODNE.ToArray();
	}

	public static bool EAKPCJEAFDO(Vector3 KJHBGFCCFCE, Vector3 HJLOLBKCMOJ, bool KNDNNFKIAHH, int COEIBHMLEGK, float CPKHPJKCDKC = 135f)
	{
		if (!KNDNNFKIAHH && Vector3.Angle(KJHBGFCCFCE, HJLOLBKCMOJ) > CPKHPJKCDKC)
		{
			return COEIBHMLEGK < 4;
		}
		return false;
	}

	public static void IBLJLOGBMOP(PJMCJFAEDFP MCFCFONAKIL, GEOBAEMHBHB IODBNOAGLBD, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG, NCNLJOAEJGK EGMIODABKIP, float KKLLNAOJDIL, float MJIBEKBAOGB, out Vector3 NKKMGCMFOII, out Vector3 PLDOMCMDAKH)
	{
		Vector3 vector = FGKOBABLIJG.DNDDFBCEICN - IMJEPJKHLDA.DNDDFBCEICN;
		vector.y = 0f;
		vector = vector.normalized;
		Vector3 vector2 = EGMIODABKIP.DNDDFBCEICN - IMJEPJKHLDA.DNDDFBCEICN;
		vector2.y = 0f;
		vector2 = vector2.normalized;
		bool flag = !GLOHNDDICHG.MGIJANNADOK(vector, vector2);
		NKKMGCMFOII = (flag ? new Vector3(0f - vector.z, 0f, vector.x) : new Vector3(vector.z, 0f, 0f - vector.x));
		float num = IANLOEEHLAD(MCFCFONAKIL, IODBNOAGLBD, IMJEPJKHLDA, FGKOBABLIJG, flag);
		Vector3 vector3 = IMJEPJKHLDA.DNDDFBCEICN + vector * Math.Max(num - KKLLNAOJDIL, 0f);
		PLDOMCMDAKH = vector3 + NKKMGCMFOII * MJIBEKBAOGB;
	}

	public static bool PKHDPGEMCCC(NCNLJOAEJGK OCGEABOCHDJ, Vector3 HFEBPMKOPEC, PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, out Vector3 PLCJKMPJGCJ)
	{
		NCNLJOAEJGK[] array = new NCNLJOAEJGK[8]
		{
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x - 1f, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z + 1f)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z + 1f)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x + 1f, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z + 1f)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x + 1f, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x + 1f, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z - 1f)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z - 1f)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x - 1f, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z - 1f)),
			MCFCFONAKIL.KOABAJHAPNJ(new Vector3(OCGEABOCHDJ.FIKBKOKEOIB.x - 1f, 0f, OCGEABOCHDJ.FIKBKOKEOIB.z))
		};
		PLCJKMPJGCJ = HFEBPMKOPEC;
		if (!LNMEKICHMDI(OCGEABOCHDJ, array, IODBNOAGLBD))
		{
			return false;
		}
		if (Mathf.Abs(HFEBPMKOPEC.x) < Mathf.Abs(HFEBPMKOPEC.z))
		{
			if (!HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[1]) && !HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[5]))
			{
				PLCJKMPJGCJ = HLJJOKCEKFK(HFEBPMKOPEC, new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f));
				return true;
			}
			if (!HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[3]) && !HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[7]))
			{
				PLCJKMPJGCJ = HLJJOKCEKFK(HFEBPMKOPEC, new Vector3(1f, 0f, 0f), new Vector3(-1f, 0f, 0f));
				return true;
			}
		}
		else
		{
			if (!HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[3]) && !HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[7]))
			{
				PLCJKMPJGCJ = HLJJOKCEKFK(HFEBPMKOPEC, new Vector3(1f, 0f, 0f), new Vector3(-1f, 0f, 0f));
				return true;
			}
			if (!HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[1]) && !HKOMPAJMKJM(IODBNOAGLBD, OCGEABOCHDJ, array[5]))
			{
				PLCJKMPJGCJ = HLJJOKCEKFK(HFEBPMKOPEC, new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f));
				return true;
			}
		}
		PLCJKMPJGCJ = GLOHNDDICHG.CDEMOFHEOMC(AJOOKCLJMAP.AKDGIOJOCBG(HFEBPMKOPEC));
		return true;
	}

	private static bool EGIKCCNPKAL(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK OCGEABOCHDJ, NCNLJOAEJGK JCEKNOBHHJB, NCNLJOAEJGK JBKHBIJIIMC, NCNLJOAEJGK MPIFFFEIEIH)
	{
		if (OCGEABOCHDJ.BEKHOLNEJPB && !JCEKNOBHHJB.BEKHOLNEJPB)
		{
			return false;
		}
		if (OCGEABOCHDJ.BEKHOLNEJPB || !JCEKNOBHHJB.BEKHOLNEJPB)
		{
			if (!IODBNOAGLBD.IELDPCDONIK(JCEKNOBHHJB.GPNEDNDNELJ) && !IODBNOAGLBD.KBIKDFPICMO(JBKHBIJIIMC.GPNEDNDNELJ, JCEKNOBHHJB.GPNEDNDNELJ, out var PDDNCBMGJHJ))
			{
				return IODBNOAGLBD.KBIKDFPICMO(MPIFFFEIEIH.GPNEDNDNELJ, JCEKNOBHHJB.GPNEDNDNELJ, out PDDNCBMGJHJ);
			}
			return true;
		}
		return true;
	}

	public static float DIKLPLCILFH(NCNLJOAEJGK FEJNILNCPEL, NCNLJOAEJGK BHPNAHLMIHE)
	{
		return OEOECJDKKGM.DIKLPLCILFH(FEJNILNCPEL.FIKBKOKEOIB, BHPNAHLMIHE.FIKBKOKEOIB).AEGDKGKFIEC();
	}

	public static void LKFIODFBJLA(PJMCJFAEDFP MCFCFONAKIL, DNCIBNMFBAA IODBNOAGLBD, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG, bool LGBPPMNMCCD, float KKLLNAOJDIL, out Vector3 NKKMGCMFOII, out Vector3 PLDOMCMDAKH, float MKEMAJFGGCH)
	{
		if (FJFPBNGMIDK.IGNCMCPBHMB(MCFCFONAKIL, IODBNOAGLBD, IMJEPJKHLDA) == 4)
		{
			MKEMAJFGGCH = 0f;
		}
		Vector3 vector = FGKOBABLIJG.DNDDFBCEICN - IMJEPJKHLDA.DNDDFBCEICN;
		vector.y = 0f;
		vector = vector.normalized;
		NKKMGCMFOII = (LGBPPMNMCCD ? new Vector3(0f - vector.z, 0f, vector.x) : new Vector3(vector.z, 0f, 0f - vector.x));
		float num = IANLOEEHLAD(MCFCFONAKIL, IODBNOAGLBD, IMJEPJKHLDA, FGKOBABLIJG, LGBPPMNMCCD);
		PLDOMCMDAKH = IMJEPJKHLDA.DNDDFBCEICN + vector * (num - KKLLNAOJDIL) + NKKMGCMFOII * MKEMAJFGGCH;
	}

	public static string EFHBBNAOFAL(NCNLJOAEJGK AHPBDLGGLLM)
	{
		if (AHPBDLGGLLM.FELNGFMLFCE == null || AHPBDLGGLLM.FELNGFMLFCE.Count <= 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < AHPBDLGGLLM.FELNGFMLFCE.Count; i++)
		{
			stringBuilder.Append(AHPBDLGGLLM.FELNGFMLFCE.get_Item(i).ToString());
			if (i < AHPBDLGGLLM.FELNGFMLFCE.Count - 1)
			{
				stringBuilder.Append(',');
			}
		}
		return stringBuilder.ToString();
	}

	public static void LKFIODFBJLA(PJMCJFAEDFP MCFCFONAKIL, DNCIBNMFBAA IODBNOAGLBD, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG, Vector3 KJHBGFCCFCE, float KKLLNAOJDIL, out Vector3 NKKMGCMFOII, out Vector3 PLDOMCMDAKH, float MKEMAJFGGCH)
	{
		bool lGBPPMNMCCD = AIEFNGJIHOA(MCFCFONAKIL, IODBNOAGLBD, IMJEPJKHLDA, FGKOBABLIJG, KJHBGFCCFCE);
		if (FJFPBNGMIDK.IGNCMCPBHMB(MCFCFONAKIL, IODBNOAGLBD, IMJEPJKHLDA) >= 4)
		{
			MKEMAJFGGCH = 0f;
		}
		LKFIODFBJLA(MCFCFONAKIL, IODBNOAGLBD, IMJEPJKHLDA, FGKOBABLIJG, lGBPPMNMCCD, KKLLNAOJDIL, out NKKMGCMFOII, out PLDOMCMDAKH, MKEMAJFGGCH);
	}

	public static bool KJENKOOJLPO(Vector3 HLGOMBEFJGN, Camera NBKOHMKKJII, float EOKNOOMLGOK = 1f, float FMPEEBGGHIL = 1f)
	{
		Vector3 vector = NBKOHMKKJII.WorldToScreenPoint(HLGOMBEFJGN);
		float num = (float)Screen.width / 2f;
		float num2 = (float)Screen.height / 2f;
		float num3 = (float)Screen.width * EOKNOOMLGOK / 2f;
		float num4 = (float)Screen.height * FMPEEBGGHIL / 2f;
		float num5 = num - num3;
		float num6 = num + num3;
		float num7 = num2 - num4;
		float num8 = num2 + num4;
		if (vector.z < 0f)
		{
			return false;
		}
		if (vector.x >= num5 && vector.x <= num6 && vector.y >= num7 && vector.y <= num8)
		{
			return true;
		}
		return false;
	}

	public static NCNLJOAEJGK PFJANLCDNIM(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED, BCMOLLNFFII MAFGBGEHLBJ, MDLAPELBHNA GLOMABFJPLO)
	{
		if (!EDGGMIEOGHG.TryGetValue(MAFGBGEHLBJ, out (int, int) value))
		{
			return null;
		}
		NCNLJOAEJGK nCNLJOAEJGK = OEKBDIEELED;
		while (nCNLJOAEJGK != null)
		{
			int num = nCNLJOAEJGK.HMAFMFPMMAA + value.Item1;
			int num2 = nCNLJOAEJGK.PDJKLHDPGMC + value.Item2;
			if (num < 0 || num > MCFCFONAKIL.KCEBGBAJOJJ || num2 < 0 || num2 > MCFCFONAKIL.AFLNLPINBHC)
			{
				return null;
			}
			uint iHCHOJFOAAJ = OEOECJDKKGM.OOMJHFMKNCA((ushort)num, (ushort)num2);
			nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(iHCHOJFOAAJ);
			if (nCNLJOAEJGK == null)
			{
				return null;
			}
			if (GLOMABFJPLO(nCNLJOAEJGK))
			{
				return nCNLJOAEJGK;
			}
		}
		return null;
	}

	public static bool FBFOCMNELCM(NCNLJOAEJGK HBHKMDAIGDL, NCNLJOAEJGK JCMPGFFGENB, Vector3 AFEANGCIHIP)
	{
		if (HBHKMDAIGDL.GPNEDNDNELJ != JCMPGFFGENB.GPNEDNDNELJ)
		{
			Vector3 fEJNILNCPEL = AFEANGCIHIP - HBHKMDAIGDL.DNDDFBCEICN;
			Vector3 bHPNAHLMIHE = JCMPGFFGENB.DNDDFBCEICN - HBHKMDAIGDL.DNDDFBCEICN;
			return GLOHNDDICHG.MGIJANNADOK(fEJNILNCPEL, bHPNAHLMIHE);
		}
		return true;
	}

	private static Vector3 HLJJOKCEKFK(Vector3 HFEBPMKOPEC, Vector3 APMIABAPHED, Vector3 IKBBKDEPAAL)
	{
		if (!(Vector3.Dot(HFEBPMKOPEC.normalized, APMIABAPHED.normalized) > 0f))
		{
			return IKBBKDEPAAL;
		}
		return APMIABAPHED;
	}

	private static bool LNMEKICHMDI(NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK[] KNJAJAPMKFG, HCEJBJJELAC IODBNOAGLBD)
	{
		for (int i = 0; i < 8; i++)
		{
			if (HKOMPAJMKJM(IODBNOAGLBD, NBFCCOJHGKC, KNJAJAPMKFG[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static NCNLJOAEJGK FMMLPHLEANM(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED, Vector3 KJHBGFCCFCE)
	{
		ushort num = (ushort)((KJHBGFCCFCE.x > 0f) ? MCFCFONAKIL.KCEBGBAJOJJ : 0);
		int num2 = num - OEKBDIEELED.HMAFMFPMMAA;
		int num3 = (int)((float)num2 * KJHBGFCCFCE.z / KJHBGFCCFCE.x);
		int num4 = OEKBDIEELED.PDJKLHDPGMC + num3;
		if (num4 < 0)
		{
			num3 = -OEKBDIEELED.PDJKLHDPGMC;
			num2 = (int)((float)num3 * KJHBGFCCFCE.x / KJHBGFCCFCE.z);
			return MCFCFONAKIL.KOABAJHAPNJ((ushort)(OEKBDIEELED.HMAFMFPMMAA + num2), 0);
		}
		if (num4 > MCFCFONAKIL.AFLNLPINBHC)
		{
			num3 = MCFCFONAKIL.AFLNLPINBHC - OEKBDIEELED.PDJKLHDPGMC;
			num2 = (int)((float)num3 * KJHBGFCCFCE.x / KJHBGFCCFCE.z);
			return MCFCFONAKIL.KOABAJHAPNJ((ushort)(OEKBDIEELED.HMAFMFPMMAA + num2), MCFCFONAKIL.AFLNLPINBHC);
		}
		return MCFCFONAKIL.KOABAJHAPNJ(num, (ushort)num4);
	}

	public static bool EDGBLKHHCMH(Vector3 CONEILLICCH, Vector3 KJHBGFCCFCE, Vector3 JCMPGFFGENB, out Vector3 PLDNADKNAIA, float MICLJJNHJEA = 1.8f)
	{
		HDCPELDGHBI CS_0024_003C_003E8__locals5 = new HDCPELDGHBI();
		CS_0024_003C_003E8__locals5.start = CONEILLICCH;
		float num = KJHBGFCCFCE.z / KJHBGFCCFCE.x;
		float num2 = CS_0024_003C_003E8__locals5.start.z - num * CS_0024_003C_003E8__locals5.start.x;
		List<Vector3> list = new List<Vector3>();
		float num3 = MICLJJNHJEA / 2f;
		float num4 = JCMPGFFGENB.x + num3;
		float num5 = num * num4 + num2;
		if (num5 <= JCMPGFFGENB.z + num3 || num5 >= JCMPGFFGENB.z - num3)
		{
			list.Add(new Vector3(num4, 0f, num5));
		}
		num4 = JCMPGFFGENB.x - num3;
		num5 = num * num4 + num2;
		if (num5 <= JCMPGFFGENB.z + num3 || num5 >= JCMPGFFGENB.z - num3)
		{
			list.Add(new Vector3(num4, 0f, num5));
		}
		num5 = JCMPGFFGENB.z + num3;
		num4 = (num5 - num2) / num;
		if (num4 <= JCMPGFFGENB.x + num3 || num4 >= JCMPGFFGENB.x - num3)
		{
			list.Add(new Vector3(num4, 0f, num5));
		}
		num5 = JCMPGFFGENB.z - num3;
		num4 = (num5 - num2) / num;
		if (num4 <= JCMPGFFGENB.x + num3 || num4 >= JCMPGFFGENB.x - num3)
		{
			list.Add(new Vector3(num4, 0f, num5));
		}
		list.Sort((Vector3 p, Vector3 q) => ((p - CS_0024_003C_003E8__locals5.start).magnitude - (q - CS_0024_003C_003E8__locals5.start).magnitude > 0f) ? 1 : (-1));
		if (list.Count > 0)
		{
			PLDNADKNAIA = list.get_Item(0);
		}
		else
		{
			PLDNADKNAIA = Vector3.negativeInfinity;
		}
		return list.Count > 0;
	}

	public static Vector3 POACBALODHI(List<Vector3> PLBJLNMMDCI)
	{
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = num;
		float num4 = num2;
		foreach (Vector3 item in PLBJLNMMDCI)
		{
			if (item.x < num)
			{
				num = item.x;
			}
			if (item.z < num3)
			{
				num3 = item.z;
			}
			if (item.x > num2)
			{
				num2 = item.x;
			}
			if (item.z > num4)
			{
				num4 = item.z;
			}
		}
		return new Vector3((num + num2) * 0.5f, 0f, (num3 + num4) * 0.5f);
	}

	public static GLIINMBDFHA EHBPEOELGEM(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK IMJEPJKHLDA, Vector3 KJHBGFCCFCE, List<uint> BAPOOBHOLNN = null, NCNLJOAEJGK JOCLPKEJGPM = null, FOLIEOFGDCF HLENOEFFOKD = null)
	{
		float num = 0f;
		GLIINMBDFHA result = null;
		for (int i = 0; i < 4; i++)
		{
			PHIKKEPADGA pHIKKEPADGA = (PHIKKEPADGA)i;
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EGBAEEOLIMJ(IMJEPJKHLDA, pHIKKEPADGA);
			if (nCNLJOAEJGK == null)
			{
				continue;
			}
			StageSide jHFANBOIACB = StageSide.NAN;
			long eINHMLNLKGM = 0L;
			if (HLENOEFFOKD != null)
			{
				eINHMLNLKGM = ((!(HLENOEFFOKD is CIEPPHHPGIP cIEPPHHPGIP)) ? HLENOEFFOKD.GPNEDNDNELJ : cIEPPHHPGIP.JPDJEPKCAOE);
				jHFANBOIACB = HLENOEFFOKD.HPMLIOLJFFH;
			}
			if (!IMJEPJKHLDA.BEKHOLNEJPB || nCNLJOAEJGK.BEKHOLNEJPB || !IODBNOAGLBD.KBIKDFPICMO(IMJEPJKHLDA.GPNEDNDNELJ, pHIKKEPADGA, out var PDDNCBMGJHJ))
			{
				PDDNCBMGJHJ = FJFPBNGMIDK.OPMANBOLOAB(IODBNOAGLBD, IMJEPJKHLDA, nCNLJOAEJGK, eINHMLNLKGM, jHFANBOIACB);
			}
			if (PDDNCBMGJHJ != null && (!PDDNCBMGJHJ.HBOMMFDELHM || (BAPOOBHOLNN != null && BAPOOBHOLNN.Contains(PDDNCBMGJHJ.EGFEGPBOOPE))))
			{
				PDDNCBMGJHJ = null;
			}
			if (PDDNCBMGJHJ != null)
			{
				int num2 = nCNLJOAEJGK.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
				int num3 = nCNLJOAEJGK.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
				float num4 = ((!PDDNCBMGJHJ.COOBGELKIEI) ? 16 : 0);
				NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA - num3), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC + num2));
				if (!OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, IMJEPJKHLDA, nCNLJOAEJGK2))
				{
					NCNLJOAEJGK fGKOBABLIJG = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA - num3 + num2), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC + num2 + num3));
					num4 += (float)(OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, nCNLJOAEJGK2, fGKOBABLIJG) ? 4 : 8);
				}
				NCNLJOAEJGK nCNLJOAEJGK3 = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA + num3), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC - num2));
				if (!OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, IMJEPJKHLDA, nCNLJOAEJGK3))
				{
					NCNLJOAEJGK fGKOBABLIJG2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IMJEPJKHLDA.HMAFMFPMMAA + num3 + num2), (ushort)(IMJEPJKHLDA.PDJKLHDPGMC - num2 + num3));
					num4 += (float)(OEOECJDKKGM.BNDHIBENFFF(IODBNOAGLBD, nCNLJOAEJGK3, fGKOBABLIJG2) ? 4 : 8);
				}
				float num5 = GLOHNDDICHG.LCLBDHIFHHC(new Vector3(num2, 0f, num3), KJHBGFCCFCE);
				num4 += (180f - num5) / 180f;
				if (object.Equals(JOCLPKEJGPM, nCNLJOAEJGK) && num5 < 91f)
				{
					num4 += 2f;
				}
				if (num4 > num)
				{
					num = num4;
					result = new GLIINMBDFHA(nCNLJOAEJGK, IMJEPJKHLDA, PDDNCBMGJHJ);
				}
			}
		}
		BCMOLLNFFII[] aPPDJFDCDHB = APPDJFDCDHB;
		for (int j = 0; j < aPPDJFDCDHB.Length; j++)
		{
			_ = aPPDJFDCDHB[j];
		}
		return result;
	}

	public static float IANLOEEHLAD(PJMCJFAEDFP MCFCFONAKIL, DNCIBNMFBAA BBCKNKNFPCK, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG, bool LHLHEFHHINJ)
	{
		int num = FGKOBABLIJG.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
		int num2 = FGKOBABLIJG.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
		num = ((num != 0) ? (2 - Math.Sign(num)) : 0);
		num2 = ((num2 != 0) ? (1 - Math.Sign(num2)) : 0);
		int num3 = (num + num2) * 2 + ((!LHLHEFHHINJ) ? 1 : 0);
		if (num3 >= 8)
		{
			Debug.LogError($"获取掩靠点距离出现意外错误！ grid = {IMJEPJKHLDA.DNDDFBCEICN} cover = {FGKOBABLIJG.DNDDFBCEICN} isLeaningLeft = {LHLHEFHHINJ}");
			num3 = 0;
		}
		float KABDNJFGKME = BBCKNKNFPCK.IANLOEEHLAD(IMJEPJKHLDA.GPNEDNDNELJ, num3);
		if (KABDNJFGKME == 0f)
		{
			KABDNJFGKME = OEOECJDKKGM.LCHIKOHPDMJ.AEGDKGKFIEC();
		}
		MCFCFONAKIL.NBCHNDLODHB(IMJEPJKHLDA, FGKOBABLIJG, ref KABDNJFGKME);
		return KABDNJFGKME;
	}

	public static float JNHIFKANEIE(PHIKKEPADGA JHFANBOIACB)
	{
		return JHFANBOIACB switch
		{
			PHIKKEPADGA.eLeft => -90f, 
			PHIKKEPADGA.eRight => 90f, 
			_ => 0f, 
		};
	}

	public static NCNLJOAEJGK PFJANLCDNIM(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED, Vector2 MAFGBGEHLBJ, MDLAPELBHNA GLOMABFJPLO)
	{
		if (MAFGBGEHLBJ.sqrMagnitude < 0.001f)
		{
			return OEKBDIEELED;
		}
		Vector3 kJHBGFCCFCE = GMBKLJBHHCF.MCAOGBGOKHJ(NKKIJGDCLGA.NKAPEHMHMDB, MAFGBGEHLBJ);
		NCNLJOAEJGK iEELGIJIDAL = FMMLPHLEANM(MCFCFONAKIL, OEKBDIEELED, kJHBGFCCFCE);
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		list.Clear();
		OEOECJDKKGM.MAAEMEEONAF(MCFCFONAKIL, OEKBDIEELED, iEELGIJIDAL, list);
		for (int i = 0; i < list.Count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = list.get_Item(i);
			if (nCNLJOAEJGK != null && nCNLJOAEJGK.GPNEDNDNELJ != OEKBDIEELED.GPNEDNDNELJ && GLOMABFJPLO(nCNLJOAEJGK))
			{
				global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
				return nCNLJOAEJGK;
			}
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(list);
		return null;
	}

	private static bool EPFPPLLDKGE(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK OCGEABOCHDJ, NCNLJOAEJGK CPFOHPGIKED)
	{
		if (OCGEABOCHDJ.BEKHOLNEJPB || !CPFOHPGIKED.BEKHOLNEJPB)
		{
			EKCFANBOHEA PDDNCBMGJHJ;
			if (OCGEABOCHDJ.BEKHOLNEJPB != CPFOHPGIKED.BEKHOLNEJPB || !IODBNOAGLBD.IELDPCDONIK(CPFOHPGIKED.GPNEDNDNELJ))
			{
				return IODBNOAGLBD.KBIKDFPICMO(OCGEABOCHDJ.GPNEDNDNELJ, CPFOHPGIKED.GPNEDNDNELJ, out PDDNCBMGJHJ);
			}
			return true;
		}
		return true;
	}

	public static bool POBNCHMKFBM(NCNLJOAEJGK AHPBDLGGLLM, Camera NBKOHMKKJII, float EOKNOOMLGOK = 1f, float FMPEEBGGHIL = 1f)
	{
		if (AHPBDLGGLLM == null)
		{
			return false;
		}
		return KJENKOOJLPO(AHPBDLGGLLM.DNDDFBCEICN, NBKOHMKKJII, EOKNOOMLGOK, FMPEEBGGHIL);
	}

	public static bool FFDLPLADABC(Vector3 OJHPPGBEKEC, Vector3 CONEILLICCH, Vector3 KJHBGFCCFCE, out Vector3 ELJNDMCNCHD, float NBPCBKDPNJL = 0.9f)
	{
		float x = KJHBGFCCFCE.x;
		float z = KJHBGFCCFCE.z;
		float num = x * x + z * z;
		float num2 = 2f * (x * (CONEILLICCH.x - OJHPPGBEKEC.x) + z * (CONEILLICCH.z - OJHPPGBEKEC.z));
		float num3 = (CONEILLICCH.x - OJHPPGBEKEC.x) * (CONEILLICCH.x - OJHPPGBEKEC.x) + (CONEILLICCH.z - OJHPPGBEKEC.z) * (CONEILLICCH.z - OJHPPGBEKEC.z) - NBPCBKDPNJL * NBPCBKDPNJL;
		float num4 = num2 * num2 - 4f * num * num3;
		if ((double)num <= 1E-07 || (double)num4 < -1E-07)
		{
			ELJNDMCNCHD = Vector3.zero;
			return false;
		}
		float num5;
		if ((double)num4 < 1E-07 && (double)num4 > -1E-07)
		{
			num5 = (0f - num2) / (2f * num);
			ELJNDMCNCHD = new Vector3(CONEILLICCH.x + num5 * x, 0f, CONEILLICCH.z + num5 * z);
			return true;
		}
		num5 = (0f - num2 + Mathf.Sqrt(num4)) / (2f * num);
		Vector3 vector = new Vector3(CONEILLICCH.x + num5 * x, 0f, CONEILLICCH.z + num5 * z);
		num5 = (0f - num2 - Mathf.Sqrt(num4)) / (2f * num);
		Vector3 vector2 = new Vector3(CONEILLICCH.x + num5 * x, 0f, CONEILLICCH.z + num5 * z);
		ELJNDMCNCHD = (vector + vector2) / 2f;
		return true;
	}

	public static ADMKOEIFFIG BHHCPANKCJP(IReadOnlyList<NCNLJOAEJGK> CJGGMGEDAPJ, PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD)
	{
		int num = 0;
		bool flag = false;
		for (int i = 1; i < CJGGMGEDAPJ.Count; i++)
		{
			if (CJGGMGEDAPJ.get_Item(i).BEKHOLNEJPB != CJGGMGEDAPJ.get_Item(i - 1).BEKHOLNEJPB)
			{
				flag = true;
			}
			num += Mathf.Abs(CJGGMGEDAPJ.get_Item(i).HMAFMFPMMAA - CJGGMGEDAPJ.get_Item(i - 1).HMAFMFPMMAA) + Mathf.Abs(CJGGMGEDAPJ.get_Item(i).PDJKLHDPGMC - CJGGMGEDAPJ.get_Item(i - 1).PDJKLHDPGMC);
		}
		if (flag)
		{
			if (num >= 3)
			{
				return ADMKOEIFFIG.LongFlash;
			}
			return ADMKOEIFFIG.ShortFlash;
		}
		if (BLBACPNCBEA(CJGGMGEDAPJ) > 1)
		{
			return ADMKOEIFFIG.LongFlash;
		}
		if (num >= 3)
		{
			return ADMKOEIFFIG.LongMove;
		}
		return ADMKOEIFFIG.ShortMove;
	}

	public static bool MLDLBCIDEGG(List<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		if (CJGGMGEDAPJ.Count > 1)
		{
			bool flag = CJGGMGEDAPJ.get_Item(0).BEKHOLNEJPB;
			for (int i = 1; i < CJGGMGEDAPJ.Count; i++)
			{
				if (CJGGMGEDAPJ.get_Item(i).BEKHOLNEJPB != flag)
				{
					return false;
				}
			}
		}
		return true;
	}

	private static Vector3 PGOLCFEFOBF(Vector3 IDFFHLDMBCL, Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, float GIANBBJADPH)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	public static Vector3 ECKIIOJOJLF(Vector3 MJKKFAGFKPA)
	{
		return new Vector3(Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.x)).AEGDKGKFIEC()), Mathf.FloorToInt(MJKKFAGFKPA.y), Mathf.FloorToInt(fix64.EPKDOJLJKKD(OEOECJDKKGM.IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.z)).AEGDKGKFIEC()));
	}

	public static void KCKGMGEBCLM(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK PLKCKJHPOLM, float MIOBHBFJFGC, float LGAFANGDPKH = 0f)
	{
		FNMKOGOHBDM.Clear();
		for (float num = 0f - MIOBHBFJFGC; num <= MIOBHBFJFGC; num++)
		{
			if (!(Mathf.Abs(num) < LGAFANGDPKH))
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)((float)(int)PLKCKJHPOLM.HMAFMFPMMAA + num), PLKCKJHPOLM.PDJKLHDPGMC);
				if (nCNLJOAEJGK != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK);
				}
			}
		}
		for (float num2 = 0f - MIOBHBFJFGC; num2 <= MIOBHBFJFGC; num2++)
		{
			if (!(Mathf.Abs(num2) < LGAFANGDPKH))
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ(PLKCKJHPOLM.HMAFMFPMMAA, (ushort)((float)(int)PLKCKJHPOLM.PDJKLHDPGMC + num2));
				if (nCNLJOAEJGK2 != null && nCNLJOAEJGK2.GPNEDNDNELJ != PLKCKJHPOLM.GPNEDNDNELJ)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK2);
				}
			}
		}
	}

	public static NCNLJOAEJGK EBENBDHIDGB(Camera NBKOHMKKJII, PJMCJFAEDFP MCFCFONAKIL, float EBOIDJCFPPC, float PGMNEDAHJNO, out Vector3 OPADFCOKLIM)
	{
		float num = PGMNEDAHJNO / (float)Screen.height;
		float num2 = EBOIDJCFPPC / (float)Screen.width;
		Vector3 vector;
		Vector3 vector2;
		if (NBKOHMKKJII.orthographic || !NBKOHMKKJII.usePhysicalProperties)
		{
			float num3 = (NBKOHMKKJII.orthographic ? NBKOHMKKJII.orthographicSize : Mathf.Tan(NBKOHMKKJII.fieldOfView * ((float)Math.PI / 180f) * 0.5f));
			float x = num3 * (float)Screen.width / (float)Screen.height * (2f * num2 - 1f);
			float y = num3 * (2f * num - 1f);
			Transform transform = NBKOHMKKJII.transform;
			vector = (NBKOHMKKJII.orthographic ? transform.forward : (transform.rotation * new Vector3(x, y, 1f)));
			if (Math.Abs(vector.y) < 1E-07f)
			{
				OPADFCOKLIM = Vector3.zero;
				return null;
			}
			Transform transform2 = NBKOHMKKJII.transform;
			Vector3 position = transform2.position;
			vector2 = (NBKOHMKKJII.orthographic ? (position + transform2.rotation * new Vector3(x, y, 0f)) : position);
		}
		else
		{
			float x2 = NBKOHMKKJII.sensorSize.x;
			float num4 = x2 * (float)Screen.height / (float)Screen.width;
			Vector2 lensShift = NBKOHMKKJII.lensShift;
			float x3 = x2 * (2f * (num2 + lensShift.x) - 1f);
			float y2 = num4 * (2f * num - 1f) + lensShift.y * NBKOHMKKJII.sensorSize.y * 2f;
			vector = NBKOHMKKJII.transform.rotation * new Vector3(x3, y2, 100f);
			if (Math.Abs(vector.y) < 1E-07f)
			{
				OPADFCOKLIM = Vector3.zero;
				return null;
			}
			vector2 = NBKOHMKKJII.transform.position;
		}
		OPADFCOKLIM = vector2 + vector * ((OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC() - vector2.y) / vector.y);
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.HENIFNGPLIL(OPADFCOKLIM);
		if (!nCNLJOAEJGK.BEKHOLNEJPB)
		{
			OPADFCOKLIM = vector2 - vector * (vector2.y / vector.y);
			nCNLJOAEJGK = MCFCFONAKIL.HENIFNGPLIL(OPADFCOKLIM);
			if (nCNLJOAEJGK.BEKHOLNEJPB && KBEBLHEANKM.ACKGOLJHOED(NBKOHMKKJII, new Vector3(EBOIDJCFPPC, PGMNEDAHJNO, 0f), 10000f, KBEBLHEANKM.BCEMDJJBFOL(), out var PFMMHOHNIAA))
			{
				OPADFCOKLIM = PFMMHOHNIAA.point;
				nCNLJOAEJGK = MCFCFONAKIL.HENIFNGPLIL(OPADFCOKLIM);
			}
		}
		OPADFCOKLIM.y = nCNLJOAEJGK.KLCPEBDGJAM.AEGDKGKFIEC();
		return nCNLJOAEJGK;
	}
}
