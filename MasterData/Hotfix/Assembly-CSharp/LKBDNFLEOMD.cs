using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKBDNFLEOMD
{
	[CompilerGenerated]
	private sealed class BMCHDLIDGFH
	{
		public GameObject target;

		public LKBDNFLEOMD _003C_003E4__this;

		internal void ILGBFGAKFNG(object _)
		{
			target.KJKHOEOBEPE(JLDANEKNAAH: false);
			_003C_003E4__this.DLHPLKNMPKB = null;
		}

		public BMCHDLIDGFH()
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
	private sealed class PNEHCOAKBEP
	{
		public UnityAction action;

		internal void IMMPDFHIGDH(GameObject _)
		{
			action();
		}

		public PNEHCOAKBEP()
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
	private sealed class EIBGNJNIOAK
	{
		public EventTriggerListener.ADAEIOBCAMB enter;

		public EventTriggerListener.ADAEIOBCAMB exit;

		public EIBGNJNIOAK()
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

		internal void AIOEJGKNPDO(GameObject go)
		{
			enter(go);
		}

		internal void HPDIOCOBFKP(GameObject go)
		{
			exit(go);
		}
	}

	public const string CNDCPGGBKML = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S";

	public const string CEFAKJONKFK = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S";

	public const string BECHIKFJHMD = "UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S";

	public static string PGMOFBHPKDI = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Color_{0}.png";

	private const int ABDJABNBMAF = 2001041;

	private static readonly int OOKEKAKBAPC = Animator.StringToHash("Finding");

	private static readonly int HHFFFELNHFH = Animator.StringToHash("PositionTip");

	private static readonly int GLMGPCNEOFH = Animator.StringToHash("TextTip");

	private MNMCECOGPCE IEPKFGLFABD;

	public Action GPIPHCCKPAL;

	private bool FJAJMFLBEHK;

	private bool CPAJDJIKBNE;

	private RectTransform NJPGBJAHKII;

	private Image ILBBGOPIFED;

	private RectTransform FJPJFPHCHBD;

	private RectTransform JLOHMKHHHNI;

	private Text PCDOGABCNPL;

	private AJKNCHEJGEA DLHPLKNMPKB;

	private string BAMGOLNBBON = string.Empty;

	private bool BMOCHKLNEKI;

	private bool CKCFGEGPFHE;

	private bool ACMJPOEOCEK;

	private long NJMKLEAJNPA;

	private uint JOBIFDLJACM;

	private int OBBKMKLNJCG;

	private string JPKLDHNAAPE;

	private string GAHLJOMOEJF;

	private string PKEOJDINOHJ;

	private string CFMGIJFMIAI;

	private uint MPMCNMAJGNO;

	private bool ABPBCGOFEOB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text JIOAAAFGALC;

	private Text PNDCIAEAIHM;

	private Image BONHHDDAKGA;

	private RectTransform EBLDPAEAPAC;

	private Image JACADCHOLAN;

	private Image CFFOIOGHJHI;

	private RectTransform GCLAMIDCKEG;

	private Image CFLHIJBEADM;

	private Image BBPECDLDOGM;

	private Image CDGHDNJNILD;

	private RectTransform EAKMIDEBFMN;

	private GFButton GNKCLEGAMKL;

	public Button HLKMGIMCGGN;

	private Animator CBEHNDJCPHN;

	private Image FAICLJPBDIH;

	private Image JHNBBBMIOLM;

	private RectTransform JMDKPCJELNJ;

	private RectTransform ODGPDPEGHOJ;

	private ScrollListChild HACCCNOCALC;

	private ScrollListChild KAOKICJIDJH;

	private void ALBGEPMDMEG(GameObject IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			BagItemInputHandler component = IEELGIJIDAL.GetComponent<BagItemInputHandler>();
			if (component != null)
			{
				component.NIJCKENBIHJ();
			}
		}
	}

	private bool GBHHJIBGPIM(HIHIFAFGBPG DMLAAAJAFLL, int LLHOLOLDGHL, string LOFOELMBDBM, string INJBNMNCBMO, string KAMJOLNFACC)
	{
		if (ACMJPOEOCEK && NJMKLEAJNPA == DMLAAAJAFLL.FJLPDJOIEAI && JOBIFDLJACM == DMLAAAJAFLL.KOKKEMABOMA && OBBKMKLNJCG == LLHOLOLDGHL && JPKLDHNAAPE == LOFOELMBDBM && GAHLJOMOEJF == INJBNMNCBMO)
		{
			return PKEOJDINOHJ == KAMJOLNFACC;
		}
		return false;
	}

	private void INDCFEBAIHO()
	{
		DLHPLKNMPKB?.CMDIPCEEPHO();
		DLHPLKNMPKB = null;
	}

	public void PJIAKKIJLAK(uint AJLCFLBNAMA, bool GNBHCCKEFNG, int LLHOLOLDGHL)
	{
		if (!(JMDKPCJELNJ == null))
		{
			JMDKPCJELNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			ODGPDPEGHOJ.KJKHOEOBEPE(!GNBHCCKEFNG);
			LCOLOIGNFJA(AJLCFLBNAMA);
			if (ColorUtility.TryParseHtmlString(GNBHCCKEFNG ? "#f3f87a" : "#6b6e73", out var color))
			{
				JHNBBBMIOLM.color = color;
			}
		}
	}

	private void KCMINILBBPN(UnityAction EKKHGACDHMG)
	{
		PNEHCOAKBEP CS_0024_003C_003E8__locals3 = new PNEHCOAKBEP();
		CS_0024_003C_003E8__locals3.action = EKKHGACDHMG;
		DEOJEILILPC();
		if (!(GNKCLEGAMKL == null) && CS_0024_003C_003E8__locals3.action != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GNKCLEGAMKL).onClick = (GameObject _) =>
			{
				CS_0024_003C_003E8__locals3.action();
			};
		}
	}

	public Transform ELBHMEOONGG()
	{
		return IIOABMACGMK;
	}

	public void DICOGKNDPEN(string MLIFPOFBLAD)
	{
		BAMGOLNBBON = MLIFPOFBLAD ?? string.Empty;
		IGBIICPJJEB();
	}

	private GameObject OKCOMIJPMOL()
	{
		if (!(JLOHMKHHHNI != null))
		{
			return PCDOGABCNPL?.gameObject;
		}
		return JLOHMKHHHNI.gameObject;
	}

	public void NEHHEEHPAOF(EventTriggerListener.ADAEIOBCAMB PIEJCMLCBBL, EventTriggerListener.ADAEIOBCAMB CNAEFEOPFPD)
	{
		ONDGHBICLBJ((GNKCLEGAMKL != null) ? GNKCLEGAMKL.gameObject : IIOABMACGMK?.gameObject, PIEJCMLCBBL, CNAEFEOPFPD);
	}

	private void GJAFLJHPPJC(HIHIFAFGBPG DMLAAAJAFLL, CMEANPILAEG ADLMBONPCGK)
	{
		int num = ((ADLMBONPCGK != null) ? Mathf.Max(0, Mathf.CeilToInt((float)ADLMBONPCGK.GFEEDLACBNG * FMKAKHAGAKA.KJAJPNBIDKD)) : 0);
		int num2 = Mathf.Max(0, DMLAAAJAFLL.FDPOEANBGEB);
		if (num <= 0)
		{
			num = Mathf.Max(1, num2);
		}
		if (num2 <= 0)
		{
			num2 = num;
		}
		int num3 = Mathf.Clamp(DMLAAAJAFLL.GOGJIKLCEGG, 0, num2);
		JHFNPEGILAB(CFLHIJBEADM, 1f);
		JHFNPEGILAB(BBPECDLDOGM, (float)num2 / (float)num);
		JHFNPEGILAB(CDGHDNJNILD, (float)num3 / (float)num);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JIOAAAFGALC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StackAndUse");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		BONHHDDAKGA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Find");
		EBLDPAEAPAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Find");
		JACADCHOLAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rank");
		CFFOIOGHJHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RankBg");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mImg_Icon");
		CFLHIJBEADM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxDurability ");
		BBPECDLDOGM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowMaxDurability ");
		CDGHDNJNILD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NowDurability ");
		EAKMIDEBFMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Select");
		GNKCLEGAMKL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ClickItem");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SelTip");
		CBEHNDJCPHN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESComItem");
		FAICLJPBDIH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FindingQualityBg");
		JHNBBBMIOLM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconPlugin");
		JMDKPCJELNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconPlugin");
		KAOKICJIDJH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_SmallIcon");
		ODGPDPEGHOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PluginDisable");
		HACCCNOCALC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpExtraNum");
	}

	private void MPAOHGMPHDA()
	{
		PCDOGABCNPL = PNDCIAEAIHM;
		JLOHMKHHHNI = ((PCDOGABCNPL != null) ? (PCDOGABCNPL.transform.parent as RectTransform) : null);
		IGBIICPJJEB();
	}

	private void LCDCBBHOHPO(string HJANMMINPGN)
	{
		KAOKICJIDJH.PNIJEOPHBEE();
		LuaBindingNew component = KAOKICJIDJH.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
		if (!(component == null))
		{
			Image image = component.GMBACJEEACH<Image>("mImg_ImgIcon");
			APCFNMEIDEM.NBNDNDEHBBM(HJANMMINPGN, image);
			image.KJKHOEOBEPE(!string.IsNullOrEmpty(HJANMMINPGN));
		}
	}

	private static bool NGKCPEKIMDP(uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if ((dataById == null || dataById.PAPJDGEPNMB != 318) && (dataById == null || dataById.PAPJDGEPNMB != 306) && (dataById == null || dataById.PAPJDGEPNMB != 305))
		{
			if (dataById == null)
			{
				return true;
			}
			return dataById.PAPJDGEPNMB != 316;
		}
		return false;
	}

	private void ONDGHBICLBJ(GameObject IEELGIJIDAL, EventTriggerListener.ADAEIOBCAMB PIEJCMLCBBL, EventTriggerListener.ADAEIOBCAMB CNAEFEOPFPD)
	{
		EIBGNJNIOAK CS_0024_003C_003E8__locals6 = new EIBGNJNIOAK();
		CS_0024_003C_003E8__locals6.enter = PIEJCMLCBBL;
		CS_0024_003C_003E8__locals6.exit = CNAEFEOPFPD;
		if (!(IEELGIJIDAL == null))
		{
			ButtonEventTriggerListener buttonEventTriggerListener = ButtonEventTriggerListener.GMBACJEEACH(IEELGIJIDAL);
			buttonEventTriggerListener.onEnter = ((CS_0024_003C_003E8__locals6.enter != null) ? ((ButtonEventTriggerListener.KLCLKGNOJHB)((GameObject go) =>
			{
				CS_0024_003C_003E8__locals6.enter(go);
			})) : null);
			buttonEventTriggerListener.onExit = ((CS_0024_003C_003E8__locals6.exit != null) ? ((ButtonEventTriggerListener.KLCLKGNOJHB)((GameObject go) =>
			{
				CS_0024_003C_003E8__locals6.exit(go);
			})) : null);
		}
	}

	public void APHONHMEMJG(JCGNEDCDKPI HOEPENOLMLG)
	{
		bool flag = HOEPENOLMLG == JCGNEDCDKPI.Unknown || HOEPENOLMLG == JCGNEDCDKPI.Loading;
		GCLAMIDCKEG.KJKHOEOBEPE(!flag);
		if (IEPKFGLFABD != null)
		{
			IEPKFGLFABD.ANNBDKEDBMP(flag);
		}
		else
		{
			CBEHNDJCPHN.SetBool(OOKEKAKBAPC, flag);
		}
		switch (HOEPENOLMLG)
		{
		case JCGNEDCDKPI.Unknown:
			EBLDPAEAPAC.KJKHOEOBEPE(JLDANEKNAAH: true);
			BONHHDDAKGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case JCGNEDCDKPI.Loading:
			EBLDPAEAPAC.KJKHOEOBEPE(JLDANEKNAAH: true);
			BONHHDDAKGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		case JCGNEDCDKPI.Revealed:
		case JCGNEDCDKPI.Empty:
			EBLDPAEAPAC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	private void NKILIJHLCCM(HIHIFAFGBPG DMLAAAJAFLL, string LOFOELMBDBM, int LLHOLOLDGHL, bool PHDCIMGMGJH)
	{
		string text = ((LOFOELMBDBM.Length > 5) ? (LOFOELMBDBM.Substring(0, 4) + "...") : LOFOELMBDBM);
		string iNJBNMNCBMO = (PHDCIMGMGJH ? MHJIIPMGNOD.POGBFONKPDI(DMLAAAJAFLL.KOKKEMABOMA) : null);
		string text2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(DMLAAAJAFLL.KOKKEMABOMA)?.HJANMMINPGN;
		KAOKICJIDJH.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!GBHHJIBGPIM(DMLAAAJAFLL, LLHOLOLDGHL, text, iNJBNMNCBMO, text2))
		{
			FHODDHCMCML(HIJJGOJLBED: false, AEOOIDECEMO: false);
			LICIPCDLMPO();
			DKBLGOFKPPG(DMLAAAJAFLL.KOKKEMABOMA, PHDCIMGMGJH, iNJBNMNCBMO);
			DCLHIBHKHKB.IADCEMBKBHK(text);
			PMBGODMBEPI(LLHOLOLDGHL);
			LCDCBBHOHPO(text2);
			DDFCHFHMJME(DMLAAAJAFLL, LLHOLOLDGHL, text, iNJBNMNCBMO, text2);
		}
	}

	private void IBMFEGEGPBC(string EFAOABPGIJN, bool KGLHBNLBMMA)
	{
		JIOAAAFGALC.IADCEMBKBHK(EFAOABPGIJN);
		JIOAAAFGALC.transform.parent.KJKHOEOBEPE(KGLHBNLBMMA);
		JIOAAAFGALC.KJKHOEOBEPE(KGLHBNLBMMA);
	}

	private void DDFCHFHMJME(HIHIFAFGBPG DMLAAAJAFLL, int LLHOLOLDGHL, string LOFOELMBDBM, string INJBNMNCBMO, string KAMJOLNFACC)
	{
		NJMKLEAJNPA = DMLAAAJAFLL.FJLPDJOIEAI;
		JOBIFDLJACM = DMLAAAJAFLL.KOKKEMABOMA;
		OBBKMKLNJCG = LLHOLOLDGHL;
		JPKLDHNAAPE = LOFOELMBDBM;
		GAHLJOMOEJF = INJBNMNCBMO;
		PKEOJDINOHJ = KAMJOLNFACC;
		ACMJPOEOCEK = true;
	}

	private void IGBIICPJJEB()
	{
		if (!(PCDOGABCNPL == null))
		{
			bool flag = BMOCHKLNEKI && !string.IsNullOrEmpty(BAMGOLNBBON);
			bool flag2 = !BMOCHKLNEKI && CKCFGEGPFHE;
			Text pCDOGABCNPL = PCDOGABCNPL;
			string fCMKJABEDAA;
			if (flag)
			{
				fCMKJABEDAA = BAMGOLNBBON;
			}
			else
			{
				fCMKJABEDAA = (flag2 ? EBKIANCIKLJ.GMBACJEEACH(2001005) : string.Empty);
			}
			pCDOGABCNPL.IADCEMBKBHK(fCMKJABEDAA);
			if (IEPKFGLFABD == null)
			{
				CBEHNDJCPHN.SetTrigger(GLMGPCNEOFH);
			}
			else if (flag | flag2)
			{
				IEPKFGLFABD.JIAGOAIIOPK(GLMGPCNEOFH);
			}
			INDCFEBAIHO();
			GameObject gameObject = OKCOMIJPMOL();
			gameObject.KJKHOEOBEPE(flag | flag2);
			if (flag)
			{
				KMNHNNOBFFP(gameObject);
			}
		}
	}

	public void HEOPIBHGAOA()
	{
		LGMJPAMGEIM((GNKCLEGAMKL != null) ? GNKCLEGAMKL.gameObject : null);
		LGMJPAMGEIM((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
	}

	public void MHEEICBDOEE()
	{
		IEPKFGLFABD?.Dispose();
		IEPKFGLFABD = null;
		KMDGDNEJLJH();
		GJJDFMJHOAH();
		HEOPIBHGAOA();
		JCGCMCJOGHG();
		GFOONNFMCBJ();
		CPAJDJIKBNE = false;
	}

	private void KMNHNNOBFFP(GameObject IEELGIJIDAL)
	{
		BMCHDLIDGFH CS_0024_003C_003E8__locals4 = new BMCHDLIDGFH();
		CS_0024_003C_003E8__locals4.target = IEELGIJIDAL;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		DLHPLKNMPKB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object _) =>
		{
			CS_0024_003C_003E8__locals4.target.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4._003C_003E4__this.DLHPLKNMPKB = null;
		});
	}

	public void OAPEBNKPMFN()
	{
		OPFLBMNPHLJ();
	}

	public void LIBKGMFCEMC(bool IDJOLHPECMD)
	{
		CKCFGEGPFHE = IDJOLHPECMD;
		IGBIICPJJEB();
	}

	public void FHODDHCMCML(bool HIJJGOJLBED, bool AEOOIDECEMO)
	{
		bool flag = HIJJGOJLBED | AEOOIDECEMO;
		if (flag && ILBBGOPIFED != null)
		{
			string text = (HIJJGOJLBED ? "Ammo" : "QuickSlot");
			if (CFMGIJFMIAI != text)
			{
				APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_" + text, ILBBGOPIFED);
				CFMGIJFMIAI = text;
			}
			ILBBGOPIFED.raycastTarget = false;
		}
		NJPGBJAHKII.KJKHOEOBEPE(flag);
	}

	public void OHHNGGFHFCB(object AGFOOEIJDHF, object EOGMPOAMPEK, MFKKHHCPBEP OPIJMIMINBF, MFKKHHCPBEP DPBOAECAGAB, MFKKHHCPBEP LFHHOFIHNNE, MFKKHHCPBEP HOIFFIIGKMB, MFKKHHCPBEP KJGAILHNPNC)
	{
		if (!(GNKCLEGAMKL == null))
		{
			DEOJEILILPC();
			NDLHFNJLHBP(GNKCLEGAMKL.gameObject, AGFOOEIJDHF, EOGMPOAMPEK, LFHHOFIHNNE, HOIFFIIGKMB, KJGAILHNPNC, OPIJMIMINBF, DPBOAECAGAB);
		}
	}

	private void DEOJEILILPC()
	{
		ButtonEventTriggerListener buttonEventTriggerListener = ((GNKCLEGAMKL != null) ? GNKCLEGAMKL.GetComponent<ButtonEventTriggerListener>() : null);
		if (!(buttonEventTriggerListener == null))
		{
			buttonEventTriggerListener.onClick = null;
			buttonEventTriggerListener.MODICEEOPPK();
		}
	}

	private static void JHFNPEGILAB(Image HOLIGFLIEDK, float ADJPNLHAAGF)
	{
		if (HOLIGFLIEDK != null)
		{
			HOLIGFLIEDK.fillAmount = Mathf.Clamp01(ADJPNLHAAGF);
		}
	}

	public void OGNEDGOGBLG(int CCFNJIAIHMB)
	{
		if (!(HACCCNOCALC == null))
		{
			HACCCNOCALC.PNIJEOPHBEE();
			HACCCNOCALC.KJKHOEOBEPE(JLDANEKNAAH: true);
			Transform transform = HACCCNOCALC.JBJILGPFMHJ();
			((transform != null) ? transform.GetComponentInChildren<Text>(includeInactive: true) : null).IADCEMBKBHK($"x{CCFNJIAIHMB}");
		}
	}

	public void KAEKFEPMOGF(bool ECACABAAFDJ)
	{
		BMOCHKLNEKI = ECACABAAFDJ;
		EAKMIDEBFMN.KJKHOEOBEPE(ECACABAAFDJ);
		IGBIICPJJEB();
	}

	public void HPEFPJAPHLK(bool BMMJHEOAJAC)
	{
		GCLAMIDCKEG.transform.parent.KJKHOEOBEPE(BMMJHEOAJAC);
		JACADCHOLAN.transform.parent.KJKHOEOBEPE(BMMJHEOAJAC);
		JIOAAAFGALC.transform.KJKHOEOBEPE(BMMJHEOAJAC);
		DCLHIBHKHKB.transform.parent.KJKHOEOBEPE(BMMJHEOAJAC);
	}

	private void DKBLGOFKPPG(uint KOKKEMABOMA, bool PHDCIMGMGJH, string INJBNMNCBMO)
	{
		Image component = GCLAMIDCKEG.GetComponent<Image>();
		if (PHDCIMGMGJH)
		{
			APCFNMEIDEM.CMJHGGJAGLG(INJBNMNCBMO, component, LEMLBJJJKHP: true, null);
		}
		else
		{
			APCFNMEIDEM.NCMKDNJHOKF(KOKKEMABOMA, component);
		}
	}

	private void LGMJPAMGEIM(GameObject IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			ButtonEventTriggerListener component = IEELGIJIDAL.GetComponent<ButtonEventTriggerListener>();
			if (!(component == null))
			{
				component.onEnter = null;
				component.onExit = null;
			}
		}
	}

	private void GGECNCEKCID(HIHIFAFGBPG DMLAAAJAFLL, CMEANPILAEG ADLMBONPCGK)
	{
		bool flag = ADLMBONPCGK != null && ADLMBONPCGK.GFEEDLACBNG != 0 && DMLAAAJAFLL.FDPOEANBGEB > 0;
		int num = DMLAAAJAFLL.BKBLEEBPCHI ?? DMLAAAJAFLL.GOGJIKLCEGG;
		FJPJFPHCHBD.KJKHOEOBEPE(flag && num <= 0);
	}

	private void DAMMLCJJALL()
	{
		EAKMIDEBFMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		FJPJFPHCHBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		FHODDHCMCML(HIJJGOJLBED: false, AEOOIDECEMO: false);
	}

	private void OPFLBMNPHLJ()
	{
		if (GNKCLEGAMKL != null && GPIPHCCKPAL != null)
		{
			GPIPHCCKPAL?.Invoke();
		}
	}

	private void NDLHFNJLHBP(GameObject IEELGIJIDAL, object AGFOOEIJDHF, object EOGMPOAMPEK, MFKKHHCPBEP LFHHOFIHNNE, MFKKHHCPBEP HOIFFIIGKMB, MFKKHHCPBEP KJGAILHNPNC, MFKKHHCPBEP OPIJMIMINBF, MFKKHHCPBEP DPBOAECAGAB)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0006: Stack underflow*/ > 7L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ != /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0027: Unknown opcode: 0xB1*/;
	}

	public void MLOEJCNOIFK(UnityAction EKKHGACDHMG)
	{
		KCMINILBBPN(EKKHGACDHMG);
	}

	public void OJAMDONABBB(bool KGLHBNLBMMA, bool FFGFCELMNJH, bool PBKIFHNHAEO = false)
	{
		HLKMGIMCGGN.transform.parent.KJKHOEOBEPE(KGLHBNLBMMA);
		HLKMGIMCGGN.gameObject.KJKHOEOBEPE(KGLHBNLBMMA);
		HLKMGIMCGGN.interactable = KGLHBNLBMMA & FFGFCELMNJH;
		PHKKGLOJNMD(KGLHBNLBMMA && !PBKIFHNHAEO, KGLHBNLBMMA & PBKIFHNHAEO, (!FFGFCELMNJH) ? 1 : 0);
	}

	public void LICIPCDLMPO()
	{
		JMDKPCJELNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void PMBGODMBEPI(int LLHOLOLDGHL)
	{
		APCFNMEIDEM.NBNDNDEHBBM(string.Format(PGMOFBHPKDI, LLHOLOLDGHL), JACADCHOLAN);
		if (FAICLJPBDIH != null)
		{
			FAICLJPBDIH.color = APCFNMEIDEM.DIEPFFBDJAJ(LLHOLOLDGHL);
		}
	}

	private void EGOFGKOKMDB(bool KGLHBNLBMMA)
	{
		((CFLHIJBEADM != null) ? CFLHIJBEADM.transform.parent.parent : null).KJKHOEOBEPE(KGLHBNLBMMA);
	}

	public void MFCJPDELFJN()
	{
		PHKKGLOJNMD(OKAFLAIHFNM: true, LKBJICJMKGK: false, 0);
		if (IEPKFGLFABD != null)
		{
			IEPKFGLFABD.JIAGOAIIOPK(HHFFFELNHFH);
		}
		else
		{
			CBEHNDJCPHN.SetTrigger(HHFFFELNHFH);
		}
	}

	private void LCOLOIGNFJA(uint AJLCFLBNAMA)
	{
		if (!ABPBCGOFEOB || MPMCNMAJGNO != AJLCFLBNAMA)
		{
			switch (AJLCFLBNAMA)
			{
			case 1u:
				APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Helmet_S", JHNBBBMIOLM);
				break;
			case 2u:
				APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Armor_S", JHNBBBMIOLM);
				break;
			case 3u:
				APCFNMEIDEM.NBNDNDEHBBM("UIRes/Atlas/ES/PlayerDetails/Img_ESPlugin_Bag_S", JHNBBBMIOLM);
				break;
			}
			MPMCNMAJGNO = AJLCFLBNAMA;
			ABPBCGOFEOB = true;
		}
	}

	private void KMDGDNEJLJH()
	{
		DEOJEILILPC();
		GPIPHCCKPAL = null;
	}

	internal GameObject FDKJEJEPPAC()
	{
		if (!(GNKCLEGAMKL != null))
		{
			return null;
		}
		return GNKCLEGAMKL.gameObject;
	}

	public void AGBIEHDPONB(HIHIFAFGBPG DMLAAAJAFLL, Action EKKHGACDHMG, bool CNJBCCCDDJN = false, bool AKCGDMPJNAA = false, bool EEMCCEPDFDD = false)
	{
		KMDGDNEJLJH();
		CPAJDJIKBNE = EEMCCEPDFDD;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DMLAAAJAFLL.KOKKEMABOMA);
		if (dataById == null)
		{
			LCNJNEGCMOP(DMLAAAJAFLL.KOKKEMABOMA);
			return;
		}
		DCLHIBHKHKB.KJKHOEOBEPE(!CNJBCCCDDJN);
		FGOILOGKDCJ(DMLAAAJAFLL, AKCGDMPJNAA);
		NKILIJHLCCM(DMLAAAJAFLL, dataById.MOLMKCBPIAH.EFBNCCHMFCE, dataById.IILPPJKCLIO, dataById.PAPJDGEPNMB == 337);
		GPIPHCCKPAL = EKKHGACDHMG;
		IGBIICPJJEB();
	}

	private void FGOILOGKDCJ(HIHIFAFGBPG DMLAAAJAFLL, bool AKCGDMPJNAA)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(DMLAAAJAFLL.KOKKEMABOMA);
		bool flag = DMLAAAJAFLL.FDPOEANBGEB > 0 || DMLAAAJAFLL.GOGJIKLCEGG > 0;
		bool flag2 = (!CPAJDJIKBNE && !AKCGDMPJNAA) & flag;
		if (CPAJDJIKBNE)
		{
			IBMFEGEGPBC(DMLAAAJAFLL.INBEPFFJIJG.ToString(), KGLHBNLBMMA: true);
		}
		else if (AKCGDMPJNAA)
		{
			float num = LMIMEOGFKEI(DMLAAAJAFLL);
			IBMFEGEGPBC(NBINNALDCNN(num), num > 0f);
		}
		else
		{
			bool kGLHBNLBMMA = !flag && NGKCPEKIMDP(DMLAAAJAFLL.KOKKEMABOMA);
			IBMFEGEGPBC(DMLAAAJAFLL.INBEPFFJIJG.ToString(), kGLHBNLBMMA);
		}
		EGOFGKOKMDB(flag2);
		if (flag2)
		{
			GJAFLJHPPJC(DMLAAAJAFLL, dataById);
		}
		GGECNCEKCID(DMLAAAJAFLL, dataById);
	}

	public LKBDNFLEOMD(Transform IIHMKDNGOAA, JJDOKEJBKHO OJFLFCPMKAM = null)
	{
		GCKMBGAJJEN(IIHMKDNGOAA);
		if (OJFLFCPMKAM != null)
		{
			IEPKFGLFABD = new MNMCECOGPCE(CBEHNDJCPHN, OJFLFCPMKAM);
		}
		DAMMLCJJALL();
		MPAOHGMPHDA();
	}

	private static float LMIMEOGFKEI(HIHIFAFGBPG DMLAAAJAFLL)
	{
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(DMLAAAJAFLL.KOKKEMABOMA);
		if (dataById == null)
		{
			return 0f;
		}
		float num = ALMJMCHMEGB.FCGCAEFJEJL(dataById) * (float)Mathf.Max(1, DMLAAAJAFLL.INBEPFFJIJG);
		if (DMLAAAJAFLL.MLMJINPDLGI != 0)
		{
			CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(DMLAAAJAFLL.MLMJINPDLGI);
			if (dataById2 != null)
			{
				num += ALMJMCHMEGB.FCGCAEFJEJL(dataById2);
			}
		}
		return num / 1000f;
	}

	public void JKCJGKGKKHN(int CCFNJIAIHMB, bool KGLHBNLBMMA = true)
	{
		EGOFGKOKMDB(KGLHBNLBMMA: false);
		JIOAAAFGALC.supportRichText = true;
		IBMFEGEGPBC((CCFNJIAIHMB > 0) ? CCFNJIAIHMB.ToString() : "<color=#FF5E41>0</color>", KGLHBNLBMMA);
	}

	private void GFOONNFMCBJ()
	{
		INDCFEBAIHO();
		BAMGOLNBBON = string.Empty;
		BMOCHKLNEKI = false;
		CKCFGEGPFHE = false;
		EAKMIDEBFMN.KJKHOEOBEPE(JLDANEKNAAH: false);
		OKCOMIJPMOL().KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void GCKMBGAJJEN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NJPGBJAHKII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconTips");
		ILBBGOPIFED = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconType");
		FJPJFPHCHBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBroken");
	}

	private void LCNJNEGCMOP(uint KOKKEMABOMA)
	{
		ACMJPOEOCEK = false;
		FHODDHCMCML(HIJJGOJLBED: false, AEOOIDECEMO: false);
		LICIPCDLMPO();
		APCFNMEIDEM.NCMKDNJHOKF(KOKKEMABOMA, GCLAMIDCKEG.GetComponent<Image>());
	}

	public void FDCFJGFDDIL(HIHIFAFGBPG DMLAAAJAFLL, bool AKCGDMPJNAA)
	{
		if (DMLAAAJAFLL.AFFJPPPMDLD)
		{
			FGOILOGKDCJ(DMLAAAJAFLL, AKCGDMPJNAA);
		}
	}

	public void GJJDFMJHOAH()
	{
		ALBGEPMDMEG((GNKCLEGAMKL != null) ? GNKCLEGAMKL.gameObject : null);
		ALBGEPMDMEG((IIOABMACGMK != null) ? IIOABMACGMK.gameObject : null);
	}

	private static string NBINNALDCNN(float GPMCLGBFCBO)
	{
		if (GPMCLGBFCBO <= 0f)
		{
			return string.Empty;
		}
		string text = GPMCLGBFCBO.ToString("0.##") + "kg";
		if ((float)LKPKEOCIFAI.PBKDJDIEMAG.HBAJGDMDGKL <= GPMCLGBFCBO * 1000f)
		{
			text = "<color=#FF5E41>" + text + "</color>";
		}
		return text;
	}

	public void DBHCDCBJAFO()
	{
		KCMINILBBPN(OPFLBMNPHLJ);
	}

	private void JCGCMCJOGHG()
	{
		ACMJPOEOCEK = false;
		ABPBCGOFEOB = false;
		CFMGIJFMIAI = null;
		FHODDHCMCML(HIJJGOJLBED: false, AEOOIDECEMO: false);
	}

	private void PHKKGLOJNMD(bool OKAFLAIHFNM, bool LKBJICJMKGK, int NDMNMGOMDAJ)
	{
		LuaBindingNew component = HLKMGIMCGGN.GetComponent<LuaBindingNew>();
		RectTransform aAKDAINNPBB = component.GMBACJEEACH<RectTransform>("mTrans_ESSelTipBlack");
		TextImgColorList textImgColorList = component.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ESSelTipMask");
		RectTransform aAKDAINNPBB2 = component.GMBACJEEACH<RectTransform>("mTrans_ESSelTargetMask");
		aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
		textImgColorList.KJKHOEOBEPE(OKAFLAIHFNM);
		aAKDAINNPBB2.KJKHOEOBEPE(LKBJICJMKGK);
		if (textImgColorList != null)
		{
			textImgColorList.JPMGGLICMPB(NDMNMGOMDAJ);
		}
	}
}
