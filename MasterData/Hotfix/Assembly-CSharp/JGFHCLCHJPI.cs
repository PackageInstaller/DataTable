using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class JGFHCLCHJPI : global::IDMLPJNFGGC<JGFHCLCHJPI>
{
	private KDAHCAJMLEB CMGDMFEGOGB = new KDAHCAJMLEB();

	private uint IINFDLKANGP;

	public uint HADLJHNHFNC => IINFDLKANGP;

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (IINFDLKANGP == 0 || CMGDMFEGOGB == null || IINFDLKANGP != BBADBPKMNDA)
		{
			return false;
		}
		if (!CMGDMFEGOGB.BNDGBIHPLDH)
		{
			return false;
		}
		if (MAIFJPCNBGP() != 0)
		{
			return false;
		}
		int num = GJDGBJEENDP();
		int num2 = 0;
		foreach (GKELDAKEHBC item in LKPKEOCIFAI.LMGGGKNCJGO.GetList())
		{
			if (item.LJNINEJPMPH > num2)
			{
				num2 = (int)item.LJNINEJPMPH;
			}
		}
		if (num >= num2)
		{
			return true;
		}
		return false;
	}

	public KDAHCAJMLEB JLFDONGCECC()
	{
		return CMGDMFEGOGB;
	}

	public override void FCJANODCMOJ()
	{
		if (IINFDLKANGP == 0)
		{
			IINFDLKANGP = LKPKEOCIFAI.NBHPHDLPCCF.GetDataByIndex(0).IHCHOJFOAAJ;
		}
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(IINFDLKANGP);
		if (dataById.JJKCHAGBLND == 0 || Singleton<MGBNOPPFPEK>.Instance.HMHAJAKMNKF(new RepeatedField<uint> { dataById.JJKCHAGBLND }))
		{
			IFAAEIKJDBG(IINFDLKANGP);
		}
	}

	public override void HIEEPMPIBJD()
	{
	}

	public int GJDGBJEENDP()
	{
		if (CMGDMFEGOGB.BIHJBIGOFFD <= 0 || IINFDLKANGP == 0)
		{
			return 0;
		}
		EIGMLFHLNDF dataById = LKPKEOCIFAI.NBHPHDLPCCF.GetDataById(IINFDLKANGP);
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(dataById.HFECNFHCGGM, 0L);
	}

	public bool BIIGLKKOAMK(int NPFIMMGKEMM)
	{
		if (CMGDMFEGOGB.BIHJBIGOFFD <= 0)
		{
			return false;
		}
		if (NPFIMMGKEMM > CMGDMFEGOGB.DOPNCIPADBF)
		{
			return false;
		}
		foreach (uint item in LKPKEOCIFAI.AHABKGDNHJE.GetDataById(NPFIMMGKEMM).PBBLNJONGKH)
		{
			if (MHGFFEGFPMA(item) == 1)
			{
				return true;
			}
		}
		return false;
	}

	public void GDMBPKGLCEJ(uint FJGOPDGHPHJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Newbee, FJGOPDGHPHJ, JJKNCOLEFOO);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LNJKJDOKEDL>(AFKDMDMGOAJ.MsgScGetNewbeeQuestV2, DHOILPLEOKN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HHOECFKNNMO>(AFKDMDMGOAJ.MsgScNewbeeTakeStepRewardV2, LMOPBMNLLGG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NGNEDDEBOFD>(AFKDMDMGOAJ.MsgScNewbeeStepUpdateV2, GCNAOLANFKA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<POCHJPJNOKD>(AFKDMDMGOAJ.MsgScNewbeeTakeFirstRewardV2, PDKNCNNFCDL);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
	}

	private void PDKNCNNFCDL(POCHJPJNOKD FJIJPJEHALB)
	{
		CMGDMFEGOGB.BNDGBIHPLDH = true;
	}

	public uint MAIFJPCNBGP()
	{
		if (IINFDLKANGP == 0 || CMGDMFEGOGB == null)
		{
			return 0u;
		}
		if (!CMGDMFEGOGB.BNDGBIHPLDH)
		{
			return 1u;
		}
		int count = LKPKEOCIFAI.AHABKGDNHJE.GetList().Count;
		for (int i = 1; i < count + 1; i++)
		{
			if (BIIGLKKOAMK(i))
			{
				return 1u;
			}
		}
		foreach (GKELDAKEHBC item in LKPKEOCIFAI.LMGGGKNCJGO.GetList())
		{
			if (GJDGBJEENDP() >= item.LJNINEJPMPH && !IPLBONLPFBP(item.IHCHOJFOAAJ))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		return MAIFJPCNBGP();
	}

	private void LMOPBMNLLGG(HHOECFKNNMO FJIJPJEHALB)
	{
		if (CMGDMFEGOGB.OIHHCJJIKPL.ContainsKey(FJIJPJEHALB.PCILPNCKCPP))
		{
			CMGDMFEGOGB.OIHHCJJIKPL[FJIJPJEHALB.PCILPNCKCPP] = true;
		}
		else
		{
			CMGDMFEGOGB.OIHHCJJIKPL.Add(FJIJPJEHALB.PCILPNCKCPP, value: true);
		}
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		if (CMGDMFEGOGB != null)
		{
			return CMGDMFEGOGB.BIHJBIGOFFD < 0;
		}
		return false;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<LNJKJDOKEDL>(AFKDMDMGOAJ.MsgScGetNewbeeQuestV2, DHOILPLEOKN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HHOECFKNNMO>(AFKDMDMGOAJ.MsgScNewbeeTakeStepRewardV2, LMOPBMNLLGG);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NGNEDDEBOFD>(AFKDMDMGOAJ.MsgScNewbeeStepUpdateV2, GCNAOLANFKA);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<POCHJPJNOKD>(AFKDMDMGOAJ.MsgScNewbeeTakeFirstRewardV2, PDKNCNNFCDL);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
	}

	public void IFAAEIKJDBG(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PMFGLMKHPAP pMFGLMKHPAP = new PMFGLMKHPAP();
		pMFGLMKHPAP.HADLJHNHFNC = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pMFGLMKHPAP, JJKNCOLEFOO);
	}

	public int MHGFFEGFPMA(uint IHCHOJFOAAJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(16u, IHCHOJFOAAJ);
	}

	public void FLALFAKEBDJ(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KJACBJDPILM kJACBJDPILM = new KJACBJDPILM();
		kJACBJDPILM.HADLJHNHFNC = IINFDLKANGP;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(kJACBJDPILM, JJKNCOLEFOO);
	}

	public void MGDIFNJCDBG(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PKFEOAPOFKM pKFEOAPOFKM = new PKFEOAPOFKM();
		pKFEOAPOFKM.HADLJHNHFNC = IINFDLKANGP;
		pKFEOAPOFKM.PCILPNCKCPP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pKFEOAPOFKM, JJKNCOLEFOO);
	}

	public bool PPKDELIOMIC(int NPFIMMGKEMM)
	{
		if (CMGDMFEGOGB.BIHJBIGOFFD <= 0)
		{
			return false;
		}
		if (NPFIMMGKEMM > CMGDMFEGOGB.DOPNCIPADBF)
		{
			return false;
		}
		foreach (uint item in LKPKEOCIFAI.AHABKGDNHJE.GetDataById(NPFIMMGKEMM).PBBLNJONGKH)
		{
			if (MHGFFEGFPMA(item) != 2)
			{
				return false;
			}
		}
		return true;
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
		Singleton<MessageSystemEx>.Instance.SendMessage(1442u, null);
	}

	private void GCNAOLANFKA(NGNEDDEBOFD FJIJPJEHALB)
	{
		CMGDMFEGOGB.DOPNCIPADBF = FJIJPJEHALB.DOPNCIPADBF;
		Singleton<MessageSystemEx>.Instance.SendMessage(6010u, FJIJPJEHALB.DOPNCIPADBF);
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public override void PLHFJANIKPL()
	{
	}

	public bool IPLBONLPFBP(uint MMFBODLGBOG)
	{
		if (CMGDMFEGOGB.OIHHCJJIKPL.ContainsKey(MMFBODLGBOG))
		{
			return CMGDMFEGOGB.OIHHCJJIKPL[MMFBODLGBOG];
		}
		return false;
	}

	private void DHOILPLEOKN(LNJKJDOKEDL FJIJPJEHALB)
	{
		CMGDMFEGOGB = FJIJPJEHALB.PKGCJPDGCME;
		IINFDLKANGP = FJIJPJEHALB.HADLJHNHFNC;
		LPMJBJNIIGE();
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Newbie";
	}
}
