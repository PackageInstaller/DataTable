using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public class BJLOJLNFLOM : BPDEIIKJMKI
{
	[CompilerGenerated]
	private string FEKPAIBELCB__BackingField;

	[CompilerGenerated]
	private string JIEHJHDHKCD__BackingField;

	[CompilerGenerated]
	private uint[] BHJIBPEHDGA__BackingField;

	[CompilerGenerated]
	private readonly CFDCFBABLGI HGACHNICIFD__BackingField;

	public DJDMCMGOFON LDDHHGFEBBI
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint BJHIGAPDGBP => AKFBPHIKGDJ?.IHCHOJFOAAJ ?? 0;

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

	public string MOLMKCBPIAH => AKFBPHIKGDJ?.LOFOELMBDBM.EFBNCCHMFCE ?? "";

	public uint IILPPJKCLIO => AKFBPHIKGDJ?.LLHOLOLDGHL ?? 0;

	public uint[] IKKFIHEJIJM
	{
		[CompilerGenerated]
		get
		{
			return BHJIBPEHDGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BHJIBPEHDGA__BackingField = value;
		}
	}

	public uint OBMPCABEPHF => AKFBPHIKGDJ?.LCHEENAAGGA ?? 0;

	public CFDCFBABLGI AKFBPHIKGDJ
	{
		[CompilerGenerated]
		get
		{
			return HGACHNICIFD__BackingField;
		}
	}

	public BJLOJLNFLOM(uint IHCHOJFOAAJ)
	{
		HGACHNICIFD__BackingField = LKPKEOCIFAI.MLIHMGHKANI.GetDataById(IHCHOJFOAAJ);
		LPGHBBNLIFA();
	}

	private void LPGHBBNLIFA()
	{
		IKKFIHEJIJM = new uint[1] { AKFBPHIKGDJ.ICLJHEGOPKG };
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AKFBPHIKGDJ.CICBJAGANKJ);
		if (dataById != null)
		{
			GPCAEFFCAME = dataById.BOBFHGFNCKJ + "/" + dataById.HJANMMINPGN;
			MCNONMEEOEB = GPCAEFFCAME;
		}
	}

	public ECMAIKAJMOI DBLDNHLFAPJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool OEBOMDOGCDI(uint PAPJDGEPNMB)
	{
		if (AKFBPHIKGDJ != null)
		{
			return AKFBPHIKGDJ.ICLJHEGOPKG == PAPJDGEPNMB;
		}
		return false;
	}

	public BBIPLPPPFFN[] HLDHDAEBLLE()
	{
		/*Error: Read out of bounds.*/;
	}

	public bool FODBJDFHHJC()
	{
		return IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.GINNPFOACJM(BJHIGAPDGBP);
	}

	public uint DINABJJDKJM()
	{
		return AKFBPHIKGDJ.CICBJAGANKJ;
	}

	public BJLOJLNFLOM(CFDCFBABLGI DMLAAAJAFLL)
	{
		HGACHNICIFD__BackingField = DMLAAAJAFLL;
		LPGHBBNLIFA();
	}

	public string AOGICOKKCMM()
	{
		return AKFBPHIKGDJ.HPIFBBHAPHL.EFBNCCHMFCE;
	}

	public void DOHDOPNKGLC()
	{
		IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.EHDJHHDCNCM(BJHIGAPDGBP);
	}

	public bool HIIEBPJCGFN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public string CFFKLEFDHLP()
	{
		return FKMFKJHEBJL.GCFGFDPMHFF(AKFBPHIKGDJ.PAICNDDONKG);
	}

	public bool OCPCPAPOHFG()
	{
		return !IKNJDCOHGPN.GMBACJEEACH().KDLMMKDBNIE.OKDKDLOANFM(BJHIGAPDGBP);
	}

	public Dictionary<uint, uint> ILCKBMDDDNH()
	{
		if (AKFBPHIKGDJ == null)
		{
			return null;
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>(2);
		for (int i = 0; i < AKFBPHIKGDJ.PAPJDGEPNMB.Length; i++)
		{
			if (i >= AKFBPHIKGDJ.PLBJLNMMDCI.Length)
			{
				LoggerHelper.Error($"芯片{BJHIGAPDGBP}流派与流派点配置数量不一致，请策划检查配置！");
			}
			else
			{
				dictionary.Add(AKFBPHIKGDJ.PAPJDGEPNMB[i], AKFBPHIKGDJ.PLBJLNMMDCI[i]);
			}
		}
		return dictionary;
	}
}
