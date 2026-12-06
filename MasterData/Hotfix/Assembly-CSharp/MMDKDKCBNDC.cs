using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class MMDKDKCBNDC : global::IDMLPJNFGGC<MMDKDKCBNDC>
{
	private RepeatedField<uint> EAOLGEKDBEL = new RepeatedField<uint>();

	private uint IINFDLKANGP;

	private List<PCKJBOOBLFM> ENNAJOANJIB = new List<PCKJBOOBLFM>();

	private List<INPNOHPAEKC> OFDKIBHCOKJ = new List<INPNOHPAEKC>();

	private uint JNJEHIDMMKK;

	public RepeatedField<uint> IJMGHHCDIJP
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	public uint HADLJHNHFNC => IINFDLKANGP;

	public List<PCKJBOOBLFM> ACHCCCDNPPM => ENNAJOANJIB;

	public List<INPNOHPAEKC> MIDICIBHNIH => OFDKIBHCOKJ;

	public uint PCILPNCKCPP => JNJEHIDMMKK;

	public void CBKAFMJMDBI(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GINDJFLFOFH gINDJFLFOFH = new GINDJFLFOFH();
		gINDJFLFOFH.KPHCPDGPJBC = IINFDLKANGP;
		gINDJFLFOFH.PCILPNCKCPP = IHCHOJFOAAJ;
		JNJEHIDMMKK = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(gINDJFLFOFH, JJKNCOLEFOO);
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FABOHLPOJOH>(AFKDMDMGOAJ.MsgScFreeSkinInfo, PEHILJAHNDG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ELOJLEHGGDG>(AFKDMDMGOAJ.MsgScFreeSkinGetReward, EECEPDNPDPA);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
	}

	public override void HIEEPMPIBJD()
	{
		EAOLGEKDBEL.Clear();
		ENNAJOANJIB.Clear();
		OFDKIBHCOKJ.Clear();
	}

	public void PPFLIKOKEAO()
	{
		KCPJHJLMNHF dataById = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(IINFDLKANGP);
		if (dataById == null)
		{
			return;
		}
		uint num = dataById.HMDIKCIHKDD;
		uint num2 = dataById.IJHFJNJANJL;
		EJAJCLDJOFH dataById2 = LKPKEOCIFAI.PPOIBNPIPKG.GetDataById(num);
		if (dataById2 == null)
		{
			return;
		}
		ENNAJOANJIB.Clear();
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			ENNAJOANJIB.Add(LKPKEOCIFAI.ANOCMALPLIN.GetDataById(dataById2.BJHIGAPDGBP[i]));
		}
		CGHEIMENJMG dataById3 = LKPKEOCIFAI.KEKOFDDJFLP.GetDataById(num2);
		if (dataById3 == null)
		{
			return;
		}
		OFDKIBHCOKJ.Clear();
		for (int j = 0; j < dataById3.BJHIGAPDGBP.Count; j++)
		{
			OFDKIBHCOKJ.Add(LKPKEOCIFAI.GGENKCCFJAH.GetDataById(dataById3.BJHIGAPDGBP[j]));
		}
		OFDKIBHCOKJ.Sort((INPNOHPAEKC a, INPNOHPAEKC b) =>
		{
			if (a.IGIJMHFIDOM > b.IGIJMHFIDOM)
			{
				return 1;
			}
			return (a.IGIJMHFIDOM < b.IGIJMHFIDOM) ? (-1) : 0;
		});
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public RepeatedField<uint> OKGEMKGMEHH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public bool MJLABAKPLKC()
	{
		uint mMFBODLGBOG = CCPKBKBPCHN();
		return IPLBONLPFBP(mMFBODLGBOG);
	}

	public bool IPLBONLPFBP(uint MMFBODLGBOG)
	{
		return EAOLGEKDBEL.Contains(MMFBODLGBOG);
	}

	private void EECEPDNPDPA(ELOJLEHGGDG FJIJPJEHALB)
	{
		if (JNJEHIDMMKK != 0)
		{
			if (!EAOLGEKDBEL.Contains(JNJEHIDMMKK))
			{
				EAOLGEKDBEL.Add(JNJEHIDMMKK);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(41002u, null);
		}
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (IINFDLKANGP == 0 || IINFDLKANGP != BBADBPKMNDA)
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

	public override void FCJANODCMOJ()
	{
		if (IINFDLKANGP == 0)
		{
			List<ABODIJCIPCF> list = Singleton<AGGGDPHMFMI>.Instance.MGPFDIJGPCG();
			for (int i = 0; i < list.Count; i++)
			{
				ABODIJCIPCF aBODIJCIPCF = list.get_Item(i);
				IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(aBODIJCIPCF.BJHIGAPDGBP);
				if ((ulong)dataById.NLCEOGLCJCH == (ulong)BBEDDENLMAH())
				{
					IINFDLKANGP = aBODIJCIPCF.BJHIGAPDGBP;
					if (dataById.JJKCHAGBLND == 0 || Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(new RepeatedField<uint> { dataById.JJKCHAGBLND }))
					{
						break;
					}
					return;
				}
			}
		}
		else
		{
			IONLBPFBHCB dataById2 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IINFDLKANGP);
			if (dataById2.JJKCHAGBLND != 0 && !Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(new RepeatedField<uint> { dataById2.JJKCHAGBLND }))
			{
				return;
			}
		}
		if (IINFDLKANGP != 0)
		{
			GGDHHMDEAAP(IINFDLKANGP);
		}
	}

	public uint MAIFJPCNBGP()
	{
		if (IINFDLKANGP == 0)
		{
			return 0u;
		}
		if (ODDKHKGEIIN())
		{
			return 0u;
		}
		if (KFECNBCOMKD())
		{
			return 1u;
		}
		if (OFDKIBHCOKJ == null)
		{
			return 0u;
		}
		int num = PENEELOKGPC();
		foreach (INPNOHPAEKC item in OFDKIBHCOKJ)
		{
			if (num >= item.IGIJMHFIDOM && !IPLBONLPFBP(item.IHCHOJFOAAJ))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public void GGDHHMDEAAP(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FEOEIECPDEF fEOEIECPDEF = new FEOEIECPDEF();
		fEOEIECPDEF.KPHCPDGPJBC = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fEOEIECPDEF, JJKNCOLEFOO);
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<FABOHLPOJOH>(AFKDMDMGOAJ.MsgScFreeSkinInfo, PEHILJAHNDG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ELOJLEHGGDG>(AFKDMDMGOAJ.MsgScFreeSkinGetReward, EECEPDNPDPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(41001u, null);
	}

	public int PENEELOKGPC()
	{
		if (IINFDLKANGP == 0)
		{
			return 0;
		}
		KCPJHJLMNHF dataById = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(IINFDLKANGP);
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		return MAIFJPCNBGP();
	}

	public uint CCPKBKBPCHN()
	{
		KCPJHJLMNHF dataById = LKPKEOCIFAI.GOLKNMDLNKE.GetDataById(IINFDLKANGP);
		if (dataById == null)
		{
			return 0u;
		}
		for (int i = 0; i < OFDKIBHCOKJ.Count; i++)
		{
			foreach (KeyValuePair<uint, uint> item in OFDKIBHCOKJ.get_Item(i).EMPMEEGDDMO)
			{
				if (item.Key == dataById.CJFGFGCJCJK)
				{
					return OFDKIBHCOKJ.get_Item(i).IHCHOJFOAAJ;
				}
			}
		}
		return 0u;
	}

	public void IEAHAKCACPP(uint FJGOPDGHPHJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityFreeSkin, FJGOPDGHPHJ, JJKNCOLEFOO);
	}

	public bool ODDKHKGEIIN()
	{
		if (OFDKIBHCOKJ.Count == 0)
		{
			return false;
		}
		foreach (INPNOHPAEKC item in OFDKIBHCOKJ)
		{
			if (!IPLBONLPFBP(item.IHCHOJFOAAJ))
			{
				return false;
			}
		}
		return true;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.FreeSkin;
	}

	public uint IKLBCPMGGEG(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(41u, IHCHOJFOAAJ);
	}

	public bool KFECNBCOMKD()
	{
		if (ENNAJOANJIB.Count == 0)
		{
			return false;
		}
		foreach (PCKJBOOBLFM item in ENNAJOANJIB)
		{
			if (MHGFFEGFPMA(item.IHCHOJFOAAJ) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/FreeSkin";
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public int MHGFFEGFPMA(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(41u, IHCHOJFOAAJ);
	}

	private void PEHILJAHNDG(FABOHLPOJOH FJIJPJEHALB)
	{
		if (FJIJPJEHALB.PPBIFKPFHDN != null)
		{
			foreach (KeyValuePair<uint, FJMHPGEDGEM> item in FJIJPJEHALB.PPBIFKPFHDN)
			{
				IINFDLKANGP = item.Key;
				EAOLGEKDBEL = item.Value.EKJCMIJMLDO;
			}
		}
		LPMJBJNIIGE();
		PPFLIKOKEAO();
	}
}
