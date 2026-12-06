using UnityEngine;

public class IBNLGLLHHPD : NIDNNLOIEEE, JCMIIHNGEBA, KHGLMFEDMKD, MLOCLDHOPAO
{
	private const float DAKOMNABNLK = 0.1f;

	private const float PDCFPHFGGAA = 0.6f;

	private const float CFHBKMBFCKH = 0.8f;

	private const float JPEKBHAEOOC = 1.5f;

	private const uint KKDHMCFGCKO = 9400003u;

	private const uint GDFMODBGAKE = 9400004u;

	private LMPAPNMOPGP GLBCPMBJKKN;

	private float POCAFLAEFCE;

	private bool KIENEICIHCF;

	private bool AKDIIPEJMOA;

	private bool JPJLPPEOENL;

	private bool HNLEACFDABN;

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		DJABAPHONGP();
		HNLEACFDABN = true;
		if (GLBCPMBJKKN == null)
		{
			GLBCPMBJKKN = new LMPAPNMOPGP(IMKMEEMFBJP);
		}
		GLBCPMBJKKN.ILPMNIADPKN((FPMAOCPFJND obj) =>
		{
			if ((bool)obj.GMBKEIFHFIC)
			{
				obj.GMBKEIFHFIC.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
			}
		});
		GLBCPMBJKKN.CBBBACEDFIK();
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private void CHHNEEIGDGC()
	{
		if (GLBCPMBJKKN != null)
		{
			GLBCPMBJKKN.BACGNJEFFDB();
		}
		GLBCPMBJKKN = null;
	}

	public void HIIHJLINEFP()
	{
		if (!KIENEICIHCF)
		{
			return;
		}
		KIENEICIHCF = false;
		if (!HNLEACFDABN || !DNCPDCJEAIG.BINOPALHLCI)
		{
			return;
		}
		float oOHKOLFPJDB = ((AKDIIPEJMOA && JPJLPPEOENL) ? 0.8f : 0.6f);
		if (!JIGFEFMMCMJ.IMEHFOJFKKB.NPJJCGENOKO(DNCPDCJEAIG.COAJIAIFHLN.NNIKPDKALCI, oOHKOLFPJDB, 1.5f, out var AHFKBCLPINB))
		{
			return;
		}
		if (!AKDIIPEJMOA)
		{
			AKDIIPEJMOA = true;
			JPJLPPEOENL = AHFKBCLPINB;
			return;
		}
		bool flag = JPJLPPEOENL != AHFKBCLPINB;
		JPJLPPEOENL = AHFKBCLPINB;
		if (flag)
		{
			uint dMLAAAJAFLL = (AHFKBCLPINB ? 9400003u : 9400004u);
			DNCPDCJEAIG.AMKNLFKIFDO?.KPOBJBNKLJP(dMLAAAJAFLL);
		}
	}

	private void DJABAPHONGP()
	{
		POCAFLAEFCE = 0f;
		KIENEICIHCF = false;
		AKDIIPEJMOA = false;
		JPJLPPEOENL = false;
		HNLEACFDABN = false;
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (HNLEACFDABN && DNCPDCJEAIG.BINOPALHLCI)
		{
			POCAFLAEFCE += PHLIBECGKMO;
			if (!(POCAFLAEFCE < 0.1f))
			{
				POCAFLAEFCE = 0f;
				KIENEICIHCF = true;
			}
		}
	}

	public override void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
