using CommonFrameWork;

public class MAPBPPFFDKB : NNPGLAJLNAD, LNCHMBEDHHA
{
	private const float GCAPPLMMMCK = 0.5f;

	private AJKNCHEJGEA KLCOMNNBGGG;

	private bool MOCHBOJPNOG;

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

	public string FLBFKNJAJHJ => "Dead";

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	public MAPBPPFFDKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		JMPFMEIHELG.HOFNHGOGACB("Dead", IMBDBDFDNLH: false);
		KLCOMNNBGGG?.OFCHJEBIIKP();
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.Death);
	}

	protected override void HEDCNIKFCDC()
	{
		MOCHBOJPNOG = false;
		if (JKNJPNHNFMA.BINOPALHLCI)
		{
			JKNJPNHNFMA.LGEIODCKPEC.GLBFHMAHIOA = false;
			JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.Death);
			return;
		}
		JKNJPNHNFMA.DIMLPEDMIBI.KBDEGDOJFMC?.KDOLFPLKILA(0f, 0.5f);
		JKNJPNHNFMA.DIMLPEDMIBI.BGKHMNBJOPK?.JABIKDNGLAD(IDJOLHPECMD: false);
		KLCOMNNBGGG?.OFCHJEBIIKP();
		KLCOMNNBGGG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, JHKMDAECICF);
	}

	public void HEMFGMIPNJM()
	{
		KLCOMNNBGGG?.OFCHJEBIIKP();
		KLCOMNNBGGG = null;
		MOCHBOJPNOG = true;
		OFCHJEBIIKP(FNMMBOGECDA: true);
		JKNJPNHNFMA.DIMLPEDMIBI?.NNGDJJABHDA?.CCJBKIFNNGC(EADPGMDHEOC.Death);
	}

	private void JHKMDAECICF(object FJOHFBDLKDH = null)
	{
		if (!MOCHBOJPNOG)
		{
			MOCHBOJPNOG = true;
			JKNJPNHNFMA.LJLGPNJMHOH?.LPPAJJGAGKC(MECPMNFJJNA.Dead);
			PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>()?.BENMHBOLKAA(JKNJPNHNFMA);
		}
	}
}
