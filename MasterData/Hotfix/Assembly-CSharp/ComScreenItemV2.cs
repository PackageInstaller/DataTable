using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Message;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ComScreenItemV2 : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct EEIJLDAFADE
	{
		public ComScreenItemV2 _003C_003E4__this;

		public string filterName;
	}

	[CompilerGenerated]
	private sealed class PMFJEJPNNHL
	{
		public HIDInputBindMainPage mainPage;

		public ComScreenItemV2 _003C_003E4__this;

		public PMFJEJPNNHL()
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

		internal void ENEHFBGANIG()
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (mainPage != null && _003C_003E4__this.JJGLLFPJOEI != null && _003C_003E4__this.JJGLLFPJOEI.RootPage != null)
			{
				mainPage.PDBJPKHGLPH();
				mainPage.NPNHEOBJNNI(ENEHFBGANIG);
			}
		}

		internal void EFEBFLBPEJO()
		{
			if (!(mainPage != null) || !(_003C_003E4__this.JJGLLFPJOEI != null) || !(_003C_003E4__this.JJGLLFPJOEI.RootPage != null))
			{
				return;
			}
			mainPage.PDBJPKHGLPH();
			mainPage.NPNHEOBJNNI(() =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (mainPage != null && _003C_003E4__this.JJGLLFPJOEI != null && _003C_003E4__this.JJGLLFPJOEI.RootPage != null)
				{
					mainPage.PDBJPKHGLPH();
					mainPage.NPNHEOBJNNI(ENEHFBGANIG);
				}
			});
			_003C_003E4__this.MCBKJLEFMCM(DOPNDNCHIAB: false);
		}
	}

	protected LuaBindingNew CHGDHFKLIFB;

	private bool DIFLKEEEGLH;

	protected KOOODOBOGBA.OFPKOLFGBEM HFAKLOGEFPC = KOOODOBOGBA.OFPKOLFGBEM.Default;

	public bool IsWhite;

	public bool IsMultipleChoice;

	public NNGNPFEBGIL ComScreenItemState;

	public int FilterId;

	public int SortId;

	public bool IsReverse;

	public Action OnValueChanged;

	protected GameObject COKELMKPMAO;

	private GameObject BNBHDDCLPAJ;

	private GameObject PFCDBCLPKFC;

	private List<PDHNMMKJDLN> JFNPDPHALJG;

	protected RectTransform HFGHFMJGDEH;

	protected RectTransform HDPPNBLHHMN;

	private ScrollListChild CJKFCLJNFFN;

	private RectTransform ILJJCDPNFBL;

	public List<RectTransform> mTrans_TextList;

	public GFButton mBtn_TypeScreen;

	private SelectRectTransFormPresetGroup BGCAGIFAEMO;

	protected GFButton OCILDFPDHKJ;

	public GFButton mBtn_Close;

	protected HIDInputBindPage JJGLLFPJOEI;

	private HIDInputActionBinding NNGCFGGKDIM;

	private HIDInputActionBinding EHEJLHHHEGP;

	private HIDInputActionBinding INFBAIBIHMC;

	private HIDInputActionBinding PGAKGGHDLNH;

	private HIDInputActionBinding BFGOLICMCNE;

	[CompilerGenerated]
	private readonly object CIAKDELCOCG__BackingField;

	public bool IsDown = true;

	private bool APGEIGOKNOE;

	protected DHOPFLNKHNK CEONKPCCCBO;

	private Action HKAJEIDLCPG;

	private Action OLBINFIMEOH;

	private Action LDPMOJKPAKN;

	private Action MFFINAJFPLM;

	private Action AAADANKMJGH;

	public virtual int NNAFBAPHEBC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected virtual object EJJBANCKJDH
	{
		[CompilerGenerated]
		get
		{
			return CIAKDELCOCG__BackingField;
		}
	}

	public virtual string APPKJGCOPBM => "";

	private void LJOLGHOCGPA()
	{
		if (!NCLIFGJMABN.KMAGMOFBKMM() || !(JJGLLFPJOEI != null) || !(JJGLLFPJOEI.RootPage != null) || !(BNBHDDCLPAJ != null))
		{
			return;
		}
		PMFJEJPNNHL CS_0024_003C_003E8__locals26 = new PMFJEJPNNHL();
		CS_0024_003C_003E8__locals26._003C_003E4__this = this;
		CS_0024_003C_003E8__locals26.mainPage = BNBHDDCLPAJ.GetComponent<HIDInputBindMainPage>();
		CS_0024_003C_003E8__locals26.mainPage.IBNJIPPNIJI(JJGLLFPJOEI.RootPage.UIGroup);
		CS_0024_003C_003E8__locals26.mainPage.gameObject.GGIKAPJFCNL<HIDInputBindPage>();
		CS_0024_003C_003E8__locals26.mainPage.CommonEscSupport = true;
		CS_0024_003C_003E8__locals26.mainPage.GMNOJACAHDO(() =>
		{
			if (CS_0024_003C_003E8__locals26.mainPage != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI.RootPage != null)
			{
				CS_0024_003C_003E8__locals26.mainPage.PDBJPKHGLPH();
				CS_0024_003C_003E8__locals26.mainPage.NPNHEOBJNNI(() =>
				{
					// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
					if (CS_0024_003C_003E8__locals26.mainPage != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI.RootPage != null)
					{
						CS_0024_003C_003E8__locals26.mainPage.PDBJPKHGLPH();
						CS_0024_003C_003E8__locals26.mainPage.NPNHEOBJNNI(CS_0024_003C_003E8__locals26.ENEHFBGANIG);
					}
				});
				CS_0024_003C_003E8__locals26._003C_003E4__this.MCBKJLEFMCM(DOPNDNCHIAB: false);
			}
		}, PPMBNIEFEDN.Common_Filter_Back_1);
		CS_0024_003C_003E8__locals26.mainPage.FOIOAHNMJNP(() =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (CS_0024_003C_003E8__locals26.mainPage != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI != null && CS_0024_003C_003E8__locals26._003C_003E4__this.JJGLLFPJOEI.RootPage != null)
			{
				CS_0024_003C_003E8__locals26.mainPage.PDBJPKHGLPH();
				CS_0024_003C_003E8__locals26.mainPage.NPNHEOBJNNI(CS_0024_003C_003E8__locals26.ENEHFBGANIG);
			}
		});
		CS_0024_003C_003E8__locals26.mainPage.LOBPLAJMABN();
	}

	private void AEBCFKFNIDC()
	{
		if (HDPPNBLHHMN != null)
		{
			HDPPNBLHHMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void GFAECFADMHI(Action EKKHGACDHMG)
	{
		MFFINAJFPLM = EKKHGACDHMG;
	}

	private PDHNMMKJDLN NEGLOCAPCGI()
	{
		GameObject iIHMKDNGOAA = ((HFGHFMJGDEH.childCount > JFNPDPHALJG.Count) ? HFGHFMJGDEH.GetChild(JFNPDPHALJG.Count).gameObject : UnityEngine.Object.Instantiate(PFCDBCLPKFC, HFGHFMJGDEH, worldPositionStays: false));
		PDHNMMKJDLN pDHNMMKJDLN = PFCCDJHECIC(iIHMKDNGOAA);
		pDHNMMKJDLN.BKLNOBHICGJ(JEJKPJJHGJB);
		JFNPDPHALJG.Add(pDHNMMKJDLN);
		return pDHNMMKJDLN;
	}

	public void JGMICFCNNLC(bool MIFDOCHHBBB = false)
	{
		if (MIFDOCHHBBB && JJGLLFPJOEI != null && JJGLLFPJOEI.RootPage != null && BNBHDDCLPAJ != null)
		{
			JJGLLFPJOEI.RootPage.LOBPLAJMABN();
		}
		ADAEDOPGKGA();
	}

	public virtual void MAPDNMHOMOA()
	{
		CEONKPCCCBO?.OCGBNEPLMLC();
	}

	public virtual void KAPHEOOPLNA(int IMBDBDFDNLH)
	{
		string text = CPOOAIBLMKF();
		if (!text.IsNullOrWhitespace())
		{
			GameSettingConfig.SetInt(text, IMBDBDFDNLH);
		}
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(36001u, NBMIHBIHLDD);
	}

	private void DLOFEACKEEJ()
	{
		MGPCJJANMAI();
		if (mBtn_TypeScreen == null)
		{
			mBtn_TypeScreen = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_TypeScreen") as GFButton;
		}
		else
		{
			CHGDHFKLIFB.JOKJKBCBJAG("mBtn_TypeScreen").EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		mBtn_TypeScreen?.onClick.RemoveAllListeners();
		mBtn_TypeScreen?.onClick.AddListener(JOOFGGJHMFM);
		(CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Sort") as GFButton)?.onClick.RemoveAllListeners();
		(CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Sort") as GFButton)?.onClick.AddListener(KHFJBPIMFIN);
		OCILDFPDHKJ = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Ascend") as GFButton;
		OCILDFPDHKJ?.onClick.RemoveAllListeners();
		OCILDFPDHKJ?.onClick.AddListener(FHOBNHJEANN);
		if (mBtn_Close == null)
		{
			mBtn_Close = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Close") as GFButton;
		}
		mBtn_Close?.onClick.RemoveAllListeners();
		mBtn_Close?.onClick.AddListener(ADAEDOPGKGA);
		BGCAGIFAEMO = CHGDHFKLIFB.JOKJKBCBJAG("mSelectRectTransFormPreset_TypeInfo") as SelectRectTransFormPresetGroup;
		DIFLKEEEGLH = true;
	}

	public void KDGHHGAAEKE(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
	{
		HFAKLOGEFPC = EPCAPMFKLCA;
	}

	public void MEPGDMBOEJG(GameObject MMBDMBGACFE, KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		if (null == MMBDMBGACFE)
		{
			MMBDMBGACFE = (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() ?? Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI)).MLLNNPOCEDM;
		}
		COKELMKPMAO = MMBDMBGACFE;
		HFAKLOGEFPC = NCIOMIIICEK;
		MGPCJJANMAI();
	}

	private void HHAHKCHBOLM()
	{
		CHGDHFKLIFB = gameObject.GetComponent<LuaBindingNew>();
		CJKFCLJNFFN = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_ScreenList") as ScrollListChild;
		if (HDPPNBLHHMN == null)
		{
			HDPPNBLHHMN = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_TypeInfo") as RectTransform;
		}
		BNBHDDCLPAJ = UnityEngine.Object.Instantiate(CJKFCLJNFFN.childItem.gameObject, CJKFCLJNFFN.transform);
		LuaBindingNew component = BNBHDDCLPAJ.GetComponent<LuaBindingNew>();
		PFCDBCLPKFC = (component.JOKJKBCBJAG("mScrollListChild_Content") as ScrollListChild).childItem.gameObject;
		HFGHFMJGDEH = component.JOKJKBCBJAG("mTrans_Content") as RectTransform;
		if (ILJJCDPNFBL == null)
		{
			ILJJCDPNFBL = CHGDHFKLIFB.JOKJKBCBJAG("mTrans_Text1") as RectTransform;
		}
		JFNPDPHALJG = new List<PDHNMMKJDLN>();
		mTrans_TextList = new List<RectTransform>();
		if (ILJJCDPNFBL != null)
		{
			int childCount = ILJJCDPNFBL.parent.childCount;
			for (int i = 0; i < childCount; i++)
			{
				mTrans_TextList.Add(ILJJCDPNFBL.parent.GetChild(i) as RectTransform);
			}
			for (int j = childCount; j < NNAFBAPHEBC; j++)
			{
				IJJIAAHFJBK();
			}
		}
	}

	protected void GFMEDFCPMEL(bool MIFDOCHHBBB = false)
	{
		if (!MIFDOCHHBBB)
		{
			GFJLCGMBAOC(!CJKFCLJNFFN.gameObject.activeSelf);
		}
		else
		{
			MCBKJLEFMCM(!CJKFCLJNFFN.gameObject.activeSelf);
		}
	}

	public virtual void HDOBCLLKPOF(bool DOPNDNCHIAB)
	{
		(CHGDHFKLIFB.JOKJKBCBJAG("mBtn_TypeScreen") as GFButton).gameObject.EJIOKCJNFOL(DOPNDNCHIAB);
	}

	public virtual void ADAEDOPGKGA()
	{
		if (IsMultipleChoice)
		{
			MAPDNMHOMOA();
		}
		IJHGKFFMLLP(DOPNDNCHIAB: false);
		FilterId = 0;
		FIJIBCGDPBJ();
		GFJLCGMBAOC(DOPNDNCHIAB: false);
	}

	public virtual void HDEPLPCJLMC()
	{
		if (CEONKPCCCBO != null)
		{
			if (CEONKPCCCBO.MLLNNPOCEDM.activeSelf)
			{
				CEONKPCCCBO.FALCDMCOLAO();
			}
			else
			{
				CEONKPCCCBO.PGGIPMNNIKI();
			}
		}
		else
		{
			AENOHOOAJKC();
			CEONKPCCCBO.PGGIPMNNIKI();
		}
	}

	protected virtual NDLPBGGFIIO.HACJFDKDGEB BCFINHLMNFM()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected virtual NDLPBGGFIIO.HACJFDKDGEB HFCLCJIOFEL()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual void FIJIBCGDPBJ()
	{
		OnValueChanged?.Invoke();
	}

	public virtual void HJGEEPHJFBJ()
	{
	}

	public virtual void OIBPFMIJDFM(CELIGHEOLLK OIAPNLFMIFI)
	{
		(CHGDHFKLIFB.JOKJKBCBJAG("mText_SortName") as Text).text = OIAPNLFMIFI.MOLMKCBPIAH;
	}

	public virtual void AENOHOOAJKC()
	{
		if (CEONKPCCCBO == null)
		{
			CEONKPCCCBO = new DHOPFLNKHNK();
			CEONKPCCCBO.FAGHHFMMNLH(HFAKLOGEFPC);
			CEONKPCCCBO.KJACKGFNAAG(OCJPKFCCKPL);
			CEONKPCCCBO.JAGEDHNFONG(HEFKDEGEPCJ);
			CEONKPCCCBO.KLPPCIPBJEF(HIEAPBKLANK);
			CEONKPCCCBO.MJDAJBNFPFI(HKAJEIDLCPG);
			CEONKPCCCBO.PMCDMBHKPJN(OLBINFIMEOH);
			CEONKPCCCBO.EFBOGIMBKCH(BOGAIOIAONA);
			EAIBEJKLNHH();
			MAPDNMHOMOA();
		}
	}

	public void MJDAJBNFPFI(Action EKKHGACDHMG)
	{
		HKAJEIDLCPG = EKKHGACDHMG;
	}

	protected virtual NDLPBGGFIIO.HACJFDKDGEB PNHNCBGOGIH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual void NHGANGHNBGP()
	{
		JJGLLFPJOEI = CHGDHFKLIFB.gameObject.GGIKAPJFCNL<HIDInputBindPage>();
		JJGLLFPJOEI.ILLIIPANEOH();
		GFButton gFButton = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Sort") as GFButton;
		if (gFButton != null)
		{
			EHEJLHHHEGP = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, HFCLCJIOFEL(), gFButton, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_DropdownPs") as RectTransform);
		}
		if (OCILDFPDHKJ != null)
		{
			INFBAIBIHMC = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, PNHNCBGOGIH(), OCILDFPDHKJ, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_ScreenPs") as RectTransform);
		}
		if (mBtn_TypeScreen != null && !APGEIGOKNOE)
		{
			PGAKGGHDLNH = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, BCFINHLMNFM(), mBtn_TypeScreen, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_TypeScreenPs") as RectTransform);
		}
		if (mBtn_Close != null && !APGEIGOKNOE)
		{
			BFGOLICMCNE = CHGDHFKLIFB.PCADGMCDCHB(JJGLLFPJOEI, HEADPMHMGBM(), mBtn_Close, CHGDHFKLIFB.JOKJKBCBJAG("mTrans_TypeScreenClosePs") as RectTransform);
		}
	}

	protected void KKKNKOEODOO()
	{
		switch (ComScreenItemState)
		{
		case NNGNPFEBGIL.Filter:
			if (!IsMultipleChoice)
			{
				LBBJGGFKIDJ();
				EBGMFOPLBMD();
			}
			break;
		case NNGNPFEBGIL.Sort:
			AIKOOBOIANL();
			EBGMFOPLBMD();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case NNGNPFEBGIL.None:
			break;
		}
	}

	public virtual void MPCNKJNKGOL()
	{
		FilterId = 0;
		SortId = 0;
		IsReverse = false;
	}

	[CompilerGenerated]
	internal static PDHNMMKJDLN AENLNMGLNGJ(PDHNMMKJDLN OIAPNLFMIFI)
	{
		OIAPNLFMIFI.GFLBMHNJPDB(ACPMAMKALKO: true);
		OIAPNLFMIFI.ACKMDEMHKAM(AJNJHLJLDPI: true);
		return OIAPNLFMIFI;
	}

	[CompilerGenerated]
	private void EOEEHMFDINH()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}

	private void CBFBFKMEHHL(HIDInputActionBinding PEGKPGKABMP)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}

	public virtual void LBBJGGFKIDJ()
	{
		_ = IsMultipleChoice;
	}

	protected void IJJIAAHFJBK()
	{
		RectTransform rectTransform = UnityEngine.Object.Instantiate(ILJJCDPNFBL, ILJJCDPNFBL.parent);
		rectTransform.KJKHOEOBEPE(JLDANEKNAAH: false);
		mTrans_TextList.Add(rectTransform);
	}

	public virtual void OBIBHNGNHKN()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM);
	}

	public virtual void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
	}

	public virtual void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
	}

	public virtual void LGCNDICBEGJ()
	{
	}

	[CompilerGenerated]
	internal static void MHAICHNOKLM(RectTransform AJCPPGBMDJO, string EFCGPKMLKCM)
	{
		AJCPPGBMDJO.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		AJCPPGBMDJO.Find("Text_Name").GetComponent<Text>().text = EFCGPKMLKCM;
	}

	public virtual void EAIBEJKLNHH()
	{
	}

	public virtual void JOOFGGJHMFM()
	{
		ComScreenItemState = NNGNPFEBGIL.Filter;
		KKKNKOEODOO();
		if (!IsMultipleChoice)
		{
			GFMEDFCPMEL();
			HJGEEPHJFBJ();
		}
		else
		{
			HDEPLPCJLMC();
		}
	}

	private void OnDestroy()
	{
		MODICEEOPPK();
	}

	[CompilerGenerated]
	private void LFFPIMHAGBC(ref EEIJLDAFADE P_0)
	{
		if (!IsMultipleChoice)
		{
			ILJJCDPNFBL.GetChild(0).GetComponent<Text>().text = P_0.filterName;
		}
		else
		{
			ABLIKIEKFEC();
		}
	}

	public virtual void AIKOOBOIANL()
	{
	}

	public void LNIMLDKACDE(Action EKKHGACDHMG)
	{
		AAADANKMJGH = EKKHGACDHMG;
	}

	protected virtual PDHNMMKJDLN HFAGKGFLKFJ()
	{
		/*Error: Read out of bounds.*/;
	}

	public void JGOOHIABBHB(int JFDBEBMJNEE = 0)
	{
		if (!(null == BGCAGIFAEMO))
		{
			BGCAGIFAEMO.GGKJCGLJEKO(JFDBEBMJNEE);
		}
	}

	protected virtual PDHNMMKJDLN PFCCDJHECIC(GameObject IIHMKDNGOAA)
	{
		return new PDHNMMKJDLN(IIHMKDNGOAA);
	}

	public virtual void HIEAPBKLANK()
	{
	}

	protected virtual NDLPBGGFIIO.HACJFDKDGEB HEADPMHMGBM()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual void BOGAIOIAONA()
	{
	}

	public virtual void AKHPANHMLIF()
	{
	}

	private void NBMIHBIHLDD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		object obj = DKMPBDOFJNA.PGLIFEADPLM;
		if (obj != null && EJJBANCKJDH != null && HIDKIBADJJA(EJJBANCKJDH, obj))
		{
			OIBPFMIJDFM(obj as CELIGHEOLLK);
			OBIBHNGNHKN();
			BFODLAFCLJK();
			AIKOOBOIANL();
			EBGMFOPLBMD();
			LGCNDICBEGJ();
			FIJIBCGDPBJ();
		}
	}

	internal void KGNEJHINBOB(params object[] PDDJJPFGMJO)
	{
		if (PDDJJPFGMJO.Length == 4)
		{
			APGEIGOKNOE = true;
			mBtn_TypeScreen = PDDJJPFGMJO[0] as GFButton;
			mBtn_Close = PDDJJPFGMJO[1] as GFButton;
			HDPPNBLHHMN = PDDJJPFGMJO[2] as RectTransform;
			ILJJCDPNFBL = PDDJJPFGMJO[3] as RectTransform;
		}
	}

	public void HCFDCBLDJDG(bool DOPNDNCHIAB)
	{
		GFJLCGMBAOC(DOPNDNCHIAB);
	}

	protected void MCBKJLEFMCM(bool DOPNDNCHIAB)
	{
		if (!DOPNDNCHIAB && JJGLLFPJOEI != null && JJGLLFPJOEI.RootPage != null && BNBHDDCLPAJ != null)
		{
			JJGLLFPJOEI.RootPage.LOBPLAJMABN();
		}
		GFJLCGMBAOC(DOPNDNCHIAB);
	}

	public virtual int OCOHBPGBIGE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF3*/;
	}

	public void EEPHCCGGNCD(bool DNKBNPIIJHJ)
	{
		if (!(JJGLLFPJOEI == null))
		{
			if (DNKBNPIIJHJ)
			{
				JJGLLFPJOEI.JHPBPHNNDNB();
			}
			else
			{
				JJGLLFPJOEI.ILLIIPANEOH();
			}
		}
	}

	protected void BFODLAFCLJK()
	{
		foreach (PDHNMMKJDLN item in JFNPDPHALJG)
		{
			item.GGMBBFPLMHH();
		}
	}

	public virtual void HEFKDEGEPCJ()
	{
	}

	public virtual void GIJOICHGHII()
	{
		if (DIFLKEEEGLH)
		{
			MPCNKJNKGOL();
			LBBJGGFKIDJ();
			EBGMFOPLBMD();
			AKHPANHMLIF();
			BFODLAFCLJK();
		}
	}

	public virtual void OFBLAKBJHLF()
	{
		CEONKPCCCBO.FALCDMCOLAO();
	}

	private void Awake()
	{
		BKLNOBHICGJ();
	}

	public void BNJCHEDMEAE(int NDELDIDFIFC)
	{
		Canvas component = CEONKPCCCBO.EEICGDNBCHC.GetComponent<Canvas>();
		if ((bool)component)
		{
			component.sortingOrder = NDELDIDFIFC;
		}
	}

	protected virtual void EBGMFOPLBMD()
	{
		PDHNMMKJDLN pDHNMMKJDLN = HFAGKGFLKFJ();
		if (pDHNMMKJDLN != null)
		{
			CHGDHFKLIFB.JDDIIOKDCEM(HFGHFMJGDEH, pDHNMMKJDLN.IGPGPFPFPKL().transform);
		}
	}

	protected virtual void GFJLCGMBAOC(bool DOPNDNCHIAB)
	{
		CJKFCLJNFFN.gameObject.KJKHOEOBEPE(DOPNDNCHIAB);
		if (DOPNDNCHIAB)
		{
			Singleton<NNHAJKKJGGJ>.Instance.HBCFHNNOPBK(gameObject, CJKFCLJNFFN.gameObject, IsDown);
		}
		else
		{
			BFODLAFCLJK();
		}
		if (JJGLLFPJOEI != null && JJGLLFPJOEI.RootPage != null)
		{
			if (DOPNDNCHIAB)
			{
				LJOLGHOCGPA();
				MFFINAJFPLM?.Invoke();
			}
			else
			{
				AAADANKMJGH?.Invoke();
			}
			KNIDIGBJLCA(DOPNDNCHIAB);
		}
	}

	private void HOIGFMJHNIL()
	{
		CJKFCLJNFFN.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		CJKFCLJNFFN.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public virtual object FNOOFEDENDP()
	{
		/*Error: Read out of bounds.*/;
	}

	private void PBGFOJJHJOD()
	{
		CHGDHFKLIFB.JPHOEGPCOOL(NNGCFGGKDIM);
		CHGDHFKLIFB.JPHOEGPCOOL(EHEJLHHHEGP);
		CHGDHFKLIFB.JPHOEGPCOOL(INFBAIBIHMC);
		CHGDHFKLIFB.JPHOEGPCOOL(PGAKGGHDLNH);
		CHGDHFKLIFB.JPHOEGPCOOL(BFGOLICMCNE);
		NNGCFGGKDIM = null;
		EHEJLHHHEGP = null;
		INFBAIBIHMC = null;
		PGAKGGHDLNH = null;
		BFGOLICMCNE = null;
	}

	public void PMCDMBHKPJN(Action EKKHGACDHMG)
	{
		OLBINFIMEOH = EKKHGACDHMG;
	}

	public virtual void KHFJBPIMFIN()
	{
		ComScreenItemState = NNGNPFEBGIL.Sort;
		KKKNKOEODOO();
		GFMEDFCPMEL();
	}

	public virtual void KNIDIGBJLCA(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			EBGMFOPLBMD();
		}
	}

	public virtual void FHOBNHJEANN()
	{
		IsReverse = !IsReverse;
		FIJIBCGDPBJ();
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(36001u, NBMIHBIHLDD);
	}

	public void IJHGKFFMLLP(bool DOPNDNCHIAB, string HNHOCPHNPBG = "", bool DEBDEHJEODA = true)
	{
		EEIJLDAFADE eEIJLDAFADE = default;
		eEIJLDAFADE._003C_003E4__this = this;
		eEIJLDAFADE.filterName = HNHOCPHNPBG;
		if (HDPPNBLHHMN.gameObject.activeSelf.Equals(DOPNDNCHIAB))
		{
			LFFPIMHAGBC(ref eEIJLDAFADE);
			return;
		}
		HDPPNBLHHMN.gameObject.KJKHOEOBEPE(DOPNDNCHIAB);
		if (!DOPNDNCHIAB)
		{
			FilterId = 0;
			if (DEBDEHJEODA)
			{
				HJGEEPHJFBJ();
			}
			GFJLCGMBAOC(DOPNDNCHIAB: false);
		}
		LFFPIMHAGBC(ref eEIJLDAFADE);
	}

	public virtual string CPOOAIBLMKF()
	{
		return APPKJGCOPBM;
	}

	public virtual void NABONKNOGBL(bool DOPNDNCHIAB)
	{
		(CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Ascend") as GFButton).gameObject.EJIOKCJNFOL(DOPNDNCHIAB);
	}

	public void NKDMNMGGGKE()
	{
		UIBlockHepler uIBlockHepler = CHGDHFKLIFB.JOKJKBCBJAG("mUIBlockHepler_ScreenList") as UIBlockHepler;
		if (null != uIBlockHepler)
		{
			uIBlockHepler.ANIEKKJCACJ();
		}
		GFJLCGMBAOC(DOPNDNCHIAB: false);
	}

	public virtual void JEJKPJJHGJB(PDHNMMKJDLN OIAPNLFMIFI)
	{
		switch (ComScreenItemState)
		{
		case NNGNPFEBGIL.Filter:
			FilterId = OIAPNLFMIFI.HLBEMDFFEFE.BJHIGAPDGBP;
			if (FilterId == 0)
			{
				JGMICFCNNLC(NCLIFGJMABN.HMPIAHGAOHN());
				return;
			}
			HJGEEPHJFBJ();
			IJHGKFFMLLP(DOPNDNCHIAB: true, OIAPNLFMIFI.HLBEMDFFEFE.MOLMKCBPIAH);
			if (!IsMultipleChoice)
			{
				GFMEDFCPMEL(MIFDOCHHBBB: true);
			}
			break;
		case NNGNPFEBGIL.Sort:
			SortId = OIAPNLFMIFI.HLBEMDFFEFE.BJHIGAPDGBP;
			KAPHEOOPLNA(SortId);
			if (EJJBANCKJDH != null)
			{
				HCGMFPIEEEN(OIAPNLFMIFI.HLBEMDFFEFE);
			}
			else
			{
				OIBPFMIJDFM(OIAPNLFMIFI.HLBEMDFFEFE);
				LGCNDICBEGJ();
			}
			GFMEDFCPMEL(MIFDOCHHBBB: true);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case NNGNPFEBGIL.None:
			break;
		}
		FIJIBCGDPBJ();
	}

	private bool HIDKIBADJJA(object JPFCMHEDDEJ, object BPNAMLNEDMJ)
	{
		foreach (object item in (IEnumerable)JPFCMHEDDEJ)
		{
			if (item is CELIGHEOLLK cELIGHEOLLK && BPNAMLNEDMJ is CELIGHEOLLK cELIGHEOLLK2 && cELIGHEOLLK.BJHIGAPDGBP == cELIGHEOLLK2.BJHIGAPDGBP)
			{
				return true;
			}
		}
		return false;
	}

	internal void FAGHHFMMNLH()
	{
		HHAHKCHBOLM();
		DLOFEACKEEJ();
		JGOOHIABBHB();
		GIJOICHGHII();
	}

	public virtual void ABLIKIEKFEC()
	{
		if (CEONKPCCCBO == null)
		{
			return;
		}
		foreach (RectTransform mTrans_Text in mTrans_TextList)
		{
			mTrans_Text.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		List<DMCIOPEEOME> list = new List<DMCIOPEEOME>();
		foreach (KeyValuePair<int, IKLHMNGBCDN> item in CEONKPCCCBO.PHCPHAKNIEO)
		{
			int key = item.Key;
			int num = CEONKPCCCBO.NEIGHNDNDKE(key);
			foreach (DMCIOPEEOME item2 in item.Value.GHMPEKMPECH())
			{
				if (num != 0 && CEONKPCCCBO.ENAIADAGBCM(key, item2.DNKINNAGKKE))
				{
					list.Add(item2);
				}
			}
			if (key != 6)
			{
				continue;
			}
			list = ((IEnumerable<DMCIOPEEOME>)list).OrderBy((Func<DMCIOPEEOME, int>)((DMCIOPEEOME o) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0003: Unknown opcode: 0xA8*/;
			})).ToList();
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			DMCIOPEEOME dMCIOPEEOME = list.get_Item(num2);
			if (mTrans_TextList.Count <= num2)
			{
				IJJIAAHFJBK();
			}
			MHAICHNOKLM(mTrans_TextList.get_Item(num2), dMCIOPEEOME.MCMFMJFPMLH);
		}
	}

	public virtual void CJEKKEPDMHJ()
	{
		SortId = GameSettingConfig.GetInt(APPKJGCOPBM);
	}

	private void MGPCJJANMAI()
	{
		if (null == CHGDHFKLIFB || null == CHGDHFKLIFB.JOKJKBCBJAG("mUIBlockHepler_ScreenList") || null == CJKFCLJNFFN || null == COKELMKPMAO)
		{
			return;
		}
		(CHGDHFKLIFB.JOKJKBCBJAG("mUIBlockHepler_ScreenList") as UIBlockHepler).MGPCJJANMAI(CJKFCLJNFFN.GetComponent<RectTransform>(), COKELMKPMAO.GetComponent<RectTransform>(), () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xA9*/;
		});
	}

	public virtual PDHNMMKJDLN HECIANNKDEB()
	{
		for (int i = 0; i < JFNPDPHALJG.Count; i++)
		{
			if (!JFNPDPHALJG.get_Item(i).GGPMNAEFIEF())
			{
				return AENLNMGLNGJ(JFNPDPHALJG.get_Item(i));
			}
		}
		return AENLNMGLNGJ(NEGLOCAPCGI());
	}

	public virtual void OCJPKFCCKPL(DMCIOPEEOME MGGHKPDABJC)
	{
	}

	private void HCGMFPIEEEN(CELIGHEOLLK IJDGIFFFLIM)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(36001u, IJDGIFFFLIM);
	}

	public virtual void MHEEICBDOEE()
	{
		PBGFOJJHJOD();
		if (IsMultipleChoice)
		{
			CEONKPCCCBO?.MHEEICBDOEE();
			CEONKPCCCBO = null;
		}
		AEBCFKFNIDC();
		if (null != gameObject)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
