using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class FCCLFMINCPK : BPDEIIKJMKI
{
	[CompilerGenerated]
	private string FEKPAIBELCB__BackingField;

	[CompilerGenerated]
	private string JIEHJHDHKCD__BackingField;

	[CompilerGenerated]
	private uint MDDGLBLMPKP__BackingField;

	[CompilerGenerated]
	private readonly uint[] BHJIBPEHDGA__BackingField;

	[CompilerGenerated]
	private readonly OKIMLLFDIBM HGACHNICIFD__BackingField;

	public DJDMCMGOFON LDDHHGFEBBI => DJDMCMGOFON.Precious;

	public uint BJHIGAPDGBP => AKFBPHIKGDJ?.BJHIGAPDGBP ?? 0;

	public string GPCAEFFCAME
	{
		[CompilerGenerated]
		get
		{
			return FEKPAIBELCB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FEKPAIBELCB__BackingField = value;
		}
	}

	public string MCNONMEEOEB
	{
		[CompilerGenerated]
		get
		{
			return JIEHJHDHKCD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JIEHJHDHKCD__BackingField = value;
		}
	}

	public string MOLMKCBPIAH
	{
		get
		{
			if (!OCPCPAPOHFG())
			{
				return AKFBPHIKGDJ?.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			return HOMJKCMHFCE.OEFJKLGKDEC(382033);
		}
	}

	public uint IILPPJKCLIO
	{
		[CompilerGenerated]
		get
		{
			return MDDGLBLMPKP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDDGLBLMPKP__BackingField = value;
		}
	}

	public uint[] IKKFIHEJIJM
	{
		[CompilerGenerated]
		get
		{
			return BHJIBPEHDGA__BackingField;
		}
	}

	public uint OBMPCABEPHF => AKFBPHIKGDJ?.OBMPCABEPHF ?? 0;

	public OKIMLLFDIBM AKFBPHIKGDJ
	{
		[CompilerGenerated]
		get
		{
			return HGACHNICIFD__BackingField;
		}
	}

	public ECMAIKAJMOI DBLDNHLFAPJ()
	{
		if (OCPCPAPOHFG() || AKFBPHIKGDJ == null)
		{
			return ECMAIKAJMOI.NotComplete;
		}
		if (IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.CNLJBBBONOA(AKFBPHIKGDJ.BJHIGAPDGBP))
		{
			return ECMAIKAJMOI.CanReceive;
		}
		return ECMAIKAJMOI.Received;
	}

	public bool HIIEBPJCGFN()
	{
		return DBLDNHLFAPJ() == ECMAIKAJMOI.CanReceive;
	}

	public void DOHDOPNKGLC()
	{
		IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.LKGGKMKIDON(BJHIGAPDGBP);
	}

	public string AOGICOKKCMM()
	{
		if (OCPCPAPOHFG())
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(382034);
		}
		return AKFBPHIKGDJ.CBJNHMPKKCN.EFBNCCHMFCE;
	}

	public bool OCPCPAPOHFG()
	{
		return IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.MGIGGLEGGIL(BJHIGAPDGBP);
	}

	public string CFFKLEFDHLP()
	{
		if (OCPCPAPOHFG())
		{
			return "";
		}
		if (AKFBPHIKGDJ.MOELFJNGPDD != null && (AKFBPHIKGDJ.MOELFJNGPDD.Count == 0 || AKFBPHIKGDJ.MOELFJNGPDD[0] == 0))
		{
			PDBIGJABHBL dataById = LKPKEOCIFAI.MNCEOOAEALN.GetDataById(BJHIGAPDGBP);
			if (dataById != null)
			{
				return FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
			}
		}
		return AKFBPHIKGDJ.BFMLOLHOLPC.EFBNCCHMFCE;
	}

	public uint DINABJJDKJM()
	{
		return AKFBPHIKGDJ.CICBJAGANKJ;
	}

	public bool OEBOMDOGCDI(uint PAPJDGEPNMB)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public BBIPLPPPFFN[] HLDHDAEBLLE()
	{
		if (AKFBPHIKGDJ == null)
		{
			return null;
		}
		if (AKFBPHIKGDJ.KGLGPCKECDN == null || AKFBPHIKGDJ.KGLGPCKECDN.Count == 0)
		{
			return null;
		}
		BBIPLPPPFFN[] array = new BBIPLPPPFFN[AKFBPHIKGDJ.KGLGPCKECDN.Count];
		int num = 0;
		foreach (KeyValuePair<uint, uint> item in AKFBPHIKGDJ.KGLGPCKECDN)
		{
			BBIPLPPPFFN bBIPLPPPFFN = new BBIPLPPPFFN();
			bBIPLPPPFFN.CICBJAGANKJ = item.Key;
			bBIPLPPPFFN.KPLBBCMGMKJ = (int)item.Value;
			array[num] = bBIPLPPPFFN;
			num++;
		}
		return array;
	}

	private void LPGHBBNLIFA()
	{
		if (AKFBPHIKGDJ != null)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AKFBPHIKGDJ.CICBJAGANKJ);
			if (dataById != null)
			{
				GPCAEFFCAME = dataById.BOBFHGFNCKJ + "/" + dataById.HJANMMINPGN;
				MCNONMEEOEB = GPCAEFFCAME + "_L";
				IILPPJKCLIO = (uint)dataById.LLHOLOLDGHL;
			}
		}
	}

	public bool FODBJDFHHJC()
	{
		return IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.BFJDHPKKBJL(BJHIGAPDGBP);
	}

	public FCCLFMINCPK(OKIMLLFDIBM DMLAAAJAFLL)
	{
		HGACHNICIFD__BackingField = DMLAAAJAFLL;
		LPGHBBNLIFA();
	}

	public Dictionary<uint, uint> ILCKBMDDDNH()
	{
		/*Error: Read out of bounds.*/;
	}

	public FCCLFMINCPK(uint IHCHOJFOAAJ)
	{
		HGACHNICIFD__BackingField = LKPKEOCIFAI.ANMIEKDMOJP.GetDataById(IHCHOJFOAAJ);
		LPGHBBNLIFA();
	}
}
