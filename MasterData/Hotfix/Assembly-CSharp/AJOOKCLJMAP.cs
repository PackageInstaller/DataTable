using System;
using System.Collections.Generic;
using UnityEngine;

public class AJOOKCLJMAP : GLOHNDDICHG
{
	private static List<Vector3> MONHBHCKOBE = new List<Vector3>();

	private static List<Vector3> NMIPEGDKAFG = new List<Vector3>();

	private static List<float> DIDGGOPGKLJ = new List<float>();

	private const float BJHCJPDEFNA = 365f;

	private const float CBEKHGPDCAD = 365f;

	private const float BEMGEIIKCJE = 400f;

	private static List<float> MHAJPOPLMGC = new List<float>(256);

	public static bool EJHLFJKNMJM(Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, Vector3 LNFJDDMFIMN, out Vector3 DCAPJGFNDFA)
	{
		DCAPJGFNDFA = Vector3.zero;
		if (DHJCDCCAMOA.x == MMDAOCFNNBE.x)
		{
			DCAPJGFNDFA.x = DHJCDCCAMOA.x;
			if (GLNHIDAOGFN.x == LNFJDDMFIMN.x)
			{
				if (GLNHIDAOGFN.x == DHJCDCCAMOA.x)
				{
					DCAPJGFNDFA.z = DHJCDCCAMOA.z;
					return true;
				}
				return false;
			}
			float num = (GLNHIDAOGFN.z - LNFJDDMFIMN.z) / (GLNHIDAOGFN.x - LNFJDDMFIMN.x);
			float num2 = GLNHIDAOGFN.z - num * GLNHIDAOGFN.x;
			DCAPJGFNDFA.z = num * DCAPJGFNDFA.x + num2;
			return true;
		}
		float num3 = (DHJCDCCAMOA.z - MMDAOCFNNBE.z) / (DHJCDCCAMOA.x - MMDAOCFNNBE.x);
		float num4 = DHJCDCCAMOA.z - num3 * DHJCDCCAMOA.x;
		if (GLNHIDAOGFN.x == LNFJDDMFIMN.x)
		{
			DCAPJGFNDFA.x = GLNHIDAOGFN.x;
			DCAPJGFNDFA.z = num3 * DCAPJGFNDFA.x + num4;
			return true;
		}
		float num5 = (GLNHIDAOGFN.z - LNFJDDMFIMN.z) / (GLNHIDAOGFN.x - LNFJDDMFIMN.x);
		float num6 = GLNHIDAOGFN.z - num5 * GLNHIDAOGFN.x;
		if (num5 == num3)
		{
			if (num4 == num6)
			{
				DCAPJGFNDFA.x = DHJCDCCAMOA.x;
				DCAPJGFNDFA.z = DHJCDCCAMOA.z;
				return true;
			}
			return false;
		}
		DCAPJGFNDFA.x = (num6 - num4) / (num3 - num5);
		DCAPJGFNDFA.z = num3 * DCAPJGFNDFA.x + num4;
		return true;
	}

	public static Vector3 ELFIDKHKMAJ(float GIANBBJADPH, Vector3 BPNGJFLNKEA, Vector3 IOBJJHNEPDJ, Vector3 ANGHINOEGPA, Vector3 DHHGECAMLOL)
	{
		float num = 1f - GIANBBJADPH;
		float num2 = num * num;
		float num3 = GIANBBJADPH * GIANBBJADPH;
		float num4 = num3 * GIANBBJADPH;
		return num2 * num * BPNGJFLNKEA + 3f * num2 * GIANBBJADPH * IOBJJHNEPDJ + 3f * num * num3 * ANGHINOEGPA + num4 * DHHGECAMLOL;
	}

	public static bool AODNPKIPGDK(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, Vector3 EPCMFJADIGC, Vector3 GLMFLEDLPEK)
	{
		return GLOHNDDICHG.AODNPKIPGDK(ACCGGGPIHAM.x, ACCGGGPIHAM.z, FMDHHEJLPML.x, FMDHHEJLPML.z, EPCMFJADIGC.x, EPCMFJADIGC.z, GLMFLEDLPEK.x, GLMFLEDLPEK.z);
	}

