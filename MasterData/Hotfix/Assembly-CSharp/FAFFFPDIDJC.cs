using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UI.MultiPlatform;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAFFFPDIDJC
{
	private class BIBLGKCOPFG
	{
		public DOJMNCEFIOO BMCAEFMBOKO;

		public int IMBDBDFDNLH;

		public BIBLGKCOPFG()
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

	private uint LKAEOCGFGIO;

	private CCLIEPEBJPB FCEOCBGDFOB;

	private Color KCJLABDOOFG = new Color(0f, 0f, 0f, 1f);

	private KOOODOBOGBA.OFPKOLFGBEM DDEBMOENKHH;

	private static readonly int ELIOHCMPBOF = Animator.StringToHash("Activated");

	private List<NPKBCGIDHLG> EFOKPIBMICG = new List<NPKBCGIDHLG>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IONCBGHACCM;

	private Text IBMCDPLCBCK;

	private Text OLPDEDJAEGN;

	private Image EGHJDKKPFKN;

	private Image GEKBKEPGGNE;

	private Image GGPKEKDNCAC;

	private Text PMMCAJKFADB;

	private Image ICONEDLJMMO;

	private ScrollListChild ANCPOHBFBDM;

	private RectTransform LMBODMOCEDC;

	private RectTransform JACCJIALJHO;

	private Text IKGNLPPEGIH;

	private UIRichText OEFMBOLMBJE;

	private Text AOPPDCMFEND;

	private UIRichText LDIPINHFHJD;

	private UIRichText LDGNEFCFDJA;

	private Text LHMJLIPKBEO;

	private RectTransform JINKPLLAPPI;

	private Text HMMMFNNICAM;

	private Image MCMNHPFGOGE;

	private RectTransform EJHMHMBCEAO;

	private RectTransform HAJMMCNIHAI;

	private RectTransform MGHLGKOKJHM;

	private UIGray AHEPOBCLFOB;

	private Image MJKBJGEFNAM;

	private GFToggle ALLNLEHBKFJ;

	private ScrollListChild CPOMAKOPLPC;

	private Button OPMOAKDGFOG;

	private RectTransform AMDDKFDFNOM;

	private RectTransform DLKGNKNFGEA;

	public ulong PPPBHNNFAHA => FCEOCBGDFOB?.IHCHOJFOAAJ ?? 0;

	private int EPIDFEDLMOK(OIJFLKHENML DMLAAAJAFLL)
	{
		int num = 0;
		foreach (DLCGAOGPOJO item in KOJCBFMCIKO.OBLGEOHHOLJ(DMLAAAJAFLL))
		{
			NPKBCGIDHLG nPKBCGIDHLG = FNHIHBAEIIH(num);
			nPKBCGIDHLG.PKBKGFGNFBL(item, IOACOOONPAD: true);
			nPKBCGIDHLG.AGHHMENBCAK(IDJOLHPECMD: true);
			num++;
		}
		for (int i = num; i < EFOKPIBMICG.Count; i++)
		{
			EFOKPIBMICG.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		return num;
	}

	public void OICDCJADKJD(bool NMBFAHLNFFF)
	{
		DLKGNKNFGEA.EJIOKCJNFOL(NMBFAHLNFFF);
	}

	private void EBCLGPIMHBE()
	{
		List<HOOKCBGHHLC> list = FCEOCBGDFOB.CEPNDKMJNJP;
		if (list == null || list.Count == 0)
		{
			LMBODMOCEDC.gameObject.SetActive(value: false);
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			string text = FCEOCBGDFOB.AGIJELEGHFM(list.get_Item(i).IHCHOJFOAAJ);
			LDGNEFCFDJA.text = text;
			LDGNEFCFDJA.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, DDEBMOENKHH);
		}
	}

	public void CJABAOAJLLK(CCLIEPEBJPB ADKMDKHKCKD)
	{
		ALLNLEHBKFJ.interactable = true;
		FCEOCBGDFOB = ADKMDKHKCKD;
		LKAEOCGFGIO = 0u;
		long iHCHOJFOAAJ = ADKMDKHKCKD.KOPEKKOAHAD;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(iHCHOJFOAAJ);
		if (eOICOPLMKAL != null)
		{
			LKAEOCGFGIO = eOICOPLMKAL.OMPKIALFHKL;
		}
		LODICAPCLAN();
		LPNGMIDHEED();
		OLDDPPFABDO();
		EBEKANKLNIF();
		EBCLGPIMHBE();
		JCOGEKICAIO();
		LAPJKEEMGFK();
		PCNFJEDFGCK();
	}

	private void LAPJKEEMGFK()
	{
		bool flag = LKAEOCGFGIO != 0;
		JINKPLLAPPI.KJKHOEOBEPE(flag);
		if (flag && LKAEOCGFGIO != 0)
		{
			string text = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LKAEOCGFGIO).LOFOELMBDBM.EFBNCCHMFCE;
			HMMMFNNICAM.text = text + LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620018L).NHIJNFCHPLL.EFBNCCHMFCE;
			APCFNMEIDEM.PLDEMHHKIGI(MCMNHPFGOGE, "Avatar", LKAEOCGFGIO);
		}
	}

	[CompilerGenerated]
	private void JBECJLAOMMD(int ONIFPOFFDEJ)
	{
		ALLNLEHBKFJ.interactable = true;
		ALLNLEHBKFJ.SetIsOnWithoutNotify(FCEOCBGDFOB.OCPCPAPOHFG);
		ALLNLEHBKFJ.NNOOAIPJDMF(FCEOCBGDFOB.OCPCPAPOHFG);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(FCEOCBGDFOB.OCPCPAPOHFG ? 102272 : 102273));
	}

	private void OBHOFNLKMHF(bool PLDNADKNAIA)
	{
		ALLNLEHBKFJ.interactable = false;
		Singleton<KOBBPNOHLFJ>.Instance.NAGGGFLLAGE(FCEOCBGDFOB.IHCHOJFOAAJ, (int ONIFPOFFDEJ) =>
		{
			ALLNLEHBKFJ.interactable = true;
			ALLNLEHBKFJ.SetIsOnWithoutNotify(FCEOCBGDFOB.OCPCPAPOHFG);
			ALLNLEHBKFJ.NNOOAIPJDMF(FCEOCBGDFOB.OCPCPAPOHFG);
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(FCEOCBGDFOB.OCPCPAPOHFG ? 102272 : 102273));
		});
	}

	private void LPNGMIDHEED()
	{
		RectTransform eJHMHMBCEAO = EJHMHMBCEAO;
		RepeatedField<uint> repeatedField = FCEOCBGDFOB.HONDMKDLIFG;
		for (int i = 0; i < eJHMHMBCEAO.childCount; i++)
		{
			eJHMHMBCEAO.GetChild(i).gameObject.SetActive(i < repeatedField.Count);
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			Image component = eJHMHMBCEAO.GetChild(j).Find("Img_QualityColor").GetComponent<Image>();
			PACDLCIAFCK pACDLCIAFCK = FCEOCBGDFOB.JLMDPNLJOCM(j);
			if (pACDLCIAFCK != null)
			{
				component.gameObject.SetActive(value: true);
				component.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL, component.color.a);
			}
			else
			{
				component.gameObject.SetActive(value: false);
				component.color = KCJLABDOOFG;
			}
		}
	}

	private void LODICAPCLAN()
	{
		IONCBGHACCM.text = FCEOCBGDFOB.MOLMKCBPIAH;
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(FCEOCBGDFOB.NLCEOGLCJCH);
		IBMCDPLCBCK.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		OLPDEDJAEGN.text = FCEOCBGDFOB.MDBLJLPALOK.LOFOELMBDBM.EFBNCCHMFCE;
		GGPKEKDNCAC.sprite = APCFNMEIDEM.LHBOAKNAHIG(FCEOCBGDFOB.JKBFIAPPDKF.NOAHFPNCGBI);
		if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LKAEOCGFGIO) != null)
		{
			APCFNMEIDEM.PLDEMHHKIGI(GEKBKEPGGNE, "Avatar", LKAEOCGFGIO);
		}
		EGHJDKKPFKN.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)FCEOCBGDFOB.IILPPJKCLIO, EGHJDKKPFKN.color.a);
		PMMCAJKFADB.text = KOMCKEPGAAF.MJIJPLDACEL(FCEOCBGDFOB.CBLHHMLLKCE);
		uint num = FCEOCBGDFOB.ABNCCEFKMDP;
		uint eCPEOJKNEBC = FCEOCBGDFOB.IJFOLBMLCGD;
		ICONEDLJMMO.gameObject.SetActive(num != 0);
		ALLNLEHBKFJ.SetIsOnWithoutNotify(FCEOCBGDFOB.OCPCPAPOHFG);
		ALLNLEHBKFJ.NNOOAIPJDMF(FCEOCBGDFOB.OCPCPAPOHFG);
		KOHOOBALENF.ANHHACKHMLD(MJKBJGEFNAM, num, eCPEOJKNEBC, true);
		KOHOOBALENF.FJNDJDPCFMI(ICONEDLJMMO, (num == 0) ? 1u : num, eCPEOJKNEBC, true);
	}

	private void OLDDPPFABDO()
	{
		List<BIBLGKCOPFG> list = new List<BIBLGKCOPFG>();
		List<DOJMNCEFIOO> list2 = HOMJKCMHFCE.PJINIDGHPHA();
		for (int i = 0; i < list2.Count; i++)
		{
			DOJMNCEFIOO dOJMNCEFIOO = list2.get_Item(i);
			int num = FCEOCBGDFOB.MNFGFOGAECP(dOJMNCEFIOO.MGAHHAMNLIM, GFFCHNPBJLJ: false);
			if (num > 0)
			{
				BIBLGKCOPFG bIBLGKCOPFG = new BIBLGKCOPFG();
				bIBLGKCOPFG.BMCAEFMBOKO = dOJMNCEFIOO;
				bIBLGKCOPFG.IMBDBDFDNLH = num;
				list.Add(bIBLGKCOPFG);
			}
		}
		list.Sort((BIBLGKCOPFG a, BIBLGKCOPFG b) => a.BMCAEFMBOKO.CJNEODFGAGP.CompareTo(b.BMCAEFMBOKO.CJNEODFGAGP));
		Transform transform = ANCPOHBFBDM.transform;
		transform.gameObject.SetActive(value: false);
		transform.gameObject.SetActive(value: true);
		ANCPOHBFBDM.PNIJEOPHBEE();
		for (int num2 = 1; num2 <= 5; num2++)
		{
			Transform transform2 = ANCPOHBFBDM.JBJILGPFMHJ();
			HDPPIIOOJIA hDPPIIOOJIA = new HDPPIIOOJIA(transform2);
			transform2.localScale = Vector3.one;
			int num3 = num2 - 1;
			if (num3 < list.Count)
			{
				hDPPIIOOJIA.PKBKGFGNFBL(list.get_Item(num3).BMCAEFMBOKO, list.get_Item(num3).IMBDBDFDNLH);
			}
			else
			{
				hDPPIIOOJIA.ACICCCDGLIF(HAGLNLAFGNA: true);
			}
		}
	}

	private void PCNFJEDFGCK()
	{
		if (!string.IsNullOrEmpty(FCEOCBGDFOB.HLBEMDFFEFE.OANPEGLCBNJ))
		{
			int num = EPIDFEDLMOK(FCEOCBGDFOB.HLBEMDFFEFE);
			CPOMAKOPLPC.KJKHOEOBEPE(num > 0);
		}
		else
		{
			CPOMAKOPLPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private NPKBCGIDHLG FNHIHBAEIIH(int JFDBEBMJNEE)
	{
		NPKBCGIDHLG nPKBCGIDHLG;
		if (JFDBEBMJNEE < EFOKPIBMICG.Count)
		{
			nPKBCGIDHLG = EFOKPIBMICG.get_Item(JFDBEBMJNEE);
		}
		else
		{
			nPKBCGIDHLG = new NPKBCGIDHLG(CPOMAKOPLPC.JBJILGPFMHJ());
			EFOKPIBMICG.Add(nPKBCGIDHLG);
		}
		return nPKBCGIDHLG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OPNLAMDIHEB(GameObject ILBHDFODPJI)
	{
		KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
		{
			EICKOKPLAJM = FCEOCBGDFOB.IHCHOJFOAAJ,
			EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.Repository
		});
	}

	private void EBEKANKLNIF()
	{
		HOOKCBGHHLC hOOKCBGHHLC = FCEOCBGDFOB.AMOOGBFOCCJ;
		if (hOOKCBGHHLC != null)
		{
			AOPPDCMFEND.text = hOOKCBGHHLC.LOFOELMBDBM.EFBNCCHMFCE + KOMCKEPGAAF.MJIJPLDACEL(hOOKCBGHHLC.CBLHHMLLKCE);
			string text = FCEOCBGDFOB.AGIJELEGHFM(hOOKCBGHHLC.IHCHOJFOAAJ);
			LDIPINHFHJD.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, DDEBMOENKHH);
			LDIPINHFHJD.text = text;
		}
		LHMJLIPKBEO.text = FCEOCBGDFOB.JKBFIAPPDKF.CBKAMNBKFLA.EFBNCCHMFCE;
	}

	public FAFFFPDIDJC(Transform IIHMKDNGOAA, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DDEBMOENKHH = EPCAPMFKLCA;
		ALLNLEHBKFJ.onValueChanged.AddListener(OBHOFNLKMHF);
		MHCKECCEIAH.DCCGIKDBLPO(OPMOAKDGFOG).onClick = OPNLAMDIHEB;
		GFPSHintContainer gFPSHintContainer = EBPOFLJGDIC.LLFILOPOEAI(PPMBNIEFEDN.Repository_Describe);
		if (gFPSHintContainer != null)
		{
			UIElementSwitch.IIPEHNHLNBH(OPMOAKDGFOG.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation, gFPSHintContainer.gameObject);
			EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, gFPSHintContainer.transform);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IONCBGHACCM = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponName");
		IBMCDPLCBCK = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponType");
		OLPDEDJAEGN = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_BulletType");
		EGHJDKKPFKN = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_Rank");
		GEKBKEPGGNE = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_ImprintIcon");
		GGPKEKDNCAC = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_WeaponIcon");
		PMMCAJKFADB = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponLevel");
		ICONEDLJMMO = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_WeaponBreakNum");
		ANCPOHBFBDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("Trans_WeaponAttribute");
		LMBODMOCEDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_WeaponSpecial");
		JACCJIALJHO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_ImprintInfo");
		IKGNLPPEGIH = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_ImprintGunName");
		OEFMBOLMBJE = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("Text_ImprintGunDes");
		AOPPDCMFEND = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponSkillNameAndLevel");
		LDIPINHFHJD = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("Text_WeaponSkillDes");
		LDGNEFCFDJA = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("Text_WeaponSpecialDes");
		LHMJLIPKBEO = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_WeaponInfoDes");
		JINKPLLAPPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_GunEquiped");
		HMMMFNNICAM = EBPOFLJGDIC.GMBACJEEACH<Text>("Text_GunEquiped");
		MCMNHPFGOGE = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_GunEquiped");
		EJHMHMBCEAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_WeaponPartActive");
		HAJMMCNIHAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_ImprintActive");
		MGHLGKOKJHM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("Trans_ImprintDisActive");
		AHEPOBCLFOB = EBPOFLJGDIC.GMBACJEEACH<UIGray>("UIGray_ImprintIcon");
		MJKBJGEFNAM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Break");
		ALLNLEHBKFJ = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Lock");
		CPOMAKOPLPC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_AccessTip");
		OPMOAKDGFOG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_WeaponDetail");
		AMDDKFDFNOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponDetail");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
	}

	public void MHEEICBDOEE()
	{
		ALLNLEHBKFJ.onValueChanged.RemoveListener(OBHOFNLKMHF);
		MHCKECCEIAH.DCCGIKDBLPO(OPMOAKDGFOG).onClick = null;
		EBPOFLJGDIC.BOMPAAMLPKN();
		UIElementSwitch.GDGBBEMKABF(OPMOAKDGFOG.gameObject, JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
	}

	public void CLOEDBOGBNO(bool IDJOLHPECMD)
	{
		AMDDKFDFNOM.EJIOKCJNFOL(IDJOLHPECMD);
	}

	private void JCOGEKICAIO()
	{
		bool flag = FCEOCBGDFOB.NOLGKKHIFOJ.OCGNCPMIPCM != 0 && FCEOCBGDFOB.FFHKAFDGNAD != null;
		JACCJIALJHO.KJKHOEOBEPE(flag);
		AHEPOBCLFOB.KJKHOEOBEPE(flag);
		if (flag)
		{
			bool flag2 = FCEOCBGDFOB.MAGOEIHHBBM(LKAEOCGFGIO);
			MGHLGKOKJHM.KJKHOEOBEPE(!flag2);
			HAJMMCNIHAI.KJKHOEOBEPE(flag2);
			AHEPOBCLFOB.HANLDOKMLNO(!flag2);
			AHEPOBCLFOB.GetComponent<Animator>()?.SetBool(ELIOHCMPBOF, flag2);
			GEKBKEPGGNE.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", FCEOCBGDFOB.FFHKAFDGNAD.EIKDDGKKAMG);
			IKGNLPPEGIH.text = FCEOCBGDFOB.FFHKAFDGNAD.LOFOELMBDBM.EFBNCCHMFCE;
			GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(FCEOCBGDFOB.NOLGKKHIFOJ.OCGNCPMIPCM);
			OEFMBOLMBJE.text = FCEOCBGDFOB.AGIJELEGHFM(dataById.IHCHOJFOAAJ);
			OEFMBOLMBJE.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, DDEBMOENKHH);
		}
	}
}
