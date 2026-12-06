using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OIKPPNALIEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class FLOLNMDKDLG
	{
		public OIKPPNALIEK _003C_003E4__this;

		public APBHBAGHJCD kittyCafeDialogueData;

		internal void CHDGMDLOPFG()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}

		public FLOLNMDKDLG()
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

		internal void FLAHIAJANEN()
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		}
	}

	[CompilerGenerated]
	private sealed class EAAPNBIDCIG
	{
		public APBHBAGHJCD tmpCurDialogueData;

		public EAAPNBIDCIG()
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

		internal void JIAOEDMDCBC(int no)
		{
			if (no == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.GFMKKDMDFEF(tmpCurDialogueData.IHNJPCIMJAN);
			}
		}
	}

	private bool GIPIEKABMIK;

	private HCEFOGCKHAN MJPDMPFLNCM;

	private List<IKKNHNGFILP> PIDHPAEHFAI = new List<IKKNHNGFILP>();

	private List<AJOBBGAJAJP> IGFMNJEIKID = new List<AJOBBGAJAJP>();

	private static List<ActivityKittyCafeModel> KGIHEOBAPBM = new List<ActivityKittyCafeModel>();

	private static List<KAFBGFFKCBA> FBHKKGBNMLC = new List<KAFBGFFKCBA>();

	private static IOrderedEnumerable<ActivityKittyCafeModel> GABPKJEEBPO;

	private static IOrderedEnumerable<KAFBGFFKCBA> FIDOMDOMNND;

	private ActivityKittyCafeModel LPPAIFPNHNN;

	private KAFBGFFKCBA KADECKMGOMB;

	private bool CKBHFOCNHGP;

	private APBHBAGHJCD JEBCMLLDIEN;

	private HPIOJLJMBLL GEGBIFCHFCJ;

	private List<AJOBBGAJAJP> GGCHIIMJNDH = new List<AJOBBGAJAJP>();

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text BALPIFAECBK;

	private GFButton KIDFKPGGHLB;

	private GFButton ENIHGNMFCMH;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild JDGPJANNOIG;

	private ScrollListChild MPFOFCMGOAE;

	private SmoothMask FDFENBKFLKN;

	private Animator KNLOEPNJDIK;

	private Animator CHKAIIPBMED;

	private Text DCLHIBHKHKB;

	private GFButton HLCFIOOCMIO;

	private RectTransform DNIJBNBBEIE;

	private GFButton JPJMMOAMLDN;

	private Image GCLAMIDCKEG;

	private Image LEMHGGODCCP;

	private Text MDPHBEDHNFI;

	private Text ALECGJNLLNK;

	private Text ACGNCFKMIPG;

	private RectTransform HDNOCBKKKCH;

	private ScrollListChild FBMBOEOLGPB;

	private void LMCMLGHBKOF()
	{
		MCBADPAOMJF mCBADPAOMJF = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MFKJNBOIMGL();
		if (mCBADPAOMJF == null)
		{
			DNIJBNBBEIE.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		DNIJBNBBEIE.KJKHOEOBEPE(JLDANEKNAAH: true);
		MDPHBEDHNFI.text = mCBADPAOMJF.KFJCBOOLFIP.EFBNCCHMFCE;
		int count = LKPKEOCIFAI.OGOKGGEBEPM.GetDataById(mCBADPAOMJF.LNOPKIOKCKE).BJHIGAPDGBP.Count;
		ALECGJNLLNK.text = count.ToString();
		MIACDPAEBHD dataById = LKPKEOCIFAI.JNLHLMKEPJK.GetDataById(mCBADPAOMJF.LAOALHEMACB);
		ACGNCFKMIPG.text = dataById.LAOALHEMACB.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.MACCCIEPAOO(mCBADPAOMJF.FAJOABKODDO);
	}

	private void MPNDMLAEBGC(GameObject PJIBLJBPEAO)
	{
		MCBADPAOMJF mCBADPAOMJF = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MFKJNBOIMGL();
		if (mCBADPAOMJF != null)
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MHPEFIHCPBJ(mCBADPAOMJF.IHCHOJFOAAJ);
		}
	}

	private void EGGHCIICEDB()
	{
		if (CKBHFOCNHGP && GEGBIFCHFCJ != null)
		{
			if (GEGBIFCHFCJ.FJMIGGHJDHN == 0)
			{
				DMEPBEJOLED();
			}
			else
			{
				KGLMENCMMJK(GEGBIFCHFCJ.FJMIGGHJDHN);
			}
		}
	}

	private void DMEPBEJOLED()
	{
		EAAPNBIDCIG CS_0024_003C_003E8__locals2 = new EAAPNBIDCIG();
		CPABNECANMF(KeyCode.Escape, NLHEFBAELJH);
		HBOFFMCBFLO(KeyCode.Space);
		CKBHFOCNHGP = false;
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCHEEHEMFOP(DOPNDNCHIAB: true);
		KNLOEPNJDIK.SetTrigger(EKPALGJNNIE);
		CHKAIIPBMED.SetTrigger(JFDGPGHLCKL);
		CS_0024_003C_003E8__locals2.tmpCurDialogueData = JEBCMLLDIEN;
		Singleton<EEDEOLNDCFF>.Instance?.KJHPHEEFAOK();
		switch (JEBCMLLDIEN.IHNJPCIMJAN)
		{
		case 3u:
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DBPNBAEKFPF(JEBCMLLDIEN.ACKKEJFBADC, 2u, 2u);
			break;
		case 5u:
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DBPNBAEKFPF(JEBCMLLDIEN.ACKKEJFBADC, 3u, 2u);
			break;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.KittyCafe2, JEBCMLLDIEN.ACKKEJFBADC, (int no) =>
		{
			if (no == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.GFMKKDMDFEF(CS_0024_003C_003E8__locals2.tmpCurDialogueData.IHNJPCIMJAN);
			}
		});
		JEBCMLLDIEN = null;
		foreach (AJOBBGAJAJP item in GGCHIIMJNDH)
		{
			if (item.AFGJDJJPBKG())
			{
				item.PHBPBNKKCIP(HAGLNLAFGNA: false);
			}
			else if (IGFMNJEIKID.Contains(item))
			{
				IGFMNJEIKID.Remove(item);
				item.MHEEICBDOEE();
			}
		}
		foreach (AJOBBGAJAJP item2 in IGFMNJEIKID)
		{
			item2.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BFGDLCJNHGK();
		Singleton<LMAIIFAKIDH>.Instance.DBHCCHFBLCP();
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.UpdateNpcPools, null, null);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.StaffManager.POEIPJCKNKJ.NFECGDBJBJP();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (null == MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB || !MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.CJMIODAMPAK)
		{
			return;
		}
		if (PIDHPAEHFAI != null && PIDHPAEHFAI.Count > 0)
		{
			foreach (IKKNHNGFILP item in PIDHPAEHFAI)
			{
				item.PKCIKMMAODB();
				item.HOFNHGOGACB();
				item.OKLKJLAPMGP();
			}
		}
		if (IGFMNJEIKID != null && IGFMNJEIKID.Count > 0)
		{
			foreach (AJOBBGAJAJP item2 in IGFMNJEIKID)
			{
				item2.PKCIKMMAODB();
			}
		}
		MJPDMPFLNCM?.OKLKJLAPMGP();
		FNFNFOLDGNN();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		BFGDLCJNHGK();
	}

	private void FNFNFOLDGNN()
	{
		ActivityKittyCafePlayer activityKittyCafePlayer = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IOJEAFJFLEL;
		if (null == activityKittyCafePlayer || (KGIHEOBAPBM.Count == 0 && FBHKKGBNMLC.Count == 0))
		{
			return;
		}
		GABPKJEEBPO = from o in KGIHEOBAPBM
			orderby (!o.AJAFILEEGBP()) ? 1 : 0, o.MMNGABHAKBD()
			select o;
		FIDOMDOMNND = from o in FBHKKGBNMLC
			orderby (!o.AJAFILEEGBP()) ? 1 : 0, o.MMNGABHAKBD()
			select o;
		float num = 1f;
		ActivityKittyCafeModel activityKittyCafeModel = ((GABPKJEEBPO.Count() > 0) ? GABPKJEEBPO.First() : null);
		KAFBGFFKCBA kAFBGFFKCBA = ((FIDOMDOMNND.Count() > 0) ? FIDOMDOMNND.First() : null);
		if (activityKittyCafeModel != null && kAFBGFFKCBA != null)
		{
			if (activityKittyCafeModel.MMNGABHAKBD() < kAFBGFFKCBA.MMNGABHAKBD())
			{
				ActivityKittyCafeModel fPGEFLMBLHH = null;
				if (activityKittyCafeModel.MMNGABHAKBD() <= num * MFACDEPEBID.MCAEHLHKJKL)
				{
					fPGEFLMBLHH = activityKittyCafeModel;
				}
				EDHNHJKECAF(fPGEFLMBLHH);
			}
			else
			{
				KAFBGFFKCBA fPGEFLMBLHH2 = null;
				if (kAFBGFFKCBA.MMNGABHAKBD() <= num * MFACDEPEBID.MCAEHLHKJKL)
				{
					fPGEFLMBLHH2 = kAFBGFFKCBA;
				}
				EDHNHJKECAF(fPGEFLMBLHH2);
			}
		}
		else if (activityKittyCafeModel != null)
		{
			ActivityKittyCafeModel fPGEFLMBLHH3 = null;
			if (activityKittyCafeModel.MMNGABHAKBD() <= num * MFACDEPEBID.MCAEHLHKJKL)
			{
				fPGEFLMBLHH3 = activityKittyCafeModel;
			}
			EDHNHJKECAF(fPGEFLMBLHH3);
		}
		else if (kAFBGFFKCBA != null)
		{
			KAFBGFFKCBA fPGEFLMBLHH4 = null;
			if (kAFBGFFKCBA.MMNGABHAKBD() <= num * MFACDEPEBID.MCAEHLHKJKL)
			{
				fPGEFLMBLHH4 = kAFBGFFKCBA;
			}
			EDHNHJKECAF(fPGEFLMBLHH4);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		foreach (AJOBBGAJAJP item in IGFMNJEIKID)
		{
			item.MHEEICBDOEE();
		}
		IGFMNJEIKID = null;
		foreach (IKKNHNGFILP item2 in PIDHPAEHFAI)
		{
			item2.MHEEICBDOEE();
		}
		MJPDMPFLNCM.FKBEHNIDJED();
		MJPDMPFLNCM = null;
		PIDHPAEHFAI = null;
		MODICEEOPPK();
	}

	private void EDHNHJKECAF(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		uint num = 0u;
		if (null != FPGEFLMBLHH)
		{
			num = FPGEFLMBLHH.FFBPLOIDHDG;
		}
		if (null != LPPAIFPNHNN && LPPAIFPNHNN.FFBPLOIDHDG != num)
		{
			GIDBGFMNAHC(LPPAIFPNHNN.FFBPLOIDHDG, HAGLNLAFGNA: false);
		}
		if (KADECKMGOMB != null && KADECKMGOMB.ODOOGKNMLHD != num)
		{
			GIDBGFMNAHC(KADECKMGOMB.ODOOGKNMLHD, HAGLNLAFGNA: false);
		}
		LPPAIFPNHNN = FPGEFLMBLHH;
		if (null != FPGEFLMBLHH)
		{
			GIDBGFMNAHC(FPGEFLMBLHH.FFBPLOIDHDG, HAGLNLAFGNA: true);
		}
	}

	private void GIDBGFMNAHC(uint CPEBBANEDIO, bool HAGLNLAFGNA)
	{
		foreach (IKKNHNGFILP item in PIDHPAEHFAI)
		{
			if (item.EEIHHPDOLBF == CPEBBANEDIO)
			{
				item.FHPIIEHCGHG(HAGLNLAFGNA);
				break;
			}
		}
		foreach (AJOBBGAJAJP item2 in IGFMNJEIKID)
		{
			if (item2.FFBPLOIDHDG == CPEBBANEDIO)
			{
				item2.FHPIIEHCGHG(HAGLNLAFGNA);
				break;
			}
		}
	}

	[CompilerGenerated]
	private void PGFLNLENPFJ(GameObject PJIBLJBPEAO)
	{
		EGGHCIICEDB();
	}

	private void GHAPBAOOEFP(ActivityKittycafe2ArticleModel CJOFCHKDNGO)
	{
		if (string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(CJOFCHKDNGO.PKCMHEJCJNC.PAHGGMFHDJO)))
		{
			return;
		}
		IKKNHNGFILP iKKNHNGFILP = new IKKNHNGFILP(MPFOFCMGOAE.GHHMGPGKEBD());
		iKKNHNGFILP.HDIIKFLHFON(CJOFCHKDNGO);
		if (!KGIHEOBAPBM.Contains(CJOFCHKDNGO))
		{
			KGIHEOBAPBM.Add(CJOFCHKDNGO);
		}
		IKKNHNGFILP iKKNHNGFILP2 = null;
		foreach (IKKNHNGFILP item in PIDHPAEHFAI)
		{
			if (item.EEIHHPDOLBF == CJOFCHKDNGO.FFBPLOIDHDG)
			{
				iKKNHNGFILP2 = item;
				break;
			}
		}
		if (iKKNHNGFILP2 != null)
		{
			PIDHPAEHFAI.Remove(iKKNHNGFILP2);
			iKKNHNGFILP2.MHEEICBDOEE();
		}
		PIDHPAEHFAI.Add(iKKNHNGFILP);
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.LoadModelUI, EOGCGAGPPJN);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.DestroyModelUI, NFLIKBNEMML);
			Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.LoadInteractArticleUI, MNEEABAFCGF);
			Singleton<MessageSystemEx>.Instance.AddListener(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		}
	}

	private void KGLMENCMMJK(uint BDAJECAJIAP)
	{
		GEGBIFCHFCJ = LKPKEOCIFAI.JKDPLBJGKMI.GetDataById(BDAJECAJIAP);
		uint num = GEGBIFCHFCJ.OBLCBPDOBOI;
		if (num == 0)
		{
			num = 99999u;
		}
		foreach (AJOBBGAJAJP item in GGCHIIMJNDH)
		{
			bool flag = item.FFBPLOIDHDG == num;
			item.PHBPBNKKCIP(flag);
			if (flag)
			{
				item.JCAGGFOAOOJ(GEGBIFCHFCJ.PLMHMFLBDJA);
				item.PHELMPIFJOB(GEGBIFCHFCJ.IDBCAKBKFMN);
			}
		}
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0)
		{
			BALPIFAECBK.text = GEGBIFCHFCJ.FCMKJABEDAA.EFBNCCHMFCE;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1)
		{
			BALPIFAECBK.text = GEGBIFCHFCJ.GACIOBIDCLC.EFBNCCHMFCE;
		}
		if (GEGBIFCHFCJ.OBLCBPDOBOI != 0)
		{
			DCLHIBHKHKB.text = GEGBIFCHFCJ.EAJCEDBIOPF.EFBNCCHMFCE;
		}
		else
		{
			DCLHIBHKHKB.text = string.Format(GEGBIFCHFCJ.EAJCEDBIOPF.EFBNCCHMFCE, Singleton<AccountNetCmdHandler>.Instance.GetName());
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		BKLNOBHICGJ();
		MJPDMPFLNCM = new HCEFOGCKHAN();
		MJPDMPFLNCM.LPGHBBNLIFA(FBMBOEOLGPB);
	}

	private void BNFGBAPBKEO(object NDNFEHLHJLO, object CEKANOJKCOD)
	{
		FLOLNMDKDLG CS_0024_003C_003E8__locals2 = new FLOLNMDKDLG();
		CS_0024_003C_003E8__locals2._003C_003E4__this = this;
		AJOBBGAJAJP aJOBBGAJAJP = null;
		if ((CS_0024_003C_003E8__locals2.kittyCafeDialogueData = CEKANOJKCOD as APBHBAGHJCD) == null)
		{
			if (NDNFEHLHJLO is ActivityKittyCafePlayer cDMIEMKEDKH)
			{
				aJOBBGAJAJP = new AJOBBGAJAJP(JDGPJANNOIG.GHHMGPGKEBD());
				aJOBBGAJAJP.OOJJNGECGII(cDMIEMKEDKH);
				IGFMNJEIKID.Add(aJOBBGAJAJP);
			}
			return;
		}
		if (NDNFEHLHJLO is ActivityKittyCafeModel activityKittyCafeModel)
		{
			if (KGIHEOBAPBM.Contains(activityKittyCafeModel))
			{
				return;
			}
			aJOBBGAJAJP = new AJOBBGAJAJP(JDGPJANNOIG.GHHMGPGKEBD());
			aJOBBGAJAJP.NHFCGCLPPFM(activityKittyCafeModel, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
			});
			KGIHEOBAPBM.Add(activityKittyCafeModel);
			IGFMNJEIKID.Add(aJOBBGAJAJP);
		}
		if (!(NDNFEHLHJLO is KAFBGFFKCBA kAFBGFFKCBA) || FBHKKGBNMLC.Contains(kAFBGFFKCBA))
		{
			return;
		}
		aJOBBGAJAJP = new AJOBBGAJAJP(JDGPJANNOIG.GHHMGPGKEBD());
		aJOBBGAJAJP.CJNFMPNHNGC(kAFBGFFKCBA, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid branch target*/;
		});
		FBHKKGBNMLC.Add(kAFBGFFKCBA);
		IGFMNJEIKID.Add(aJOBBGAJAJP);
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.LoadModelUI, EOGCGAGPPJN);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.DestroyModelUI, NFLIKBNEMML);
			Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.LoadInteractArticleUI, MNEEABAFCGF);
			Singleton<MessageSystemEx>.Instance.RemoveListener(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		}
	}

	public OIKPPNALIEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NGHOELNANMG = true;
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.GHFEOGOGHIH();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.ODCKMMBPBNK();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCHEEHEMFOP(DOPNDNCHIAB: true);
		GIFLCGCMDBD(BFAOCPFBOGM: true);
		foreach (IKKNHNGFILP item in PIDHPAEHFAI)
		{
			item.MAIFJPCNBGP();
		}
		if (CHKAIIPBMED.gameObject.activeSelf)
		{
			CHKAIIPBMED.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LMCMLGHBKOF();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.HPIAPGKEMON();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BFGDLCJNHGK();
	}

	private void BFGDLCJNHGK()
	{
		GAPBBEOBNKF.text = Singleton<LMAIIFAKIDH>.Instance.MHHFMANHECB.ToString("D2");
		FDFENBKFLKN.FillAmount = Singleton<LMAIIFAKIDH>.Instance.OAGELMLCAEP;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCHEEHEMFOP(DOPNDNCHIAB: false);
		GIFLCGCMDBD(BFAOCPFBOGM: false);
	}

	private void EDKKFGOPADF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint[] array = (uint[])DKMPBDOFJNA.NGKDJOAJPGD;
		_ = array[0];
		uint num = array[1];
		if (num == 0 || num != 22001)
		{
			return;
		}
		MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270144), (object ACCGGGPIHAM) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIKittyCafeMainPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(KIDFKPGGHLB.gameObject).onClick = (GameObject go) =>
		{
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCHEEHEMFOP(DOPNDNCHIAB: false);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeProsperRewardDialog);
		};
		ButtonEventTriggerListener.GMBACJEEACH(ENIHGNMFCMH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EGGHCIICEDB();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLCFIOOCMIO.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeOperationsGuideDialog);
		};
		MHCKECCEIAH.DCCGIKDBLPO(JPJMMOAMLDN).onClick = MPNDMLAEBGC;
		UIRedPointWatcher.FNHOIPPPNIL(HDNOCBKKKCH, "KittyCatRedRoot");
	}

	private void KFAOKJLJDKE(APBHBAGHJCD BAAHEMLFNKA)
	{
		BNNKECLECDE dataById = LKPKEOCIFAI.LBAPELPFKHD.GetDataById(BAAHEMLFNKA.JFNDJMMLDHM);
		if (dataById == null || dataById.BJHIGAPDGBP.Length == 0)
		{
			return;
		}
		HBOFFMCBFLO(KeyCode.Escape);
		CPABNECANMF(KeyCode.Space, ENIHGNMFCMH);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.OCHEEHEMFOP(DOPNDNCHIAB: false);
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.OCHEEHEMFOP(DOPNDNCHIAB: true);
		CKBHFOCNHGP = true;
		KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
		if (CHKAIIPBMED.gameObject.activeSelf)
		{
			CHKAIIPBMED.SetTrigger(EKPALGJNNIE);
		}
		else
		{
			CHKAIIPBMED.gameObject.SetActive(value: true);
		}
		JEBCMLLDIEN = BAAHEMLFNKA;
		switch (JEBCMLLDIEN.IHNJPCIMJAN)
		{
		case 3u:
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DBPNBAEKFPF(JEBCMLLDIEN.ACKKEJFBADC, 2u, 1u);
			break;
		case 5u:
			MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DBPNBAEKFPF(JEBCMLLDIEN.ACKKEJFBADC, 3u, 1u);
			break;
		}
		GGCHIIMJNDH.Clear();
		foreach (AJOBBGAJAJP item in IGFMNJEIKID)
		{
			if (item.AFGJDJJPBKG() || (item.OEEFJEJEJJC != null && JEBCMLLDIEN.OBLCBPDOBOI.Contains(item.OEEFJEJEJJC.FFBPLOIDHDG)) || (item.JFPLLKOOLPI != null && JEBCMLLDIEN.OBLCBPDOBOI.Contains(item.JFPLLKOOLPI.ODOOGKNMLHD)))
			{
				GGCHIIMJNDH.Add(item);
				item.PGOEJIDNPAN(HAGLNLAFGNA: true);
			}
			else
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		KGLMENCMMJK(dataById.BJHIGAPDGBP[0]);
	}

	private void EOGCGAGPPJN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BNFGBAPBKEO(DKMPBDOFJNA.PGLIFEADPLM, DKMPBDOFJNA.NGKDJOAJPGD);
	}

	private void GIFLCGCMDBD(bool BFAOCPFBOGM)
	{
		if (IGFMNJEIKID == null || IGFMNJEIKID.Count <= 0)
		{
			return;
		}
		foreach (AJOBBGAJAJP item in IGFMNJEIKID)
		{
			item?.DHDDIAKBKOB(BFAOCPFBOGM);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		KIDFKPGGHLB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Prosper");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Next");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		JDGPJANNOIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_NameRoot");
		MPFOFCMGOAE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_FunctionRoot");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		CHKAIIPBMED = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Chat");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HLCFIOOCMIO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_OperationsGuide");
		DNIJBNBBEIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnFestival");
		JPJMMOAMLDN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Festival");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LEMHGGODCCP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgTextHL");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FBMBOEOLGPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpResourceTip");
	}

	private void NFLIKBNEMML(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HHDADCLLKMM(DKMPBDOFJNA.PGLIFEADPLM);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void MNEEABAFCGF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ActivityKittycafe2ArticleModel cJOFCHKDNGO = DKMPBDOFJNA.PGLIFEADPLM as ActivityKittycafe2ArticleModel;
		GHAPBAOOEFP(cJOFCHKDNGO);
	}

	[CompilerGenerated]
	private void GIGLHKPCONH(object ACCGGGPIHAM)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HHDADCLLKMM(object NDNFEHLHJLO)
	{
		uint num = 0u;
		AJOBBGAJAJP aJOBBGAJAJP = null;
		if (NDNFEHLHJLO is ActivityKittyCafeModel activityKittyCafeModel)
		{
			num = activityKittyCafeModel.FFBPLOIDHDG;
		}
		if (NDNFEHLHJLO is ActivityKittyCafePlayer)
		{
			num = 99999u;
		}
		if (NDNFEHLHJLO is KAFBGFFKCBA kAFBGFFKCBA)
		{
			num = kAFBGFFKCBA.ODOOGKNMLHD;
		}
		if (num == 0)
		{
			return;
		}
		foreach (AJOBBGAJAJP item in IGFMNJEIKID)
		{
			if (item.FFBPLOIDHDG == num)
			{
				aJOBBGAJAJP = item;
				break;
			}
		}
		if (IGFMNJEIKID.Contains(aJOBBGAJAJP))
		{
			IGFMNJEIKID.Remove(aJOBBGAJAJP);
		}
		if (aJOBBGAJAJP != null && null != aJOBBGAJAJP.OEEFJEJEJJC && KGIHEOBAPBM.Contains(aJOBBGAJAJP.OEEFJEJEJJC))
		{
			KGIHEOBAPBM.Remove(aJOBBGAJAJP.OEEFJEJEJJC);
		}
		if (aJOBBGAJAJP != null && aJOBBGAJAJP.JFPLLKOOLPI != null && FBHKKGBNMLC.Contains(aJOBBGAJAJP.JFPLLKOOLPI))
		{
			FBHKKGBNMLC.Remove(aJOBBGAJAJP.JFPLLKOOLPI);
		}
		aJOBBGAJAJP?.MHEEICBDOEE();
	}

	private void EDHNHJKECAF(KAFBGFFKCBA FPGEFLMBLHH)
	{
		uint num = 0u;
		if (FPGEFLMBLHH != null)
		{
			num = FPGEFLMBLHH.ODOOGKNMLHD;
		}
		if (null != LPPAIFPNHNN && LPPAIFPNHNN.FFBPLOIDHDG != num)
		{
			GIDBGFMNAHC(LPPAIFPNHNN.FFBPLOIDHDG, HAGLNLAFGNA: false);
		}
		if (KADECKMGOMB != null && KADECKMGOMB.ODOOGKNMLHD != num)
		{
			GIDBGFMNAHC(KADECKMGOMB.ODOOGKNMLHD, HAGLNLAFGNA: false);
		}
		KADECKMGOMB = FPGEFLMBLHH;
		if (FPGEFLMBLHH != null)
		{
			GIDBGFMNAHC(FPGEFLMBLHH.ODOOGKNMLHD, HAGLNLAFGNA: true);
		}
	}
}
