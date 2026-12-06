using System;
using UnityEngine;

public sealed class ANGLNNJABPC : GBACOEIPLIA
{
	public static readonly ANGLNNJABPC IMEHFOJFKKB = new ANGLNNJABPC();

	private const float HBDFJODBDLC = 0.12f;

	public Vector3 NLDDLPKEKLG(NOIBENINIII AGFOOEIJDHF, Vector3 KJFHGALPJLK, float PPEBGLMJMAK)
	{
		Vector3 aCCPPFCJFKG = new Vector3(KJFHGALPJLK.x, 0f, KJFHGALPJLK.z);
		float magnitude = aCCPPFCJFKG.magnitude;
		bool flag = PPEBGLMJMAK < IDLOKNPNCBJ.OPLLFDNKEAC(AGFOOEIJDHF) || !LAAJGIMJFAC.HCDJGOPBEKF(aCCPPFCJFKG);
		if (flag)
		{
			aCCPPFCJFKG = AGFOOEIJDHF.COAJIAIFHLN.GKNDENADGJN * Vector3.forward;
			aCCPPFCJFKG.y = 0f;
			if (!LAAJGIMJFAC.HCDJGOPBEKF(aCCPPFCJFKG))
			{
				return KJFHGALPJLK;
			}
		}
		float num = Mathf.Atan2(KJFHGALPJLK.y, magnitude) * 57.29578f;
		float num2 = LAAJGIMJFAC.COOMFBNBHKH(num, float.NaN);
		if (!flag && Mathf.Approximately(num2, num))
		{
			return KJFHGALPJLK;
		}
		float f = num2 * ((float)Math.PI / 180f);
		return aCCPPFCJFKG.normalized * Mathf.Cos(f) + Vector3.up * Mathf.Sin(f);
	}

	public bool LFDMOKMOMEP(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null)
		{
			return false;
		}
		bool flag = AGFOOEIJDHF.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB<DJAOPEJKEAC>();
		bool flag2 = AGFOOEIJDHF.KDNGOJBGBPC != null && AGFOOEIJDHF.KDNGOJBGBPC.FHIFGJBKDJI(MBKAAMJMAKE.Gaze);
		return flag & flag2;
	}

	private ANGLNNJABPC()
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

	public float OCKLOEAPEMM(NOIBENINIII AGFOOEIJDHF)
	{
		if (!BEBLPHJNNIK(AGFOOEIJDHF))
		{
			return 0f;
		}
		return 0.12f;
	}

	private static bool BEBLPHJNNIK(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF.OONPPDDLLNL != null)
		{
			return AGFOOEIJDHF.OONPPDDLLNL.LHCFKNEOEBI;
		}
		return false;
	}

	public Vector3 FGLMLPNDGIK(NOIBENINIII AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF.JOHAFKBDFPB != null && AGFOOEIJDHF.JOHAFKBDFPB.LBIIOCDFILL())
		{
			Vector3 aCCPPFCJFKG = AGFOOEIJDHF.COAJIAIFHLN.GKNDENADGJN * Vector3.forward;
			aCCPPFCJFKG.y = 0f;
			if (!LAAJGIMJFAC.HCDJGOPBEKF(aCCPPFCJFKG))
			{
				return Vector3.forward;
			}
			return aCCPPFCJFKG.normalized;
		}
		if (!BEBLPHJNNIK(AGFOOEIJDHF) && LAAJGIMJFAC.HCDJGOPBEKF(AGFOOEIJDHF.COAJIAIFHLN.NMKKOHAHIJE))
		{
			return AGFOOEIJDHF.COAJIAIFHLN.NMKKOHAHIJE.normalized;
		}
		return FFNMHKDLFFI.IMEHFOJFKKB.FGLMLPNDGIK(AGFOOEIJDHF);
	}
}
