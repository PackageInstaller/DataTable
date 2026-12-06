using CommonFrameWork;
using UnityEngine;

public class PLHIPBONIGG : KNENPGBDCJE
{
	private GameObject JDNLIEPOLMF;

	public void DCHCAENKJLF()
	{
		if (JDNLIEPOLMF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JDNLIEPOLMF);
			JDNLIEPOLMF = null;
		}
	}

	public override void FAGHHFMMNLH()
	{
	}

	public override void PPDFDNHBAIB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC7*/;
	}

	public void MAGALKNMLEJ(PFKPKOFAJKD NDPOONIEMHK)
	{
		string text = NDPOONIEMHK.FPGEFLMBLHH;
		if (!MFOJJCADFLK.FNGCCMMKDEK(text))
		{
			string lJOKKHADJFE = "Assets/ArtsResource/Effect/Effect_sum/Chess/" + text + ".prefab";
			JDNLIEPOLMF = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			if (!(JDNLIEPOLMF == null))
			{
				JDNLIEPOLMF.transform.SetParent(AGFOOEIJDHF.IIHMKDNGOAA);
				JDNLIEPOLMF.transform.MDCAEBBOIKK();
				float x = (float)DLPLGNHPJKE.OBMBLPHCNOB((AGFOOEIJDHF as LAFMNFPADBK)?.FOGGPDJOKBP, null, NDPOONIEMHK.CDNLFPDIFLL);
				JDNLIEPOLMF.transform.localScale = new Vector3(x, 1f, 1f);
			}
		}
	}

	public override void EPAEMFLAKDN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC7*/;
	}
}
