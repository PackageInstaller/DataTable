using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGHELPOPBDP : KKHHKPCKKKO
{
	public enum BNDAEIADJFA
	{
		Weapon = 1,
		WeaponPart,
		Support
	}

	[CompilerGenerated]
	private sealed class KHNLEMCDDPN
	{
		public PGHELPOPBDP _003C_003E4__this;

		public bool useSkin;

		public bool showPop;

		public KHNLEMCDDPN()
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

		internal void BAFBCNJMPFF(int no)
		{
			_003C_003E4__this.GCJKPDLBMCJ.OLEDCHBCNBE = (_003C_003E4__this.EEIIGLMIPPJ.MDBMCIMKNMK == 2) | useSkin;
			if (showPop)
			{
				string text = HOMJKCMHFCE.OEFJKLGKDEC(45005);
				if (_003C_003E4__this.EEIIGLMIPPJ.MDBMCIMKNMK == 2)
				{
					string text2 = HOMJKCMHFCE.OEFJKLGKDEC(45004);
					PDOCNHDPILG.DBMKKEFBMDF(text + text2);
				}
				else
				{
					string text3 = HOMJKCMHFCE.OEFJKLGKDEC(45003);
					PDOCNHDPILG.DBMKKEFBMDF(text + text3);
				}
			}
			_003C_003E4__this.BDDHPKFFDEN();
			_003C_003E4__this.OAPEHMOLJCA();
			Singleton<MessageSystemEx>.Instance.SendMessage(29020u, _003C_003E4__this.GCJKPDLBMCJ.OLEDCHBCNBE);
			Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
		}
	}

	[CompilerGenerated]
	private sealed class GOLIOJHPGAH
	{
		public int index;

		public PGHELPOPBDP _003C_003E4__this;

		public GOLIOJHPGAH()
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

		internal void JGLINFCMBLM(GameObject go)
		{
			_003C_003E4__this.INIMINHCKFJ(index);
		}
	}

	[CompilerGenerated]
	private sealed class CIMIDHLKFBL
	{
		public PGHELPOPBDP _003C_003E4__this;

		public DFAPCEFGJND uiBtnChrWeaponSkinItem;

		public CIMIDHLKFBL()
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

		internal void CMEIKEKEIEI()
		{
			_003C_003E4__this.AKAEKCGOMOH(uiBtnChrWeaponSkinItem, LDMHEHEFKNL: true);
		}
	}

	[CompilerGenerated]
	private sealed class PKFJAOFCHNO
	{
		public GNHHLMOFCEC.LIDIICAHPEO targetType;

		internal void JGOAHGJJFCB(GameObject go)
		{
			GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, targetType);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
		}

		public PKFJAOFCHNO()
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
	private sealed class KHJGFDMCFBF
	{
		public PGHELPOPBDP _003C_003E4__this;

		public PGLMGJIICKD uiBtnChrWeaponPartsSkinItem;

		internal void KDKFIBDBGAK(int i1)
		{
			_003C_003E4__this.LDBLDDCGFKH(i1, uiBtnChrWeaponPartsSkinItem, LDMHEHEFKNL: true);
		}

		public KHJGFDMCFBF()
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
	private sealed class EBKEEMCOIGK
	{
		public GNHHLMOFCEC.LIDIICAHPEO targetType;

		public EBKEEMCOIGK()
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

		internal void BFHGCILIJGM(GameObject go)
		{
			GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, targetType);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
		}
	}

	[CompilerGenerated]
	private sealed class CBBEFNIAENN
	{
		public int i1;

		public PGHELPOPBDP _003C_003E4__this;

		internal void BDOJDEJHGGH()
		{
			_003C_003E4__this.NBFJFGFBJPB(i1);
			_003C_003E4__this.ODMIKFOKGFI();
		}

		public CBBEFNIAENN()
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
	private sealed class HEEKLKIAPNI
	{
		public int i1;

		public PGHELPOPBDP _003C_003E4__this;

		public HEEKLKIAPNI()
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

		internal void BBNLPALEBNN()
		{
			_003C_003E4__this.ELCLJLDMENC(i1);
		}
	}

	private new LACJHPEEBJD PJLNDMCDEPD;

	private CCLIEPEBJPB GCJKPDLBMCJ;

	private GameObject KBFBJPKBBCG;

	private WeaponAssembler BDCFKBANMJO;

	private bool AEGDELBDDKG;

	private bool CAGKKEDCMAP;

	private int KIIFMGKIHJD;

	private BNDAEIADJFA MBOPFFLAAME;

	private string JHIAINFNGJG;

	private bool LEIONBBDBHG;

	private int ICOKBBGAGFM;

	private List<JCKHDGPFLLL> MEHOHEFMACC;

	private JCKHDGPFLLL EEIIGLMIPPJ;

	private DFAPCEFGJND BALPMDHLLMC;

	private List<PGLMGJIICKD> MOCMKOEHBEB;

	private Text AAJMCNLCMNO;

	private Text AMOHCMPJONN;

	private bool APEPKFICAEM;

	private ComScreenItemV2WeaponSkin FJNFBKDECBM;

	private List<uint> CGJMMCMDOEJ;

	private bool KEDLINPKNFJ;

	private List<LPJMJFIBEPM> MNBBMGEBNNO;

	private LPJMJFIBEPM PLBOLAFGKCM;

	private DFAPCEFGJND HBECJHJFLOJ;

	private DFAPCEFGJND.LABGLBAKELE OJHLDPOPNDA;

	private PGLMGJIICKD ICGOHPDABOJ;

	private PGLMGJIICKD.IDONCPBKGFD PDBIBGGONJK;

	private string DHBBAFGMLPE;

	private Color HLPLEHKCNJN = BJELBPNBMGF.JPDCCPKBBJJ("C9C8CE");

	private List<ICGBLIANLLB> KHDJIBDKLGG;

	private ICGBLIANLLB LEFDGDEDNAO;

	private uint FBGEKGLHCKO;

	private uint EAMCAOJJNDJ;

	private int IDDJNDIKFJH;

	private int JHDOPJPDAHA;

	private HGMCBKNLAEM CNBMCNKFKGM;

	private HGMCBKNLAEM LHDKOAIDGEM;

	private Transform FMBBGBBDIBJ;

	private bool PEEOCFAAGAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BFHCDDBABKH;

	private Text MHMAIOOJJDF;

	private Text LDIMAGLOLCN;

	private Text POLLHGLNHMB;

	private GFButton FFMKONOGMHJ;

	private Animator ACFBJCMBAMF;

	private Animator KNLOEPNJDIK;

	private Animator POIPDMLGGHG;

	private Button ECBMEDOHPHF;

	private Button BLJOMMMLNOP;

	private Button JGDPDBLFICI;

	private Button HPKKEMOFINB;

	private Button HLNHKDLLPMJ;

	private RectTransform HCCCMKBBEIF;

	private GFToggle NFEEGNCDKNL;

	private ScrollListChild KEGFGDEJHLI;

	private ScrollListChild LNHBJHPDIGD;

	private ScrollListChild PJELKAAHGML;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild ECPCOGMFEPE;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController LBHHIGEKKJD;

	private SuperGridScrollerController EOPMGAJBEJD;

	private Text MKCJEBJHGFJ;

	private RectTransform ICFLGONHGME;

	private Button OMBLGEKENFA;

	private RectTransform NPNJPLMNCBA;

	private RectTransform HDLCBGHDMBM;

	private Image MFKJAPBBBAB;

	private RectTransform INDANMBFCAO;

	private RectTransform DEECNDDLLIH;

	private Button EFHIKPBGMBH;

	private Button JNANCDEFBOB;

	public new Transform HOODHEPCCMM => IIOABMACGMK;

	private GameObject OAMMNCEICPB
	{
		get
		{
			if (null == KBFBJPKBBCG)
			{
				KBFBJPKBBCG = Singleton<KELJMBAIJAC>.Instance.CKJBIFNNFPL;
			}
			return KBFBJPKBBCG;
		}
	}

	private WeaponAssembler PEODFOOIOEL
	{
		get
		{
			if (null == BDCFKBANMJO && null != OAMMNCEICPB)
			{
				BDCFKBANMJO = OAMMNCEICPB.GetComponent<WeaponAssembler>();
			}
			return BDCFKBANMJO;
		}
	}

	private string IJNOCDHNGLM
	{
		get
		{
			if (MFOJJCADFLK.FNGCCMMKDEK(DHBBAFGMLPE))
			{
				DHBBAFGMLPE = HOMJKCMHFCE.OEFJKLGKDEC(45016);
			}
			return DHBBAFGMLPE;
		}
	}

	private HGMCBKNLAEM FKCLLBPGGHA => GCJKPDLBMCJ.HGMCBKNLAEM;

	private void IMGHLAAAHKD(DFAPCEFGJND CMKNDBGEMFM)
	{
		HIDPBHANHMM();
		if (CMKNDBGEMFM.JBDEIJDNHBI == BDDICLOEIAF.Unlock)
		{
			bool flag = GCJKPDLBMCJ.OBBAMKMGCNE == CMKNDBGEMFM.BJBBGOFLBJE;
			DEECNDDLLIH.gameObject.SetActive(flag);
			BLJOMMMLNOP.transform.parent.gameObject.SetActive(!flag);
			return;
		}
		LCOJLGLMMCB(CMKNDBGEMFM.JBDEIJDNHBI);
		if (null != FMBBGBBDIBJ && CMKNDBGEMFM.JBDEIJDNHBI == BDDICLOEIAF.CanUnlock)
		{
			FMBBGBBDIBJ.gameObject.JMHGAPHAOEO(CMKNDBGEMFM.DKNLENBBHBE);
		}
	}

	[CompilerGenerated]
	private void GOGEBLBNJJD(GameObject PJIBLJBPEAO)
	{
		JINFOGNFAIF();
	}

	[CompilerGenerated]
	private void BKAJEBFFLHE(int ONIFPOFFDEJ)
	{
		APEPKFICAEM = PDBIBGGONJK.PPELAJBDGDG != 0;
		LHDKOAIDGEM.CBGGMHABBJD(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.DMPHBCMIKDG);
		CNBMCNKFKGM.CBGGMHABBJD(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.DMPHBCMIKDG);
		PDOCNHDPILG.DBMKKEFBMDF(JHIAINFNGJG);
		KAFOJMLFGDF();
		MPACGKDBMMP();
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
	}

	private void EGOCEMFMGFN(List<IPLKCKKPEBM> GCEKIBBMPOF, ref List<uint> HHMLDMAPCHM)
	{
		IOrderedEnumerable<IPLKCKKPEBM> orderedEnumerable = GCEKIBBMPOF.OrderBy((IPLKCKKPEBM BPHHALPPCME) =>
		{
			if (GCJKPDLBMCJ.NDKENKKMGNK == null || GCJKPDLBMCJ.NDKENKKMGNK.Count == 0)
			{
				return 0;
			}
			return (!GCJKPDLBMCJ.NDKENKKMGNK.Contains(BPHHALPPCME.IHCHOJFOAAJ)) ? 1 : 0;
		}).ThenBy((IPLKCKKPEBM o) => Singleton<KOBBPNOHLFJ>.Instance.ANFDELIIEHL(BNDAEIADJFA.WeaponPart, o.IHCHOJFOAAJ) switch
		{
			BDDICLOEIAF.Lock => 3, 
			BDDICLOEIAF.GoBuy => 2, 
			BDDICLOEIAF.CanUnlock => 1, 
			BDDICLOEIAF.Unlock => 0, 
			_ => throw new ArgumentOutOfRangeException(), 
		}).ThenByDescending((Func<IPLKCKKPEBM, uint>)((IPLKCKKPEBM o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEE*/;
		}))
			.ThenByDescending((IPLKCKKPEBM o) => o.LLHOLOLDGHL);
		HHMLDMAPCHM = new List<uint>();
		foreach (IPLKCKKPEBM item in orderedEnumerable)
		{
			HHMLDMAPCHM.Add(item.IHCHOJFOAAJ);
		}
		if (FJNFBKDECBM.IsReverse)
		{
			HHMLDMAPCHM.Reverse();
		}
	}

	public int BDOGBGNKEDO()
	{
		if (KHDJIBDKLGG.get_Item(ICOKBBGAGFM).KBJMGAJIPNB() != null)
		{
			return ICOKBBGAGFM;
		}
		for (int i = 0; i < KHDJIBDKLGG.Count; i++)
		{
			ICGBLIANLLB iCGBLIANLLB = KHDJIBDKLGG.get_Item(i);
			if (iCGBLIANLLB.KBJMGAJIPNB() != null)
			{
				ICOKBBGAGFM = i;
				return i;
			}
		}
		return -1;
	}

	private void HINMCBJMFAI()
	{
		CGJMMCMDOEJ = (List<uint>)FJNFBKDECBM.FNOOFEDENDP();
		EGOCEMFMGFN(ref CGJMMCMDOEJ);
		LBHHIGEKKJD.NDHGHLJMJKB = CGJMMCMDOEJ.Count;
		LBHHIGEKKJD.FFBODONHIOJ();
		LBHHIGEKKJD.CHHMMJAGMHA();
		LBHHIGEKKJD.PMJBFFBCHJI = 0f;
		int jFDBEBMJNEE = 0;
		for (int i = 0; i < CGJMMCMDOEJ.Count; i++)
		{
			uint num = CGJMMCMDOEJ.get_Item(i);
			if (FBGEKGLHCKO == num && num != 0)
			{
				jFDBEBMJNEE = i;
				break;
			}
		}
		LoopGridViewItem loopGridViewItem = LBHHIGEKKJD.LKJODPPBHEN(jFDBEBMJNEE);
		if (null != loopGridViewItem)
		{
			DFAPCEFGJND aGKOPHMLEFG = loopGridViewItem.DMLAAAJAFLL as DFAPCEFGJND;
			AKAEKCGOMOH(aGKOPHMLEFG, LDMHEHEFKNL: true);
		}
	}

	[CompilerGenerated]
	private int AEALAMHGOJC(MKMOGDHAEGO BPHHALPPCME)
	{
		if (GCJKPDLBMCJ.OBBAMKMGCNE != BPHHALPPCME.IHCHOJFOAAJ)
		{
			return 1;
		}
		return 0;
	}

	public override void HEKGDJBHLCE()
	{
		MAIFJPCNBGP();
		if (KIIFMGKIHJD == 2 && PEEOCFAAGAC)
		{
			MPACGKDBMMP();
			PEEOCFAAGAC = false;
		}
	}

	public override void MODICEEOPPK()
	{
		if (!CAGKKEDCMAP)
		{
			NFEEGNCDKNL.onValueChanged.RemoveListener(AAJDNMBGJOI);
			AEGDELBDDKG = false;
			CAGKKEDCMAP = true;
		}
	}

	public override void BKLNOBHICGJ()
	{
		if (!AEGDELBDDKG)
		{
			NFEEGNCDKNL.LIBEDOBEFKF();
			NFEEGNCDKNL.onValueChanged.AddListener(AAJDNMBGJOI);
			AEGDELBDDKG = true;
			CAGKKEDCMAP = false;
		}
	}

	private void JINFOGNFAIF()
	{
		CCCHMHFGHGM.BCBOHOOPFEC bCBOHOOPFEC = FPCJDPFAPKD();
		bCBOHOOPFEC.IMHPMIHPAMJ = MGAECKKLLOG;
		bCBOHOOPFEC.EHPLAJHEOLA = CCCHMHFGHGM.JLFGADKBLFL.GoBuy;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponSkinConditionCheckDialog, bCBOHOOPFEC);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (!IDJOLHPECMD)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(29012u, null);
			HBECJHJFLOJ?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			ICGOHPDABOJ?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			APEPKFICAEM = false;
			PEEOCFAAGAC = false;
			foreach (JCKHDGPFLLL item in MEHOHEFMACC)
			{
				item.OCJHPGDFPFE(AEGBDPPNNHC: false);
			}
			foreach (LPJMJFIBEPM item2 in MNBBMGEBNNO)
			{
				item2.OCJHPGDFPFE(FMDHHEJLPML: false);
			}
			Singleton<KELJMBAIJAC>.Instance.LIHEPEOLCDH(null);
			Singleton<KELJMBAIJAC>.Instance.ENOHOOMPAOA(null);
			LEFDGDEDNAO?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			LEFDGDEDNAO = null;
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(29012u, OMBLGEKENFA);
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			KLGNABCHPOK();
			Singleton<KELJMBAIJAC>.Instance.LIHEPEOLCDH(() =>
			{
				MIEPIKEBANC(DODIOJALIDM: false);
				Singleton<MessageSystemEx>.Instance.SendMessage(29016u, true);
				Singleton<MessageSystemEx>.Instance.SendMessage(29015u, false);
			});
			Singleton<KELJMBAIJAC>.Instance.ENOHOOMPAOA(() =>
			{
				MIEPIKEBANC(DODIOJALIDM: true);
				Singleton<MessageSystemEx>.Instance.SendMessage(29016u, false);
				Singleton<MessageSystemEx>.Instance.SendMessage(29015u, KIIFMGKIHJD == 1);
			});
		}
	}

	private void HGPHAOJIIHC(int POFKLLDFPEI = 0)
	{
		HGMAAEDHDGF(POFKLLDFPEI);
		PGLLEKEIDMB();
		ICOKBBGAGFM = BDOGBGNKEDO();
		if (ICOKBBGAGFM == -1)
		{
			Debug.LogError("mylog:武器配置错误，没有配件涂装槽位");
			return;
		}
		if (KIIFMGKIHJD == 2)
		{
			EKLBFBLNNMC(ICOKBBGAGFM);
		}
		MAIFJPCNBGP();
	}

	private CCCHMHFGHGM.BCBOHOOPFEC FPCJDPFAPKD()
	{
		CCCHMHFGHGM.BCBOHOOPFEC bCBOHOOPFEC = new CCCHMHFGHGM.BCBOHOOPFEC();
		bCBOHOOPFEC.HBIGNDNBHNG = MBOPFFLAAME;
		uint num = 0u;
		object obj = null;
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			if (HBECJHJFLOJ == null)
			{
				LoggerHelper.Error("错误的弹窗参数");
				return null;
			}
			num = OJHLDPOPNDA.BJBBGOFLBJE;
			obj = OJHLDPOPNDA.JIELCEJALFO;
			break;
		case BNDAEIADJFA.WeaponPart:
			if (ICGOHPDABOJ == null)
			{
				LoggerHelper.Error("错误的弹窗参数");
				return null;
			}
			num = PDBIBGGONJK.PPELAJBDGDG;
			obj = PDBIBGGONJK.IHPBNEOJMPF;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		bCBOHOOPFEC.PPELAJBDGDG = num;
		bCBOHOOPFEC.JKBFIAPPDKF = obj;
		return bCBOHOOPFEC;
	}

	public override void IMMBAAMFMKB(CCLIEPEBJPB GCJKPDLBMCJ)
	{
	}

	private void JLDPBJACLEC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private void HPLBAMABFKM()
	{
		MBOPFFLAAME = BNDAEIADJFA.Weapon;
		NBFJFGFBJPB(0);
		HGMAAEDHDGF(2);
	}

	private void LHNGGLKCOCE()
	{
		CGJMMCMDOEJ = (List<uint>)FJNFBKDECBM.FNOOFEDENDP();
		EGOCEMFMGFN(ref CGJMMCMDOEJ);
		EOPMGAJBEJD.NDHGHLJMJKB = CGJMMCMDOEJ.Count;
		EOPMGAJBEJD.FFBODONHIOJ();
		EOPMGAJBEJD.CHHMMJAGMHA();
		EOPMGAJBEJD.PMJBFFBCHJI = 0f;
		int jFDBEBMJNEE = 0;
		for (int i = 0; i < CGJMMCMDOEJ.Count; i++)
		{
			uint num = CGJMMCMDOEJ.get_Item(i);
			if (EAMCAOJJNDJ == num && num != 0)
			{
				jFDBEBMJNEE = i;
				break;
			}
		}
		LoopGridViewItem loopGridViewItem = EOPMGAJBEJD.LKJODPPBHEN(jFDBEBMJNEE);
		if (null != loopGridViewItem)
		{
			PGLMGJIICKD nOBEMIGPBHC = loopGridViewItem.DMLAAAJAFLL as PGLMGJIICKD;
			LDBLDDCGFKH(ICOKBBGAGFM, nOBEMIGPBHC, LDMHEHEFKNL: true);
		}
	}

	public override void MAIFJPCNBGP()
	{
	}

	public override bool MDIFGNFNICJ()
	{
		return KIIFMGKIHJD == 1;
	}

	private void FHGMBGJIBNN()
	{
		BALPMDHLLMC.KMBOGEGDBAG();
		BALPMDHLLMC.HGPHAOJIIHC(GCJKPDLBMCJ);
		bool iDJOLHPECMD = Singleton<KOBBPNOHLFJ>.Instance.LKCBFNPCALL(GCJKPDLBMCJ.NLCEOGLCJCH);
		BALPMDHLLMC.MAIFJPCNBGP(iDJOLHPECMD);
		BALPMDHLLMC.ILFCCKDIDPC(KIIFMGKIHJD == 1);
		BALPMDHLLMC.BIAOPJMJOEO(HPLBAMABFKM);
	}

	[CompilerGenerated]
	private void EFHBIPDAJDK()
	{
		MIEPIKEBANC(DODIOJALIDM: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(29016u, true);
		Singleton<MessageSystemEx>.Instance.SendMessage(29015u, false);
	}

	private void COGGNCIFCEJ()
	{
		EOPMGAJBEJD.FNDPOPNPFMI = OCOEGJEIPPC;
		EOPMGAJBEJD.PLPAJEHLGFB = IHMALKOPNCH;
	}

	public override void CLGBFIFMNIM(CCLIEPEBJPB GCJKPDLBMCJ, bool JMIBAFKJDJF)
	{
		this.GCJKPDLBMCJ = GCJKPDLBMCJ;
		KLGNABCHPOK();
		if (JMIBAFKJDJF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(29012u, OMBLGEKENFA);
			HGPHAOJIIHC(KIIFMGKIHJD);
		}
	}

	private void GBOILGCAPNH()
	{
		CONKMLADLDH(LHDKOAIDGEM);
	}

	private void EGOCEMFMGFN(ref List<uint> HHMLDMAPCHM)
	{
		if (HHMLDMAPCHM == null || HHMLDMAPCHM.Count == 0)
		{
			HHMLDMAPCHM.Insert(0, 0u);
			return;
		}
		if (HHMLDMAPCHM.get_Item(0) == 0)
		{
			HHMLDMAPCHM.RemoveAt(0);
		}
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
		{
			List<MKMOGDHAEGO> list2 = new List<MKMOGDHAEGO>();
			foreach (uint item in HHMLDMAPCHM)
			{
				MKMOGDHAEGO dataById2 = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item);
				list2.Add(dataById2);
			}
			EGOCEMFMGFN(list2, ref HHMLDMAPCHM);
			break;
		}
		case BNDAEIADJFA.WeaponPart:
		{
			List<IPLKCKKPEBM> list = new List<IPLKCKKPEBM>();
			foreach (uint item2 in HHMLDMAPCHM)
			{
				IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(item2);
				list.Add(dataById);
			}
			EGOCEMFMGFN(list, ref HHMLDMAPCHM);
			break;
		}
		}
		HHMLDMAPCHM.Insert(0, 0u);
	}

	private bool NJHKKKACAEC(HGMCBKNLAEM DAAEEIKEGHI)
	{
		if (null == PEODFOOIOEL)
		{
			return false;
		}
		return PEODFOOIOEL.PENFJFMNHCH(DAAEEIKEGHI);
	}

	private void EDCCENIBJBJ(bool ODANKKABDON = false)
	{
		uint num = 0u;
		if (ICGOHPDABOJ != null && PDBIBGGONJK.OFFLEKMMNJB != null)
		{
			num = PDBIBGGONJK.OFFLEKMMNJB.PBBPAJAPJJL;
		}
		LHDKOAIDGEM = new HGMCBKNLAEM(CNBMCNKFKGM);
		LHDKOAIDGEM.OLEDCHBCNBE = true;
		if (ODANKKABDON)
		{
			LHDKOAIDGEM.CBGGMHABBJD(0u, ICOKBBGAGFM);
		}
		if (num != 0 && !NJHKKKACAEC(LHDKOAIDGEM))
		{
			CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(new PBFKEBDAPEC(GCJKPDLBMCJ.LNFLJEKNLOI));
			cCLIEPEBJPB.NCMMGGJODLD(LHDKOAIDGEM.OLEDCHBCNBE);
			cCLIEPEBJPB.LLEBKFAMJOA(LHDKOAIDGEM.JKCGCFFHCAE);
			cCLIEPEBJPB.OGJKFNOHBJN(LHDKOAIDGEM);
			Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(cCLIEPEBJPB, EALCPMALNGP: true, DNAJHFILKBI: true, MGJCCLKOJLI: false);
		}
	}

	[CompilerGenerated]
	private void LLLBLCIJKBN()
	{
		PEEOCFAAGAC = true;
		MPACGKDBMMP();
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIChrWeaponSkinConditionCheckDialog);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			Singleton<KOBBPNOHLFJ>.Instance.NFGONNDHODL(OJHLDPOPNDA.BJBBGOFLBJE, GCJKPDLBMCJ.NLCEOGLCJCH);
			Singleton<KOBBPNOHLFJ>.Instance.CLGDIFCFAFL(OJHLDPOPNDA.BJBBGOFLBJE, GCJKPDLBMCJ.NLCEOGLCJCH);
			HBECJHJFLOJ.KOABEMLGAEJ();
			IMGHLAAAHKD(HBECJHJFLOJ);
			EJDFDPCPODA(OJHLDPOPNDA.JIELCEJALFO.LOFOELMBDBM.EFBNCCHMFCE, OJHLDPOPNDA.JIELCEJALFO.LLHOLOLDGHL);
			break;
		case BNDAEIADJFA.WeaponPart:
			Singleton<IDIKFEAIMIJ>.Instance.GHGICAOCJFH(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.IHPBNEOJMPF.PAPJDGEPNMB);
			Singleton<IDIKFEAIMIJ>.Instance.KMBHBIFHJIO(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.IHPBNEOJMPF.PAPJDGEPNMB);
			ICGOHPDABOJ.KOABEMLGAEJ();
			IMGHLAAAHKD(ICGOHPDABOJ);
			EJDFDPCPODA(PDBIBGGONJK.IHPBNEOJMPF.LOFOELMBDBM.EFBNCCHMFCE, PDBIBGGONJK.IHPBNEOJMPF.LLHOLOLDGHL);
			break;
		}
	}

	private void HMDOENNIMEA()
	{
		CONKMLADLDH(FKCLLBPGGHA);
	}

	private void PGLLEKEIDMB()
	{
		NAIDBOFOMDK dataById = LKPKEOCIFAI.IMPLHDGFNFE.GetDataById(GCJKPDLBMCJ.NLCEOGLCJCH);
		for (int i = 0; i < INDANMBFCAO.childCount; i++)
		{
			RepeatedField<uint> repeatedField = dataById.KMDNJCIPCFN(i + 1);
			Transform child = INDANMBFCAO.GetChild(i);
			ICGBLIANLLB iCGBLIANLLB = KHDJIBDKLGG.get_Item(i);
			if (repeatedField == null || repeatedField.Length == 0)
			{
				child.gameObject.SetActive(value: false);
				iCGBLIANLLB.PEFPIKNIMCM();
			}
			else
			{
				child.gameObject.SetActive(value: true);
				iCGBLIANLLB.DGGALJNAFIL(GCJKPDLBMCJ, i);
			}
		}
	}

	private void DCHIECKIEKD(bool HOLJOACHMPG = false, bool DECABBAKEBH = true)
	{
		KHNLEMCDDPN CS_0024_003C_003E8__locals13 = new KHNLEMCDDPN();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.useSkin = HOLJOACHMPG;
		CS_0024_003C_003E8__locals13.showPop = DECABBAKEBH;
		if (CS_0024_003C_003E8__locals13.useSkin && GCJKPDLBMCJ.OLEDCHBCNBE)
		{
			return;
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, true);
		Singleton<KOBBPNOHLFJ>.Instance.OJBCPHOAENL(GCJKPDLBMCJ.IHCHOJFOAAJ, (EEIIGLMIPPJ.MDBMCIMKNMK == 2) | CS_0024_003C_003E8__locals13.useSkin, (int no) =>
		{
			CS_0024_003C_003E8__locals13._003C_003E4__this.GCJKPDLBMCJ.OLEDCHBCNBE = (CS_0024_003C_003E8__locals13._003C_003E4__this.EEIIGLMIPPJ.MDBMCIMKNMK == 2) | CS_0024_003C_003E8__locals13.useSkin;
			if (CS_0024_003C_003E8__locals13.showPop)
			{
				string text = HOMJKCMHFCE.OEFJKLGKDEC(45005);
				if (CS_0024_003C_003E8__locals13._003C_003E4__this.EEIIGLMIPPJ.MDBMCIMKNMK == 2)
				{
					string text2 = HOMJKCMHFCE.OEFJKLGKDEC(45004);
					PDOCNHDPILG.DBMKKEFBMDF(text + text2);
				}
				else
				{
					string text3 = HOMJKCMHFCE.OEFJKLGKDEC(45003);
					PDOCNHDPILG.DBMKKEFBMDF(text + text3);
				}
			}
			CS_0024_003C_003E8__locals13._003C_003E4__this.BDDHPKFFDEN();
			CS_0024_003C_003E8__locals13._003C_003E4__this.OAPEHMOLJCA();
			Singleton<MessageSystemEx>.Instance.SendMessage(29020u, CS_0024_003C_003E8__locals13._003C_003E4__this.GCJKPDLBMCJ.OLEDCHBCNBE);
			Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
		});
	}

	private void OCOEGJEIPPC(LoopGridViewItem FJBGLHBOJJI)
	{
		PGLMGJIICKD iMBDBDFDNLH = new PGLMGJIICKD(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void NBFJFGFBJPB(int LMOJOLOLOCJ)
	{
		PLBOLAFGKCM?.OCJHPGDFPFE(FMDHHEJLPML: false);
		LPJMJFIBEPM lPJMJFIBEPM = MNBBMGEBNNO.get_Item(LMOJOLOLOCJ);
		lPJMJFIBEPM.OCJHPGDFPFE(FMDHHEJLPML: true);
		PLBOLAFGKCM = lPJMJFIBEPM;
		MBOPFFLAAME = (BNDAEIADJFA)(LMOJOLOLOCJ + 1);
		EDCCENIBJBJ();
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			INDANMBFCAO.gameObject.SetActive(value: false);
			break;
		case BNDAEIADJFA.WeaponPart:
			INDANMBFCAO.gameObject.SetActive(value: true);
			break;
		}
		GBOILGCAPNH();
	}

	private void GBDMKMMJFFB(int JFDBEBMJNEE)
	{
		LEFDGDEDNAO?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		LEFDGDEDNAO = KHDJIBDKLGG.get_Item(JFDBEBMJNEE);
		LEFDGDEDNAO.OCJHPGDFPFE(AEGBDPPNNHC: true);
		ICOKBBGAGFM = JFDBEBMJNEE;
	}

	public override void HEIOIBOCHLK()
	{
		INIMINHCKFJ((!GCJKPDLBMCJ.OLEDCHBCNBE) ? 1 : 2);
		HGPHAOJIIHC();
	}

	public bool OGIDGAKKEEA()
	{
		if (KIIFMGKIHJD == 2)
		{
			return MBOPFFLAAME == BNDAEIADJFA.WeaponPart;
		}
		return false;
	}

	[CompilerGenerated]
	private void MANAGAHEIJL(int ONIFPOFFDEJ)
	{
		APEPKFICAEM = OJHLDPOPNDA.BJBBGOFLBJE != 0;
		LHDKOAIDGEM.KPFDEGHBNHB(OJHLDPOPNDA.BJBBGOFLBJE);
		CNBMCNKFKGM.KPFDEGHBNHB(OJHLDPOPNDA.BJBBGOFLBJE);
		PDOCNHDPILG.DBMKKEFBMDF(JHIAINFNGJG);
		MPACGKDBMMP();
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
	}

	private void AKMIEMLOLKM()
	{
		KHDJIBDKLGG = new List<ICGBLIANLLB>();
		for (int i = 0; i < INDANMBFCAO.childCount; i++)
		{
			Transform child = INDANMBFCAO.GetChild(i);
			child.gameObject.SetActive(value: true);
			Transform transform = ((child.childCount <= 0) ? child.GetComponent<ScrollListChild>()?.GHHMGPGKEBD() : child.GetChild(0));
			if (null != transform)
			{
				HEEKLKIAPNI CS_0024_003C_003E8__locals4 = new HEEKLKIAPNI();
				CS_0024_003C_003E8__locals4._003C_003E4__this = this;
				ICGBLIANLLB iCGBLIANLLB = new ICGBLIANLLB(transform);
				KHDJIBDKLGG.Add(iCGBLIANLLB);
				CS_0024_003C_003E8__locals4.i1 = i;
				iCGBLIANLLB.BIAOPJMJOEO(() =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.ELCLJLDMENC(CS_0024_003C_003E8__locals4.i1);
				});
			}
		}
	}

	private void DLOFEACKEEJ()
	{
		ButtonEventTriggerListener.GMBACJEEACH(ECBMEDOHPHF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EBLCFHOICEJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFHIKPBGMBH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JLDPBJACLEC();
		};
		ButtonEventTriggerListener.GMBACJEEACH(BLJOMMMLNOP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IDJEDIPGHHG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(JGDPDBLFICI.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			LMNDLJEAOLM();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HPKKEMOFINB.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EKNHMHCEIMJ();
		};
		ButtonEventTriggerListener.GMBACJEEACH(HLNHKDLLPMJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JINFOGNFAIF();
		};
		ButtonEventTriggerListener.GMBACJEEACH(OMBLGEKENFA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JFPLKKFDFMI();
		};
		LuaBindingNew component = ECBMEDOHPHF.GetComponent<LuaBindingNew>();
		AAJMCNLCMNO = component.GMBACJEEACH<Text>("mText_Name");
		LuaBindingNew component2 = EFHIKPBGMBH.GetComponent<LuaBindingNew>();
		AMOHCMPJONN = component2.GMBACJEEACH<Text>("mText_Name");
		FMBBGBBDIBJ = HPKKEMOFINB.transform.Find("Root/Trans_RedPoint");
	}

	private void KLGNABCHPOK()
	{
		CNBMCNKFKGM = new HGMCBKNLAEM(GCJKPDLBMCJ.HGMCBKNLAEM);
		LHDKOAIDGEM = new HGMCBKNLAEM(GCJKPDLBMCJ.HGMCBKNLAEM);
		LHDKOAIDGEM.OLEDCHBCNBE = true;
	}

	private void HIDPBHANHMM()
	{
		DEECNDDLLIH.gameObject.SetActive(value: false);
		BLJOMMMLNOP.transform.parent.gameObject.SetActive(value: false);
		JGDPDBLFICI.transform.parent.gameObject.SetActive(value: false);
		HPKKEMOFINB.transform.parent.gameObject.SetActive(value: false);
		HLNHKDLLPMJ.transform.parent.gameObject.SetActive(value: false);
	}

	private void CONKMLADLDH(HGMCBKNLAEM EGPCDADEGAM)
	{
		if (!NJHKKKACAEC(EGPCDADEGAM))
		{
			CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(new PBFKEBDAPEC(GCJKPDLBMCJ.LNFLJEKNLOI));
			cCLIEPEBJPB.NCMMGGJODLD(EGPCDADEGAM.OLEDCHBCNBE);
			cCLIEPEBJPB.LLEBKFAMJOA(EGPCDADEGAM.JKCGCFFHCAE);
			cCLIEPEBJPB.OGJKFNOHBJN(EGPCDADEGAM);
			Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(cCLIEPEBJPB, EALCPMALNGP: false, DNAJHFILKBI: true, MGJCCLKOJLI: false);
		}
	}

	public override void BLJFJJDBHPC(bool DOPNDNCHIAB)
	{
	}

	private void GIPMDINICKO()
	{
		Transform iIHMKDNGOAA = null;
		if (KEGFGDEJHLI.transform.childCount > 0)
		{
			iIHMKDNGOAA = KEGFGDEJHLI.transform.GetChild(0);
		}
		BALPMDHLLMC = new DFAPCEFGJND(KEGFGDEJHLI, iIHMKDNGOAA);
	}

	private void MPACGKDBMMP()
	{
		int num = -1;
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			num = OJHLDPOPNDA?.JGHOMMNALCB ?? (-1);
			if (num != -1)
			{
				LBHHIGEKKJD.OOBMAFNFHCM(IDDJNDIKFJH);
				LBHHIGEKKJD.OOBMAFNFHCM(num);
				LoopGridViewItem loopGridViewItem2 = LBHHIGEKKJD.LKJODPPBHEN(num);
				if (!(null == loopGridViewItem2) && loopGridViewItem2.DMLAAAJAFLL != null)
				{
					DFAPCEFGJND hBECJHJFLOJ = loopGridViewItem2.DMLAAAJAFLL as DFAPCEFGJND;
					HBECJHJFLOJ = hBECJHJFLOJ;
					OJHLDPOPNDA = new DFAPCEFGJND.LABGLBAKELE(HBECJHJFLOJ.DDFILLABJKL);
				}
			}
			break;
		case BNDAEIADJFA.WeaponPart:
			num = PDBIBGGONJK?.JGHOMMNALCB ?? (-1);
			if (num != -1)
			{
				EOPMGAJBEJD.OOBMAFNFHCM(JHDOPJPDAHA);
				EOPMGAJBEJD.OOBMAFNFHCM(num);
				LoopGridViewItem loopGridViewItem = EOPMGAJBEJD.LKJODPPBHEN(num);
				if (!(null == loopGridViewItem) && loopGridViewItem.DMLAAAJAFLL != null)
				{
					PGLMGJIICKD iCGOHPDABOJ = loopGridViewItem.DMLAAAJAFLL as PGLMGJIICKD;
					ICGOHPDABOJ = iCGOHPDABOJ;
					PDBIBGGONJK = new PGLMGJIICKD.IDONCPBKGFD(ICGOHPDABOJ.DDFILLABJKL);
				}
			}
			break;
		}
	}

	private void JFPLKKFDFMI()
	{
		if (LEIONBBDBHG)
		{
			return;
		}
		if (KIIFMGKIHJD == 2)
		{
			if (MBOPFFLAAME == BNDAEIADJFA.Weapon)
			{
				foreach (uint item in CGJMMCMDOEJ)
				{
					if (item != 0)
					{
						MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(item);
						if (Singleton<KOBBPNOHLFJ>.Instance.DKNLENBBHBE(dataById))
						{
							Singleton<KOBBPNOHLFJ>.Instance.CLGDIFCFAFL(item, dataById.PAPJDGEPNMB);
						}
					}
				}
			}
			else
			{
				foreach (uint item2 in CGJMMCMDOEJ)
				{
					if (item2 != 0)
					{
						IPLKCKKPEBM dataById2 = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(item2);
						if (Singleton<IDIKFEAIMIJ>.Instance.NHGLKBABAFI(dataById2))
						{
							Singleton<IDIKFEAIMIJ>.Instance.KMBHBIFHJIO(item2, dataById2.PAPJDGEPNMB);
						}
					}
				}
			}
			LHDKOAIDGEM = new HGMCBKNLAEM(CNBMCNKFKGM);
			LHDKOAIDGEM.OLEDCHBCNBE = true;
			if (APEPKFICAEM)
			{
				CNBMCNKFKGM.OLEDCHBCNBE = true;
			}
			HGMAAEDHDGF(1);
			if (ICGOHPDABOJ != null)
			{
				Singleton<KELJMBAIJAC>.Instance.MKHFMGPDJBH(OAMMNCEICPB, CNBMCNKFKGM);
			}
			if (APEPKFICAEM)
			{
				INIMINHCKFJ(2);
			}
			LEFDGDEDNAO?.OCJHPGDFPFE(AEGBDPPNNHC: false);
			Singleton<KELJMBAIJAC>.Instance.AFFHLFMDIDP();
		}
		else
		{
			HMDOENNIMEA();
			Singleton<MessageSystemEx>.Instance.SendMessage(29014u, false);
		}
	}

	[CompilerGenerated]
	private void EBKPJJHCLDF()
	{
		MIEPIKEBANC(DODIOJALIDM: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(29016u, false);
		Singleton<MessageSystemEx>.Instance.SendMessage(29015u, KIIFMGKIHJD == 1);
	}

	private void IDJEDIPGHHG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, true);
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			if (HBECJHJFLOJ == null)
			{
				LoggerHelper.Error("替换不存在的item");
				return;
			}
			Singleton<KOBBPNOHLFJ>.Instance.JBBKFODMOON(GCJKPDLBMCJ.IHCHOJFOAAJ, OJHLDPOPNDA.BJBBGOFLBJE, (int ONIFPOFFDEJ) =>
			{
				APEPKFICAEM = OJHLDPOPNDA.BJBBGOFLBJE != 0;
				LHDKOAIDGEM.KPFDEGHBNHB(OJHLDPOPNDA.BJBBGOFLBJE);
				CNBMCNKFKGM.KPFDEGHBNHB(OJHLDPOPNDA.BJBBGOFLBJE);
				PDOCNHDPILG.DBMKKEFBMDF(JHIAINFNGJG);
				MPACGKDBMMP();
				Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
			});
			if (OJHLDPOPNDA.BJBBGOFLBJE != 0)
			{
				DCHIECKIEKD(HOLJOACHMPG: true, DECABBAKEBH: false);
			}
			break;
		case BNDAEIADJFA.WeaponPart:
			if (ICGOHPDABOJ == null)
			{
				LoggerHelper.Error("替换不存在的item");
				return;
			}
			Singleton<IDIKFEAIMIJ>.Instance.CNCGJPDCGCC(GCJKPDLBMCJ.IHCHOJFOAAJ, PDBIBGGONJK.PPELAJBDGDG, (uint)(PDBIBGGONJK.DMPHBCMIKDG + 1), (int ONIFPOFFDEJ) =>
			{
				APEPKFICAEM = PDBIBGGONJK.PPELAJBDGDG != 0;
				LHDKOAIDGEM.CBGGMHABBJD(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.DMPHBCMIKDG);
				CNBMCNKFKGM.CBGGMHABBJD(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.DMPHBCMIKDG);
				PDOCNHDPILG.DBMKKEFBMDF(JHIAINFNGJG);
				KAFOJMLFGDF();
				MPACGKDBMMP();
				Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
			});
			if (PDBIBGGONJK.PPELAJBDGDG != 0)
			{
				DCHIECKIEKD(HOLJOACHMPG: true, DECABBAKEBH: false);
			}
			break;
		}
		Singleton<KELJMBAIJAC>.Instance.NOKFANNPJHM(JFDDJINLAGK: true);
	}

	private void LCOJLGLMMCB(BDDICLOEIAF OKNGJPAGDNI)
	{
		switch (OKNGJPAGDNI)
		{
		case BDDICLOEIAF.CanUnlock:
			HPKKEMOFINB.transform.parent.gameObject.SetActive(value: true);
			break;
		case BDDICLOEIAF.Lock:
			JGDPDBLFICI.transform.parent.gameObject.SetActive(value: true);
			break;
		case BDDICLOEIAF.GoBuy:
			HLNHKDLLPMJ.transform.parent.gameObject.SetActive(value: true);
			break;
		default:
			throw new ArgumentOutOfRangeException("unlockState", OKNGJPAGDNI, null);
		case BDDICLOEIAF.Unlock:
			break;
		}
	}

	private void AKAEKCGOMOH(DFAPCEFGJND AGKOPHMLEFG, bool LDMHEHEFKNL = false)
	{
		PKFJAOFCHNO CS_0024_003C_003E8__locals5 = new PKFJAOFCHNO();
		if (HBECJHJFLOJ != null)
		{
			HBECJHJFLOJ.OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
		HBECJHJFLOJ = AGKOPHMLEFG;
		OJHLDPOPNDA = new DFAPCEFGJND.LABGLBAKELE(HBECJHJFLOJ.DDFILLABJKL);
		HBECJHJFLOJ.OCJHPGDFPFE(AEGBDPPNNHC: true);
		FBGEKGLHCKO = OJHLDPOPNDA.BJBBGOFLBJE;
		if (OJHLDPOPNDA.JIELCEJALFO != null)
		{
			BFHCDDBABKH.text = OJHLDPOPNDA.JIELCEJALFO.MOLMKCBPIAH.EFBNCCHMFCE;
			MHMAIOOJJDF.gameObject.SetActive(value: true);
			MHMAIOOJJDF.text = OJHLDPOPNDA.BDCMIACAKOL.MOLMKCBPIAH.EFBNCCHMFCE;
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(OJHLDPOPNDA.JIELCEJALFO.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
			CS_0024_003C_003E8__locals5.targetType = (OJHLDPOPNDA.JIELCEJALFO.IICELMMHJHB ? GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect : GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
		}
		else
		{
			BFHCDDBABKH.text = HOMJKCMHFCE.OEFJKLGKDEC(45019);
			MHMAIOOJJDF.gameObject.SetActive(value: false);
			MFKJAPBBBAB.color = HLPLEHKCNJN;
			CS_0024_003C_003E8__locals5.targetType = GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal;
		}
		MHCKECCEIAH.DCCGIKDBLPO(JNANCDEFBOB).onClick = (GameObject go) =>
		{
			GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, CS_0024_003C_003E8__locals5.targetType);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
		};
		RectTransform rectTransform = JNANCDEFBOB.transform.Find("Root/Trans_IconPaint")?.GetComponent<RectTransform>();
		RectTransform rectTransform2 = JNANCDEFBOB.transform.Find("Root/Trans_IconEffect")?.GetComponent<RectTransform>();
		if ((object)rectTransform != null)
		{
			rectTransform.EJIOKCJNFOL(CS_0024_003C_003E8__locals5.targetType == GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
		}
		rectTransform2?.EJIOKCJNFOL(CS_0024_003C_003E8__locals5.targetType == GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect);
		uint bJBBGOFLBJE = OJHLDPOPNDA.BJBBGOFLBJE;
		IMGHLAAAHKD(HBECJHJFLOJ);
		CCLIEPEBJPB cCLIEPEBJPB = new CCLIEPEBJPB(new PBFKEBDAPEC(GCJKPDLBMCJ.LNFLJEKNLOI));
		cCLIEPEBJPB.NCMMGGJODLD(HOLJOACHMPG: true);
		cCLIEPEBJPB.LLEBKFAMJOA(bJBBGOFLBJE);
		Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(cCLIEPEBJPB, LDMHEHEFKNL, DNAJHFILKBI: true);
	}

	private void MGAECKKLLOG()
	{
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			if (HBECJHJFLOJ == null)
			{
				LoggerHelper.Error("mylog:购买皮肤失败，当前item为空");
				break;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(29013u, true);
			Singleton<KOBBPNOHLFJ>.Instance.NPOKELKBNEE(OJHLDPOPNDA.BJBBGOFLBJE, (int ONIFPOFFDEJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
			break;
		case BNDAEIADJFA.WeaponPart:
			if (ICGOHPDABOJ == null)
			{
				LoggerHelper.Error("mylog:购买皮肤失败，当前item为空");
				break;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(29013u, true);
			Singleton<IDIKFEAIMIJ>.Instance.CMHFJEIFNAH(PDBIBGGONJK.PPELAJBDGDG, (int ONIFPOFFDEJ) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
			});
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public override void CADMIGPKNIM()
	{
		HGMAAEDHDGF(KIIFMGKIHJD);
		Singleton<MessageSystemEx>.Instance.SendMessage(29014u, true);
	}

	[CompilerGenerated]
	private JCKHDGPFLLL AENAEIDIHME(int JFDBEBMJNEE, int KFHKDLHKMLC)
	{
		GOLIOJHPGAH CS_0024_003C_003E8__locals7 = new GOLIOJHPGAH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.index = JFDBEBMJNEE;
		int childCount = PJELKAAHGML.transform.childCount;
		Transform iIHMKDNGOAA = ((CS_0024_003C_003E8__locals7.index >= childCount) ? null : PJELKAAHGML.transform.GetChild(CS_0024_003C_003E8__locals7.index));
		JCKHDGPFLLL jCKHDGPFLLL = new JCKHDGPFLLL(PJELKAAHGML, iIHMKDNGOAA);
		jCKHDGPFLLL.ELDCEBMDABP(KFHKDLHKMLC);
		jCKHDGPFLLL.PKBKGFGNFBL(CS_0024_003C_003E8__locals7.index);
		jCKHDGPFLLL.HOOAGHDCDJE((GameObject go) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.INIMINHCKFJ(CS_0024_003C_003E8__locals7.index);
		});
		return jCKHDGPFLLL;
	}

	private void EKNHMHCEIMJ()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, true);
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			if (HBECJHJFLOJ == null)
			{
				LoggerHelper.Error("替换不存在的item");
				break;
			}
			Singleton<KOBBPNOHLFJ>.Instance.BIBMAPEJBBD(GCJKPDLBMCJ.IHCHOJFOAAJ, OJHLDPOPNDA.BJBBGOFLBJE, (int ONIFPOFFDEJ) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ < 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
			break;
		case BNDAEIADJFA.WeaponPart:
			if (ICGOHPDABOJ == null)
			{
				LoggerHelper.Error("替换不存在的item");
				break;
			}
			Singleton<IDIKFEAIMIJ>.Instance.KFKINBLDMBA(GCJKPDLBMCJ.IHCHOJFOAAJ, PDBIBGGONJK.PPELAJBDGDG, (int ONIFPOFFDEJ) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ < 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
			break;
		}
	}

	public new void MHEEICBDOEE()
	{
		if (FJNFBKDECBM != null)
		{
			FJNFBKDECBM.ALNCBDNJBAC();
			FJNFBKDECBM.MHEEICBDOEE();
		}
		Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.Overview, ICMIEHAKDDN: false);
		NFEEGNCDKNL.isOn = false;
		FJNFBKDECBM = null;
		HBECJHJFLOJ?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		ICGOHPDABOJ?.OCJHPGDFPFE(AEGBDPPNNHC: false);
	}

	[CompilerGenerated]
	private void GLFGKFHEPOD(GameObject PJIBLJBPEAO)
	{
		EBLCFHOICEJ();
	}

	private void AAJDNMBGJOI(bool JNFINIOCLBP)
	{
		KEDLINPKNFJ = JNFINIOCLBP;
		if (ICGOHPDABOJ != null || HBECJHJFLOJ != null)
		{
			GBOILGCAPNH();
		}
		ODMIKFOKGFI();
	}

	[CompilerGenerated]
	private void ONEKPOLFGHA(GameObject PJIBLJBPEAO)
	{
		IDJEDIPGHHG();
	}

	private void EJDFDPCPODA(string LOFOELMBDBM, int LLHOLOLDGHL)
	{
		PDOCNHDPILG.ECAIEABGGDH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(45023), LOFOELMBDBM), LLHOLOLDGHL);
	}

	public override void CBNHIAGIGNK()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	private void HGMAAEDHDGF(int POFKLLDFPEI = 0)
	{
		if (POFKLLDFPEI == 0)
		{
			POFKLLDFPEI = 1;
		}
		HBECJHJFLOJ?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		ICGOHPDABOJ?.OCJHPGDFPFE(AEGBDPPNNHC: false);
		KIIFMGKIHJD = POFKLLDFPEI;
		ACFBJCMBAMF.ResetTrigger("Overview");
		ACFBJCMBAMF.ResetTrigger("Change");
		Singleton<MessageSystemEx>.Instance.SendMessage(29018u, KIIFMGKIHJD == 1);
		Singleton<MessageSystemEx>.Instance.SendMessage(29015u, KIIFMGKIHJD == 1);
		switch (KIIFMGKIHJD)
		{
		case 1:
			ACFBJCMBAMF.SetTrigger("Overview");
			Singleton<MessageSystemEx>.Instance.SendMessage(29017u, false);
			IBAMNGIKDJC();
			if (Singleton<KELJMBAIJAC>.Instance.ICHLNAEHNPF != KELJMBAIJAC.DLCGLEACMJL.Overview)
			{
				Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.Overview, ICMIEHAKDDN: true);
			}
			break;
		case 2:
			ACFBJCMBAMF.SetTrigger("Change");
			Singleton<MessageSystemEx>.Instance.SendMessage(29017u, true);
			ODMIKFOKGFI();
			if (Singleton<KELJMBAIJAC>.Instance.ICHLNAEHNPF != KELJMBAIJAC.DLCGLEACMJL.ReplaceView)
			{
				Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.ReplaceView, ICMIEHAKDDN: true);
			}
			break;
		}
	}

	private void LMNDLJEAOLM()
	{
		CCCHMHFGHGM.BCBOHOOPFEC bCBOHOOPFEC = FPCJDPFAPKD();
		bCBOHOOPFEC.EHPLAJHEOLA = CCCHMHFGHGM.JLFGADKBLFL.ShowCondition;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrWeaponSkinConditionCheckDialog, bCBOHOOPFEC);
	}

	private void EKLBFBLNNMC(int JFDBEBMJNEE)
	{
		MBOPFFLAAME = BNDAEIADJFA.WeaponPart;
		GBDMKMMJFFB(JFDBEBMJNEE);
		NBFJFGFBJPB(1);
		HGMAAEDHDGF(2);
		Singleton<KELJMBAIJAC>.Instance.NHKOIFHOFLB(JFDBEBMJNEE, GCJKPDLBMCJ);
		Singleton<KELJMBAIJAC>.Instance.MFKHGEONMMO();
	}

	private void LDBLDDCGFKH(int DIPOHLGEJEK, PGLMGJIICKD NOBEMIGPBHC, bool LDMHEHEFKNL = false)
	{
		EBKEEMCOIGK CS_0024_003C_003E8__locals5 = new EBKEEMCOIGK();
		if (ICGOHPDABOJ != null)
		{
			ICGOHPDABOJ.OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
		ICGOHPDABOJ = NOBEMIGPBHC;
		PDBIBGGONJK = new PGLMGJIICKD.IDONCPBKGFD(ICGOHPDABOJ.DDFILLABJKL);
		ICGOHPDABOJ.OCJHPGDFPFE(AEGBDPPNNHC: true);
		EAMCAOJJNDJ = PDBIBGGONJK.PPELAJBDGDG;
		if (PDBIBGGONJK.IHPBNEOJMPF != null)
		{
			BFHCDDBABKH.text = PDBIBGGONJK.IHPBNEOJMPF.MOLMKCBPIAH.EFBNCCHMFCE;
			MHMAIOOJJDF.gameObject.SetActive(value: true);
			MHMAIOOJJDF.text = PDBIBGGONJK.BDCMIACAKOL.MOLMKCBPIAH.EFBNCCHMFCE;
			LDIMAGLOLCN.gameObject.SetActive(value: true);
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(PDBIBGGONJK.IHPBNEOJMPF.LLHOLOLDGHL, MFKJAPBBBAB.color.a);
			CS_0024_003C_003E8__locals5.targetType = (PDBIBGGONJK.IHPBNEOJMPF.IICELMMHJHB ? GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect : GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
		}
		else
		{
			BFHCDDBABKH.text = HOMJKCMHFCE.OEFJKLGKDEC(45019);
			MHMAIOOJJDF.gameObject.SetActive(value: false);
			LDIMAGLOLCN.gameObject.SetActive(value: false);
			MFKJAPBBBAB.color = HLPLEHKCNJN;
			CS_0024_003C_003E8__locals5.targetType = GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal;
		}
		MHCKECCEIAH.DCCGIKDBLPO(JNANCDEFBOB).onClick = (GameObject go) =>
		{
			GNHHLMOFCEC.GNHFFGNCPFF lCHDHKPOFMB = new GNHHLMOFCEC.GNHFFGNCPFF(null, CS_0024_003C_003E8__locals5.targetType);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIChrSkinDescriptionDialog, lCHDHKPOFMB);
		};
		RectTransform rectTransform = JNANCDEFBOB.transform.Find("Root/Trans_IconPaint")?.GetComponent<RectTransform>();
		RectTransform rectTransform2 = JNANCDEFBOB.transform.Find("Root/Trans_IconEffect")?.GetComponent<RectTransform>();
		if ((object)rectTransform != null)
		{
			rectTransform.EJIOKCJNFOL(CS_0024_003C_003E8__locals5.targetType == GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinNormal);
		}
		rectTransform2?.EJIOKCJNFOL(CS_0024_003C_003E8__locals5.targetType == GNHHLMOFCEC.LIDIICAHPEO.WeaponSkinEffect);
		POLLHGLNHMB.text = KKIELGCOKND(GCJKPDLBMCJ.NLCEOGLCJCH, DIPOHLGEJEK + 1);
		uint pPELAJBDGDG = PDBIBGGONJK.PPELAJBDGDG;
		List<uint> list = FKCLLBPGGHA.BJEFOHKCIFK.ToList();
		list.set_Item(ICOKBBGAGFM, pPELAJBDGDG);
		IMGHLAAAHKD(ICGOHPDABOJ);
		if (pPELAJBDGDG == 0)
		{
			Singleton<KELJMBAIJAC>.Instance.AFFHLFMDIDP();
			EDCCENIBJBJ(ODANKKABDON: true);
		}
		else if (LDMHEHEFKNL)
		{
			Singleton<KELJMBAIJAC>.Instance.AFFHLFMDIDP();
			LHDKOAIDGEM = new HGMCBKNLAEM(GCJKPDLBMCJ.CMJCEJMNODO, GCJKPDLBMCJ.DKDOMIBBDEE, list, HOLJOACHMPG: true, GCJKPDLBMCJ.OBBAMKMGCNE);
			Singleton<KELJMBAIJAC>.Instance.MKHFMGPDJBH(OAMMNCEICPB, LHDKOAIDGEM);
			Singleton<KELJMBAIJAC>.Instance.NHKOIFHOFLB(DIPOHLGEJEK, GCJKPDLBMCJ);
			Singleton<KELJMBAIJAC>.Instance.MFKHGEONMMO();
		}
	}

	private void KAFOJMLFGDF()
	{
		foreach (ICGBLIANLLB item in KHDJIBDKLGG)
		{
			item.CGMELDAPOIG();
		}
	}

	private void OAPEHMOLJCA()
	{
		bool flag = GCJKPDLBMCJ.OLEDCHBCNBE == (EEIIGLMIPPJ.MDBMCIMKNMK == 2);
		ICFLGONHGME.gameObject.SetActive(flag);
		ECBMEDOHPHF.gameObject.SetActive(!flag && EEIIGLMIPPJ.MDBMCIMKNMK == 1);
		EFHIKPBGMBH.gameObject.SetActive(!flag && EEIIGLMIPPJ.MDBMCIMKNMK == 2);
		string nBHANCLADBI = EEIIGLMIPPJ.NBHANCLADBI;
		if (flag)
		{
			string text = HOMJKCMHFCE.OEFJKLGKDEC(45005);
			MKCJEBJHGFJ.text = text + nBHANCLADBI;
		}
		else
		{
			string text = HOMJKCMHFCE.OEFJKLGKDEC(45006);
			AAJMCNLCMNO.text = text + nBHANCLADBI;
			AMOHCMPJONN.text = text + nBHANCLADBI;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BFHCDDBABKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkinName");
		MHMAIOOJJDF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Quality");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		POLLHGLNHMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Type");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		ACFBJCMBAMF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ChrWeaponSkinItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		POIPDMLGGHG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Hold");
		ECBMEDOHPHF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSet");
		BLJOMMMLNOP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnChange");
		JGDPDBLFICI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnShowCondition");
		HPKKEMOFINB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnUnlock");
		HLNHKDLLPMJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoBuy");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		NFEEGNCDKNL = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Hold");
		KEGFGDEJHLI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeapon");
		LNHBJHPDIGD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSlot");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ECPCOGMFEPE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content1");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		LBHHIGEKKJD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_WeaponList");
		EOPMGAJBEJD = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_PartsList");
		MKCJEBJHGFJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SettedName");
		ICFLGONHGME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Setted");
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		NPNJPLMNCBA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TabBar");
		HDLCBGHDMBM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SkinChangeTab1");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		INDANMBFCAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Slot");
		DEECNDDLLIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChangeSetted");
		EFHIKPBGMBH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Skin");
		JNANCDEFBOB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Effect");
	}

	private void IHMALKOPNCH(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		KHJGFDMCFBF CS_0024_003C_003E8__locals10 = new KHJGFDMCFBF();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem = FJBGLHBOJJI.DMLAAAJAFLL as PGLMGJIICKD;
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem.OCJHPGDFPFE(AEGBDPPNNHC: false);
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem.ILFCCKDIDPC(HAGLNLAFGNA: false);
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem.HLOACDMENKG(GCJKPDLBMCJ, ICOKBBGAGFM, CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ), LMOJOLOLOCJ);
		uint eAMCAOJJNDJ = EAMCAOJJNDJ;
		if (CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ) == eAMCAOJJNDJ)
		{
			LDBLDDCGFKH(ICOKBBGAGFM, CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem);
		}
		uint num = GCJKPDLBMCJ.NDKENKKMGNK[ICOKBBGAGFM];
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem.GODIHICHAIF(CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ) == num);
		if (CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ) == num)
		{
			JHDOPJPDAHA = LMOJOLOLOCJ;
		}
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem.BIAOPJMJOEO((int i1) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.LDBLDDCGFKH(i1, CS_0024_003C_003E8__locals10.uiBtnChrWeaponPartsSkinItem, LDMHEHEFKNL: true);
		});
	}

	private void NALLPDAEDDM()
	{
		FJNFBKDECBM.MFJBHGKIIHO = MFJBHGKIIHO.Weapon;
		RepeatedField<uint> repeatedField = Singleton<KOBBPNOHLFJ>.Instance.IFNELFLJMFK(GCJKPDLBMCJ.JKBFIAPPDKF.PAPJDGEPNMB);
		if (repeatedField == null)
		{
			repeatedField = new RepeatedField<uint>();
		}
		List<uint> list;
		if (!KEDLINPKNFJ)
		{
			list = repeatedField.ToList();
		}
		else
		{
			list = new List<uint>();
			foreach (uint item in repeatedField)
			{
				int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(60u, item);
				bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(60u, item);
				if (num == 1 && !flag)
				{
					list.Add(item);
				}
			}
		}
		list.Insert(0, 0u);
		FJNFBKDECBM.MPCNKJNKGOL();
		FJNFBKDECBM.ELJBEGGFCNM(list);
	}

	private void NAGPPPPAFDF()
	{
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			FBGEKGLHCKO = GCJKPDLBMCJ.OBBAMKMGCNE;
			HINMCBJMFAI();
			break;
		case BNDAEIADJFA.WeaponPart:
			EAMCAOJJNDJ = GCJKPDLBMCJ.NDKENKKMGNK[ICOKBBGAGFM];
			LHNGGLKCOCE();
			break;
		}
	}

	[CompilerGenerated]
	private void NCFPLOKFFDD(int ONIFPOFFDEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void MIEPIKEBANC(bool DODIOJALIDM)
	{
		LEIONBBDBHG = !DODIOJALIDM;
	}

	[CompilerGenerated]
	private void MHAEJLPFLLK(int ONIFPOFFDEJ)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void MGOPHNFALDN(EOICOPLMKAL HFFBNOLPGEK, bool JMIBAFKJDJF)
	{
		GCJKPDLBMCJ = HFFBNOLPGEK.GOOJKACKHMK;
		KLGNABCHPOK();
		if (JMIBAFKJDJF)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(29012u, OMBLGEKENFA);
			INIMINHCKFJ((!GCJKPDLBMCJ.OLEDCHBCNBE) ? 1 : 2);
			HGPHAOJIIHC(KIIFMGKIHJD);
		}
	}

	private void ELCLJLDMENC(int JFDBEBMJNEE)
	{
		EKLBFBLNNMC(JFDBEBMJNEE);
	}

	private void FJMCKALHIAG()
	{
		FJNFBKDECBM.MFJBHGKIIHO = MFJBHGKIIHO.WeaponPart;
		RepeatedField<uint> repeatedField = Singleton<IDIKFEAIMIJ>.Instance.KEAMCDCIGNB(GCJKPDLBMCJ.NLCEOGLCJCH, ICOKBBGAGFM);
		if (repeatedField == null)
		{
			repeatedField = new RepeatedField<uint>();
		}
		List<uint> list;
		if (!KEDLINPKNFJ)
		{
			list = repeatedField.ToList();
		}
		else
		{
			list = new List<uint>();
			foreach (uint item in repeatedField)
			{
				int num = Singleton<BJMKLHLNMJL>.Instance.FJMOFKDCHHI(61u, item);
				bool flag = Singleton<BJMKLHLNMJL>.Instance.FLKLPEABHJM(61u, item);
				if (num == 1 && !flag)
				{
					list.Add(item);
				}
			}
		}
		list.Insert(0, 0u);
		FJNFBKDECBM.MPCNKJNKGOL();
		FJNFBKDECBM.ELJBEGGFCNM(list);
	}

	private void IBAMNGIKDJC()
	{
		JMGMKOCHNEP();
		BDDHPKFFDEN();
		FHGMBGJIBNN();
		DGGALJNAFIL();
	}

	private void POJFCEPMFNK()
	{
		LBHHIGEKKJD.FNDPOPNPFMI = OJMLIEKCKFK;
		LBHHIGEKKJD.PLPAJEHLGFB = DMJMOCDONLC;
	}

	public PGHELPOPBDP(Transform IIHMKDNGOAA, KCDMAMEOMKH PJLNDMCDEPD)
		: base(IIHMKDNGOAA, PJLNDMCDEPD)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void BDDHPKFFDEN()
	{
		foreach (JCKHDGPFLLL item in MEHOHEFMACC)
		{
			bool eAAKFGMPOPE = GCJKPDLBMCJ.OLEDCHBCNBE == (item.MDBMCIMKNMK == 2);
			item.PPFLFFGMGJO(eAAKFGMPOPE);
		}
	}

	private void LDHEBOHNDDC()
	{
		if (!(null != FJNFBKDECBM))
		{
			FJNFBKDECBM = Singleton<NNHAJKKJGGJ>.Instance.IFLCEHKBEAM(EIOLKJPFNDD.gameObject, null, NAGPPPPAFDF);
		}
	}

	public override void FJCKNDEFDKB(bool IDJOLHPECMD)
	{
		AGHHMENBCAK(IDJOLHPECMD);
	}

	private void OJMLIEKCKFK(LoopGridViewItem FJBGLHBOJJI)
	{
		DFAPCEFGJND iMBDBDFDNLH = new DFAPCEFGJND(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void DMJMOCDONLC(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		CIMIDHLKFBL CS_0024_003C_003E8__locals10 = new CIMIDHLKFBL();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem = FJBGLHBOJJI.DMLAAAJAFLL as DFAPCEFGJND;
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem.OCJHPGDFPFE(AEGBDPPNNHC: false);
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem.ILFCCKDIDPC(HAGLNLAFGNA: false);
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem.HLDGPLJJOGI(CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ), LMOJOLOLOCJ, GCJKPDLBMCJ.NLCEOGLCJCH);
		if (CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ) == FBGEKGLHCKO)
		{
			AKAEKCGOMOH(CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem);
		}
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem.GODIHICHAIF(CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ) == GCJKPDLBMCJ.OBBAMKMGCNE);
		if (CGJMMCMDOEJ.get_Item(LMOJOLOLOCJ) == GCJKPDLBMCJ.OBBAMKMGCNE)
		{
			IDDJNDIKFJH = LMOJOLOLOCJ;
		}
		CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem.BIAOPJMJOEO(() =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.AKAEKCGOMOH(CS_0024_003C_003E8__locals10.uiBtnChrWeaponSkinItem, LDMHEHEFKNL: true);
		});
	}

	private unsafe void EGOCEMFMGFN(List<MKMOGDHAEGO> MJMHPJCKDNM, ref List<uint> HHMLDMAPCHM)
	{
		IOrderedEnumerable<MKMOGDHAEGO> orderedEnumerable = MJMHPJCKDNM.OrderBy((MKMOGDHAEGO BPHHALPPCME) => (GCJKPDLBMCJ.OBBAMKMGCNE != BPHHALPPCME.IHCHOJFOAAJ) ? 1 : 0).ThenBy((MKMOGDHAEGO o) => Singleton<KOBBPNOHLFJ>.Instance.ANFDELIIEHL(BNDAEIADJFA.Weapon, o.IHCHOJFOAAJ) switch
		{
			BDDICLOEIAF.Lock => 3, 
			BDDICLOEIAF.GoBuy => 2, 
			BDDICLOEIAF.CanUnlock => 1, 
			BDDICLOEIAF.Unlock => 0, 
			_ => throw new ArgumentOutOfRangeException(), 
		}).ThenByDescending((Func<MKMOGDHAEGO, uint>)((MKMOGDHAEGO o) =>
		{
			//IL_0002: Unsupported input type for neg.
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Expected I4, but got Unknown
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(int*)(nint)/*Error near IL_0004: Stack underflow*/ = 0 - /*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}))
			.ThenByDescending((MKMOGDHAEGO o) => o.LLHOLOLDGHL);
		HHMLDMAPCHM = new List<uint>();
		foreach (MKMOGDHAEGO item in orderedEnumerable)
		{
			HHMLDMAPCHM.Add(item.IHCHOJFOAAJ);
		}
		if (FJNFBKDECBM.IsReverse)
		{
			HHMLDMAPCHM.Reverse();
		}
	}

	private void INIMINHCKFJ(int JFDBEBMJNEE)
	{
		if (EEIIGLMIPPJ != null)
		{
			EEIIGLMIPPJ.OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
		EEIIGLMIPPJ = MEHOHEFMACC.get_Item(JFDBEBMJNEE - 1);
		EEIIGLMIPPJ.OCJHPGDFPFE(AEGBDPPNNHC: true);
		OAPEHMOLJCA();
		if (EEIIGLMIPPJ.MDBMCIMKNMK == 1)
		{
			CNBMCNKFKGM.OLEDCHBCNBE = false;
		}
		else if (EEIIGLMIPPJ.MDBMCIMKNMK == 2)
		{
			CNBMCNKFKGM.OLEDCHBCNBE = true;
			CNBMCNKFKGM.BJBBGOFLBJE = FKCLLBPGGHA.JKCGCFFHCAE;
		}
		JMGMKOCHNEP();
	}

	public static string KKIELGCOKND(uint LKJJDDCIOML, int MFKPKHGPOCK)
	{
		return LKPKEOCIFAI.IMPLHDGFNFE.GetDataById(LKJJDDCIOML).KKIELGCOKND(MFKPKHGPOCK);
	}

	private void CPPHEDOGLMN()
	{
		MNBBMGEBNNO = new List<LPJMJFIBEPM>();
		int childCount = NPNJPLMNCBA.childCount;
		for (int i = 0; i < 2; i++)
		{
			CBBEFNIAENN CS_0024_003C_003E8__locals5 = new CBBEFNIAENN();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			Transform transform = null;
			if (i < childCount)
			{
				transform = NPNJPLMNCBA.GetChild(i);
			}
			if (null == transform)
			{
				transform = UnityEngine.Object.Instantiate(HDLCBGHDMBM, NPNJPLMNCBA);
			}
			LPJMJFIBEPM lPJMJFIBEPM = new LPJMJFIBEPM(transform);
			MNBBMGEBNNO.Add(lPJMJFIBEPM);
			lPJMJFIBEPM.PKBKGFGNFBL(i);
			CS_0024_003C_003E8__locals5.i1 = i;
			lPJMJFIBEPM.BBMFFFNGJKJ(() =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.NBFJFGFBJPB(CS_0024_003C_003E8__locals5.i1);
				CS_0024_003C_003E8__locals5._003C_003E4__this.ODMIKFOKGFI();
			});
		}
	}

	[CompilerGenerated]
	private void ELDJAMMJHAO(int ONIFPOFFDEJ)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void JMGMKOCHNEP()
	{
		CONKMLADLDH(CNBMCNKFKGM);
	}

	public static PGHELPOPBDP IHKLFBDIPGC(Transform IIHMKDNGOAA, KCDMAMEOMKH PJLNDMCDEPD)
	{
		return new PGHELPOPBDP(IIHMKDNGOAA, PJLNDMCDEPD);
	}

	private void NKMKAMAAGBN()
	{
		MEHOHEFMACC = new List<JCKHDGPFLLL>();
		MEHOHEFMACC.Add(AENAEIDIHME(1, 45003));
		MEHOHEFMACC.Add(AENAEIDIHME(2, 45004));
	}

	private void IMGHLAAAHKD(PGLMGJIICKD MKHDCIJMOFK)
	{
		HIDPBHANHMM();
		if (MKHDCIJMOFK.JBDEIJDNHBI == BDDICLOEIAF.Unlock)
		{
			bool flag = GCJKPDLBMCJ.NDKENKKMGNK[MKHDCIJMOFK.DMPHBCMIKDG] == MKHDCIJMOFK.PPELAJBDGDG;
			DEECNDDLLIH.gameObject.SetActive(flag);
			BLJOMMMLNOP.transform.parent.gameObject.SetActive(!flag);
			return;
		}
		LCOJLGLMMCB(MKHDCIJMOFK.JBDEIJDNHBI);
		if (null != FMBBGBBDIBJ && MKHDCIJMOFK.JBDEIJDNHBI == BDDICLOEIAF.CanUnlock)
		{
			FMBBGBBDIBJ.gameObject.JMHGAPHAOEO(MKHDCIJMOFK.NHGLKBABAFI);
		}
	}

	private void DGGALJNAFIL()
	{
		MOCMKOEHBEB?.Clear();
		MOCMKOEHBEB = new List<PGLMGJIICKD>();
		NAIDBOFOMDK dataById = LKPKEOCIFAI.IMPLHDGFNFE.GetDataById(GCJKPDLBMCJ.NLCEOGLCJCH);
		for (int i = 0; i < GCJKPDLBMCJ.BNNAFAOJJNA.Count; i++)
		{
			RepeatedField<uint> repeatedField = dataById.KMDNJCIPCFN(i + 1);
			Transform transform = null;
			if (LNHBJHPDIGD.transform.childCount > i)
			{
				transform = LNHBJHPDIGD.transform.GetChild(i);
			}
			if (repeatedField == null || repeatedField.Length == 0)
			{
				if (null != transform)
				{
					transform.gameObject.SetActive(value: false);
				}
				continue;
			}
			PGLMGJIICKD pGLMGJIICKD = new PGLMGJIICKD(LNHBJHPDIGD, transform);
			MOCMKOEHBEB.Add(pGLMGJIICKD);
			pGLMGJIICKD.KMBOGEGDBAG();
			pGLMGJIICKD.HLOACDMENKG(GCJKPDLBMCJ, i, GCJKPDLBMCJ.NDKENKKMGNK[i]);
			pGLMGJIICKD.ILFCCKDIDPC(KIIFMGKIHJD == 1);
			pGLMGJIICKD.BIAOPJMJOEO(EKLBFBLNNMC);
			pGLMGJIICKD.MAIFJPCNBGP(IDJOLHPECMD: false);
			foreach (uint item in repeatedField)
			{
				if (Singleton<IDIKFEAIMIJ>.Instance.NFKLLGDFAPH(item))
				{
					pGLMGJIICKD.MAIFJPCNBGP(IDJOLHPECMD: true);
					break;
				}
			}
		}
	}

	public override void FAGHHFMMNLH(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		this.GCJKPDLBMCJ = GCJKPDLBMCJ;
		KLGNABCHPOK();
		JHIAINFNGJG = HOMJKCMHFCE.OEFJKLGKDEC(45025);
		APEPKFICAEM = false;
		DLOFEACKEEJ();
		NKMKAMAAGBN();
		GIPMDINICKO();
		LDHEBOHNDDC();
		CPPHEDOGLMN();
		POJFCEPMFNK();
		COGGNCIFCEJ();
		AKMIEMLOLKM();
	}

	[CompilerGenerated]
	private void OLGONPNGIFG(GameObject PJIBLJBPEAO)
	{
		JLDPBJACLEC();
	}

	[CompilerGenerated]
	private void MLBFIOOEMNL(GameObject PJIBLJBPEAO)
	{
		JFPLKKFDFMI();
	}

	private void EBLCFHOICEJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private int EGKALAPAKCN(IPLKCKKPEBM BPHHALPPCME)
	{
		if (GCJKPDLBMCJ.NDKENKKMGNK == null || GCJKPDLBMCJ.NDKENKKMGNK.Count == 0)
		{
			return 0;
		}
		if (!GCJKPDLBMCJ.NDKENKKMGNK.Contains(BPHHALPPCME.IHCHOJFOAAJ))
		{
			return 1;
		}
		return 0;
	}

	public override void IAADGMJOODK()
	{
		MHEEICBDOEE();
	}

	[CompilerGenerated]
	private void KMBLELCIFIN(GameObject PJIBLJBPEAO)
	{
		EKNHMHCEIMJ();
	}

	[CompilerGenerated]
	private void JJGIIIHHAJJ(int ONIFPOFFDEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void ODMIKFOKGFI()
	{
		LDHEBOHNDDC();
		LDIMAGLOLCN.gameObject.SetActive(MBOPFFLAAME == BNDAEIADJFA.WeaponPart);
		POLLHGLNHMB.gameObject.SetActive(MBOPFFLAAME == BNDAEIADJFA.WeaponPart);
		LBHHIGEKKJD.gameObject.SetActive(MBOPFFLAAME == BNDAEIADJFA.Weapon);
		EOPMGAJBEJD.gameObject.SetActive(MBOPFFLAAME == BNDAEIADJFA.WeaponPart);
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			FBGEKGLHCKO = GCJKPDLBMCJ.OBBAMKMGCNE;
			NALLPDAEDDM();
			break;
		case BNDAEIADJFA.WeaponPart:
			GBDMKMMJFFB(ICOKBBGAGFM);
			EAMCAOJJNDJ = GCJKPDLBMCJ.NDKENKKMGNK[ICOKBBGAGFM];
			FJMCKALHIAG();
			break;
		}
		NAGPPPPAFDF();
	}

	[CompilerGenerated]
	private void LKAKKCKHKBH(GameObject PJIBLJBPEAO)
	{
		LMNDLJEAOLM();
	}

	[CompilerGenerated]
	private void EHIHKAMJGMD()
	{
		PEEOCFAAGAC = true;
		MPACGKDBMMP();
		Singleton<MessageSystemEx>.Instance.SendMessage(29013u, false);
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		switch (MBOPFFLAAME)
		{
		case BNDAEIADJFA.Weapon:
			Singleton<KOBBPNOHLFJ>.Instance.NKFDLMIPAPL(60, OJHLDPOPNDA.BJBBGOFLBJE);
			Singleton<KOBBPNOHLFJ>.Instance.CLGDIFCFAFL(OJHLDPOPNDA.BJBBGOFLBJE, GCJKPDLBMCJ.NLCEOGLCJCH);
			HBECJHJFLOJ.KOABEMLGAEJ();
			IMGHLAAAHKD(HBECJHJFLOJ);
			EJDFDPCPODA(OJHLDPOPNDA.JIELCEJALFO.LOFOELMBDBM.EFBNCCHMFCE, OJHLDPOPNDA.JIELCEJALFO.LLHOLOLDGHL);
			break;
		case BNDAEIADJFA.WeaponPart:
			Singleton<KOBBPNOHLFJ>.Instance.NKFDLMIPAPL(61, PDBIBGGONJK.PPELAJBDGDG);
			Singleton<IDIKFEAIMIJ>.Instance.KMBHBIFHJIO(PDBIBGGONJK.PPELAJBDGDG, PDBIBGGONJK.IHPBNEOJMPF.PAPJDGEPNMB);
			ICGOHPDABOJ.KOABEMLGAEJ();
			IMGHLAAAHKD(ICGOHPDABOJ);
			EJDFDPCPODA(PDBIBGGONJK.IHPBNEOJMPF.LOFOELMBDBM.EFBNCCHMFCE, PDBIBGGONJK.IHPBNEOJMPF.LLHOLOLDGHL);
			break;
		}
	}
}
