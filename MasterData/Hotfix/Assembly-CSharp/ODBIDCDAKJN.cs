using UnityEngine;

internal class ODBIDCDAKJN : ACBGLJFICDH
{
	private string LOFOELMBDBM;

	private bool AJFKHBBCDIB;

	private string KOOIMILBHOL;

	private DPNANFLDBLE GOLBJICPKEE;

	private DPNANFLDBLE NNOLCFEFIHN;

	public override string BJHIGAPDGBP => "SelectionClick";

	public override void MLPLHOKHBLE(KFLHJODDAMO KABEFJGNOMD)
	{
		if (GOLBJICPKEE == null || KABEFJGNOMD.DDFILLABJKL.OMLFMNLNOCD(GOLBJICPKEE))
		{
			KABEFJGNOMD.DFHENCCJMJB.OEEGODMFDJM(KOOIMILBHOL, LOFOELMBDBM, AJFKHBBCDIB, NNOLCFEFIHN, IAKKGMJIPML);
		}
	}

	public override string[] COIKALDCNKB(ACBGLJFICDH GCJPMPHCKAN)
	{
		//IL_0021: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			return (string[])/*Error near IL_0003: Stack underflow*/;
		}
		if ((float)/*Error near IL_0023: Stack underflow*/ <= (float)/*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -1;
		/*Error near IL_0025: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected override void EPAEMFLAKDN()
	{
		KOOIMILBHOL = CEDHCJMBJNH(MINCEENPJJJ.Arg1);
		string text = FOCEDAMJHHB(MINCEENPJJJ.Arg2, "");
		if (string.IsNullOrEmpty(text))
		{
			GOLBJICPKEE = null;
		}
		else
		{
			GOLBJICPKEE = PGNCKHKFFBI.KOKLOJFGFAG(text);
			if (GOLBJICPKEE.GNDKNKEGABP != null)
			{
				Debug.LogError(FADEOMNNLEI(GOLBJICPKEE.GNDKNKEGABP));
			}
		}
		string text2 = FOCEDAMJHHB(MINCEENPJJJ.Arg3, "");
		if (string.IsNullOrEmpty(text2))
		{
			NNOLCFEFIHN = null;
		}
		else
		{
			NNOLCFEFIHN = PGNCKHKFFBI.BNFKMMNIIAL(text2);
			if (NNOLCFEFIHN.GNDKNKEGABP != null)
			{
				Debug.LogError(FADEOMNNLEI(NNOLCFEFIHN.GNDKNKEGABP));
			}
		}
		LOFOELMBDBM = HILPMNCFCDD<string>(MINCEENPJJJ.Arg4);
		AJFKHBBCDIB = FOCEDAMJHHB(MINCEENPJJJ.Arg5, NOOLOMJBICO: true);
	}

	public override string[] MCBFNEKNPOA()
	{
		return new string[1] { KOOIMILBHOL };
	}

	public override bool CCECLCNFIIJ()
	{
		return true;
	}
}
