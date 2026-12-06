using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class ANOPAFDFHCO
{
	private const float GHMPDJCAFKP = 1E-05f;

	private Vector2[] MGNCMKOKCJO;

	private ushort[] NOELGNFPMHO;

	private readonly List<ONJNKIJJJAF> NMMPPGGKPML = new List<ONJNKIJJJAF>(64);

	public bool AFFJPPPMDLD
	{
		get
		{
			if (MGNCMKOKCJO != null && MGNCMKOKCJO.Length >= 3 && NOELGNFPMHO != null && NOELGNFPMHO.Length >= 3)
			{
				return NMMPPGGKPML.Count > 0;
			}
			return false;
		}
	}

	private static bool KLCMIMADONE(Vector2 PLBJLNMMDCI, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 EPCMFJADIGC)
	{
		if (Mathf.Abs(DNPPFGPGIGC(FMDHHEJLPML - ACCGGGPIHAM, EPCMFJADIGC - ACCGGGPIHAM)) <= 1E-05f)
		{
			return false;
		}
		float num = DNPPFGPGIGC(FMDHHEJLPML - ACCGGGPIHAM, PLBJLNMMDCI - ACCGGGPIHAM);
		float num2 = DNPPFGPGIGC(EPCMFJADIGC - FMDHHEJLPML, PLBJLNMMDCI - FMDHHEJLPML);
		float num3 = DNPPFGPGIGC(ACCGGGPIHAM - EPCMFJADIGC, PLBJLNMMDCI - EPCMFJADIGC);
		bool flag = num < -1E-05f || num2 < -1E-05f || num3 < -1E-05f;
		bool flag2 = num > 1E-05f || num2 > 1E-05f || num3 > 1E-05f;
		return !(flag & flag2);
	}

	public bool JKOLFPIIHJJ(Vector2 BBFNGFLLDGM, Rect PCGJIJFFHIN, float NFOLBFNGLIG)
	{
		if (!AFFJPPPMDLD || PCGJIJFFHIN.width <= 1E-05f || PCGJIJFFHIN.height <= 1E-05f || NFOLBFNGLIG < 0f)
		{
			return false;
		}
		Vector2 pLBJLNMMDCI = new Vector2((BBFNGFLLDGM.x - PCGJIJFFHIN.xMin) / PCGJIJFFHIN.width, (BBFNGFLLDGM.y - PCGJIJFFHIN.yMin) / PCGJIJFFHIN.height);
		if (!GJKBAHCEDCJ(pLBJLNMMDCI))
		{
			return false;
		}
		float num = NFOLBFNGLIG * NFOLBFNGLIG;
		for (int i = 0; i < NMMPPGGKPML.Count; i++)
		{
			ONJNKIJJJAF oNJNKIJJJAF = NMMPPGGKPML.get_Item(i);
			Vector2 cONEILLICCH = ODLFJPHCBPD(MGNCMKOKCJO[oNJNKIJJJAF.HDGMMBFGALD], PCGJIJFFHIN);
			Vector2 jCECOLIPJCB = ODLFJPHCBPD(MGNCMKOKCJO[oNJNKIJJJAF.HJPACNMFFHG], PCGJIJFFHIN);
			if (EKLHAPPJECE(BBFNGFLLDGM, cONEILLICCH, jCECOLIPJCB) + 1E-05f < num)
			{
				return false;
			}
		}
		return true;
	}

	private bool IIIBIKINHON(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0)
		{
			return JFDBEBMJNEE < MGNCMKOKCJO.Length;
		}
		return false;
	}

	private static float EKLHAPPJECE(Vector2 PLBJLNMMDCI, Vector2 CONEILLICCH, Vector2 JCECOLIPJCB)
	{
		Vector2 vector = JCECOLIPJCB - CONEILLICCH;
		float sqrMagnitude = vector.sqrMagnitude;
		if (sqrMagnitude <= 1E-05f)
		{
			return (PLBJLNMMDCI - CONEILLICCH).sqrMagnitude;
		}
		float num = Mathf.Clamp01(Vector2.Dot(PLBJLNMMDCI - CONEILLICCH, vector) / sqrMagnitude);
		Vector2 vector2 = CONEILLICCH + vector * num;
		return (PLBJLNMMDCI - vector2).sqrMagnitude;
	}

	private void NIJCKENBIHJ()
	{
		MGNCMKOKCJO = null;
		NOELGNFPMHO = null;
		NMMPPGGKPML.Clear();
	}

	private bool GJKBAHCEDCJ(Vector2 PLBJLNMMDCI)
	{
		for (int i = 0; i + 2 < NOELGNFPMHO.Length; i += 3)
		{
			Vector2 aCCGGGPIHAM = MGNCMKOKCJO[NOELGNFPMHO[i]];
			Vector2 fMDHHEJLPML = MGNCMKOKCJO[NOELGNFPMHO[i + 1]];
			Vector2 ePCMFJADIGC = MGNCMKOKCJO[NOELGNFPMHO[i + 2]];
			if (KLCMIMADONE(PLBJLNMMDCI, aCCGGGPIHAM, fMDHHEJLPML, ePCMFJADIGC))
			{
				return true;
			}
		}
		return false;
	}

	public bool PFMOKNBCNKK(Sprite IFECOKPIPNB)
	{
		NIJCKENBIHJ();
		if (IFECOKPIPNB == null || IFECOKPIPNB.rect.width <= 1E-05f || IFECOKPIPNB.rect.height <= 1E-05f || IFECOKPIPNB.pixelsPerUnit <= 1E-05f)
		{
			return false;
		}
		Vector2[] vertices;
		ushort[] triangles;
		try
		{
			vertices = IFECOKPIPNB.vertices;
			triangles = IFECOKPIPNB.triangles;
		}
		catch (Exception)
		{
			return false;
		}
		if (vertices == null || vertices.Length < 3 || triangles == null || triangles.Length < 3 || triangles.Length % 3 != 0)
		{
			return false;
		}
		MGNCMKOKCJO = new Vector2[vertices.Length];
		Vector2 pivot = IFECOKPIPNB.pivot;
		float pixelsPerUnit = IFECOKPIPNB.pixelsPerUnit;
		Vector2 size = IFECOKPIPNB.rect.size;
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector2 vector = vertices[i] * pixelsPerUnit + pivot;
			MGNCMKOKCJO[i] = new Vector2(vector.x / size.x, vector.y / size.y);
		}
		NOELGNFPMHO = triangles;
		Dictionary<ulong, int> dictionary = new Dictionary<ulong, int>(triangles.Length);
		for (int j = 0; j + 2 < triangles.Length; j += 3)
		{
			ushort num = triangles[j];
			ushort num2 = triangles[j + 1];
			ushort num3 = triangles[j + 2];
			if (!IIIBIKINHON(num) || !IIIBIKINHON(num2) || !IIIBIKINHON(num3))
			{
				NIJCKENBIHJ();
				return false;
			}
			JJMEPOOGGAM(dictionary, num, num2);
			JJMEPOOGGAM(dictionary, num2, num3);
			JJMEPOOGGAM(dictionary, num3, num);
		}
		foreach (KeyValuePair<ulong, int> item in dictionary)
		{
			if (item.Value == 1)
			{
				NMMPPGGKPML.Add(new ONJNKIJJJAF((int)(item.Key >> 32), (int)(item.Key & 0xFFFFFFFFu)));
			}
		}
		if (!AFFJPPPMDLD)
		{
			NIJCKENBIHJ();
			return false;
		}
		return true;
	}

	private static float DNPPFGPGIGC(Vector2 MDANKFBCFDK, Vector2 KOKKONFAHHP)
	{
		return MDANKFBCFDK.x * KOKKONFAHHP.y - MDANKFBCFDK.y * KOKKONFAHHP.x;
	}

	private static void JJMEPOOGGAM(Dictionary<ulong, int> ELNPCDMFCIB, int NBBCMCCNNEE, int NGMIKKLPAKI)
	{
		int num = Mathf.Min(NBBCMCCNNEE, NGMIKKLPAKI);
		int num2 = Mathf.Max(NBBCMCCNNEE, NGMIKKLPAKI);
		ulong key = ((ulong)(uint)num << 32) | (uint)num2;
		ELNPCDMFCIB.TryGetValue(key, out var value);
		ELNPCDMFCIB.set_Item(key, value + 1);
	}

	private static Vector2 ODLFJPHCBPD(Vector2 JCNCMIHNCOF, Rect PCGJIJFFHIN)
	{
		return new Vector2(Mathf.Lerp(PCGJIJFFHIN.xMin, PCGJIJFFHIN.xMax, JCNCMIHNCOF.x), Mathf.Lerp(PCGJIJFFHIN.yMin, PCGJIJFFHIN.yMax, JCNCMIHNCOF.y));
	}
}
