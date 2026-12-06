using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HIPCNHAJGAI
{
	public class FMLDEMAAAEI
	{
		[CompilerGenerated]
		private sealed class NFHACJIELBD
		{
			public FMLDEMAAAEI _003C_003E4__this;

			public KeyCode keyCode;

			internal void HIFFEMHMKKN()
			{
				_003C_003E4__this.GFJOFAGGKLH(keyCode);
			}

			public NFHACJIELBD()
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

			internal void MEOAFNHENLD()
			{
				_003C_003E4__this.ILBCHGPHLAP(keyCode);
			}

			internal void CLLGNICGKOJ()
			{
				_003C_003E4__this.EJJFGPICANN(keyCode);
			}
		}

		private HIPCNHAJGAI OGAHJJLDFAI;

		private HashSet<KeyCode> APNGDMGKPOD = new HashSet<KeyCode>();

		public FMLDEMAAAEI(HIPCNHAJGAI DOOKDDOEPED)
		{
			OGAHJJLDFAI = DOOKDDOEPED;
			CPABNECANMF(KeyCode.C);
			CPABNECANMF(KeyCode.Q);
			CPABNECANMF(KeyCode.E);
		}

		private void ILBCHGPHLAP(KeyCode ENOPGNALLNL)
		{
			if (OGAHJJLDFAI.JHLHKPMAINF())
			{
				switch (ENOPGNALLNL)
				{
				case KeyCode.Q:
					OGAHJJLDFAI.AFHAHNGKODH(null);
					break;
				case KeyCode.E:
					OGAHJJLDFAI.FNJEOCMIELC(null);
					break;
				}
			}
		}

		public void Update()
		{
		}

		public void MHEEICBDOEE()
		{
			OGAHJJLDFAI.KOLLBCBJPCF.BMEMGGNDHLN();
			APNGDMGKPOD.Clear();
		}

		private void GFJOFAGGKLH(KeyCode ENOPGNALLNL)
		{
			if (OGAHJJLDFAI.JHLHKPMAINF())
			{
				switch (ENOPGNALLNL)
				{
				case KeyCode.C:
					KIMMALGDLBN(OGAHJJLDFAI.JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.GPDFKPNOIOF);
					break;
				case KeyCode.Q:
					OGAHJJLDFAI.CHDJNHLLJAL(null);
					break;
				case KeyCode.E:
					OGAHJJLDFAI.BGIBDMAFNPM(null);
					break;
				}
			}
		}

		public void LJLJOAFMEAB(Toggle HAGHHHCGFKO)
		{
			if (HAGHHHCGFKO.gameObject.activeInHierarchy && HAGHHHCGFKO.enabled && HAGHHHCGFKO.interactable)
			{
				HAGHHHCGFKO.isOn = !HAGHHHCGFKO.isOn;
			}
		}

		public void KIMMALGDLBN(Button ILBHDFODPJI)
		{
			if (ILBHDFODPJI.gameObject.activeInHierarchy && ILBHDFODPJI.enabled && ILBHDFODPJI.interactable)
			{
				ILBHDFODPJI.onClick.Invoke();
			}
		}

		private void EJJFGPICANN(KeyCode ENOPGNALLNL)
		{
		}

		protected void CPABNECANMF(KeyCode ENOPGNALLNL)
		{
			NFHACJIELBD CS_0024_003C_003E8__locals11 = new NFHACJIELBD();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.keyCode = ENOPGNALLNL;
			if (!APNGDMGKPOD.Contains(CS_0024_003C_003E8__locals11.keyCode))
			{
				APNGDMGKPOD.Add(CS_0024_003C_003E8__locals11.keyCode);
				OGAHJJLDFAI.KOLLBCBJPCF.CPABNECANMF(CS_0024_003C_003E8__locals11.keyCode, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.GFJOFAGGKLH(CS_0024_003C_003E8__locals11.keyCode);
				}, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.EJJFGPICANN(CS_0024_003C_003E8__locals11.keyCode);
				}, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.ILBCHGPHLAP(CS_0024_003C_003E8__locals11.keyCode);
				}, 0.5f);
			}
		}
	}

	[CompilerGenerated]
	private sealed class HBMKFGOHKOP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HIPCNHAJGAI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xA9*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
				/*Error near IL_0003: Unknown opcode: 0xA9*/;
			}
		}

		[DebuggerHidden]
		public HBMKFGOHKOP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			HIPCNHAJGAI hIPCNHAJGAI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (Singleton<POIKMNKBCAF>.Instance.BHHFPHLABHD(PAOIJNAMCPC.SlgPrefight, hIPCNHAJGAI.JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP))
				{
					hIPCNHAJGAI.EOBHELMIIEL.gameObject.SetActive(value: false);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				return false;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public LuaBindingNew LFGBCHKLDHE;

	public LuaBindingNew EFDJHBOMALO;

	public Dictionary<uint, LuaBindingNew> IIHKEDFFOMI = new Dictionary<uint, LuaBindingNew>();

	public Dictionary<int, LuaBindingNew> IEAOHAFPBIF = new Dictionary<int, LuaBindingNew>();

	public Dictionary<uint, LuaBindingNew> HOCMIENODGB = new Dictionary<uint, LuaBindingNew>();

	public GFButton OMBLGEKENFA;

	public Button CELCJNLKPAD;

	public Button LHOBHINFLFO;

	public Button NMCOAEOMIOA;

	public Text EOFGADDMKGN;

	public Text FAHGMLELFJN;

	public Text DGIFPODKJDI;

	public Transform AEJKHIPKDNJ;

	public Transform OBOEPKHJEBJ;

	public Transform NGHFEJFPHEP;

	public Transform DDKJEHBNIIB;

	public Transform HDPPNBLHHMN;

	public GFButton OEHJLLOGEEN;

	public Transform PFDDDOFJDFA;

	public List<Text> EFCIHDPKAJP;

	public Transform HJIOGPKFKNA;

	public Transform FGPPPHHFMNE;

	public Transform HNJJNBHDJJA;

	public Text BDINMGKOCFC;

	public Button KFNECCDOIIK;

	public Transform INKOJINOKNI;

	public Text GEDNALDJBBI;

	public Text PADFGKGDEJN;

	public Text FPCKHFEHENJ;

	public AutoScrollFade JIFFHKGALLO;

	public Animator EOBHELMIIEL;

	public CanvasGroup KPBFJPDCEGC;

	public Transform GIJFAHGFFGD;

	public Transform ONIAJGIEILP;

	public Transform EGDNHJFBBMO;

	public Transform PKLIBNEDLJL;

	public Text EBCOJAKHKHL;

	protected FMLDEMAAAEI CADOEAMIIOJ;

	protected KCNALCBOMGF JMCIPLKBBGP;

	private GameObject EANLGNOHIBE;

	protected CNHLOBBMOPE KOLLBCBJPCF;

	[CompilerGenerated]
	private HIDInputBindPage LJFJEMKIBGH__BackingField;

	[CompilerGenerated]
	private HIDInputBindPage[] NHKMFHBDKPE__BackingField;

	[CompilerGenerated]
	private ComScreenItemV2GamepadExtension NOJPGLMIIIH__BackingField;

	private GFPSNavigableGrid[] IKAFCKDCLBA;

	public bool MBGAGEAOCBB = true;

	public HIDInputBindPage BFBGCNDLEMD
	{
		[CompilerGenerated]
		get
		{
			return LJFJEMKIBGH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJFJEMKIBGH__BackingField = value;
		}
	}

	public HIDInputBindPage[] HOLKPPFFLEB
	{
		[CompilerGenerated]
		get
		{
			return NHKMFHBDKPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NHKMFHBDKPE__BackingField = value;
		}
	}

	public ComScreenItemV2GamepadExtension IKDOEGKNLNA
	{
		[CompilerGenerated]
		get
		{
			return NOJPGLMIIIH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NOJPGLMIIIH__BackingField = value;
		}
	}

	private void OOELCLALIBH(Transform KMJIHGABOMM)
	{
		LFGBCHKLDHE = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		BFBGCNDLEMD = KMJIHGABOMM.GetComponent<HIDInputBindPage>();
		IKAFCKDCLBA = KMJIHGABOMM.GetComponentsInChildren<GFPSNavigableGrid>(includeInactive: true);
		HJIOGPKFKNA = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_TabBtn");
		HNJJNBHDJJA = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTransAssistTab");
		Transform transform = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnScreen");
		if ((bool)transform)
		{
			Transform childItem = transform.GetComponent<ScrollListChild>().childItem;
			if ((bool)childItem)
			{
				EFDJHBOMALO = UnityEngine.Object.Instantiate(childItem.gameObject, transform)?.GetComponent<LuaBindingNew>();
				KFNECCDOIIK = EFDJHBOMALO?.GMBACJEEACH<Button>("mBtn_TypeScreen");
			}
		}
		NGHFEJFPHEP = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_ScreenList");
		DDKJEHBNIIB = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_Root");
		FGPPPHHFMNE = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_Screen");
		HOLKPPFFLEB = FGPPPHHFMNE.GetComponentsInChildren<HIDInputBindPage>(includeInactive: true);
		IKDOEGKNLNA = EFDJHBOMALO.gameObject.GGIKAPJFCNL<ComScreenItemV2GamepadExtension>();
		IKDOEGKNLNA.LPGHBBNLIFA(EFDJHBOMALO.gameObject);
		HDPPNBLHHMN = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_TypeInfo");
		OEHJLLOGEEN = LFGBCHKLDHE.GMBACJEEACH<GFButton>("mBtn_Close");
		PFDDDOFJDFA = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_TypeContent");
		GameObject gameObject = PFDDDOFJDFA.Find("GrpText1").gameObject;
		for (int i = 0; i < 5; i++)
		{
			UnityEngine.Object.Instantiate(gameObject, PFDDDOFJDFA, worldPositionStays: false);
		}
		EFCIHDPKAJP = new List<Text>();
		EFCIHDPKAJP.AddRange(PFDDDOFJDFA.GetComponentsInChildren<Text>());
		EOBHELMIIEL = LFGBCHKLDHE.GMBACJEEACH<Animator>("mAnimator_Root");
		INKOJINOKNI = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_ChrNone");
		GEDNALDJBBI = LFGBCHKLDHE.GMBACJEEACH<Text>("mTxt_ChrNone");
		PADFGKGDEJN = LFGBCHKLDHE.GMBACJEEACH<Text>("mTxt_Tittle");
		KPBFJPDCEGC = LFGBCHKLDHE.GMBACJEEACH<CanvasGroup>("mCanvasGroup");
		GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("Btn_ChrChangeDutyTabItem.prefab");
		HJIOGPKFKNA.gameObject.SetActive(value: false);
		GameObject gameObject3 = UnityEngine.Object.Instantiate(gameObject2, HJIOGPKFKNA);
		if (gameObject3 != null)
		{
			LuaBindingNew component = gameObject3.GetComponent<LuaBindingNew>();
			IIHKEDFFOMI.Add(0u, component);
		}
		EGDNHJFBBMO = LFGBCHKLDHE.GMBACJEEACH<Transform>("mGrpElementList");
		PKLIBNEDLJL = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_GrpEndlessTower");
		FKMDMJMFIOE fKMDMJMFIOE = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as FKMDMJMFIOE;
		PKLIBNEDLJL.KJKHOEOBEPE(fKMDMJMFIOE != null);
		EBCOJAKHKHL = LFGBCHKLDHE.GMBACJEEACH<Text>("mTextEndLess");
		if (fKMDMJMFIOE != null)
		{
			CNPODNALAPB dataById = LKPKEOCIFAI.OICNMJGBONB.GetDataById(fKMDMJMFIOE.LMCKFHOGJDO);
			if (dataById != null)
			{
				EBCOJAKHKHL.IADCEMBKBHK(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(597140), dataById.GEOABABFLCJ.ToString()));
			}
		}
		ScrollListChild scrollListChild = LFGBCHKLDHE.GMBACJEEACH<ScrollListChild>("mGrpElementListContent");
		for (int j = 0; j <= 6; j++)
		{
			LuaBindingNew component2 = UnityEngine.Object.Instantiate(scrollListChild.childItem, scrollListChild.transform).GetComponent<LuaBindingNew>();
			Image image = component2.GMBACJEEACH<Image>("mTrans_Icon");
			if (j == 0)
			{
				image.sprite = APCFNMEIDEM.EHPGOAAHIPF("Icon_Professional_ALL_W");
			}
			else
			{
				MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(j - 1);
				image.sprite = APCFNMEIDEM.LJKFCBPIPDA(dataById2.PCIDGPFCDKC);
			}
			IEAOHAFPBIF.Add(j, component2);
		}
		for (int k = 0; k < LKPKEOCIFAI.POFLOCECNIK.Count; k++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[k];
			if (nJEACMNLNFB == null)
			{
				continue;
			}
			gameObject3 = UnityEngine.Object.Instantiate(gameObject2, HJIOGPKFKNA);
			LuaBindingNew component3 = gameObject3.GetComponent<LuaBindingNew>();
			if (component3 != null)
			{
				Image image2 = component3.GMBACJEEACH<Image>("mTrans_Icon");
				if (image2 != null)
				{
					image2.sprite = APCFNMEIDEM.NICJEEFJIAD(nJEACMNLNFB.HJANMMINPGN);
				}
				IIHKEDFFOMI.Add(nJEACMNLNFB.IHCHOJFOAAJ, component3);
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(gameObject2);
		CELCJNLKPAD = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnConfirm"));
		LHOBHINFLFO = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnChange"));
		NMCOAEOMIOA = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnRemove"));
		Transform transform2 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnConfirm");
		Transform transform3 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnChange");
		Transform transform4 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnRemove");
		LuaBindingNew componentInChildren = transform2.GetComponentInChildren<LuaBindingNew>();
		LuaBindingNew componentInChildren2 = transform3.GetComponentInChildren<LuaBindingNew>();
		LuaBindingNew componentInChildren3 = transform4.GetComponentInChildren<LuaBindingNew>();
		EOFGADDMKGN = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		FAHGMLELFJN = componentInChildren2.GMBACJEEACH<Text>("mText_Name");
		DGIFPODKJDI = componentInChildren3.GMBACJEEACH<Text>("mText_Name");
		OMBLGEKENFA = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_BtnBack")) as GFButton;
		AEJKHIPKDNJ = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_Action");
		OBOEPKHJEBJ = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTrans_None");
		FPCKHFEHENJ = LFGBCHKLDHE.GMBACJEEACH<Text>("mTxt_Tips");
		GIJFAHGFFGD = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTransFormationScreen");
		ONIAJGIEILP = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTransFormationScreenList");
		Transform transform5 = LFGBCHKLDHE.GMBACJEEACH<Transform>("mTransAssistTab");
		if ((bool)transform5)
		{
			ABFHMCKGGAH dataById3 = LKPKEOCIFAI.MAACPKEGGMM.GetDataById(JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB);
			_ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC;
			if (dataById3.MBEHNBHLCFN != 0)
			{
				bool flag = false;
				if ((dataById3.MBEHNBHLCFN != 1) ? (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0) : Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Friend))
				{
					transform5.gameObject.SetActive(value: true);
					Transform childItem2 = transform5.GetComponent<ScrollListChild>().childItem;
					if ((bool)childItem2)
					{
						LuaBindingNew component4 = UnityEngine.Object.Instantiate(childItem2.gameObject, transform5).GetComponent<LuaBindingNew>();
						component4.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(391067);
						HOCMIENODGB.Add(0u, component4);
						LuaBindingNew component5 = UnityEngine.Object.Instantiate(childItem2.gameObject, transform5).GetComponent<LuaBindingNew>();
						if (dataById3.MBEHNBHLCFN == 1)
						{
							component5.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(391057);
						}
						else
						{
							component5.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(391056);
						}
						HOCMIENODGB.Add(1u, component5);
					}
				}
				else
				{
					transform5.gameObject.SetActive(value: false);
				}
			}
			else
			{
				transform5.gameObject.SetActive(value: false);
			}
		}
		SuperGridScrollerController superGridScrollerController = LFGBCHKLDHE.JOKJKBCBJAG("GunList") as SuperGridScrollerController;
		JIFFHKGALLO = superGridScrollerController.gameObject.GetComponentInChildren<AutoScrollFade>();
		JMCIPLKBBGP.IEHMBOJDDEJ(this);
	}

	public bool JMPMDLNJKKJ()
	{
		return KPBFJPDCEGC.blocksRaycasts;
	}

	public void AFHAHNGKODH(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221051u, !flag, true);
	}

	public void CHDJNHLLJAL(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221051u, !flag, false);
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF, bool CIDAKGLDAIF = true)
	{
		if (JMIBAFKJDJF)
		{
			KPBFJPDCEGC.alpha = 1f;
			KPBFJPDCEGC.blocksRaycasts = true;
		}
		else
		{
			KPBFJPDCEGC.alpha = 0f;
			KPBFJPDCEGC.blocksRaycasts = false;
		}
		if (CIDAKGLDAIF)
		{
			MBGAGEAOCBB = JMIBAFKJDJF;
		}
	}

	public void BNMIMODLHDJ()
	{
		EOBHELMIIEL.Update(0f);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeOut);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeIn);
		EOBHELMIIEL.Update(0f);
		EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeOut);
	}

	public HIPCNHAJGAI(GameObject IIHMKDNGOAA, KCNALCBOMGF GALAHINFNCF)
	{
		EANLGNOHIBE = IIHMKDNGOAA;
		JMCIPLKBBGP = GALAHINFNCF;
		KOLLBCBJPCF = GALAHINFNCF.EEMGEDBGIIK;
	}

	public void CEIPHGHOONF(bool NMBFAHLNFFF)
	{
		if (!NCLIFGJMABN.HMPIAHGAOHN())
		{
			return;
		}
		if (NMBFAHLNFFF)
		{
			BFBGCNDLEMD.LOBPLAJMABN();
		}
		else
		{
			BFBGCNDLEMD.IJHDOHIDJAF();
		}
		if (IKAFCKDCLBA != null)
		{
			GFPSNavigableGrid[] iKAFCKDCLBA = IKAFCKDCLBA;
			for (int i = 0; i < iKAFCKDCLBA.Length; i++)
			{
				iKAFCKDCLBA[i].enabled = NMBFAHLNFFF;
			}
		}
		if (JMCIPLKBBGP.PENPPFHAHML.LHOCMAKAKIC)
		{
			HNJJNBHDJJA.FOIEFAJJEEM(JMCIPLKBBGP.FCOAIIHFEFJ != DMMKAGLKBOI.Robot);
		}
		if (JMCIPLKBBGP.AEAKHGIFPJJ != null && !JMCIPLKBBGP.MFAEDABLJDB.HDPPNBLHHMN.gameObject.activeSelf)
		{
			if (NMBFAHLNFFF)
			{
				JMCIPLKBBGP.AEAKHGIFPJJ.EKGIFIOJFDL();
			}
			else
			{
				JMCIPLKBBGP.AEAKHGIFPJJ.IJHDOHIDJAF();
			}
		}
		if (JMCIPLKBBGP.MFAEDABLJDB.HDPPNBLHHMN.gameObject.activeSelf)
		{
			if (NMBFAHLNFFF)
			{
				JMCIPLKBBGP.MFAEDABLJDB.DFCABJAGFBJ?.EKGIFIOJFDL();
			}
			else
			{
				JMCIPLKBBGP.MFAEDABLJDB.DFCABJAGFBJ?.IJHDOHIDJAF();
			}
		}
		if (HOLKPPFFLEB != null)
		{
			HIDInputBindPage[] array = HOLKPPFFLEB;
			foreach (HIDInputBindPage hIDInputBindPage in array)
			{
				if (NMBFAHLNFFF)
				{
					hIDInputBindPage?.LOBPLAJMABN();
				}
				else
				{
					hIDInputBindPage?.IJHDOHIDJAF();
				}
			}
		}
		if (IKDOEGKNLNA != null)
		{
			IKDOEGKNLNA.ABDJHMBFMBN(NMBFAHLNFFF);
		}
	}

	public void BGIBDMAFNPM(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221051u, flag, false);
	}

	public bool JHLHKPMAINF()
	{
		HNOIJIAPLAD pLIAKPIMEOB = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB;
		if (pLIAKPIMEOB != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(pLIAKPIMEOB.BJHIGAPDGBP, NOFFPLPFIDD: false);
			bool flag = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
			if (pLIAKPIMEOB.IBNFNEBOHML)
			{
				if (pLIAKPIMEOB.IBNFNEBOHML)
				{
					return !flag;
				}
				return false;
			}
			return true;
		}
		return true;
	}

	public void FAGHHFMMNLH()
	{
		OOELCLALIBH(EANLGNOHIBE.transform);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, JMCIPLKBBGP.MFAEDABLJDB.FKBOJPFHIBN);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Return, JMCIPLKBBGP.MFAEDABLJDB.HBPIKJMNGKL);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.KeypadEnter, JMCIPLKBBGP.MFAEDABLJDB.HBPIKJMNGKL);
		CADOEAMIIOJ = new FMLDEMAAAEI(this);
		GameRoot.Instance.StartCoroutineSys(IMNJICCKGHC());
	}

	public void FNJEOCMIELC(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221051u, flag, true);
	}

	[IteratorStateMachine(typeof(HBMKFGOHKOP))]
	private IEnumerator IMNJICCKGHC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new HBMKFGOHKOP(0)
		{
			_003C_003E4__this = this
		};
	}

	public void HEIOIBOCHLK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101139u, this);
		JIFFHKGALLO.enabled = false;
	}

	public void FJCKNDEFDKB(bool JLDANEKNAAH)
	{
		EOBHELMIIEL.gameObject.SetActive(value: true);
		EOBHELMIIEL.Update(0f);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeOut);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeIn);
		EOBHELMIIEL.Update(0f);
		if (!JLDANEKNAAH)
		{
			EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeOut);
		}
		else
		{
			EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeIn);
		}
	}

	public void FALCDMCOLAO()
	{
		CADOEAMIIOJ?.MHEEICBDOEE();
		CADOEAMIIOJ = null;
		if (EANLGNOHIBE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(EANLGNOHIBE);
		}
	}
}
