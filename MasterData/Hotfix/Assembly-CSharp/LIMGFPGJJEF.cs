using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LIMGFPGJJEF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class AILIODMPLIF
	{
		public IONLBPFBHCB EFOMIKBCOHA;

		public AILIODMPLIF(IONLBPFBHCB ECNFCOOPEAB)
		{
			EFOMIKBCOHA = ECNFCOOPEAB;
		}
	}

	private IONLBPFBHCB ECNFCOOPEAB;

	private List<NPJHNPIMKKL> FPMIMGPNCGD = new List<NPJHNPIMKKL>();

	private int MPLFCIFJOIB;

	private int MPIPLOOAEOJ;

	private int DJKJLHLGCBB;

	private int JKFDPHCJBAD;

	private uint INGMGFHNNOG;

	private uint HFMEGIHKBJB;

	private MJHJCPICCOD EAFAILOJOIC;

	private ELFHGMIKNKC INAFIINNHDI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Text JLANDIPLNBF;

	private Button JEPLCIEJPFF;

	private SuperGridScrollerController KMIOCCBJCON;

	private Text ACGLEOGCEBB;

	private Text CNEMNLLFAKK;

	private Image HBIICEPNCLH;

	private RectTransform ODDAPEMABAE;

	private Text ALECGJNLLNK;

	private GFButton NBCKLACNHMC;

	private Text EBHJIJDDJEE;

	private RectTransform CNIJIAJNJKE;

	private Text EODAKOHMKPP;

	private Text BECLILDOKCL;

	private GFButton ODJHMGOABKM;

	private GFButton HMAILBCJDMP;

	private RectTransform NCLOPJDIJCA;

	private RectTransform FOKHCKODGCI;

	private Text MPDFKHDOIFK;

	private Text LEDPFEKOMAH;

	private Image PGIFMLAOFJM;

	private ScrollListChild ELNIFPGLPPO;

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	[CompilerGenerated]
	private void JBOMHILDIKI(object BPHHALPPCME)
	{
		float x = HBIICEPNCLH.rectTransform.rect.size.x;
		float x2 = ((MPLFCIFJOIB > 0) ? ((0f - x) / 2f + (float)JKFDPHCJBAD / (float)MPLFCIFJOIB * x) : 0f);
		ODDAPEMABAE.localPosition = new Vector3(x2, ODDAPEMABAE.localPosition.y, 0f);
		INAFIINNHDI = null;
	}

	private void PPPODDKFIIB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStoreRecordDialog);
	}

	[CompilerGenerated]
	private unsafe void BAFIPGGLEOE(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < FPMIMGPNCGD.Count && FDMMKGKDJHI.DMLAAAJAFLL is KCODLKGDLAF kCODLKGDLAF)
		{
			NPJHNPIMKKL dMLAAAJAFLL = FPMIMGPNCGD.get_Item(JFDBEBMJNEE);
			kCODLKGDLAF.PKBKGFGNFBL(dMLAAAJAFLL, JFDBEBMJNEE == DJKJLHLGCBB);
		}
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		KCODLKGDLAF iMBDBDFDNLH = new KCODLKGDLAF(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void NDLKKPFLEFC(GameObject BPHHALPPCME)
	{
		JNAGBIHFJNN(1002u);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		FLLJAGBMCCJ();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		FLLJAGBMCCJ();
	}

	private void KNOOGMLAFBK()
	{
		FPMIMGPNCGD = Singleton<JALCBCMCHPM>.Instance.HOMGMFHMLJD();
		MPIPLOOAEOJ = (int)((FPMIMGPNCGD.Count > 0) ? Singleton<BKOLMKMKCJA>.Instance.IBHMCIPOBGC(35u, FPMIMGPNCGD.get_Item(0).IHCHOJFOAAJ) : 0);
		DJKJLHLGCBB = -1;
		for (int i = 0; i < FPMIMGPNCGD.Count; i++)
		{
			NPJHNPIMKKL nPJHNPIMKKL = FPMIMGPNCGD.get_Item(i);
			if (MPIPLOOAEOJ >= nPJHNPIMKKL.HBKAGACFDJP && i > DJKJLHLGCBB)
			{
				DJKJLHLGCBB = i;
			}
		}
		KMIOCCBJCON.NDHGHLJMJKB = FPMIMGPNCGD.Count;
		KMIOCCBJCON.OOBMAFNFHCM();
	}

	private unsafe void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = FFIHABJCMFF;
		MHCKECCEIAH.DCCGIKDBLPO(JEPLCIEJPFF).onClick = PPPODDKFIIB;
		MHCKECCEIAH.DCCGIKDBLPO(ODJHMGOABKM).onClick = (GameObject BPHHALPPCME) =>
		{
			JNAGBIHFJNN(1001u);
		};
		MHCKECCEIAH.DCCGIKDBLPO(HMAILBCJDMP).onClick = (GameObject BPHHALPPCME) =>
		{
			JNAGBIHFJNN(1002u);
		};
		if (HFMEGIHKBJB != 0 && Singleton<JALCBCMCHPM>.Instance.GIPDHKEGCFN(INGMGFHNNOG))
		{
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(NBCKLACNHMC.gameObject, HFMEGIHKBJB);
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(NBCKLACNHMC).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(long*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		};
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public LIMGFPGJJEF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		JEPLCIEJPFF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Record");
		KMIOCCBJCON = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Box");
		ACGLEOGCEBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Exp");
		CNEMNLLFAKK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Total");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
		ODDAPEMABAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NBCKLACNHMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SpecialBox");
		EBHJIJDDJEE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Special");
		CNIJIAJNJKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SpecialFinish");
		EODAKOHMKPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumOrdinary");
		BECLILDOKCL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumSenior");
		ODJHMGOABKM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Ordinary");
		HMAILBCJDMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Senior");
		NCLOPJDIJCA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OrdinaryRed");
		FOKHCKODGCI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SeniorRed");
		MPDFKHDOIFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ordinary");
		LEDPFEKOMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Senior");
		PGIFMLAOFJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Cost");
		ELNIFPGLPPO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mList_Item");
	}

	private void JNAGBIHFJNN(uint IHCHOJFOAAJ)
	{
		DOLCKPBHMGD dataById = LKPKEOCIFAI.BHHNLGACIMG.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			JDCPIKIOHNO.KHOPKGIFLDC lCHDHKPOFMB = new JDCPIKIOHNO.KHOPKGIFLDC(NABEHHPFFFP(IHCHOJFOAAJ) != 0, dataById);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityStoreOptionalGiftDialog, lCHDHKPOFMB);
		}
		else
		{
			LoggerHelper.Error($"[宝箱收集]{IHCHOJFOAAJ}:宝箱表未找到对应数据!");
		}
	}

	[CompilerGenerated]
	private void JEHLAAKKCBG(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(NBCKLACNHMC.gameObject, HFMEGIHKBJB);
			if (EAFAILOJOIC != null)
			{
				Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(EAFAILOJOIC.HOODHEPCCMM.gameObject, HFMEGIHKBJB);
				EAFAILOJOIC.OEHACFHOMIH(CEBFNMDHFAA: true);
				EAFAILOJOIC.NEKENOLFAJM(OLNJLCGMCGL: false);
				EAFAILOJOIC.LIECKMJFODD(JMIBAFKJDJF: false);
			}
			Singleton<JALCBCMCHPM>.Instance.LPMJBJNIIGE();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private int NABEHHPFFFP(uint MKIOJFEGEHK)
	{
		int num = Singleton<JALCBCMCHPM>.Instance.NABEHHPFFFP(MKIOJFEGEHK);
		switch (MKIOJFEGEHK)
		{
		case 1001u:
			if (num > 0)
			{
				MPDFKHDOIFK.text = HOMJKCMHFCE.OEFJKLGKDEC(260151);
			}
			else
			{
				MPDFKHDOIFK.text = HOMJKCMHFCE.OEFJKLGKDEC(260176);
			}
			NCLOPJDIJCA.gameObject.KLCJCELOAKB(Singleton<JALCBCMCHPM>.Instance.KKGJAJEOALE(MKIOJFEGEHK));
			break;
		case 1002u:
			if (num > 0)
			{
				LEDPFEKOMAH.text = HOMJKCMHFCE.OEFJKLGKDEC(260151);
			}
			else
			{
				LEDPFEKOMAH.text = HOMJKCMHFCE.OEFJKLGKDEC(260176);
			}
			FOKHCKODGCI.gameObject.KLCJCELOAKB(Singleton<JALCBCMCHPM>.Instance.KKGJAJEOALE(MKIOJFEGEHK));
			break;
		}
		return num;
	}

	private unsafe void JBPKCCPHNCO()
	{
		ACGLEOGCEBB.text = MPIPLOOAEOJ.ToString();
		MPLFCIFJOIB = (int)((FPMIMGPNCGD.Count > 0) ? FPMIMGPNCGD.get_Item(FPMIMGPNCGD.Count - 1).HBKAGACFDJP : 0);
		CNEMNLLFAKK.text = $"/{MPLFCIFJOIB}";
		HBIICEPNCLH.fillAmount = (float)MPIPLOOAEOJ / (float)MPLFCIFJOIB;
		JKFDPHCJBAD = 0;
		INGMGFHNNOG = 0u;
		HFMEGIHKBJB = 0u;
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO((FPMIMGPNCGD.Count > 0) ? FPMIMGPNCGD.get_Item(0).KCPPDJDPNHJ : 0);
		if (oIJFLKHENML != null)
		{
			PGIFMLAOFJM.sprite = APCFNMEIDEM.JJGIPFFFDLA(oIJFLKHENML.HJANMMINPGN);
		}
		for (int i = 0; i < FPMIMGPNCGD.Count; i++)
		{
			NPJHNPIMKKL nPJHNPIMKKL = FPMIMGPNCGD.get_Item(i);
			if (nPJHNPIMKKL.NHPBKDNBKGD.Count <= 0)
			{
				continue;
			}
			INGMGFHNNOG = nPJHNPIMKKL.IHCHOJFOAAJ;
			JKFDPHCJBAD = (int)nPJHNPIMKKL.HBKAGACFDJP;
			foreach (KeyValuePair<uint, uint> item in nPJHNPIMKKL.NHPBKDNBKGD)
			{
				if (EAFAILOJOIC != null)
				{
					Object.Destroy(EAFAILOJOIC.HOODHEPCCMM.gameObject);
					EAFAILOJOIC = null;
				}
				Transform iIHMKDNGOAA = ELNIFPGLPPO.GHHMGPGKEBD();
				EAFAILOJOIC = new MJHJCPICCOD(iIHMKDNGOAA);
				EAFAILOJOIC.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
				HFMEGIHKBJB = item.Key;
			}
		}
		if (EAFAILOJOIC != null && INGMGFHNNOG != 0)
		{
			EAFAILOJOIC.LIECKMJFODD(MPIPLOOAEOJ >= JKFDPHCJBAD && !Singleton<JALCBCMCHPM>.Instance.GIPDHKEGCFN(INGMGFHNNOG));
			if (MPIPLOOAEOJ < JKFDPHCJBAD)
			{
				EAFAILOJOIC.OEHACFHOMIH(CEBFNMDHFAA: false);
				EAFAILOJOIC.NEKENOLFAJM(OLNJLCGMCGL: true);
				EAFAILOJOIC.MMGENNMKPJJ();
			}
			else if (Singleton<JALCBCMCHPM>.Instance.GIPDHKEGCFN(INGMGFHNNOG))
			{
				EAFAILOJOIC.OEHACFHOMIH(CEBFNMDHFAA: true);
				EAFAILOJOIC.NEKENOLFAJM(OLNJLCGMCGL: false);
			}
			else
			{
				EAFAILOJOIC.OEHACFHOMIH(CEBFNMDHFAA: false);
				EAFAILOJOIC.NEKENOLFAJM(OLNJLCGMCGL: false);
				EAFAILOJOIC.PPCLPDHBEPJ((MJHJCPICCOD OIAPNLFMIFI) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(long*)(nint)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Read out of bounds.*/;
				});
			}
		}
		ALECGJNLLNK.text = JKFDPHCJBAD.ToString();
		EBHJIJDDJEE.text = JKFDPHCJBAD.ToString();
		INAFIINNHDI = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			float x = HBIICEPNCLH.rectTransform.rect.size.x;
			float x2 = ((MPLFCIFJOIB > 0) ? ((0f - x) / 2f + (float)JKFDPHCJBAD / (float)MPLFCIFJOIB * x) : 0f);
			ODDAPEMABAE.localPosition = new Vector3(x2, ODDAPEMABAE.localPosition.y, 0f);
			INAFIINNHDI = null;
		});
		FLLJAGBMCCJ();
	}

	[CompilerGenerated]
	private void BEJDDGEHIMK(GameObject BPHHALPPCME)
	{
		JNAGBIHFJNN(1001u);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		AILIODMPLIF aILIODMPLIF = MMCIMBBDCPD.CEGOMBCLFEM as AILIODMPLIF;
		ECNFCOOPEAB = aILIODMPLIF.EFOMIKBCOHA;
		CABFAEFNFJI();
		KMIOCCBJCON.FNDPOPNPFMI = IMEGMNLEKDE;
		KMIOCCBJCON.PLPAJEHLGFB = IBKHNIKNMJB;
		KNOOGMLAFBK();
		JBPKCCPHNCO();
		EAIELJDFLDI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void FLLJAGBMCCJ()
	{
		EODAKOHMKPP.text = NABEHHPFFFP(1001u).ToString();
		BECLILDOKCL.text = NABEHHPFFFP(1002u).ToString();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private unsafe void ACKPJPOCDPH(MJHJCPICCOD OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void OJMKJODOOJH()
	{
		if (MPIPLOOAEOJ >= JKFDPHCJBAD)
		{
			if (INGMGFHNNOG == 0 || Singleton<JALCBCMCHPM>.Instance.GIPDHKEGCFN(INGMGFHNNOG))
			{
				return;
			}
			Singleton<JALCBCMCHPM>.Instance.ECKABJCINOJ(INGMGFHNNOG, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
				{
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
					Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(NBCKLACNHMC.gameObject, HFMEGIHKBJB);
					if (EAFAILOJOIC != null)
					{
						Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(EAFAILOJOIC.HOODHEPCCMM.gameObject, HFMEGIHKBJB);
						EAFAILOJOIC.OEHACFHOMIH(CEBFNMDHFAA: true);
						EAFAILOJOIC.NEKENOLFAJM(OLNJLCGMCGL: false);
						EAFAILOJOIC.LIECKMJFODD(JMIBAFKJDJF: false);
					}
					Singleton<JALCBCMCHPM>.Instance.LPMJBJNIIGE();
				}
			});
		}
		else
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(101L);
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260173), oIJFLKHENML.LOFOELMBDBM.EFBNCCHMFCE, JKFDPHCJBAD.ToString()));
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (EAFAILOJOIC != null)
		{
			Object.Destroy(EAFAILOJOIC.HOODHEPCCMM.gameObject);
			EAFAILOJOIC = null;
		}
		if (INAFIINNHDI != null)
		{
			INAFIINNHDI.OFCHJEBIIKP();
			INAFIINNHDI = null;
		}
	}
}
