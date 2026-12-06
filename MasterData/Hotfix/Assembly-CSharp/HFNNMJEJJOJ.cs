using Animancer;

public class HFNNMJEJJOJ : NNPGLAJLNAD, LNCHMBEDHHA
{
	private const float FCJPJEBPEDL = 0.4f;

	private AnimancerState EPFOHCAEIDH;

	private bool LNMDCGBIHGC;

	private bool ADDJEBDJFBF;

	public override CGNOBJICPKD OHECJJNOFJH => CGNOBJICPKD.Full;

	public override OHMBIBHOBLB OGLOHJOHBKH
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string FLBFKNJAJHJ => "Fall";

	public bool NCKFOIBOKLB
	{
		get
		{
			if (DEKFDKHELHK && LNMDCGBIHGC && EPFOHCAEIDH != null && EPFOHCAEIDH.IsValid)
			{
				return EPFOHCAEIDH.NormalizedTime >= 0.4f;
			}
			return false;
		}
	}

	public bool CHDFLOIGJPI()
	{
		if (!NCKFOIBOKLB || ADDJEBDJFBF)
		{
			return false;
		}
		FOEFGKKHLCE();
		return true;
	}

	private void KAIKCMGJIFJ()
	{
		PADJHECFOCO(BBPFHOBFALL.FallLoop.ToString());
	}

	private bool GLAJNLJLMLF()
	{
		return JMPFMEIHELG.HMJGALHBBFB("IsMove") | JMPFMEIHELG.HMJGALHBBFB("IsRoll") | JMPFMEIHELG.HMJGALHBBFB("IsRun");
	}

	protected override void HEDCNIKFCDC()
	{
		LNMDCGBIHGC = false;
		ADDJEBDJFBF = false;
		EPFOHCAEIDH = null;
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CFGJOCOGOOL(EADPGMDHEOC.Fall);
		PADJHECFOCO(BBPFHOBFALL.FallStart.ToString(), 0, 0f, KAIKCMGJIFJ);
	}

	public HFNNMJEJJOJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		if (!LNMDCGBIHGC && JMPFMEIHELG.HMJGALHBBFB("FallReayEnd"))
		{
			LNMDCGBIHGC = true;
			EPFOHCAEIDH = PADJHECFOCO(BBPFHOBFALL.FallEnd.ToString(), 0, 0f, FOEFGKKHLCE);
		}
		if (NCKFOIBOKLB && !ADDJEBDJFBF && GLAJNLJLMLF())
		{
			FOEFGKKHLCE();
		}
	}

	private void FOEFGKKHLCE()
	{
		if (!ADDJEBDJFBF)
		{
			ADDJEBDJFBF = true;
			JMPFMEIHELG.HOFNHGOGACB("IsFall", IMBDBDFDNLH: false);
		}
	}

	protected override void AKACFDCEELM(bool FNMMBOGECDA)
	{
		LNMDCGBIHGC = false;
		ADDJEBDJFBF = false;
		EPFOHCAEIDH = null;
		JKNJPNHNFMA.DIMLPEDMIBI.NNGDJJABHDA.CCJBKIFNNGC(EADPGMDHEOC.Fall);
		JMPFMEIHELG.HOFNHGOGACB("IsFall", IMBDBDFDNLH: false);
		JMPFMEIHELG.HOFNHGOGACB("FallReayEnd", IMBDBDFDNLH: false);
	}
}
