public class LLHBAALPINA : NNPGLAJLNAD, LNCHMBEDHHA
{
	private bool LCIPCMCNOIH;

	private bool HEAPIFLCBKG;

	private float EPCJJLIGFMK;

	private uint LIOBBPDECHB;

	public override CGNOBJICPKD OHECJJNOFJH => CGNOBJICPKD.Full;

	public override OHMBIBHOBLB OGLOHJOHBKH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override AKBPLIGLCEA EEMMADAENDL
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public string FLBFKNJAJHJ => "Dying";

	protected override void HEDCNIKFCDC()
	{
		LCIPCMCNOIH = false;
		HEAPIFLCBKG = false;
		EPCJJLIGFMK = JOBJAIEOIJB();
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.Death);
		if (JMPFMEIHELG.OOCOIBFDPPE("FormState") == 3)
		{
			PADJHECFOCO("DieFly", 0, 0.1f, DGOPLNMLENK);
		}
		else
		{
			PADJHECFOCO("Die", 0, 0.1f, DGOPLNMLENK);
		}
		JKNJPNHNFMA.LJLGPNJMHOH.LPPAJJGAGKC(MECPMNFJJNA.Dying);
		JIFMLCNPBKJ();
	}

	private void JIFMLCNPBKJ()
	{
		(JKNJPNHNFMA.BLLNJPPEOKF?.NKGFNBPBCGI<EECGILIAIAN>())?.JIFMLCNPBKJ();
	}

	private void PMKMONCHFGK()
	{
		uint lIOBBPDECHB = LIOBBPDECHB;
		if (lIOBBPDECHB != 0)
		{
			LIOBBPDECHB = 0u;
			JKNJPNHNFMA.MFHNGHKCIOJ?.KPOBJBNKLJP(OCPKMAPNEAI.CPHAJOBJLKL(lIOBBPDECHB));
		}
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!HEAPIFLCBKG)
		{
			EPCJJLIGFMK -= PHLIBECGKMO;
			if (LCIPCMCNOIH && EPCJJLIGFMK <= 0f)
			{
				HEAPIFLCBKG = true;
				JMPFMEIHELG.HOFNHGOGACB("Dead", IMBDBDFDNLH: true);
			}
		}
	}

	public LLHBAALPINA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	private float JOBJAIEOIJB()
	{
		uint num = 0u;
		if (JKNJPNHNFMA.EOOGFICNNAN == GAOIAFMJJNA.UnitCharacter)
		{
			num = NOPECNBKLGJ.IMEHFOJFKKB.FLPAFAJOPFC;
		}
		else
		{
			if (JKNJPNHNFMA.LCJGEJKPIFD?.AKFBPHIKGDJ == null)
			{
				return 0f;
			}
			num = JKNJPNHNFMA.LCJGEJKPIFD.AKFBPHIKGDJ.BEIKIBGOIDK;
		}
		MNJHDIILLDK dataById = LKPKEOCIFAI.EKBGNINGJPH.GetDataById(num);
		if (dataById == null || !dataById.LPMJINJEHIA.TryGetValue(3u, out var value) || value == 0)
		{
			return 0f;
		}
		OCPKMAPNEAI dMLAAAJAFLL = OCPKMAPNEAI.CPHAJOBJLKL(value);
		dMLAAAJAFLL.IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
		dMLAAAJAFLL.EECCFHLIFOE(JKNJPNHNFMA);
		JKNJPNHNFMA.ALKPHMHCNPG?.KPOBJBNKLJP(dMLAAAJAFLL);
		LIOBBPDECHB = value;
		return dMLAAAJAFLL.MKLGCENPBKL;
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		EPCJJLIGFMK = 0f;
		PMKMONCHFGK();
	}

	private void DGOPLNMLENK()
	{
		LCIPCMCNOIH = true;
	}
}
