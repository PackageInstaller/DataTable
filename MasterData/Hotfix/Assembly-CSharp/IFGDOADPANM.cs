using System;
using System.Collections.Generic;
using UnityEngine;

public static class IFGDOADPANM
{
	public const float OCEFPMMMHJB = 0.5f;

	public const float EEELGLJJMJA = 10f;

	public const float GHJELCCAPBL = 359f;

	internal static bool CGIBBJBOLBE(Vector2 IDFFHLDMBCL, Vector2 DHJCDCCAMOA, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 EPCMFJADIGC)
	{
		if (BIPCJKMIAAA(IDFFHLDMBCL, ACCGGGPIHAM, FMDHHEJLPML, EPCMFJADIGC))
		{
			return true;
		}
		if (BIPCJKMIAAA(DHJCDCCAMOA, ACCGGGPIHAM, FMDHHEJLPML, EPCMFJADIGC))
		{
			return true;
		}
		if (DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, ACCGGGPIHAM, FMDHHEJLPML, out var HCAMKFEPJJI) || DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, FMDHHEJLPML, EPCMFJADIGC, out HCAMKFEPJJI) || DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, EPCMFJADIGC, ACCGGGPIHAM, out HCAMKFEPJJI))
		{
			return true;
		}
		return false;
	}

	internal static float MINEBGHIHKO(Vector2 DHJCDCCAMOA, Vector2 MMDAOCFNNBE, Vector2 GLNHIDAOGFN)
	{
		return (DHJCDCCAMOA.x - GLNHIDAOGFN.x) * (MMDAOCFNNBE.y - GLNHIDAOGFN.y) - (MMDAOCFNNBE.x - GLNHIDAOGFN.x) * (DHJCDCCAMOA.y - GLNHIDAOGFN.y);
	}

	internal static bool CIJKKEBKAMH(Vector2 IDFFHLDMBCL, Vector2 DHJCDCCAMOA, Bounds DFADCJIPDON)
	{
		Rect rect = new Rect(DFADCJIPDON.min.x, DFADCJIPDON.min.z, DFADCJIPDON.size.x, DFADCJIPDON.size.z);
		if (rect.Contains(IDFFHLDMBCL) || rect.Contains(DHJCDCCAMOA))
		{
			return true;
		}
		Vector2 vector = new Vector2(rect.xMin, rect.yMin);
		Vector2 vector2 = new Vector2(rect.xMax, rect.yMin);
		Vector2 vector3 = new Vector2(rect.xMax, rect.yMax);
		Vector2 vector4 = new Vector2(rect.xMin, rect.yMax);
		if (!DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, vector, vector2) && !DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, vector2, vector3) && !DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, vector3, vector4))
		{
			return DEIGDGLFHMO(IDFFHLDMBCL, DHJCDCCAMOA, vector4, vector);
		}
		return true;
	}

	internal static bool BIPCJKMIAAA(Vector2 PDHMIFOADMN, Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 EPCMFJADIGC)
	{
		float num = MINEBGHIHKO(PDHMIFOADMN, ACCGGGPIHAM, FMDHHEJLPML);
		float num2 = MINEBGHIHKO(PDHMIFOADMN, FMDHHEJLPML, EPCMFJADIGC);
		float num3 = MINEBGHIHKO(PDHMIFOADMN, EPCMFJADIGC, ACCGGGPIHAM);
		bool flag = num < 0f || num2 < 0f || num3 < 0f;
		bool flag2 = num > 0f || num2 > 0f || num3 > 0f;
		return !(flag & flag2);
	}

	internal static bool DEIGDGLFHMO(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 EPCMFJADIGC, Vector2 GLMFLEDLPEK)
	{
		Vector2 HCAMKFEPJJI;
		return DEIGDGLFHMO(ACCGGGPIHAM, FMDHHEJLPML, EPCMFJADIGC, GLMFLEDLPEK, out HCAMKFEPJJI);
	}

	internal static bool DEIGDGLFHMO(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML, Vector2 EPCMFJADIGC, Vector2 GLMFLEDLPEK, out Vector2 HCAMKFEPJJI)
	{
		HCAMKFEPJJI = Vector2.zero;
		Vector2 vector = FMDHHEJLPML - ACCGGGPIHAM;
		Vector2 fMDHHEJLPML = GLMFLEDLPEK - EPCMFJADIGC;
		float num = DNPPFGPGIGC(vector, fMDHHEJLPML);
		if (Mathf.Abs(num) < 1E-06f)
		{
			return false;
		}
		Vector2 aCCGGGPIHAM = EPCMFJADIGC - ACCGGGPIHAM;
		float num2 = DNPPFGPGIGC(aCCGGGPIHAM, fMDHHEJLPML) / num;
		float num3 = DNPPFGPGIGC(aCCGGGPIHAM, vector) / num;
		if (num2 < 0f || num2 > 1f || num3 < 0f || num3 > 1f)
		{
			return false;
		}
		HCAMKFEPJJI = ACCGGGPIHAM + vector * num2;
		return true;
	}

	public static bool OLDBMGBLOHN(Vector3 EOHDLOALADA, Vector3 FDNEKKOBDFJ, Vector3 AFEANGCIHIP, float NLDFNLJKJHG, float BKJFIEKPAEH, float KGGMHHMGPLO)
	{
		Vector2 vector = new Vector2(AFEANGCIHIP.x - EOHDLOALADA.x, AFEANGCIHIP.z - EOHDLOALADA.z);
		float magnitude = vector.magnitude;
		if (HNOJNBDMFDD(EOHDLOALADA, AFEANGCIHIP, NLDFNLJKJHG))
		{
			return true;
		}
		if (KGGMHHMGPLO <= 0f || float.IsNaN(KGGMHHMGPLO) || float.IsInfinity(KGGMHHMGPLO))
		{
			return false;
		}
		if (magnitude > BKJFIEKPAEH)
		{
			return false;
		}
		float num = Mathf.Clamp(KGGMHHMGPLO, 1f, 360f);
		if (num >= 359f)
		{
			return true;
		}
		Vector2 lhs = new Vector2(FDNEKKOBDFJ.x, FDNEKKOBDFJ.z);
		if (lhs.sqrMagnitude < 1E-05f || vector.sqrMagnitude < 1E-05f)
		{
			return true;
		}
		lhs.Normalize();
		Vector2 normalized = vector.normalized;
		float num2 = Vector2.Dot(lhs, normalized);
		float num3 = Mathf.Cos(num * 0.5f * ((float)Math.PI / 180f));
		return num2 + 1E-05f >= num3;
	}

	public static Bounds PNNNANMINEB(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float DEGMBOGDPCI, float FEFDGLAJOJI)
	{
		Vector3 min = Vector3.Min(FEJNILNCPEL, BHPNAHLMIHE);
		Vector3 max = Vector3.Max(FEJNILNCPEL, BHPNAHLMIHE);
		Bounds result = default;
		result.SetMinMax(min, max);
		result.Expand(new Vector3(DEGMBOGDPCI * 2f, FEFDGLAJOJI * 2f, DEGMBOGDPCI * 2f));
		return result;
	}

	internal static float DNPPFGPGIGC(Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		return ACCGGGPIHAM.x * FMDHHEJLPML.y - ACCGGGPIHAM.y * FMDHHEJLPML.x;
	}

	public static bool HNOJNBDMFDD(Vector3 EOHDLOALADA, Vector3 AFEANGCIHIP, float NLDFNLJKJHG)
	{
		if (NLDFNLJKJHG <= 0f)
		{
			return false;
		}
		float num = AFEANGCIHIP.x - EOHDLOALADA.x;
		float num2 = AFEANGCIHIP.z - EOHDLOALADA.z;
		return num * num + num2 * num2 <= NLDFNLJKJHG * NLDFNLJKJHG;
	}

	public static bool JDBDMKEIELM(List<OKOIFJCENEH> FNKONFFJOBC, int ENDIMACDEPO, int PFKLFDAIKID, Vector2 NKKDHHJOMNL, Vector2 BDPNLKCAKJO, out int FIIMLPLPMEI, out int LCPOINLKCLD)
	{
		FIIMLPLPMEI = 0;
		LCPOINLKCLD = 0;
		if (FNKONFFJOBC == null)
		{
			return false;
		}
		int count = FNKONFFJOBC.Count;
		if (ENDIMACDEPO < 0)
		{
			ENDIMACDEPO = 0;
		}
		if (PFKLFDAIKID > count)
		{
			PFKLFDAIKID = count;
		}
		for (int i = ENDIMACDEPO; i < PFKLFDAIKID; i++)
		{
			FIIMLPLPMEI++;
			OKOIFJCENEH oKOIFJCENEH = FNKONFFJOBC.get_Item(i);
			if (CIJKKEBKAMH(NKKDHHJOMNL, BDPNLKCAKJO, oKOIFJCENEH.NOOCIDIJLCD))
			{
				LCPOINLKCLD++;
				Vector2 aCCGGGPIHAM = new Vector2(oKOIFJCENEH.PHEDDMOBEBD.x, oKOIFJCENEH.PHEDDMOBEBD.z);
				Vector2 fMDHHEJLPML = new Vector2(oKOIFJCENEH.DKLDMOIJKBG.x, oKOIFJCENEH.DKLDMOIJKBG.z);
				Vector2 ePCMFJADIGC = new Vector2(oKOIFJCENEH.BFGJOGCONKD.x, oKOIFJCENEH.BFGJOGCONKD.z);
				if (CGIBBJBOLBE(NKKDHHJOMNL, BDPNLKCAKJO, aCCGGGPIHAM, fMDHHEJLPML, ePCMFJADIGC))
				{
					return true;
				}
			}
		}
		return false;
	}
}