	public static float JNDFFOFEFCH(Vector2 DHJCDCCAMOA, Vector2 MMDAOCFNNBE)
	{
		Vector2 vector = new Vector2
		{
			x = MMDAOCFNNBE.x - DHJCDCCAMOA.x,
			y = MMDAOCFNNBE.y - DHJCDCCAMOA.y
		};
		return Mathf.Atan2(vector.y, vector.x) * 180f / (float)Math.PI;
	}

	public static float PPGBFFEELMB(float MKIOBNIOBBH)
	{
		float num = 365f;
		float num2 = 365f;
		return 400f * (1f / (1f + Mathf.Pow(10f, (0f - (Mathf.Abs(MKIOBNIOBBH) - num2)) / num)) - 1f / (1f + Mathf.Pow(10f, num2 / num)));
	}

	public static List<Vector3> BFFCPFJKDBG(IList<Vector3> ANFFBBPFFAH, int NIGBMLBCOIE, float KHMKBCGHPMD, float HPKMHDOILBI = 0f, bool EIJJJNEBLLN = false, List<Vector3> PLDNADKNAIA = null)
	{
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = NMIPEGDKAFG;
		}
		PLDNADKNAIA.Clear();
		if (KHMKBCGHPMD <= 0f)
		{
			PLDNADKNAIA.AddRange(ANFFBBPFFAH);
			return PLDNADKNAIA;
		}
		MONHBHCKOBE.Clear();
		if (EIJJJNEBLLN)
		{
			Vector3 vector = ANFFBBPFFAH.get_Item(ANFFBBPFFAH.Count - 1);
			if (Vector3.Distance(vector, ANFFBBPFFAH.get_Item(0)) > 0.001f)
			{
				ANFFBBPFFAH.Add(ANFFBBPFFAH.get_Item(0));
				ANFFBBPFFAH.Insert(0, vector);
			}
			else
			{
				ANFFBBPFFAH.Insert(0, ANFFBBPFFAH.get_Item(ANFFBBPFFAH.Count - 2));
			}
		}
		int count = ANFFBBPFFAH.Count;
		if (MONHBHCKOBE.Capacity < count)
		{
			MONHBHCKOBE.Capacity = count;
		}
		DIDGGOPGKLJ.Clear();
		if (DIDGGOPGKLJ.Capacity < count)
		{
			DIDGGOPGKLJ.Capacity = count;
		}
		for (int i = 0; i < ANFFBBPFFAH.Count; i++)
		{
			Vector3 vector2 = ANFFBBPFFAH.get_Item((i + 1) % ANFFBBPFFAH.Count) - ANFFBBPFFAH.get_Item(i);
			MONHBHCKOBE.Add(vector2.normalized);
			DIDGGOPGKLJ.Add(vector2.magnitude * 0.5f);
		}
		HPKMHDOILBI = Mathf.Min(KHMKBCGHPMD * 0.5f, HPKMHDOILBI);
		if (!EIJJJNEBLLN)
		{
			PLDNADKNAIA.Add(ANFFBBPFFAH.get_Item(0));
		}
		for (int j = 1; j < ANFFBBPFFAH.Count - 1; j++)
		{
			Vector3 bPNGJFLNKEA = ANFFBBPFFAH.get_Item(j) - MONHBHCKOBE.get_Item(j - 1) * Mathf.Min(KHMKBCGHPMD, DIDGGOPGKLJ.get_Item(j - 1));
			Vector3 iOBJJHNEPDJ = ANFFBBPFFAH.get_Item(j) - MONHBHCKOBE.get_Item(j - 1) * Mathf.Min(HPKMHDOILBI, DIDGGOPGKLJ.get_Item(j - 1) * 0.5f);
			Vector3 aNGHINOEGPA = ANFFBBPFFAH.get_Item(j) + MONHBHCKOBE.get_Item(j) * Mathf.Min(HPKMHDOILBI, DIDGGOPGKLJ.get_Item(j) * 0.5f);
			Vector3 dHHGECAMLOL = ANFFBBPFFAH.get_Item(j) + MONHBHCKOBE.get_Item(j) * Mathf.Min(KHMKBCGHPMD, DIDGGOPGKLJ.get_Item(j));
			float num = 1f / (float)(NIGBMLBCOIE + 1);
			for (int k = 0; k <= NIGBMLBCOIE; k++)
			{
				Vector3 item = ELFIDKHKMAJ((float)k * num, bPNGJFLNKEA, iOBJJHNEPDJ, aNGHINOEGPA, dHHGECAMLOL);
				PLDNADKNAIA.Add(item);
			}
		}
		if (!EIJJJNEBLLN)
		{
			PLDNADKNAIA.Add(ANFFBBPFFAH.get_Item(ANFFBBPFFAH.Count - 1));
		}
		else
		{
			PLDNADKNAIA.Add(PLDNADKNAIA.get_Item(0));
		}
		return PLDNADKNAIA;
	}

	public static Vector3 BPIPOIOOIPK(float GIANBBJADPH, Vector3 IDFFHLDMBCL, Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN)
	{
		float num = 1f - GIANBBJADPH;
		float num2 = num * num;
		float num3 = GIANBBJADPH * num;
		float num4 = GIANBBJADPH * GIANBBJADPH;
		Vector3 vector = IDFFHLDMBCL * (num2 * -3f);
		vector += DHJCDCCAMOA * (3f * (num2 - 2f * num3));
		vector += MMDAOCFNNBE * (3f * (2f * num3 - num4));
		return (vector + GLNHIDAOGFN * (3f * num4)).normalized;
	}

	public static Vector3 GHPGJAFGAKD(Camera NBKOHMKKJII, float EBOIDJCFPPC, float PGMNEDAHJNO, float KLCPEBDGJAM)
	{
		PGMNEDAHJNO /= (float)Screen.height;
		EBOIDJCFPPC /= (float)Screen.width;
		Vector3 vector;
		Vector3 vector2;
		if (NBKOHMKKJII.orthographic || !NBKOHMKKJII.usePhysicalProperties)
		{
			float num = (NBKOHMKKJII.orthographic ? NBKOHMKKJII.orthographicSize : Mathf.Tan(NBKOHMKKJII.fieldOfView * ((float)Math.PI / 180f) * 0.5f));
			float x = num * (float)Screen.width / (float)Screen.height * (2f * EBOIDJCFPPC - 1f);
			float y = num * (2f * PGMNEDAHJNO - 1f);
			Transform transform = NBKOHMKKJII.transform;
			vector = (NBKOHMKKJII.orthographic ? transform.forward : (transform.rotation * new Vector3(x, y, 1f)));
			if (vector.y == 0f)
			{
				return Vector3.zero;
			}
			vector2 = (NBKOHMKKJII.orthographic ? (transform.position + transform.rotation * new Vector3(x, y, 0f)) : transform.position);
		}
		else
		{
			float x2 = NBKOHMKKJII.sensorSize.x;
			float num2 = x2 * (float)Screen.height / (float)Screen.width;
			Vector2 lensShift = NBKOHMKKJII.lensShift;
			float x3 = x2 * (2f * (EBOIDJCFPPC + lensShift.x) - 1f);
			float y2 = num2 * (2f * PGMNEDAHJNO - 1f) + lensShift.y * NBKOHMKKJII.sensorSize.y * 2f;
			vector = NBKOHMKKJII.transform.rotation * new Vector3(x3, y2, 100f);
			if (vector.y == 0f)
			{
				return Vector3.zero;
			}
			vector2 = NBKOHMKKJII.transform.position;
		}
		return vector2 + vector * ((KLCPEBDGJAM - vector2.y) / vector.y);
	}

	public static float FEPGEJACMBK(float DLGKCNPIMMD)
	{
		DLGKCNPIMMD %= 360f;
		if (DLGKCNPIMMD < -180f)
		{
			DLGKCNPIMMD += 360f;
		}
		else if (DLGKCNPIMMD > 180f)
		{
			DLGKCNPIMMD -= 360f;
		}
		return DLGKCNPIMMD;
	}

	public static void KHGMCOKBBNE<T>(IList<T> JPFCMHEDDEJ)
	{
		int count = JPFCMHEDDEJ.Count;
		for (int i = 0; i < count; i++)
		{
			int num = i + UnityEngine.Random.Range(0, count - i);
			int index = num;
			int index2 = i;
			T val = JPFCMHEDDEJ.get_Item(i);
			T val2 = JPFCMHEDDEJ.get_Item(num);
			T val3;
			JPFCMHEDDEJ.set_Item(index, val3 = val);
			JPFCMHEDDEJ.set_Item(index2, val3 = val2);
		}
	}

	public static List<Vector3> BFFCPFJKDBG(Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML, Vector3 EPCMFJADIGC, int NIGBMLBCOIE, float BEHMKEPMCJI, List<Vector3> PLDNADKNAIA = null)
	{
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = NMIPEGDKAFG;
		}
		PLDNADKNAIA.Clear();
		Vector3 iOBJJHNEPDJ = Vector3.Lerp(ACCGGGPIHAM, FMDHHEJLPML, BEHMKEPMCJI);
		Vector3 aNGHINOEGPA = Vector3.Lerp(EPCMFJADIGC, FMDHHEJLPML, BEHMKEPMCJI);
		float num = 1f / (float)(NIGBMLBCOIE + 1);
		for (int i = 1; i <= NIGBMLBCOIE; i++)
		{
			Vector3 item = ELFIDKHKMAJ((float)i * num, ACCGGGPIHAM, iOBJJHNEPDJ, aNGHINOEGPA, EPCMFJADIGC);
			PLDNADKNAIA.Add(item);
		}
		return PLDNADKNAIA;
	}

	public static List<Vector3> MCODJNCJIOM(IList<Vector3> ANFFBBPFFAH, float KODNFMODDJH, float BEHMKEPMCJI, List<Vector3> PLDNADKNAIA = null)
	{
		return MCODJNCJIOM(ANFFBBPFFAH, KODNFMODDJH, BEHMKEPMCJI, BEHMKEPMCJI, PLDNADKNAIA);
	}

	public static void BKHBGHMDGAN(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, List<Vector3> BLGEHPHBKPD, List<Vector3> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		for (int i = 0; i < BLGEHPHBKPD.Count; i++)
		{
			Vector3 vector = BLGEHPHBKPD.get_Item(i);
			Vector3 vector2 = BLGEHPHBKPD.get_Item((i + 1) % BLGEHPHBKPD.Count);
			if (AODNPKIPGDK(CONEILLICCH, JCECOLIPJCB, vector, vector2) && EJHLFJKNMJM(CONEILLICCH, JCECOLIPJCB, vector, vector2, out var DCAPJGFNDFA) && !PLDNADKNAIA.Contains(DCAPJGFNDFA))
			{
				PLDNADKNAIA.Add(DCAPJGFNDFA);
			}
		}
	}

	public new static BCMOLLNFFII AKDGIOJOCBG(Vector3 ACCPPFCJFKG)
	{
		float num = Math.Abs(ACCPPFCJFKG.x);
		float num2 = Math.Abs(ACCPPFCJFKG.z);
		if (num < num2)
		{
			if (!(ACCPPFCJFKG.z > 0f))
			{
				return BCMOLLNFFII.Dir_Back;
			}
			return BCMOLLNFFII.Dir_Forward;
		}
		if (!(ACCPPFCJFKG.x > 0f))
		{
			return BCMOLLNFFII.Dir_Left;
		}
		return BCMOLLNFFII.Dir_Right;
	}

	public static Vector3 KDFKPJGLDHI(float DHGMFPJDFNG)
	{
		return GLOHNDDICHG.CDEMOFHEOMC(GLOHNDDICHG.KPNECDBEKNP(DHGMFPJDFNG));
	}

	public static List<Vector3> MCODJNCJIOM(Vector3[] ANFFBBPFFAH, int NIGBMLBCOIE, float BEHMKEPMCJI, List<Vector3> PLDNADKNAIA = null)
	{
		int num = ANFFBBPFFAH.Length + NIGBMLBCOIE * (ANFFBBPFFAH.Length - 1);
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = NMIPEGDKAFG;
		}
		PLDNADKNAIA.Clear();
		if (num > PLDNADKNAIA.Capacity)
		{
			PLDNADKNAIA.Capacity = num;
		}
		if (ANFFBBPFFAH.Length < 3)
		{
			PLDNADKNAIA.AddRange(ANFFBBPFFAH);
			return PLDNADKNAIA;
		}
		MONHBHCKOBE.Clear();
		DIDGGOPGKLJ.Clear();
		if (DIDGGOPGKLJ.Capacity < ANFFBBPFFAH.Length - 1)
		{
			DIDGGOPGKLJ.Capacity = ANFFBBPFFAH.Length - 1;
		}
		MONHBHCKOBE.Add(ANFFBBPFFAH[0]);
		for (int i = 0; i < ANFFBBPFFAH.Length - 1; i++)
		{
			DIDGGOPGKLJ.Add((ANFFBBPFFAH[i + 1] - ANFFBBPFFAH[i]).magnitude);
		}
		for (int j = 1; j < ANFFBBPFFAH.Length - 1; j++)
		{
			Vector3 vector = (ANFFBBPFFAH[j - 1] - ANFFBBPFFAH[j + 1]) * BEHMKEPMCJI * 0.5f;
			float num2 = 1f / (DIDGGOPGKLJ.get_Item(j) + DIDGGOPGKLJ.get_Item(j - 1));
			MONHBHCKOBE.Add(ANFFBBPFFAH[j] + vector * DIDGGOPGKLJ.get_Item(j - 1) * num2);
			MONHBHCKOBE.Add(ANFFBBPFFAH[j]);
			MONHBHCKOBE.Add(ANFFBBPFFAH[j] - vector * DIDGGOPGKLJ.get_Item(j) * num2);
		}
		MONHBHCKOBE.Add(ANFFBBPFFAH[ANFFBBPFFAH.Length - 1]);
		float num3 = 1f / (float)(NIGBMLBCOIE + 1);
		PLDNADKNAIA.Add(ANFFBBPFFAH[0]);
		for (int k = 1; k <= NIGBMLBCOIE; k++)
		{
			Vector3 item = AIONBMIFEPG((float)k * num3, MONHBHCKOBE.get_Item(0), MONHBHCKOBE.get_Item(1), MONHBHCKOBE.get_Item(2));
			PLDNADKNAIA.Add(item);
		}
		for (int l = 1; l < ANFFBBPFFAH.Length - 2; l++)
		{
			PLDNADKNAIA.Add(ANFFBBPFFAH[l]);
			int num4 = (l - 1) * 3 + 2;
			for (int m = 1; m <= NIGBMLBCOIE; m++)
			{
				Vector3 item2 = ELFIDKHKMAJ((float)m * num3, MONHBHCKOBE.get_Item(num4), MONHBHCKOBE.get_Item(num4 + 1), MONHBHCKOBE.get_Item(num4 + 2), MONHBHCKOBE.get_Item(num4 + 3));
				PLDNADKNAIA.Add(item2);
			}
		}
		PLDNADKNAIA.Add(ANFFBBPFFAH[ANFFBBPFFAH.Length - 2]);
		int num5 = MONHBHCKOBE.Count - 3;
		for (int n = 1; n <= NIGBMLBCOIE; n++)
		{
			Vector3 item3 = AIONBMIFEPG((float)n * num3, MONHBHCKOBE.get_Item(num5), MONHBHCKOBE.get_Item(num5 + 1), MONHBHCKOBE.get_Item(num5 + 2));
			PLDNADKNAIA.Add(item3);
		}
		PLDNADKNAIA.Add(ANFFBBPFFAH[ANFFBBPFFAH.Length - 1]);
		return PLDNADKNAIA;
	}

	public static void DJCNNKIHBNK<T>(List<T> JPFCMHEDDEJ, T OIAPNLFMIFI, bool DJDIJGNMBNE = true) where T : IComparable
	{
		int num = 0;
		int num2 = JPFCMHEDDEJ.Count - 1;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			int num4 = (DJDIJGNMBNE ? JPFCMHEDDEJ.get_Item(num3).CompareTo(OIAPNLFMIFI) : OIAPNLFMIFI.CompareTo(JPFCMHEDDEJ.get_Item(num3)));
			if (num4 == 0)
			{
				JPFCMHEDDEJ.Insert(num3, OIAPNLFMIFI);
				return;
			}
			if (num4 > 0)
			{
				num2 = num3 - 1;
			}
			else
			{
				num = num3 + 1;
			}
		}
		JPFCMHEDDEJ.Insert(num, OIAPNLFMIFI);
	}

	public static Vector3 KMLONBGPDCJ(IList<Vector3> PGOKBCDFBNF, float GIANBBJADPH)
	{
		if (PGOKBCDFBNF.Count == 0)
		{
			return Vector3.zero;
		}
		if (PGOKBCDFBNF.Count == 1)
		{
			return PGOKBCDFBNF.get_Item(0);
		}
		float num = Mathf.Clamp01(GIANBBJADPH);
		if (PGOKBCDFBNF.Count == 2)
		{
			return Vector3.Lerp(PGOKBCDFBNF.get_Item(0), PGOKBCDFBNF.get_Item(1), num);
		}
		float num2 = 0f;
		MHAJPOPLMGC.Clear();
		MHAJPOPLMGC.Add(0f);
		for (int i = 1; i < PGOKBCDFBNF.Count; i++)
		{
			float num3 = Vector3.Distance(PGOKBCDFBNF.get_Item(i), PGOKBCDFBNF.get_Item(i - 1));
			num2 += num3;
			MHAJPOPLMGC.Add(num2);
		}
		float num4 = num2 * num;
		for (int j = 1; j < MHAJPOPLMGC.Count; j++)
		{
			if (MHAJPOPLMGC.get_Item(j) >= num4)
			{
				float t = (num4 - MHAJPOPLMGC.get_Item(j - 1)) / (MHAJPOPLMGC.get_Item(j) - MHAJPOPLMGC.get_Item(j - 1));
				return Vector3.Lerp(PGOKBCDFBNF.get_Item(j - 1), PGOKBCDFBNF.get_Item(j), t);
			}
		}
		return PGOKBCDFBNF.get_Item(PGOKBCDFBNF.Count - 1);
	}

	public static Vector3 AIONBMIFEPG(float GIANBBJADPH, Vector3 BPNGJFLNKEA, Vector3 IOBJJHNEPDJ, Vector3 ANGHINOEGPA)
	{
		float num = 1f - GIANBBJADPH;
		float num2 = num * num;
		float num3 = GIANBBJADPH * GIANBBJADPH;
		return num2 * BPNGJFLNKEA + 2f * num * GIANBBJADPH * IOBJJHNEPDJ + num3 * ANGHINOEGPA;
	}

	public static List<Vector3> MCODJNCJIOM(IList<Vector3> ANFFBBPFFAH, float KODNFMODDJH, float KHMKBCGHPMD, float HPKMHDOILBI, List<Vector3> PLDNADKNAIA = null)
	{
		if (PLDNADKNAIA == null)
		{
			PLDNADKNAIA = NMIPEGDKAFG;
		}
		PLDNADKNAIA.Clear();
		if (ANFFBBPFFAH.Count < 3)
		{
			PLDNADKNAIA.AddRange(ANFFBBPFFAH);
			return PLDNADKNAIA;
		}
		MONHBHCKOBE.Clear();
		DIDGGOPGKLJ.Clear();
		if (DIDGGOPGKLJ.Capacity < ANFFBBPFFAH.Count - 1)
		{
			DIDGGOPGKLJ.Capacity = ANFFBBPFFAH.Count - 1;
		}
		MONHBHCKOBE.Add(ANFFBBPFFAH.get_Item(0));
		for (int i = 0; i < ANFFBBPFFAH.Count - 1; i++)
		{
			DIDGGOPGKLJ.Add((ANFFBBPFFAH.get_Item(i + 1) - ANFFBBPFFAH.get_Item(i)).magnitude);
		}
		int num = (ANFFBBPFFAH.Count - 2) * 2;
		for (int j = 1; j < ANFFBBPFFAH.Count - 1; j++)
		{
			float num2 = KHMKBCGHPMD + (HPKMHDOILBI - KHMKBCGHPMD) * (float)(j * 2 - 2) / (float)num;
			Vector3 vector = (ANFFBBPFFAH.get_Item(j - 1) - ANFFBBPFFAH.get_Item(j + 1)) * (num2 * 0.5f);
			float num3 = 1f / (DIDGGOPGKLJ.get_Item(j) + DIDGGOPGKLJ.get_Item(j - 1));
			MONHBHCKOBE.Add(ANFFBBPFFAH.get_Item(j) + vector * (DIDGGOPGKLJ.get_Item(j - 1) * num3));
			MONHBHCKOBE.Add(ANFFBBPFFAH.get_Item(j));
			float num4 = KHMKBCGHPMD + (HPKMHDOILBI - KHMKBCGHPMD) * (float)(j * 2 - 1) / (float)num;
			Vector3 vector2 = (ANFFBBPFFAH.get_Item(j - 1) - ANFFBBPFFAH.get_Item(j + 1)) * (num4 * 0.5f);
			MONHBHCKOBE.Add(ANFFBBPFFAH.get_Item(j) - vector2 * (DIDGGOPGKLJ.get_Item(j) * num3));
		}
		MONHBHCKOBE.Add(ANFFBBPFFAH.get_Item(ANFFBBPFFAH.Count - 1));
		int num5 = Mathf.RoundToInt(DIDGGOPGKLJ.get_Item(0) / KODNFMODDJH);
		float num6 = 1f / (float)(num5 + 1);
		PLDNADKNAIA.Add(ANFFBBPFFAH.get_Item(0));
		for (int k = 1; k <= num5; k++)
		{
			Vector3 item = AIONBMIFEPG((float)k * num6, MONHBHCKOBE.get_Item(0), MONHBHCKOBE.get_Item(1), MONHBHCKOBE.get_Item(2));
			PLDNADKNAIA.Add(item);
		}
		for (int l = 1; l < ANFFBBPFFAH.Count - 2; l++)
		{
			PLDNADKNAIA.Add(ANFFBBPFFAH.get_Item(l));
			num5 = Mathf.RoundToInt(DIDGGOPGKLJ.get_Item(l) / KODNFMODDJH);
			num6 = 1f / (float)(num5 + 1);
			int num7 = (l - 1) * 3 + 2;
			for (int m = 1; m <= num5; m++)
			{
				Vector3 item2 = ELFIDKHKMAJ((float)m * num6, MONHBHCKOBE.get_Item(num7), MONHBHCKOBE.get_Item(num7 + 1), MONHBHCKOBE.get_Item(num7 + 2), MONHBHCKOBE.get_Item(num7 + 3));
				PLDNADKNAIA.Add(item2);
			}
		}
		PLDNADKNAIA.Add(ANFFBBPFFAH.get_Item(ANFFBBPFFAH.Count - 2));
		num5 = Mathf.RoundToInt(DIDGGOPGKLJ.get_Item(ANFFBBPFFAH.Count - 2) / KODNFMODDJH);
		num6 = 1f / (float)(num5 + 1);
		int num8 = MONHBHCKOBE.Count - 3;
		for (int n = 1; n <= num5; n++)
		{
			Vector3 item3 = AIONBMIFEPG((float)n * num6, MONHBHCKOBE.get_Item(num8), MONHBHCKOBE.get_Item(num8 + 1), MONHBHCKOBE.get_Item(num8 + 2));
			PLDNADKNAIA.Add(item3);
		}
		PLDNADKNAIA.Add(ANFFBBPFFAH.get_Item(ANFFBBPFFAH.Count - 1));
		return PLDNADKNAIA;
	}

	public static List<Vector3> OLAAOFDFHPB(IList<Vector3> ANFFBBPFFAH, int NIGBMLBCOIE, float BEHMKEPMCJI, bool EIJJJNEBLLN = false, List<Vector3> PLDNADKNAIA = null)
	{
		return PLDNADKNAIA;
	}
}
