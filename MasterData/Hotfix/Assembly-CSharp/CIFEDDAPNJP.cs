using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CIFEDDAPNJP
{
	private readonly List<CKDBDGAELKE> OPHEBBEANBE = new List<CKDBDGAELKE>();

	private readonly List<CKDBDGAELKE> BHDBKPANMFL = new List<CKDBDGAELKE>();

	private KIELLPBKGLM HAJPLMHKHJE;

	private int NMJGIKODDBJ;

	private uint MCKCBHMFNGJ;

	private bool KLILIADCKOI;

	private UIWeaponModelParameters ADLKMGNCJNE;

	private Image FIPOBKMHLGI;

	private GameObject PPFFIPNIGAE;

	private bool AGBMFIGNJHM;

	private AJKNCHEJGEA GFOCCBGJCAC;

	private bool LIEKKLCBHPB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private SuperGridScrollerController PLPBJGOMMGH;

	private Component EBJCKPKBDIG;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private Text PLNEHMHDDDJ;

	private Image OLLHFPJANGP;

	private Text EOIALOAHDKN;

	private RectTransform KPBEMBFHNLD;

	private RectTransform NNLEBKJHGIB;

	private RectTransform AIBPAPMHDBE;

	private GFButton COGODCCAHMB;

	private Animator IPIKCNCHHGC;

	private RectTransform LKDKLHKAMEL;

	private Text BALPIFAECBK;

	private GFButton ALCNDGNNJGF;

	private Button KCEBHAJOLFC;

	private RectTransform IHPLCLABJPD;

	private Animator KNLOEPNJDIK;

	private Image EPNDHDGKCMD;

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	public void MHEEICBDOEE()
	{
		MDOOAFMLMFD();
		FPLICBKKEGM();
		AGBMFIGNJHM = false;
		HAJPLMHKHJE = null;
		BHDBKPANMFL.Clear();
		OPHEBBEANBE.Clear();
		KLILIADCKOI = false;
		EBFBFGEPFGP();
	}

	private void PFICLEPBOCG()
	{
		IADCFBGBEMO?.FCHGPGONDMM(KGLHBNLBMMA: true);
		IADCFBGBEMO?.PFICLEPBOCG();
	}

	private void FPLICBKKEGM()
	{
		LIEKKLCBHPB = false;
		IADCFBGBEMO?.JLEAHLJEMLC();
		IADCFBGBEMO?.ANGBPAOJLPO();
		NGFLGLHOMDG();
		LBFEKKAGJNJ();
	}

	private void DPPLMCHMJPC(GameObject PJIBLJBPEAO)
	{
		if (MCKCBHMFNGJ != 0)
		{
			uint num = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(MCKCBHMFNGJ, ignoreEmpty: true)?.OMPKIALFHKL ?? 0;
			if (num != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESFormationWeaponPanelV2, new MNDNNNEEHMK.HGBHHONGIBH
				{
					GLMHFKJLMDP = num,
					JJBCLCOGGMF = MCKCBHMFNGJ
				});
			}
		}
	}

	private void PMFFLGMCKPK(NBKJEELCDOO DNEIMDPHAFN)
	{
		bool flag = DNEIMDPHAFN != null && !string.IsNullOrEmpty(DNEIMDPHAFN.HJANMMINPGN);
		EPNDHDGKCMD.KJKHOEOBEPE(flag);
		if (flag && !(EPNDHDGKCMD == null))
		{
			EPNDHDGKCMD.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB(DNEIMDPHAFN.HJANMMINPGN));
		}
	}

	private void ICAMHLAKDGH()
	{
		DGBOGOPLBBG();
		PFICLEPBOCG();
	}

	private void CEHEEIHPJFG(GameObject PJIBLJBPEAO)
	{
		KLILIADCKOI = !KLILIADCKOI;
		EBFBFGEPFGP();
		BPHMMIKDGFP(JBAMHDNECDH: true);
		OHLDDIEAHLK();
	}

	private void DGBOGOPLBBG()
	{
		GameObject gameObject = IADCFBGBEMO?.CMPJKPJFDBN;
		if (gameObject == null)
		{
			return;
		}
		PPFFIPNIGAE = gameObject.transform.Find("UICharacterCamera/3DCanvas")?.gameObject;
		if (!(PPFFIPNIGAE == null))
		{
			FIPOBKMHLGI = PPFFIPNIGAE.transform.Find("Panel")?.GetComponent<Image>();
			if (!(FIPOBKMHLGI == null))
			{
				FIPOBKMHLGI.transform.Find("Mask").KJKHOEOBEPE(JLDANEKNAAH: false);
				FIPOBKMHLGI.sprite = Singleton<JIHMNDGPNMF>.Instance.CMOFDBMNOHJ("Img_ESHandbookWeapon_Bg");
				KBEBLHEANKM.CKHENGIOEJI(PPFFIPNIGAE.transform, KBEBLHEANKM.HFBHJCMDEBI);
				PPFFIPNIGAE.SetActive(value: true);
				IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: true);
			}
		}
	}

	public void OOHAOLOIPKE()
	{
		if (LIEKKLCBHPB)
		{
			LIEKKLCBHPB = false;
			AGBMFIGNJHM = true;
			return;
		}
		AGBMFIGNJHM = true;
		ICAMHLAKDGH();
		if (BHDBKPANMFL.Count == 0)
		{
			OPNBGJEPPDE();
		}
		else
		{
			AIFJJKOPINP();
		}
	}

	public void NGFLGLHOMDG()
	{
		if (!LIEKKLCBHPB)
		{
			AGBMFIGNJHM = false;
			OPNBGJEPPDE();
		}
	}

	private void LBNNACLANJO()
	{
		bool flag = BHDBKPANMFL.Count == 0;
		bool flag2 = !flag && Singleton<MHJIIPMGNOD>.Instance.IPBNPGAANND(MCKCBHMFNGJ);
		EBJCKPKBDIG.KJKHOEOBEPE(flag);
		NNLEBKJHGIB.KJKHOEOBEPE(flag);
		LKDKLHKAMEL.KJKHOEOBEPE(!flag);
		KPBEMBFHNLD.KJKHOEOBEPE(!flag && !flag2);
		AIBPAPMHDBE.KJKHOEOBEPE(!flag);
		if (flag)
		{
			EPNDHDGKCMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PPJPFLNBPGF();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PLPBJGOMMGH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpGunList");
		EBJCKPKBDIG = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_GrpLeftEmpty");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		PLNEHMHDDDJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Own");
		OLLHFPJANGP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Head");
		EOIALOAHDKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Season");
		KPBEMBFHNLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightLock");
		NNLEBKJHGIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightEmpty");
		AIBPAPMHDBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightNormal");
		COGODCCAHMB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Switch");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Switch");
		LKDKLHKAMEL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeftGunList");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		ALCNDGNNJGF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Story");
		KCEBHAJOLFC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_goto");
		IHPLCLABJPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Goto");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		EPNDHDGKCMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SeasonIcon");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!IDJOLHPECMD)
		{
			FPLICBKKEGM();
		}
	}

	private void BPHMMIKDGFP(bool JBAMHDNECDH, uint ANEOKNGJPHP = 0u)
	{
		uint num = ((ANEOKNGJPHP != 0) ? ANEOKNGJPHP : (JBAMHDNECDH ? MCKCBHMFNGJ : 0u));
		BHDBKPANMFL.Clear();
		for (int i = 0; i < OPHEBBEANBE.Count; i++)
		{
			CKDBDGAELKE cKDBDGAELKE = OPHEBBEANBE.get_Item(i);
			if (!KLILIADCKOI || Singleton<MHJIIPMGNOD>.Instance.IPBNPGAANND(cKDBDGAELKE.CHNGIMPJNKH))
			{
				BHDBKPANMFL.Add(cKDBDGAELKE);
			}
		}
		HAJPLMHKHJE = null;
		NMJGIKODDBJ = 0;
		MCKCBHMFNGJ = 0u;
		if (BHDBKPANMFL.Count == 0)
		{
			if (PLPBJGOMMGH != null)
			{
				PLPBJGOMMGH.NDHGHLJMJKB = 0;
				PLPBJGOMMGH.OOBMAFNFHCM();
			}
			ICAMHLAKDGH();
			OPNBGJEPPDE();
			LBNNACLANJO();
			return;
		}
		int num2 = 0;
		if (num != 0)
		{
			for (int j = 0; j < BHDBKPANMFL.Count; j++)
			{
				if (BHDBKPANMFL.get_Item(j).CHNGIMPJNKH == num)
				{
					num2 = j;
					break;
				}
			}
		}
		NMJGIKODDBJ = num2;
		MCKCBHMFNGJ = BHDBKPANMFL.get_Item(num2).CHNGIMPJNKH;
		if (PLPBJGOMMGH != null)
		{
			PLPBJGOMMGH.NDHGHLJMJKB = BHDBKPANMFL.Count;
			PLPBJGOMMGH.OOBMAFNFHCM();
			if (num2 > 0)
			{
				PLPBJGOMMGH.CHMBEHKCGJE(num2, IBNEEGGFFAD: false);
			}
		}
		NHDMAFCHFIK(num2, HAJPLMHKHJE);
	}

	private void PPJPFLNBPGF()
	{
		bool jLDANEKNAAH = BHDBKPANMFL.Count > 0 && MHJIIPMGNOD.FIDPJOBHOFA(MCKCBHMFNGJ) && Singleton<MHJIIPMGNOD>.Instance.IPBNPGAANND(MCKCBHMFNGJ);
		IHPLCLABJPD.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void AIFJJKOPINP()
	{
		if (MCKCBHMFNGJ != 0)
		{
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(MCKCBHMFNGJ);
			if (dataById != null)
			{
				uint eICKOKPLAJM = dataById.HPHLNJKNOOL;
				CKDBDGAELKE dataById2 = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(MCKCBHMFNGJ, ignoreEmpty: true);
				CCLIEPEBJPB gCJKPDLBMCJ = ((dataById2 == null) ? HKBNEAIHIGM(eICKOKPLAJM) : HKBNEAIHIGM(eICKOKPLAJM, dataById2.HPCACJFFBEO));
				UIWeaponModelParameters oIPNMIIEPGM = JFLACFJJPJJ(gCJKPDLBMCJ);
				IADCFBGBEMO?.AIFJJKOPINP(gCJKPDLBMCJ, oIPNMIIEPGM, HOOEMEJEBBK: false, HJLGCBDDHKM: false, DMDLDAAANGE: true);
			}
		}
	}

	private void MDOOAFMLMFD()
	{
		if (GFOCCBGJCAC != null)
		{
			GFOCCBGJCAC.OFCHJEBIIKP();
			GFOCCBGJCAC = null;
		}
	}

	public CIFEDDAPNJP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (PLPBJGOMMGH != null)
		{
			PLPBJGOMMGH.FNDPOPNPFMI = KFPHNKPNIPP;
			PLPBJGOMMGH.PLPAJEHLGFB = IBKHNIKNMJB;
		}
		if (COGODCCAHMB != null)
		{
			COGODCCAHMB.HNHNMLLJGOI(CEHEEIHPJFG);
		}
		if (ALCNDGNNJGF != null)
		{
			ALCNDGNNJGF.HNHNMLLJGOI(LEPGFFBCOOF);
		}
		if (KCEBHAJOLFC != null)
		{
			KCEBHAJOLFC.HNHNMLLJGOI(DPPLMCHMJPC);
		}
		EBFBFGEPFGP();
	}

	public void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		KIELLPBKGLM iMBDBDFDNLH = new KIELLPBKGLM(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void BFDCJDIGGLP()
	{
		if (MCKCBHMFNGJ == 0)
		{
			return;
		}
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(MCKCBHMFNGJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(MCKCBHMFNGJ);
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.KOPEKKOAHAD);
		if (dataById2 == null || dataById3 == null)
		{
			return;
		}
		DCLHIBHKHKB.text = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
		AFNLIALJFKH dataById4 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(MCKCBHMFNGJ, ignoreEmpty: true);
		if (BALPIFAECBK != null)
		{
			BALPIFAECBK.text = ((dataById4 != null) ? dataById4.LFGKLDPELDJ.EFBNCCHMFCE : dataById2.BDMPMGPJDOH.EFBNCCHMFCE);
		}
		bool flag = Singleton<MHJIIPMGNOD>.Instance.IPBNPGAANND(MCKCBHMFNGJ);
		AEAEMNGPIFA.KJKHOEOBEPE(flag);
		if (flag)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<MHJIIPMGNOD>.Instance.ENOEFHFPBPA(MCKCBHMFNGJ));
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(2024003, $"{dateTime.Year}/{dateTime.Month:00}/{dateTime.Day:00}");
		}
		OLLHFPJANGP.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(dataById.KOPEKKOAHAD));
		PLNEHMHDDDJ.text = HOMJKCMHFCE.OEFJKLGKDEC(2024004, "<color=#ffaf30>" + dataById3.MOLMKCBPIAH.EFBNCCHMFCE + "</color>");
		LKPKEOCIFAI.EOKMMELMKFM.ForcePreLoadAll();
		List<NBKJEELCDOO> list = LKPKEOCIFAI.EOKMMELMKFM.GetList();
		NBKJEELCDOO nBKJEELCDOO = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).EPIJCEOKLOE == MCKCBHMFNGJ)
			{
				nBKJEELCDOO = list.get_Item(i);
				break;
			}
		}
		EOIALOAHDKN.text = HOMJKCMHFCE.OEFJKLGKDEC(2024011, (nBKJEELCDOO != null) ? nBKJEELCDOO.FHPHNGLNHEF : string.Empty);
		PMFFLGMCKPK(nBKJEELCDOO);
	}

	private void LBFEKKAGJNJ()
	{
		PPFFIPNIGAE?.SetActive(value: false);
		FIPOBKMHLGI = null;
		PPFFIPNIGAE = null;
		IADCFBGBEMO?.NODKDPDFPGD(ECACABAAFDJ: false);
	}

	[CompilerGenerated]
	private void LHHCCDMHGOD(object BPHHALPPCME)
	{
		GFOCCBGJCAC = null;
		if (IPIKCNCHHGC != null)
		{
			IPIKCNCHHGC.SetBool("Bool", value: true);
		}
	}

	private void EBFBFGEPFGP()
	{
		MDOOAFMLMFD();
		if (IPIKCNCHHGC == null)
		{
			return;
		}
		if (!KLILIADCKOI)
		{
			IPIKCNCHHGC.SetBool("Bool", value: false);
			return;
		}
		GFOCCBGJCAC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			GFOCCBGJCAC = null;
			if (IPIKCNCHHGC != null)
			{
				IPIKCNCHHGC.SetBool("Bool", value: true);
			}
		});
	}

	private void LEPGFFBCOOF(GameObject PJIBLJBPEAO)
	{
		if (MCKCBHMFNGJ != 0)
		{
			LIEKKLCBHPB = true;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESHandbookGunStoryDialog, MCKCBHMFNGJ);
		}
	}

	private void CDFIJMLHHGD()
	{
		if (!(ADLKMGNCJNE == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
			ADLKMGNCJNE = null;
		}
	}

	private UIWeaponModelParameters JFLACFJJPJJ(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		UIWeaponModelParametersController.FDCLJMGBONH fDCLJMGBONH = (UIWeaponModelParametersController.FDCLJMGBONH)GCJKPDLBMCJ.NLCEOGLCJCH;
		uint num = GCJKPDLBMCJ.HGMCBKNLAEM.LIAKJDDNDCD();
		string lJOKKHADJFE = string.Concat(UIWeaponModelParametersController.parametersSavePath, fDCLJMGBONH, "_", num, ".asset");
		if (ADLKMGNCJNE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
		}
		ADLKMGNCJNE = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UIWeaponModelParameters>(lJOKKHADJFE);
		return ADLKMGNCJNE;
	}

	private unsafe CCLIEPEBJPB HKBNEAIHIGM(uint EICKOKPLAJM, uint JCLIANGLPBP = 0u)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I8, but got Unknown
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > -32)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0011: Stack underflow*/;
		/*Error near IL_0011: Unknown opcode: 0x24*/;
	}

	private void OPNBGJEPPDE()
	{
		IADCFBGBEMO?.LDKOOJIPNPH();
		CDFIJMLHHGD();
	}

	public void OOBMAFNFHCM(uint JJBCLCOGGMF = 0u)
	{
		KLILIADCKOI = false;
		OPHEBBEANBE.Clear();
		LKPKEOCIFAI.GDHEPFAPLCC.ForcePreLoadAll();
		LKPKEOCIFAI.LJMPJECCEHB.ForcePreLoadAll();
		List<IGNLPDCKGJD> list = LKPKEOCIFAI.GDHEPFAPLCC.GetList();
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i) != null && list.get_Item(i).IHCHOJFOAAJ != 0)
				{
					CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(list.get_Item(i).IHCHOJFOAAJ, ignoreEmpty: true);
					if (dataById != null && dataById.CHNGIMPJNKH != 0)
					{
						OPHEBBEANBE.Add(dataById);
					}
				}
			}
		}
		int num = 0;
		for (int j = 0; j < OPHEBBEANBE.Count; j++)
		{
			if (Singleton<MHJIIPMGNOD>.Instance.IPBNPGAANND(OPHEBBEANBE.get_Item(j).CHNGIMPJNKH))
			{
				num++;
			}
		}
		if (ALECGJNLLNK != null)
		{
			ALECGJNLLNK.text = $"<color=#f06034>{num}</color>/{OPHEBBEANBE.Count}";
		}
		BPHMMIKDGFP(JBAMHDNECDH: false, JJBCLCOGGMF);
		EBFBFGEPFGP();
	}

	private void FBGMFEEFKOI(KIELLPBKGLM OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			bool flag = OIAPNLFMIFI.COACHGFPJNP != NMJGIKODDBJ;
			NHDMAFCHFIK(OIAPNLFMIFI.COACHGFPJNP, OIAPNLFMIFI);
			if (flag)
			{
				OHLDDIEAHLK();
			}
		}
	}

	private void NHDMAFCHFIK(int JFDBEBMJNEE, KIELLPBKGLM OIAPNLFMIFI = null)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BHDBKPANMFL.Count)
		{
			if (OIAPNLFMIFI != null && OIAPNLFMIFI != HAJPLMHKHJE)
			{
				HAJPLMHKHJE?.NKKEJDKGIKJ(GFDABLKFBKG: false);
				HAJPLMHKHJE = OIAPNLFMIFI;
			}
			HAJPLMHKHJE?.NKKEJDKGIKJ(GFDABLKFBKG: true);
			NMJGIKODDBJ = JFDBEBMJNEE;
			MCKCBHMFNGJ = BHDBKPANMFL.get_Item(JFDBEBMJNEE).CHNGIMPJNKH;
			if (MHJIIPMGNOD.IHMOBOBAHDN(MCKCBHMFNGJ))
			{
				HAJPLMHKHJE?.GAJPOBELNHI();
				Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("ESHandbookInternalRedRoot/ESHandbook_Gun_Root");
			}
			ICAMHLAKDGH();
			if (AGBMFIGNJHM)
			{
				AIFJJKOPINP();
			}
			BFDCJDIGGLP();
			LBNNACLANJO();
		}
	}

	private void OHLDDIEAHLK()
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("Switch");
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is KIELLPBKGLM kIELLPBKGLM)
		{
			kIELLPBKGLM.PKBKGFGNFBL(BHDBKPANMFL.get_Item(JFDBEBMJNEE), JFDBEBMJNEE, FBGMFEEFKOI);
			if (JFDBEBMJNEE == NMJGIKODDBJ)
			{
				HAJPLMHKHJE = kIELLPBKGLM;
				HAJPLMHKHJE.NKKEJDKGIKJ(GFDABLKFBKG: true);
			}
		}
	}
}
