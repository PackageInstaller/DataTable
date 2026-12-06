using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LJOIDANIIJI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JBOFOICBGDH
	{
		public LJOIDANIIJI _003C_003E4__this;

		public MFGDPCEMNDN item;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.HHPFPPKNONA(item);
		}

		public JBOFOICBGDH()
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

	private EOICOPLMKAL AAAHPEHKGGO;

	private bool CEIANEJNHCB;

	private bool PHPFLNOOEMJ;

	private EOICOPLMKAL LOOCEOJPAAC;

	private float HAKHMKADMOO = 0.01f;

	private bool PCBKCFPMFKD;

	private EOICOPLMKAL EPKCNLCKBAA;

	private PCODPEIDJAH MJIOEDAMNJH;

	private List<EOICOPLMKAL> CCIHMFCHFHP;

	private MFGDPCEMNDN AGNEBIDOHPI;

	private ComScreenItemV2DormGun BLHKGHIELEL;

	private Action LBMGENDDBAI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController IGBLNABFKPG;

	private Text KKCAKFGEILN;

	private ScrollListChild EIOLKJPFNDD;

	private ScrollListChild CJKFCLJNFFN;

	private Button EKLHLCICAGO;

	private RectTransform DLKGNKNFGEA;

	private Text PCDAIGGMDHP;

	private RectTransform ELOACBFFLGO;

	private RectTransform FGPPPHHFMNE;

	private RectTransform DDKJEHBNIIB;

	private RectTransform HAEGLHJDGDA;

	protected override float GOHGCLHMAKJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void HAIEODMLJHG(EOICOPLMKAL HFFBNOLPGEK)
	{
		LOOCEOJPAAC = HFFBNOLPGEK;
		Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN((uint)HFFBNOLPGEK.BJHIGAPDGBP);
	}

	public void LBCCEJJHPBL()
	{
		if (PHPFLNOOEMJ)
		{
			string text = "";
			for (int i = 0; i < EPKCNLCKBAA.MAFGGLOJCLL.Count; i++)
			{
				uint num = EPKCNLCKBAA.MAFGGLOJCLL[i];
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num);
				text += dataById.BFMLOLHOLPC.EFBNCCHMFCE;
			}
			PCDAIGGMDHP.text = text;
		}
		DLKGNKNFGEA.gameObject.SetActive(PHPFLNOOEMJ);
		ELOACBFFLGO.gameObject.SetActive(EPKCNLCKBAA.BJHIGAPDGBP == LOOCEOJPAAC.BJHIGAPDGBP);
		EKLHLCICAGO.gameObject.SetActive(EPKCNLCKBAA.BJHIGAPDGBP != LOOCEOJPAAC.BJHIGAPDGBP && !PHPFLNOOEMJ);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AAAHPEHKGGO = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		CEIANEJNHCB = false;
		NHICBKADMAO(AAAHPEHKGGO, GKDHCEMMMPL: false);
		PHPFLNOOEMJ = AAAHPEHKGGO.OGDPLLNIDOE;
		LOOCEOJPAAC = null;
		HAIEODMLJHG(AAAHPEHKGGO);
		EAIELJDFLDI();
		DBAJCGGFNIK();
		FGPPPHHFMNE.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void ADPMAFELKDD(GameObject MDLJCPCEJCM)
	{
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
		HAKHMKADMOO = 0f;
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
	}

	public void LNNMKDCAPLE()
	{
		int num = 0;
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.DINKAODNNCM();
		for (int i = 0; i < list.Count; i++)
		{
			num += list.get_Item(i).MIHIKCOOMJK();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		CJKFCLJNFFN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ScreenList");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
		FGPPPHHFMNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Screen");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		HAEGLHJDGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Inter");
	}

	public void OONPFEHKJFE()
	{
		bool flag = CCIHMFCHFHP.Count == 0;
		LNNMKDCAPLE();
		if (!flag)
		{
			if (EPKCNLCKBAA == null)
			{
				NHICBKADMAO(CCIHMFCHFHP.get_Item(0), GKDHCEMMMPL: false);
			}
			List<uint> iMMMFJKCAHE = HNPDKPBBNJF.CGNGGDFNEIJ(CCIHMFCHFHP);
			IGBLNABFKPG.EIIEDBELKHI(iMMMFJKCAHE);
			IGBLNABFKPG.NDHGHLJMJKB = CCIHMFCHFHP.Count;
		}
		else
		{
			IGBLNABFKPG.NDHGHLJMJKB = 0;
		}
		if (AGNEBIDOHPI != null)
		{
			AGNEBIDOHPI.NKKEJDKGIKJ(HAGLNLAFGNA: false);
			AGNEBIDOHPI = null;
		}
		int jFDBEBMJNEE = CCIHMFCHFHP.IndexOf(EPKCNLCKBAA);
		IGBLNABFKPG.OOBMAFNFHCM();
		IGBLNABFKPG.CHMBEHKCGJE(jFDBEBMJNEE);
	}

	[CompilerGenerated]
	private void DAPBJILFACE(int FBALCCPOKGO)
	{
		if (LBMGENDDBAI != null && !Singleton<CBKFICBBIIB>.Instance.CCKMLEKLIOA(EPKCNLCKBAA.OMPKIALFHKL))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftPanel);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EBPOFLJGDIC.BOMPAAMLPKN();
		HBOFFMCBFLO(KeyCode.Escape);
		PCBKCFPMFKD = false;
		if (Singleton<CBKFICBBIIB>.Instance.CCKMLEKLIOA(EPKCNLCKBAA.OMPKIALFHKL))
		{
			LBMGENDDBAI?.Invoke();
		}
		LBMGENDDBAI = null;
	}

	[CompilerGenerated]
	private void ELAJPONDFPF(GameObject MDLJCPCEJCM)
	{
		BCDJGAOPHJP();
	}

	private void OCIFBHCGKJD()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	protected override float JOAAKFCOFED()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void DBAJCGGFNIK()
	{
		CCIHMFCHFHP = Singleton<JPNCPBHPNLA>.Instance.LAEOEPCIFMP();
		IGBLNABFKPG.FNDPOPNPFMI = IMEGMNLEKDE;
		IGBLNABFKPG.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: false);
		KKCAKFGEILN.text = MJIOEDAMNJH.LOFOELMBDBM.EFBNCCHMFCE;
		LBCCEJJHPBL();
		OONPFEHKJFE();
	}

	public void NHICBKADMAO(EOICOPLMKAL HFFBNOLPGEK, bool GKDHCEMMMPL = true)
	{
		GKDHCEMMMPL = GKDHCEMMMPL;
		EPKCNLCKBAA = HFFBNOLPGEK;
		if (EPKCNLCKBAA != null)
		{
			MJIOEDAMNJH = EPKCNLCKBAA.GOPBIHCCKAD;
		}
		if (MJIOEDAMNJH == null)
		{
			MJIOEDAMNJH = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(HFFBNOLPGEK.CMJCEJMNODO);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LoungeHelper.OKCIGDAPKMO.isDebug = false;
	}

	public void GDGPEIPMFHO()
	{
		if (Singleton<CBKFICBBIIB>.Instance.KDNNEGKAPKC != 0)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(Singleton<CBKFICBBIIB>.Instance.KDNNEGKAPKC);
			PHPFLNOOEMJ = eOICOPLMKAL == null;
			if (eOICOPLMKAL == null)
			{
				EOICOPLMKAL eOICOPLMKAL2 = new EOICOPLMKAL();
				eOICOPLMKAL2.PKBKGFGNFBL(Singleton<CBKFICBBIIB>.Instance.KDNNEGKAPKC);
				NHICBKADMAO(eOICOPLMKAL2, GKDHCEMMMPL: false);
			}
			else
			{
				NHICBKADMAO(eOICOPLMKAL, GKDHCEMMMPL: false);
			}
			Singleton<CBKFICBBIIB>.Instance.KDNNEGKAPKC = 0u;
		}
	}

	public void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = (GameObject x) =>
		{
			Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrChangePanel);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = (GameObject MDLJCPCEJCM) =>
		{
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			HAKHMKADMOO = 0f;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject MDLJCPCEJCM) =>
		{
			BCDJGAOPHJP();
		};
		CPABNECANMF(KeyCode.Escape, OMBLGEKENFA);
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, HAEGLHJDGDA, OCIFBHCGKJD);
	}

	[CompilerGenerated]
	private void BGCBBOEBIIH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrChangePanel);
		Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(EPKCNLCKBAA.BJHIGAPDGBP, (PAKFDMOIIFN x) =>
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object a) =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
			});
		});
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void HHPFPPKNONA(MFGDPCEMNDN GOOGLNGLHJC)
	{
		if (PCBKCFPMFKD || GOOGLNGLHJC == null)
		{
			return;
		}
		if (AGNEBIDOHPI != null)
		{
			if (AGNEBIDOHPI.MJIOEDAMNJH.IHCHOJFOAAJ == GOOGLNGLHJC.MJIOEDAMNJH.IHCHOJFOAAJ)
			{
				return;
			}
			AGNEBIDOHPI.NKKEJDKGIKJ(HAGLNLAFGNA: false);
		}
		AGNEBIDOHPI = GOOGLNGLHJC.Clone() as MFGDPCEMNDN;
		AGNEBIDOHPI.NKKEJDKGIKJ(HAGLNLAFGNA: true);
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(AGNEBIDOHPI.MJIOEDAMNJH.IHCHOJFOAAJ);
		PHPFLNOOEMJ = eOICOPLMKAL == null;
		if (eOICOPLMKAL == null)
		{
			EOICOPLMKAL eOICOPLMKAL2 = new EOICOPLMKAL();
			eOICOPLMKAL2.PKBKGFGNFBL(AGNEBIDOHPI.MJIOEDAMNJH.IHCHOJFOAAJ);
			NHICBKADMAO(eOICOPLMKAL2, !eOICOPLMKAL2.OGDPLLNIDOE);
		}
		else
		{
			NHICBKADMAO(eOICOPLMKAL, !eOICOPLMKAL.OGDPLLNIDOE);
		}
		if (EPKCNLCKBAA == null)
		{
			NHICBKADMAO(Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(AGNEBIDOHPI.MJIOEDAMNJH.IHCHOJFOAAJ));
		}
		LBCCEJJHPBL();
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		JBOFOICBGDH CS_0024_003C_003E8__locals10 = new JBOFOICBGDH();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		EOICOPLMKAL hFFBNOLPGEK = CCIHMFCHFHP.get_Item(JFDBEBMJNEE);
		CS_0024_003C_003E8__locals10.item = (MFGDPCEMNDN)FDMMKGKDJHI.DMLAAAJAFLL;
		CS_0024_003C_003E8__locals10.item.GDHLPMNIAOA(JFDBEBMJNEE, hFFBNOLPGEK, () =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.HHPFPPKNONA(CS_0024_003C_003E8__locals10.item);
		});
		CS_0024_003C_003E8__locals10.item.PIDHMKJGDII(LOOCEOJPAAC.BJHIGAPDGBP);
		if (MJIOEDAMNJH.BJHIGAPDGBP == CS_0024_003C_003E8__locals10.item.MJIOEDAMNJH.BJHIGAPDGBP)
		{
			HHPFPPKNONA(CS_0024_003C_003E8__locals10.item);
			CS_0024_003C_003E8__locals10.item.NKKEJDKGIKJ(HAGLNLAFGNA: true);
		}
		else
		{
			CS_0024_003C_003E8__locals10.item.NKKEJDKGIKJ(HAGLNLAFGNA: false);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public LJOIDANIIJI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			LBMGENDDBAI = BLBAOLKJKLI.CEGOMBCLFEM as Action;
		}
	}

	public void BCDJGAOPHJP()
	{
		HAIEODMLJHG(EPKCNLCKBAA);
		KKCAKFGEILN.text = MJIOEDAMNJH.LOFOELMBDBM.EFBNCCHMFCE;
		LBCCEJJHPBL();
		AGNEBIDOHPI.PIDHMKJGDII(LOOCEOJPAAC.BJHIGAPDGBP);
		Singleton<CBKFICBBIIB>.Instance.DCFENOPGAOB((uint)LOOCEOJPAAC.IHCHOJFOAAJ, (int FBALCCPOKGO) =>
		{
			if (LBMGENDDBAI != null && !Singleton<CBKFICBBIIB>.Instance.CCKMLEKLIOA(EPKCNLCKBAA.OMPKIALFHKL))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormGiftPanel);
			}
		});
		PCBKCFPMFKD = true;
		Singleton<CBKFICBBIIB>.Instance.ACNJDJLOOEB();
		Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
		LoungeHelper.JPDJAOLLJPE.CKACAJBOEHD();
		LoungeHelper.MPLBKIPOCNF();
		LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDormChrChangePanel);
			Singleton<IMKEPHDNLPG>.Instance.CDODJDILIDJ(EPKCNLCKBAA.BJHIGAPDGBP, (PAKFDMOIIFN x) =>
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object a) =>
				{
					Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f);
				});
			});
			LoungeHelper.OKCIGDAPKMO.CameraPreObj.BEOBMAFHMNH();
		});
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Invalid branch target*/;
	}
}
