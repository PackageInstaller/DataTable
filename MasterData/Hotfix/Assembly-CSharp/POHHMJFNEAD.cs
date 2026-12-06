using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POHHMJFNEAD
{
	[CompilerGenerated]
	private sealed class KOBAEKMLBEE
	{
		public Action<int> clickGunCallback;

		public int index;

		internal void DBPOAMFNPPD(GameObject go)
		{
			clickGunCallback?.Invoke(index);
		}

		public KOBAEKMLBEE()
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
	private sealed class OKFBOBIJCHE
	{
		public HCICDJBBHHP.KIKEHDNOIMJ type;

		public JKJMBBELLHG assistant;

		public POHHMJFNEAD _003C_003E4__this;

		public OKFBOBIJCHE()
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

		internal void MAGIENLNOLH(GameObject go)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(211000u, assistant);
		}

		internal void OIDPFNMAOMF(GameObject go)
		{
			if (type == HCICDJBBHHP.KIKEHDNOIMJ.Formation)
			{
				EOICOPLMKAL eOICOPLMKAL = EOICOPLMKAL.LKGMMCOEACJ(assistant.GPNEDNDNELJ);
				if (eOICOPLMKAL != null)
				{
					eOICOPLMKAL.DHANAGEHHOM.BOFNDDFNGMD = assistant.BOFNDDFNGMD;
					Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(eOICOPLMKAL);
				}
			}
			else if (type == HCICDJBBHHP.KIKEHDNOIMJ.Self)
			{
				EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.LHCFNNNLDEH((int)assistant.GPNEDNDNELJ, assistant.BOFNDDFNGMD);
				eOICOPLMKAL2.DHANAGEHHOM.BOFNDDFNGMD = assistant.BOFNDDFNGMD;
				Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(eOICOPLMKAL2);
			}
			else
			{
				int iHGGHEGNJIJ = (int)((type <= HCICDJBBHHP.KIKEHDNOIMJ.Guild) ? _003C_003E4__this.NLCEOGLCJCH : HCICDJBBHHP.KIKEHDNOIMJ.None);
				IGHDDMDBAMI.ABHOEMAOEBL(_003C_003E4__this.FMMHLGLPKKM, assistant.GPNEDNDNELJ, iHGGHEGNJIJ, assistant.BOFNDDFNGMD);
			}
		}
	}

	[CompilerGenerated]
	private sealed class IKKGPIFLFIG
	{
		public Action callback;

		internal void KLOENGODICM(GameObject go)
		{
			callback?.Invoke();
		}

		public IKKGPIFLFIG()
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

	public ulong FMMHLGLPKKM;

	public JKJMBBELLHG PEBACIPDIIG;

	private HCICDJBBHHP.KIKEHDNOIMJ NLCEOGLCJCH;

	protected bool PKKGJHPIIIO;

	protected Transform NNDCDKIEFPP;

	protected Transform AFPGKIHLHCP;

	protected Image EAMHKBFDKIH;

	protected PIIEKBFAJFM IIFCEMADJMA;

	protected PJNPACGBAKN KFDJPHDMNGH;

	private HEGCPBKNPCI NPCCBAOBGJA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private ScrollListChild HECHEGEIDBF;

	private GFButton BHMBNPHKLKN;

	private Animator EOBHELMIIEL;

	private RectTransform BLDJJFDKDJN;

	private RectTransform KCLJHJBGHGG;

	private Text DFGCHKDCEAA;

	private CanvasGroup LGLDDGCDNBO;

	private RectTransform MDLCLCJIFBF;

	private Image EPFKLOFNJFK;

	private Text FLAAPODHBKP;

	private RectTransform LNPBCLBBDPO;

	public POHHMJFNEAD(Transform IIHMKDNGOAA, bool FMEFGIEMOLH = false)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PKKGJHPIIIO = FMEFGIEMOLH;
	}

	public void MHEEICBDOEE()
	{
		if (!PKKGJHPIIIO)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
		if (EAMHKBFDKIH != null)
		{
			HNPDKPBBNJF.BGEOHDGJPOC(EAMHKBFDKIH.gameObject);
			EAMHKBFDKIH = null;
		}
		if (IIFCEMADJMA != null)
		{
			IIFCEMADJMA.MHEEICBDOEE();
			IIFCEMADJMA = null;
		}
		if (KFDJPHDMNGH != null)
		{
			KFDJPHDMNGH.MHEEICBDOEE();
			KFDJPHDMNGH = null;
		}
	}

	public void FCFAEDFKFJE(List<uint> GGGCJPKJLAH, List<uint> MBPOFHOECNE = null)
	{
		if (GGGCJPKJLAH == null)
		{
			return;
		}
		bool flag = false;
		int num = -1;
		for (int i = 0; i < GGGCJPKJLAH.Count; i++)
		{
			if (Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(PEBACIPDIIG.GPNEDNDNELJ) == Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(GGGCJPKJLAH.get_Item(i)) && (MBPOFHOECNE == null || PEBACIPDIIG.BOFNDDFNGMD == MBPOFHOECNE.get_Item(i)))
			{
				flag = true;
				num = i;
			}
		}
		KCLJHJBGHGG.gameObject.BOCNBCKMHOI(flag);
		if (flag)
		{
			DFGCHKDCEAA.text = (num + 1).ToString();
		}
		EBPOFLJGDIC.PKIGGPEMOPA(BHMBNPHKLKN.transform, flag ? 710079 : 270100);
	}

	public void GEIKCBLOHBK()
	{
		bool flag = IGHDDMDBAMI.OFFDEEJPOFD != null && IGHDDMDBAMI.OFFDEEJPOFD.FMMHLGLPKKM == FMMHLGLPKKM && IGHDDMDBAMI.OFFDEEJPOFD.GPNEDNDNELJ == PEBACIPDIIG.GPNEDNDNELJ && IGHDDMDBAMI.OFFDEEJPOFD.BOFNDDFNGMD == PEBACIPDIIG.BOFNDDFNGMD;
		HHHDLJNKFDF(!flag);
		EOBHELMIIEL.SetTrigger(flag ? "Disabled" : "Normal");
		bool jMIBAFKJDJF = IGHDDMDBAMI.BBJIAFDMCAF != null && IGHDDMDBAMI.BBJIAFDMCAF.FMMHLGLPKKM == FMMHLGLPKKM && IGHDDMDBAMI.BBJIAFDMCAF.GPNEDNDNELJ == PEBACIPDIIG.GPNEDNDNELJ && IGHDDMDBAMI.BBJIAFDMCAF.BOFNDDFNGMD == PEBACIPDIIG.BOFNDDFNGMD;
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
	}

	public void CNOJEBGJKCK(JKJMBBELLHG GMNGLOIHKNN, HCICDJBBHHP.KIKEHDNOIMJ PAPJDGEPNMB = HCICDJBBHHP.KIKEHDNOIMJ.Friend, bool LKHOLJHPPPP = true, bool CLDMLEDHDHN = true, bool GDNLJDOPGGH = false)
	{
		OKFBOBIJCHE CS_0024_003C_003E8__locals37 = new OKFBOBIJCHE();
		CS_0024_003C_003E8__locals37.type = PAPJDGEPNMB;
		CS_0024_003C_003E8__locals37.assistant = GMNGLOIHKNN;
		CS_0024_003C_003E8__locals37._003C_003E4__this = this;
		FMMHLGLPKKM = CS_0024_003C_003E8__locals37.assistant.FMMHLGLPKKM;
		PEBACIPDIIG = CS_0024_003C_003E8__locals37.assistant;
		NLCEOGLCJCH = CS_0024_003C_003E8__locals37.type;
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals37.assistant.LNFLJEKNLOI.GOPBIHCCKAD.MOLMKCBPIAH.EFBNCCHMFCE;
		ALECGJNLLNK.text = CS_0024_003C_003E8__locals37.assistant.EIBILALLMAF.ToString();
		if (NNDCDKIEFPP == null)
		{
			NNDCDKIEFPP = HECHEGEIDBF.GHHMGPGKEBD();
		}
		GFButton component = NNDCDKIEFPP.GetComponent<GFButton>();
		if (component != null)
		{
			Navigation navigation = component.navigation;
			navigation.mode = Navigation.Mode.None;
			component.navigation = navigation;
		}
		LuaBindingNew component2 = NNDCDKIEFPP.GetComponent<LuaBindingNew>();
		component2.GMBACJEEACH<Image>("mImg_Avatar").sprite = APCFNMEIDEM.NNFENNMHJME(GLMELCHINHI: CLDMLEDHDHN ? CS_0024_003C_003E8__locals37.assistant.LNFLJEKNLOI.BOHJCMEPBHO : CS_0024_003C_003E8__locals37.assistant.LNFLJEKNLOI.KHPNDKKKENF.LOOJIMMPAKK, GFHNAHCPKBN: "Avatar", BDBCBOEDDIL: "Head", GLMHFKJLMDP: CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ);
		Image image = component2.GMBACJEEACH<Image>("mImg_Duty");
		if (EAMHKBFDKIH == null)
		{
			EAMHKBFDKIH = UnityEngine.Object.Instantiate(image, image.transform.parent);
		}
		EAMHKBFDKIH.KJKHOEOBEPE(CS_0024_003C_003E8__locals37.type == HCICDJBBHHP.KIKEHDNOIMJ.Guild);
		ScrollListChild scrollListChild = component2.GMBACJEEACH<ScrollListChild>("mScrollListChild_DormLoveVow");
		scrollListChild.KJKHOEOBEPE(GDNLJDOPGGH);
		if ((scrollListChild != null) & GDNLJDOPGGH)
		{
			if (NPCCBAOBGJA == null)
			{
				NPCCBAOBGJA = new HEGCPBKNPCI(scrollListChild.GHHMGPGKEBD());
			}
			EOICOPLMKAL hFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ);
			NPCCBAOBGJA.PKBKGFGNFBL(hFFBNOLPGEK);
		}
		if (CS_0024_003C_003E8__locals37.type == HCICDJBBHHP.KIKEHDNOIMJ.Guild)
		{
			bool jMIBAFKJDJF = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM(CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ);
			bool jLDANEKNAAH = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN(CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ);
			image.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
			image.sprite = APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.OECDAMLJNEK);
			EAMHKBFDKIH.KJKHOEOBEPE(jLDANEKNAAH);
			EAMHKBFDKIH.sprite = APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.KIHAALJLGCI);
		}
		else
		{
			image.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		RectTransform rectTransform = component2.GMBACJEEACH<RectTransform>("mTran_Element");
		if (LKHOLJHPPPP)
		{
			if (IIFCEMADJMA == null)
			{
				UICommonContainer component3 = rectTransform.GetComponent<UICommonContainer>();
				IIFCEMADJMA = new PIIEKBFAJFM(component3.HFMJBAMEBMN().transform);
			}
			IIFCEMADJMA.PKBKGFGNFBL(CS_0024_003C_003E8__locals37.assistant.BGNGHDPGLFL);
		}
		rectTransform.KJKHOEOBEPE(LKHOLJHPPPP);
		component2.GMBACJEEACH<Text>("mText_Level").text = $"Lv.{CS_0024_003C_003E8__locals37.assistant.CBLHHMLLKCE}";
		component2.GMBACJEEACH<Image>("mImg_Color").color = HOMJKCMHFCE.BNKHNBLJLLJ(CS_0024_003C_003E8__locals37.assistant.IILPPJKCLIO);
		if (CS_0024_003C_003E8__locals37.assistant.BOFNDDFNGMD != 0)
		{
			component2.GMBACJEEACH<Transform>("mTrans_RightIcon").gameObject.SetActive(value: true);
			component2.GMBACJEEACH<Transform>("mTrans_GrpFormation").gameObject.SetActive(value: true);
			component2.GMBACJEEACH<Text>("mText_Formation").text = CS_0024_003C_003E8__locals37.assistant.BOFNDDFNGMD.ToString();
		}
		else
		{
			component2.GMBACJEEACH<Transform>("mTrans_RightIcon").gameObject.SetActive(value: false);
			component2.GMBACJEEACH<Transform>("mTrans_GrpFormation").gameObject.SetActive(value: false);
		}
		ScrollListChild component4 = NNDCDKIEFPP.Find("GrpPlayerInfo/GrpLeftIcon/Trans_Stage").GetComponent<ScrollListChild>();
		if (AFPGKIHLHCP == null)
		{
			AFPGKIHLHCP = component4.GHHMGPGKEBD();
		}
		Text component5 = AFPGKIHLHCP.Find("Text_Num").GetComponent<Text>();
		Transform transform = AFPGKIHLHCP.Find("Lv_None");
		component5.text = CS_0024_003C_003E8__locals37.assistant.GEHDGIPELJC.ToString();
		component5.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals37.assistant.GEHDGIPELJC != 0);
		transform.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals37.assistant.GEHDGIPELJC == 0);
		component4.gameObject.KLCJCELOAKB(!GDNLJDOPGGH);
		MHCKECCEIAH.DCCGIKDBLPO(NNDCDKIEFPP.GetComponent<GFButton>()).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals37.type == HCICDJBBHHP.KIKEHDNOIMJ.Formation)
			{
				EOICOPLMKAL eOICOPLMKAL = EOICOPLMKAL.LKGMMCOEACJ(CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ);
				if (eOICOPLMKAL != null)
				{
					eOICOPLMKAL.DHANAGEHHOM.BOFNDDFNGMD = CS_0024_003C_003E8__locals37.assistant.BOFNDDFNGMD;
					Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(eOICOPLMKAL);
				}
			}
			else if (CS_0024_003C_003E8__locals37.type == HCICDJBBHHP.KIKEHDNOIMJ.Self)
			{
				EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.LHCFNNNLDEH((int)CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ, CS_0024_003C_003E8__locals37.assistant.BOFNDDFNGMD);
				eOICOPLMKAL2.DHANAGEHHOM.BOFNDDFNGMD = CS_0024_003C_003E8__locals37.assistant.BOFNDDFNGMD;
				Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(eOICOPLMKAL2);
			}
			else
			{
				int iHGGHEGNJIJ = (int)((CS_0024_003C_003E8__locals37.type <= HCICDJBBHHP.KIKEHDNOIMJ.Guild) ? CS_0024_003C_003E8__locals37._003C_003E4__this.NLCEOGLCJCH : HCICDJBBHHP.KIKEHDNOIMJ.None);
				IGHDDMDBAMI.ABHOEMAOEBL(CS_0024_003C_003E8__locals37._003C_003E4__this.FMMHLGLPKKM, CS_0024_003C_003E8__locals37.assistant.GPNEDNDNELJ, iHGGHEGNJIJ, CS_0024_003C_003E8__locals37.assistant.BOFNDDFNGMD);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(211000u, CS_0024_003C_003E8__locals37.assistant);
		};
		GEIKCBLOHBK();
	}

	public void ONCOFKDIFLG(uint LLJFBGEOGHE)
	{
		LGLDDGCDNBO.enabled = PEBACIPDIIG.GPNEDNDNELJ != LLJFBGEOGHE;
	}

	public void OJLDJKKCFLB(Action JJKNCOLEFOO)
	{
		IKKGPIFLFIG CS_0024_003C_003E8__locals2 = new IKKGPIFLFIG();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		};
	}

	public void LICJBMBNCIP(bool JNFINIOCLBP)
	{
		LNPBCLBBDPO.KJKHOEOBEPE(JNFINIOCLBP);
	}

	public ScrollListChild DMFDOLCFEKG()
	{
		return HECHEGEIDBF;
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void BEICJPMPHEF()
	{
		Text aLECGJNLLNK = ALECGJNLLNK;
		if ((object)aLECGJNLLNK != null)
		{
			aLECGJNLLNK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		NNDCDKIEFPP.Find("GrpPlayerInfo/GrpLevel").KJKHOEOBEPE(JLDANEKNAAH: false);
		NNDCDKIEFPP.GetComponent<GFButton>().enabled = false;
	}

	public void ELKDAMFGNAN(uint LLJFBGEOGHE)
	{
		BLDJJFDKDJN.gameObject.JMHGAPHAOEO(PEBACIPDIIG.GPNEDNDNELJ == LLJFBGEOGHE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PPFLFFGMGJO(bool ECACABAAFDJ)
	{
		KFDJPHDMNGH?.PPFLFFGMGJO(ECACABAAFDJ);
	}

	public void HHHDLJNKFDF(bool CFACBHFGIJJ)
	{
		BHMBNPHKLKN.interactable = CFACBHFGIJJ;
	}

	protected virtual void KPGDDECJGOJ(uint GLMHFKJLMDP, uint GLMELCHINHI)
	{
		if (KFDJPHDMNGH == null)
		{
			if (NNDCDKIEFPP == null)
			{
				NNDCDKIEFPP = HECHEGEIDBF.GHHMGPGKEBD();
			}
			KFDJPHDMNGH = new PJNPACGBAKN(NNDCDKIEFPP);
			KFDJPHDMNGH.HCMAJEHCEGB(ECACABAAFDJ: false);
		}
		NNDCDKIEFPP.GetComponent<GFButton>().enabled = false;
		LuaBindingNew component = NNDCDKIEFPP.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Image>("mImg_Avatar").sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Head", GLMHFKJLMDP, GLMELCHINHI);
		component.GMBACJEEACH<Text>("mText_Level").KJKHOEOBEPE(JLDANEKNAAH: false);
		Image image = component.GMBACJEEACH<Image>("mImg_Color");
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
		image.color = HOMJKCMHFCE.BNKHNBLJLLJ(pCODPEIDJAH.LLHOLOLDGHL);
	}

	public void BGDEGEFKNLC(uint LLHOLOLDGHL, float FHGMHBJEOJN, Color COKFNHJEHNC)
	{
		MDLCLCJIFBF.KJKHOEOBEPE(JLDANEKNAAH: true);
		FLAAPODHBKP.text = $"{LLHOLOLDGHL:00}";
		EPFKLOFNJFK.color = new Color(EPFKLOFNJFK.color.r, EPFKLOFNJFK.color.g, EPFKLOFNJFK.color.b, FHGMHBJEOJN);
		FLAAPODHBKP.color = COKFNHJEHNC;
	}

	public Text OOIPGLBONGN()
	{
		return DCLHIBHKHKB;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HECHEGEIDBF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Avatar");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		DFGCHKDCEAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpSelNum");
		LGLDDGCDNBO = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas_ImgSel");
		MDLCLCJIFBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLv");
		EPFKLOFNJFK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GrpLvBg");
		FLAAPODHBKP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpLv");
		LNPBCLBBDPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Support");
	}

	public void FOJAFJINCEN(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			EBPOFLJGDIC.LOBPLAJMABN(IIOABMACGMK);
		}
		else
		{
			EBPOFLJGDIC.IJHDOHIDJAF(IIOABMACGMK);
		}
	}

	public void FNOENKPNKHI(uint GLMHFKJLMDP, int JFDBEBMJNEE, Action<int> BFDEHEPGJFC)
	{
		KOBAEKMLBEE CS_0024_003C_003E8__locals4 = new KOBAEKMLBEE();
		CS_0024_003C_003E8__locals4.clickGunCallback = BFDEHEPGJFC;
		CS_0024_003C_003E8__locals4.index = JFDBEBMJNEE;
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
		DCLHIBHKHKB.text = pCODPEIDJAH.MOLMKCBPIAH.EFBNCCHMFCE;
		Text aLECGJNLLNK = ALECGJNLLNK;
		if ((object)aLECGJNLLNK != null)
		{
			aLECGJNLLNK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KPGDDECJGOJ(GLMHFKJLMDP, 0u);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = (GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.clickGunCallback?.Invoke(CS_0024_003C_003E8__locals4.index);
		};
	}

	public void LFFDGKJDOLF(bool ECACABAAFDJ)
	{
		KFDJPHDMNGH?.LFFDGKJDOLF(ECACABAAFDJ);
	}

	public void LFNCHMAJOPH(ulong CFPDINLKEEA)
	{
		ALECGJNLLNK.text = CFPDINLKEEA.ToString();
	}
}
