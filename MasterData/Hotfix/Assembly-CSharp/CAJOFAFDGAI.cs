using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class CAJOFAFDGAI : global::IDMLPJNFGGC<CAJOFAFDGAI>
{
	private bool FGGOKAGEICG;

	private uint IINFDLKANGP;

	private List<GBPBKGDMPIM> ENNAJOANJIB = new List<GBPBKGDMPIM>();

	private List<IJHHMIELNKL> OFDKIBHCOKJ = new List<IJHHMIELNKL>();

	public uint HADLJHNHFNC => IINFDLKANGP;

	public List<GBPBKGDMPIM> ACHCCCDNPPM => ENNAJOANJIB;

	public List<IJHHMIELNKL> MIDICIBHNIH => OFDKIBHCOKJ;

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (IINFDLKANGP == 0 || IINFDLKANGP != BBADBPKMNDA)
		{
			return false;
		}
		if (!DMIOEOBDKFI())
		{
			return false;
		}
		if (!FGGOKAGEICG)
		{
			return false;
		}
		if (ODDKHKGEIIN())
		{
			return true;
		}
		MAIFJPCNBGP();
		_ = 0;
		return false;
	}

	private void PLKAJPDPNND(MAKCJCHPPDK FJIJPJEHALB)
	{
		if (FJIJPJEHALB.LHMLFJEKNJO != null)
		{
			FGGOKAGEICG = FJIJPJEHALB.LHMLFJEKNJO.JKEMNMPNJNB;
		}
		LPMJBJNIIGE();
		PPFLIKOKEAO();
		Singleton<JIOGEJPBIEP>.Instance.HMCHLCOPJCB((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				LPMJBJNIIGE();
				Singleton<MessageSystemEx>.Instance.SendMessage(42060u);
			}
		});
	}

	public bool DMIOEOBDKFI()
	{
		foreach (GBPBKGDMPIM item in ENNAJOANJIB)
		{
			if (MHGFFEGFPMA(item.BJHIGAPDGBP) != 2)
			{
				return false;
			}
		}
		return true;
	}

	public void BPDBAKNNFEP(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		List<uint> list = new List<uint>();
		foreach (GBPBKGDMPIM item in ENNAJOANJIB)
		{
			if (MHGFFEGFPMA(item.BJHIGAPDGBP) == 1)
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		if (list.Count > 0)
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.CharacterRerun, list.ToArray(), JJKNCOLEFOO);
		}
	}

	public override void COOBIHKCEOJ(uint BBADBPKMNDA)
	{
		base.COOBIHKCEOJ(BBADBPKMNDA);
		IINFDLKANGP = BBADBPKMNDA;
		CMJKGLAJMFL(BBADBPKMNDA);
	}

	public bool KFECNBCOMKD()
	{
		if (ENNAJOANJIB.Count == 0)
		{
			return false;
		}
		foreach (GBPBKGDMPIM item in ENNAJOANJIB)
		{
			if (MHGFFEGFPMA(item.BJHIGAPDGBP) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public override void HIEEPMPIBJD()
	{
		FGGOKAGEICG = false;
		ENNAJOANJIB.Clear();
		OFDKIBHCOKJ.Clear();
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/CharacterReturn";
	}

	public void PPFLIKOKEAO()
	{
		GJNJGFHKADF dataById = LKPKEOCIFAI.ICMIJJKDOFM.GetDataById(IINFDLKANGP);
		ENNAJOANJIB.Clear();
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				ENNAJOANJIB.Add(LKPKEOCIFAI.HLPGBNKPCLH.GetDataById(dataById.BJHIGAPDGBP[i]));
			}
		}
		EBNCEDAHMCJ dataById2 = LKPKEOCIFAI.JFADFLKCMJO.GetDataById(IINFDLKANGP);
		OFDKIBHCOKJ.Clear();
		if (dataById2 != null)
		{
			for (int j = 0; j < dataById2.BJHIGAPDGBP.Count; j++)
			{
				OFDKIBHCOKJ.Add(LKPKEOCIFAI.LDHOHDGOODJ.GetDataById(dataById2.BJHIGAPDGBP[j]));
			}
		}
		OFDKIBHCOKJ.Sort((IJHHMIELNKL a, IJHHMIELNKL b) =>
		{
			if (a.KKGEHCPMFDC > b.KKGEHCPMFDC)
			{
				return 1;
			}
			return (a.KKGEHCPMFDC < b.KKGEHCPMFDC) ? (-1) : 0;
		});
	}

	public int MHGFFEGFPMA(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(78u, IHCHOJFOAAJ);
	}

	public bool ODDKHKGEIIN()
	{
		if (OFDKIBHCOKJ.Count == 0)
		{
			return false;
		}
		foreach (IJHHMIELNKL item in OFDKIBHCOKJ)
		{
			if (!IPLBONLPFBP(item.BJHIGAPDGBP))
			{
				return false;
			}
		}
		return true;
	}

	public override void FCJANODCMOJ()
	{
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<MAKCJCHPPDK>(AFKDMDMGOAJ.MsgScActivityGetCharacterRerunInfo, PLKAJPDPNND);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<KNGIMAMLNII>(AFKDMDMGOAJ.MsgScActivityCharacterRerunGetReward, HMJCHMGJLMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
	}

	public void CMJKGLAJMFL(uint BBADBPKMNDA)
	{
		OJAJLCKCALA oJAJLCKCALA = new OJAJLCKCALA();
		oJAJLCKCALA.KPHCPDGPJBC = BBADBPKMNDA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oJAJLCKCALA);
	}

	public uint JIHAELOFCEK()
	{
		if (IINFDLKANGP == 0)
		{
			return 0u;
		}
		if (OFDKIBHCOKJ == null)
		{
			return 0u;
		}
		if (KFECNBCOMKD())
		{
			return 1u;
		}
		int num = PENEELOKGPC();
		foreach (IJHHMIELNKL item in OFDKIBHCOKJ)
		{
			if (num >= item.KKGEHCPMFDC && !IPLBONLPFBP(item.BJHIGAPDGBP))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public void PNPKENKONFB(uint AMBEGJFIDFJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.CharacterRerun, AMBEGJFIDFJ, JJKNCOLEFOO);
	}

	public bool MJLABAKPLKC()
	{
		uint mMFBODLGBOG = CCPKBKBPCHN();
		return IPLBONLPFBP(mMFBODLGBOG);
	}

	public int PENEELOKGPC()
	{
		if (IINFDLKANGP == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (GBPBKGDMPIM item in ENNAJOANJIB)
		{
			if (MHGFFEGFPMA(item.BJHIGAPDGBP) >= 1)
			{
				num++;
			}
		}
		return num;
	}

	public bool IPLBONLPFBP(uint MMFBODLGBOG)
	{
		return Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.CharacterRerun, MMFBODLGBOG);
	}

	public void AFBMJCNGJFE(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CMJKGLAJMFL(IHCHOJFOAAJ);
	}

	public void LIPJAPCBACD(uint FJGOPDGHPHJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.CharacterRerun, FJGOPDGHPHJ, JJKNCOLEFOO);
	}

	public override void PDMONGPIPCG()
	{
		if (IINFDLKANGP != 0)
		{
			CMJKGLAJMFL(IINFDLKANGP);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(42061u);
	}

	private void HMJCHMGJLMA(KNGIMAMLNII FJIJPJEHALB)
	{
		FGGOKAGEICG = true;
		LPMJBJNIIGE();
		Singleton<MessageSystemEx>.Instance.SendMessage(42060u);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
		Singleton<MessageSystemEx>.Instance.SendMessage(42060u);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MAKCJCHPPDK>(AFKDMDMGOAJ.MsgScActivityGetCharacterRerunInfo, PLKAJPDPNND);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KNGIMAMLNII>(AFKDMDMGOAJ.MsgScActivityCharacterRerunGetReward, HMJCHMGJLMA);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
	}

	public uint CCPKBKBPCHN()
	{
		if (OFDKIBHCOKJ.Count == 0)
		{
			return 0u;
		}
		return OFDKIBHCOKJ.get_Item(OFDKIBHCOKJ.Count - 1).BJHIGAPDGBP;
	}

	public uint IKLBCPMGGEG(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.CharacterRerun, IHCHOJFOAAJ);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		return MAIFJPCNBGP();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool LEKBHNNPMCO(uint BBADBPKMNDA)
	{
		return !FGGOKAGEICG;
	}

	[CompilerGenerated]
	private void AEPBMPPGEKL(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			LPMJBJNIIGE();
			Singleton<MessageSystemEx>.Instance.SendMessage(42060u);
		}
	}

	public uint MAIFJPCNBGP()
	{
		if (IINFDLKANGP == 0)
		{
			return 0u;
		}
		if (!FGGOKAGEICG)
		{
			return 1u;
		}
		return JIHAELOFCEK();
	}
}
