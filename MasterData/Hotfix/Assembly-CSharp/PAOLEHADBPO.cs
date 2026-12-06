using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;

public class PAOLEHADBPO : FMABEJIKOKB, KJKCOMAABEA, PLMCIBMJPLP
{
	private BDMBBEEBBJP AGFOOEIJDHF;

	private ELHOCJCCOHO CFHJEJMPENA;

	[CompilerGenerated]
	private FPMCGHHDJCP MMLNFCGMJPD__BackingField;

	private bool KKFIMCBDNOC;

	private bool EALJKFMPAKK;

	private DNJBEJGCEKM DEJKNEAAPEK;

	private DNJBEJGCEKM BNEFKCJOACM;

	public FPMCGHHDJCP FEIMHDHNKPF
	{
		[CompilerGenerated]
		get
		{
			return MMLNFCGMJPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMLNFCGMJPD__BackingField = value;
		}
	}

	public void NEJBKBDIGNC(bool HLJOCLGBCMH)
	{
		if (AGFOOEIJDHF.BINOPALHLCI)
		{
			if (HLJOCLGBCMH && NJCJBCKINKH())
			{
				FIEFAFDEMOK();
			}
			AGFOOEIJDHF.DIMLPEDMIBI.DBFNAPFGDDE(HBEDBKCMDME.HBMECHLLBFD(JLLMKKJGKJF.InteractEnd));
		}
	}

	public void ANKPFNPGEMI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC8*/;
	}

	public void OILIDOBNLJD(CLPBLLKJCIG JKJCIBCJEDH)
	{
		foreach (FPMCGHHDJCP item in JKJCIBCJEDH.MIFDHNPBDKI)
		{
			NPKCGFHBILP(item);
			CFHJEJMPENA.BPHECINOEEH(item);
		}
		PIDHEGPFBLJ();
	}

	public bool AIPDJMCNPCP(bool LALJFCMIAOO = true)
	{
		return AIPDJMCNPCP(FEIMHDHNKPF, LALJFCMIAOO);
	}

	public void FLOHBLILOAF(CLPBLLKJCIG JKJCIBCJEDH)
	{
		if (JKJCIBCJEDH != null)
		{
			AGFOOEIJDHF.HJGANMAADKH?.NIELEHPLALM(JKJCIBCJEDH);
		}
	}

	public void ONFIKACHINM(CLPBLLKJCIG JKJCIBCJEDH)
	{
		foreach (FPMCGHHDJCP item in JKJCIBCJEDH.MIFDHNPBDKI)
		{
			CFHJEJMPENA.LDLOOKIHCMO(item);
		}
		PIDHEGPFBLJ();
	}

	public void LGMOLDJKBNA()
	{
		DMAIBPDOCDD.KCLEKBILEDC.BICCGOMPFBL();
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (AGFOOEIJDHF.BINOPALHLCI)
		{
			if (EALJKFMPAKK)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(DEJKNEAAPEK);
				EALJKFMPAKK = false;
			}
			if (KKFIMCBDNOC)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BNEFKCJOACM);
				KKFIMCBDNOC = false;
			}
		}
	}

	public void NPKCGFHBILP(FPMCGHHDJCP JKJCIBCJEDH)
	{
		if (AIPDJMCNPCP(JKJCIBCJEDH))
		{
			FEIMHDHNKPF?.GGHJDMHBNOE();
			FEIMHDHNKPF = null;
		}
	}

	public void ONFCAEFGODJ(CLPBLLKJCIG JKJCIBCJEDH)
	{
		if (JKJCIBCJEDH != null)
		{
			AGFOOEIJDHF.HJGANMAADKH?.CGMPJKBBACA(JKJCIBCJEDH);
		}
	}

	public PAOLEHADBPO(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		this.AGFOOEIJDHF = AGFOOEIJDHF;
	}

	public override void Init()
	{
		CFHJEJMPENA = new ELHOCJCCOHO(AGFOOEIJDHF, 8);
		DEJKNEAAPEK = new DNJBEJGCEKM(1000088u, null);
		BNEFKCJOACM = new DNJBEJGCEKM(1000038u, CFHJEJMPENA);
	}

	public void PBOIKFILPCC<T>() where T : CLPBLLKJCIG
	{
		if (AGFOOEIJDHF.BINOPALHLCI)
		{
			AGFOOEIJDHF.HJGANMAADKH.PIBNCNLBAKG<T>();
		}
	}

	public void AKILPADMCLC()
	{
		if (AGFOOEIJDHF.BINOPALHLCI)
		{
			AGFOOEIJDHF.HJGANMAADKH.AKILPADMCLC();
		}
	}

	public void PIDHEGPFBLJ()
	{
		KKFIMCBDNOC = true;
	}

	public void DFOLBMNGCKI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC8*/;
	}

	public override void Destroy()
	{
		CFHJEJMPENA?.NIJCKENBIHJ();
	}

	public bool NJCJBCKINKH()
	{
		return CFHJEJMPENA.PLOJGEPEHHL > 0;
	}

	public bool NLAFLBNELEO()
	{
		return CFHJEJMPENA.PLOJGEPEHHL != 0;
	}

	public void FMHKHKFDJNL<T>() where T : CLPBLLKJCIG
	{
		if (AGFOOEIJDHF.BINOPALHLCI)
		{
			AGFOOEIJDHF.HJGANMAADKH.FMHKHKFDJNL<T>();
		}
	}

	public void BOHOOCIOKNC(FPMCGHHDJCP JKJCIBCJEDH)
	{
		if (JKJCIBCJEDH != null && JKJCIBCJEDH.HCMFPKEGPIA())
		{
			CKMCEPPDNFC(JKJCIBCJEDH);
			if (JKJCIBCJEDH.HAAMHFDLLGF() > 0f)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000079u, null);
			}
		}
	}

	public bool AIPDJMCNPCP(CLPBLLKJCIG IEELGIJIDAL, bool LALJFCMIAOO = true)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (LALJFCMIAOO && IEELGIJIDAL.MCJPFDOOONA.DOFMJJNEHJK == ICKNDEEKFDO.Destroy)
		{
			return false;
		}
		if (FEIMHDHNKPF == null)
		{
			return false;
		}
		foreach (FPMCGHHDJCP item in IEELGIJIDAL.MIFDHNPBDKI)
		{
			if (FEIMHDHNKPF == item)
			{
				return true;
			}
		}
		return false;
	}

	public void CKMCEPPDNFC(FPMCGHHDJCP JKJCIBCJEDH)
	{
		if (FEIMHDHNKPF != JKJCIBCJEDH)
		{
			NPKCGFHBILP(FEIMHDHNKPF);
			FEIMHDHNKPF = JKJCIBCJEDH;
			FEIMHDHNKPF?.OJGGEIBIOOG();
		}
	}

	public void FIEFAFDEMOK()
	{
		EALJKFMPAKK = true;
	}

	public void PPHHBCPODOK()
	{
		CKMCEPPDNFC(null);
	}

	public bool AIPDJMCNPCP(FPMCGHHDJCP IEELGIJIDAL, bool LALJFCMIAOO = true)
	{
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (LALJFCMIAOO && IEELGIJIDAL.HAHCEGNLBLL.MCJPFDOOONA.DOFMJJNEHJK == ICKNDEEKFDO.Destroy)
		{
			return false;
		}
		if (FEIMHDHNKPF == null)
		{
			return false;
		}
		return FEIMHDHNKPF == IEELGIJIDAL;
	}
}
