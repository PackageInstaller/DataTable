using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class NHMFHBPOCJF : Singleton<NHMFHBPOCJF>
{
	[CompilerGenerated]
	private sealed class OKCHMBGHFPK
	{
		public uint id;

		public NHMFHBPOCJF _003C_003E4__this;

		internal int KFLGFCENABD(MFIGHDBBMCJ _)
		{
			return _003C_003E4__this.CPFKHEBBONM(id);
		}

		public OKCHMBGHFPK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class FHGDIELMHAF
	{
		public uint subTabId;

		public OKCHMBGHFPK CS_0024_003C_003E8__locals1;

		public FHGDIELMHAF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal int PIPHILENKGM(MFIGHDBBMCJ _)
		{
			return CS_0024_003C_003E8__locals1._003C_003E4__this.CPFKHEBBONM(CS_0024_003C_003E8__locals1.id, subTabId);
		}
	}

	private uint HBHFKCHEGCK;

	private uint JBCCFDEDAIM;

	private uint NAKIKDLAFIF = 1u;

	private Dictionary<LGKMAACCKOO, BGFFHGHANBG> EFACPEMIBPG;

	private EEJONHLJPKA OPHIHAFLEGN;

	public void BKDPAKFIPOM(uint CDIPFANGEPI)
	{
		if (EFACPEMIBPG.TryGetValue((LGKMAACCKOO)CDIPFANGEPI, out var value))
		{
			value.BKDPAKFIPOM();
		}
	}

	public void FLHIGMLLANG()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(45001u))
		{
			GOFGHCIMNCL dKMPBDOFJNA = new GOFGHCIMNCL();
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		}
	}

	public void DHANMJGGAFN()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JCKFFDJOGBD>(AFKDMDMGOAJ.MsgScOutfitCollectionInfo, DHABAEIFJDP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NIPNDNFFHJE>(AFKDMDMGOAJ.MsgScOutfitCollectionLevelReward, LCIJPPKHGKM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IFIMCCCKMOC>(AFKDMDMGOAJ.MsgScOutfitCollectionConfirmScore, BBKMIKHLNBN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CODIDEBLPLO>(AFKDMDMGOAJ.MsgScOutfitCollectionScoreUpdate, PNACGAFEKPE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5008u, NNBJIJDDDEF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5014u, MNFKHOJEECB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1045u, BEKCDFLIIBN);
	}

	public uint POFLDJNCBNH()
	{
		return JBCCFDEDAIM;
	}

	private void BEKCDFLIIBN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((uint)IHIJNGMLPPK.NGKDJOAJPGD == 45001)
		{
			FLHIGMLLANG();
		}
	}

	public void BKDPAKFIPOM(uint CDIPFANGEPI, uint BDGGAGDOJOP)
	{
		if (!IEMBEHPHOOG(CDIPFANGEPI, BDGGAGDOJOP) || !OPHIHAFLEGN.BKDPAKFIPOM(CDIPFANGEPI, BDGGAGDOJOP))
		{
			return;
		}
		long count = LKPKEOCIFAI.JNFGLGOINLH.Count;
		for (int i = 0; i < count; i++)
		{
			AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
			uint oEFOFOENJAE = dataByIndex.IHCHOJFOAAJ;
			if (dataByIndex.LDDHHGFEBBI.Contains(CDIPFANGEPI))
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG(oEFOFOENJAE));
				for (int j = 0; j < dataByIndex.KCEPAOONDPK.Count; j++)
				{
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG(oEFOFOENJAE, dataByIndex.KCEPAOONDPK[j]));
				}
			}
			OPHIHAFLEGN.EMIPHNEDBMN();
		}
	}

	private void PNACGAFEKPE(CODIDEBLPLO IHIJNGMLPPK)
	{
		HBHFKCHEGCK = IHIJNGMLPPK.OOPCDMFNNIE;
		if (IGIFFFCLGGO() > NAKIKDLAFIF)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OutfitCollection");
		}
	}

	public string JCMFDADMGFG(uint OEFOFOENJAE, uint BCIMOPDJDME)
	{
		return "Main/OutfitCollectionNew" + $"/OutfitCollectionId_{OEFOFOENJAE}/SubTabId_{BCIMOPDJDME}";
	}

	public uint GHGPMDFGJFB()
	{
		return HBHFKCHEGCK;
	}

	private void BBKMIKHLNBN(IFIMCCCKMOC IHIJNGMLPPK)
	{
		JBCCFDEDAIM = IHIJNGMLPPK.MNPHKADGMOK;
	}

	public bool HOOOGGNFOKM()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("FirstOpenCommanderTab") == 0;
	}

	public uint IGIFFFCLGGO()
	{
		return KFFABGLBALF.PKEDMIHHDJI(HBHFKCHEGCK);
	}

	public void FFNIAMBEHDG()
	{
		if (JBCCFDEDAIM != HBHFKCHEGCK)
		{
			HCMAMMPNLAN();
		}
		uint num = IGIFFFCLGGO();
		if (NAKIKDLAFIF != num)
		{
			HGHOABEGAMM(num);
		}
	}

	private int CPFKHEBBONM(uint IHCHOJFOAAJ, uint BCIMOPDJDME)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(45001u))
		{
			return 0;
		}
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(IHCHOJFOAAJ);
		for (int i = 0; i < dataById.GFJBMGCOCDC.Count; i++)
		{
			if (EFACPEMIBPG.TryGetValue((LGKMAACCKOO)dataById.GFJBMGCOCDC[i], out var value) && value.AMHBNNOJAAP(BCIMOPDJDME))
			{
				return 1;
			}
		}
		return 0;
	}

	private void IJPODGDABOP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/OutfitCollection", NGBIINOCBHE);
		long count = LKPKEOCIFAI.JNFGLGOINLH.Count;
		for (int i = 0; i < count; i++)
		{
			OKCHMBGHFPK CS_0024_003C_003E8__locals11 = new OKCHMBGHFPK();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
			CS_0024_003C_003E8__locals11.id = dataByIndex.IHCHOJFOAAJ;
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(JCMFDADMGFG(CS_0024_003C_003E8__locals11.id), (MFIGHDBBMCJ _) => CS_0024_003C_003E8__locals11._003C_003E4__this.CPFKHEBBONM(CS_0024_003C_003E8__locals11.id));
			for (int num = 0; num < dataByIndex.KCEPAOONDPK.Count; num++)
			{
				FHGDIELMHAF CS_0024_003C_003E8__locals14 = new FHGDIELMHAF();
				CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals11;
				CS_0024_003C_003E8__locals14.subTabId = dataByIndex.KCEPAOONDPK[num];
				Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(JCMFDADMGFG(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.id, CS_0024_003C_003E8__locals14.subTabId), (MFIGHDBBMCJ _) => CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1._003C_003E4__this.CPFKHEBBONM(CS_0024_003C_003E8__locals14.CS_0024_003C_003E8__locals1.id, CS_0024_003C_003E8__locals14.subTabId));
			}
		}
	}

	private void DHABAEIFJDP(JCKFFDJOGBD IHIJNGMLPPK)
	{
		HBHFKCHEGCK = IHIJNGMLPPK.PBOAIIHLMIN.LPCLHAAFECG;
		JBCCFDEDAIM = IHIJNGMLPPK.PBOAIIHLMIN.IGPGLOINOCD;
		NAKIKDLAFIF = (uint)Mathf.Max(1f, IHIJNGMLPPK.PBOAIIHLMIN.PNGLGDFLNCF);
		if (IGIFFFCLGGO() > NAKIKDLAFIF)
		{
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OutfitCollection");
		}
	}

	private int NGBIINOCBHE(MFIGHDBBMCJ MPGDFDBLKGO)
	{
		if (IGIFFFCLGGO() <= NAKIKDLAFIF)
		{
			return 0;
		}
		return 1;
	}

	public bool KKPMDNNJIFE(uint CDIPFANGEPI, uint IHCHOJFOAAJ)
	{
		if (!IEMBEHPHOOG(CDIPFANGEPI, IHCHOJFOAAJ))
		{
			return false;
		}
		return OPHIHAFLEGN.KKPMDNNJIFE(CDIPFANGEPI, IHCHOJFOAAJ);
	}

	public void HGHOABEGAMM(uint JJDBINEHHEK, FPMEMJGMAJF BKBDCGCKCFD = null)
	{
		DLODBBJEJBH dKMPBDOFJNA = new DLODBBJEJBH
		{
			CBLHHMLLKCE = JJDBINEHHEK
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, BKBDCGCKCFD);
	}

	public bool IEMBEHPHOOG(uint CDIPFANGEPI, uint IHCHOJFOAAJ)
	{
		return Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(CDIPFANGEPI, IHCHOJFOAAJ);
	}

	public void HIIALLINILM()
	{
		PGCDLFJOLEL.JLMFMPLFJFL("FirstOpenCommanderTab", 1);
	}

	public void HCMAMMPNLAN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LLDPLDBHLJP dKMPBDOFJNA = new LLDPLDBHLJP();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public uint HFJCFHIABIG()
	{
		uint num = IGIFFFCLGGO();
		PBOAHFAGLBP dataById = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(num + 1, ignoreEmpty: true);
		if (dataById == null)
		{
			dataById = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(num);
		}
		return dataById.GOLBJICPKEE;
	}

	public bool IEMBEHPHOOG(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		uint num = PLNOKHGIEKN.HFKGKBDACPP((LGKMAACCKOO)dataById.PAPJDGEPNMB, dataById.IHCHOJFOAAJ);
		if (num == 0)
		{
			return false;
		}
		return Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC((uint)dataById.PAPJDGEPNMB, num);
	}

	public string JCMFDADMGFG(uint OEFOFOENJAE)
	{
		return "Main/OutfitCollectionNew" + $"/OutfitCollectionId_{OEFOFOENJAE}";
	}

	private void HGPFHLEALGD(BGFFHGHANBG DMLAAAJAFLL)
	{
		if (EFACPEMIBPG.ContainsKey(DMLAAAJAFLL.LDDHHGFEBBI))
		{
			LoggerHelper.Error($"重复添加图鉴类型({DMLAAAJAFLL.LDDHHGFEBBI})");
		}
		else
		{
			EFACPEMIBPG.Add(DMLAAAJAFLL.LDDHHGFEBBI, DMLAAAJAFLL);
		}
	}

	public float MJPDOAJMNHP()
	{
		uint num = IGIFFFCLGGO();
		PBOAHFAGLBP dataById = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(num + 1, ignoreEmpty: true);
		if (dataById == null)
		{
			return 1f;
		}
		PBOAHFAGLBP dataById2 = LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(num);
		return (float)(HBHFKCHEGCK - dataById2.GOLBJICPKEE) / (float)(dataById.GOLBJICPKEE - dataById2.GOLBJICPKEE);
	}

	public void LPGHBBNLIFA()
	{
		EFACPEMIBPG = new Dictionary<LGKMAACCKOO, BGFFHGHANBG>();
		HGPFHLEALGD(new NJGGHLIGNGM());
		HGPFHLEALGD(new OHDBPEGEBOK());
		HGPFHLEALGD(new CPLANCLGJDH());
		HGPFHLEALGD(new AFHAEILEEAL());
		HGPFHLEALGD(new KKPPHIHDPIK());
		HGPFHLEALGD(new HHFJDOJFAKJ());
		HGPFHLEALGD(new CIPMGGDPDJC());
		HGPFHLEALGD(new MLHKMJKAGIM());
		HGPFHLEALGD(new ELGHPJBKAHK());
		HGPFHLEALGD(new IBCCINEFEKO());
		OPHIHAFLEGN = new EEJONHLJPKA();
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JCKFFDJOGBD>(AFKDMDMGOAJ.MsgScOutfitCollectionInfo, DHABAEIFJDP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NIPNDNFFHJE>(AFKDMDMGOAJ.MsgScOutfitCollectionLevelReward, LCIJPPKHGKM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFIMCCCKMOC>(AFKDMDMGOAJ.MsgScOutfitCollectionConfirmScore, BBKMIKHLNBN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CODIDEBLPLO>(AFKDMDMGOAJ.MsgScOutfitCollectionScoreUpdate, PNACGAFEKPE);
		Singleton<MessageSystemEx>.Instance.AddListener(35012u, IJPODGDABOP);
		Singleton<MessageSystemEx>.Instance.AddListener(5008u, NNBJIJDDDEF);
		Singleton<MessageSystemEx>.Instance.AddListener(5014u, MNFKHOJEECB);
		Singleton<MessageSystemEx>.Instance.AddListener(1045u, BEKCDFLIIBN);
	}

	private void LCIJPPKHGKM(NIPNDNFFHJE IHIJNGMLPPK)
	{
		NAKIKDLAFIF = IHIJNGMLPPK.CBLHHMLLKCE;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/OutfitCollection");
		Singleton<MessageSystemEx>.Instance.SendMessage(5013u, null);
	}

	private void NNBJIJDDDEF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long count = LKPKEOCIFAI.JNFGLGOINLH.Count;
		for (int i = 0; i < count; i++)
		{
			AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
			uint oEFOFOENJAE = dataByIndex.IHCHOJFOAAJ;
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG(oEFOFOENJAE));
			for (int j = 0; j < dataByIndex.KCEPAOONDPK.Count; j++)
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG(oEFOFOENJAE, dataByIndex.KCEPAOONDPK[j]));
			}
		}
	}

	public bool IDGJGFOCDPD()
	{
		if (LKPKEOCIFAI.AJHIBKPAOCD.GetDataById(IGIFFFCLGGO() + 1, ignoreEmpty: true) == null)
		{
			return true;
		}
		return false;
	}

	public void JGOJKHDFODP(uint CDIPFANGEPI, uint HNDJFLMBJMI)
	{
		if (EFACPEMIBPG.TryGetValue((LGKMAACCKOO)CDIPFANGEPI, out var value))
		{
			value.BKDPAKFIPOM(HNDJFLMBJMI);
		}
	}

	public uint JHOHCPMLGNE()
	{
		return NAKIKDLAFIF;
	}

	public void HIEEPMPIBJD()
	{
		OPHIHAFLEGN.NIJCKENBIHJ();
		HBHFKCHEGCK = 0u;
		NAKIKDLAFIF = 1u;
		JBCCFDEDAIM = 0u;
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/OutfitCollection");
		long count = LKPKEOCIFAI.JNFGLGOINLH.Count;
		for (int i = 0; i < count; i++)
		{
			AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(JCMFDADMGFG(dataByIndex.IHCHOJFOAAJ));
			for (int j = 0; j < dataByIndex.KCEPAOONDPK.Count; j++)
			{
				uint bCIMOPDJDME = dataByIndex.KCEPAOONDPK[j];
				Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(JCMFDADMGFG(dataByIndex.IHCHOJFOAAJ, bCIMOPDJDME));
			}
		}
	}

	public int KPNLHGGNNMB(LGKMAACCKOO CDIPFANGEPI)
	{
		if (EFACPEMIBPG.TryGetValue(CDIPFANGEPI, out var value))
		{
			return value.CJNNEMJJOFE();
		}
		LoggerHelper.Error($"未支持的图鉴类型: {CDIPFANGEPI}");
		return 0;
	}

	private void MNFKHOJEECB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint item = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		_ = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		long count = LKPKEOCIFAI.JNFGLGOINLH.Count;
		for (int i = 0; i < count; i++)
		{
			AEGAPKJHEHC dataByIndex = LKPKEOCIFAI.JNFGLGOINLH.GetDataByIndex(i);
			uint oEFOFOENJAE = dataByIndex.IHCHOJFOAAJ;
			if (dataByIndex.LDDHHGFEBBI.Contains(item))
			{
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG(oEFOFOENJAE));
				for (int j = 0; j < dataByIndex.KCEPAOONDPK.Count; j++)
				{
					Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG(oEFOFOENJAE, dataByIndex.KCEPAOONDPK[j]));
				}
			}
		}
	}

	private int CPFKHEBBONM(uint IHCHOJFOAAJ)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(45001u))
		{
			return 0;
		}
		AEGAPKJHEHC dataById = LKPKEOCIFAI.JNFGLGOINLH.GetDataById(IHCHOJFOAAJ);
		for (int i = 0; i < dataById.GFJBMGCOCDC.Count; i++)
		{
			if (EFACPEMIBPG.TryGetValue((LGKMAACCKOO)dataById.GFJBMGCOCDC[i], out var value) && value.AMHBNNOJAAP())
			{
				return 1;
			}
		}
		return 0;
	}
}
