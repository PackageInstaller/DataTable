using UnityEngine;

public class GEENOCGMKJE : ACBGLJFICDH
{
	private string KOOIMILBHOL;

	private DPNANFLDBLE GOLBJICPKEE;

	private DPNANFLDBLE OEGONHCFIFG;

	public override string BJHIGAPDGBP => "JumpRandomEnd";

	public override void MLPLHOKHBLE(KFLHJODDAMO KABEFJGNOMD)
	{
		if (DPLOAMHFIBC())
		{
			PLICMPDKOLA.KMBPEBMHKDL.BONEMODLPCN(this, MGJJGGDANJN());
		}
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
			OEGONHCFIFG = null;
			return;
		}
		OEGONHCFIFG = PGNCKHKFFBI.BNFKMMNIIAL(text2);
		if (OEGONHCFIFG.GNDKNKEGABP != null)
		{
			Debug.LogError(FADEOMNNLEI(OEGONHCFIFG.GNDKNKEGABP));
		}
	}

	private float MGJJGGDANJN()
	{
		if (OEGONHCFIFG == null)
		{
			return 1f;
		}
		return PGNCKHKFFBI.KDIHNFANEPB(OEGONHCFIFG);
	}

	internal void DBLEOPHALJL(KFLHJODDAMO KABEFJGNOMD, MLNJAECFJGK LMBHAIOKJOO)
	{
		if (!string.IsNullOrEmpty(KOOIMILBHOL))
		{
			LMBHAIOKJOO.KMBPEBMHKDL.IACOCDIDOEE();
			LMBHAIOKJOO.KMBPEBMHKDL.OAJEJHKOKOE(KOOIMILBHOL);
		}
	}

	public override string[] COIKALDCNKB(ACBGLJFICDH GCJPMPHCKAN)
	{
		if (GCJPMPHCKAN == null || !(GCJPMPHCKAN is GEENOCGMKJE))
		{
			return new string[1] { "JumpRandomEnd" };
		}
		return null;
	}

	private bool DPLOAMHFIBC()
	{
		if (GOLBJICPKEE != null)
		{
			return PGNCKHKFFBI.OMLFMNLNOCD(GOLBJICPKEE);
		}
		return true;
	}

	public override string[] MCBFNEKNPOA()
	{
		return new string[1] { KOOIMILBHOL };
	}
}
