using GF2.FixedMath;
using UnityEngine;

public class GABDGHEAFOO
{
	private const float KOBIEKOOLHF = 0.2f;

	private const float CKFCBJJPKHJ = 1f;

	public const float HGCEFKGDKAB = 5f;

	public void LJOOKPNOJKN(EFNJNPDBIBH FBINCOIOMCE, OKBCFGJBKMD JMPFMEIHELG)
	{
		if (FBINCOIOMCE != null)
		{
			FBINCOIOMCE.DKFFFHPLPEA(0f);
			if (JMPFMEIHELG != null)
			{
				JMPFMEIHELG.LNIBOOHEIAD = IHACMJIFKLI.Idle;
			}
		}
	}

	public void Update(EFNJNPDBIBH FBINCOIOMCE, AGGEBKLHHBE OCFPBMHKNFO, float PHLIBECGKMO)
	{
		if (FBINCOIOMCE != null)
		{
			float num = FBINCOIOMCE.BDBHOAGNOED;
			num += FBINCOIOMCE.IPNFEHCOJPD();
			if (ODMDINGNLFO(FBINCOIOMCE, OCFPBMHKNFO))
			{
				num -= 0.2f * PHLIBECGKMO;
			}
			num = Mathf.Clamp(num, 0f, 5f);
			FBINCOIOMCE.DKFFFHPLPEA(num);
		}
	}

	private bool KBMPCPAILCI(EFNJNPDBIBH FBINCOIOMCE, AGGEBKLHHBE OCFPBMHKNFO)
	{
		if (OCFPBMHKNFO == null)
		{
			return false;
		}
		if (!(OCFPBMHKNFO is NOIBENINIII { PJFDLBJENCE: not null } nOIBENINIII))
		{
			return false;
		}
		float num = nOIBENINIII.PJFDLBJENCE.PPJOCEJLFON;
		if (!FBINCOIOMCE.AJHLILKGHPP(out var IEELGIJIDAL))
		{
			return false;
		}
		fixV3 fixV4 = IEELGIJIDAL.BMPKMJAHGJB;
		return (new Vector3(fix64.KPIDMNAKHIJ(fixV4.x), fix64.KPIDMNAKHIJ(fixV4.y), fix64.KPIDMNAKHIJ(fixV4.z)) - OCFPBMHKNFO.FGFGFDDKLPC).sqrMagnitude <= num * num;
	}

	private bool ODMDINGNLFO(EFNJNPDBIBH FBINCOIOMCE, AGGEBKLHHBE OCFPBMHKNFO)
	{
		if (OMHIICNDGBA.FJGEBJEBPJG - FBINCOIOMCE.LHALBAHDPMK < 1f)
		{
			return false;
		}
		return !KBMPCPAILCI(FBINCOIOMCE, OCFPBMHKNFO);
	}

	public void KBOMBBLPICM(EFNJNPDBIBH FBINCOIOMCE, float ADJPNLHAAGF, uint BELEJMIPJMO)
	{
		if (FBINCOIOMCE != null)
		{
			PMLBKGEGJGL pMLBKGEGJGL = new PMLBKGEGJGL(BELEJMIPJMO);
			FBINCOIOMCE.FLABODFILNM(pMLBKGEGJGL);
			pMLBKGEGJGL.FEFCMDCNIAL(new PCPMIFKBIPG(BELEJMIPJMO, DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(BELEJMIPJMO)?.FGFGFDDKLPC ?? Vector3.zero, LCBEFNEMONC.Default, 1f, OMHIICNDGBA.FJGEBJEBPJG));
			float a = FBINCOIOMCE.BDBHOAGNOED + ADJPNLHAAGF;
			a = Mathf.Min(a, 5f);
			FBINCOIOMCE.DKFFFHPLPEA(a);
		}
	}

	public GABDGHEAFOO()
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
}
