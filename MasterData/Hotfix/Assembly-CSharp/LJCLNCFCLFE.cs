using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using DG.Tweening;
using GF2.Data;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using Lobby.World;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LJCLNCFCLFE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DPGCEOGLKIB
	{
		public uint OMPKIALFHKL;

		public DPGCEOGLKIB(uint GLMHFKJLMDP)
		{
			OMPKIALFHKL = GLMHFKJLMDP;
		}
	}

	public enum DKOMJJBCCEL
	{
		Functional = 5,
		Heartfelt = 4
	}

	[CompilerGenerated]
	private sealed class PJMFIDGEIMD
	{
		public LJCLNCFCLFE _003C_003E4__this;

		public bool isVisible;

		public PJMFIDGEIMD()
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

		internal void ELJMBFLLDAG(object o)
		{
			_003C_003E4__this.PDDMHNJJJDJ.KJKHOEOBEPE(isVisible);
		}
	}

	[CompilerGenerated]
	private sealed class JKMJLBIODEN
	{
		public uint tempOldPropertyLvl;

		public int s;

		public LJCLNCFCLFE _003C_003E4__this;

		internal void EFLEEJCIKIM(int msg)
		{
			if (msg == -1000001 && tempOldPropertyLvl < _003C_003E4__this.OIHGNNBIGOG)
			{
				string text = JPKBLHJDOAI.MEKONCAOKFG(NFLEDAOCNHH(_003C_003E4__this.JOBDHNGEFJL, _003C_003E4__this.BKFFKNILADP).BFMLOLHOLPC);
				string bFMLOLHOLPC = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803253), _003C_003E4__this.LFKMKHDANDG.MOLMKCBPIAH.EFBNCCHMFCE, text);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendCompleteDialog, new CKJGNFJDPPB.ALOIGIFNONP(DKOMJJBCCEL.Functional, bFMLOLHOLPC, text, s, _003C_003E4__this.JOBDHNGEFJL), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
		}

		public JKMJLBIODEN()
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
	private sealed class JLBBOFHHGBB
	{
		public string titalHint;

		public string propertyDes;

		public int s;

		public JLBBOFHHGBB()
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

		internal void HFOCIBKDNKK(int msg)
		{
			if (msg == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendCompleteDialog, new CKJGNFJDPPB.ALOIGIFNONP(DKOMJJBCCEL.Heartfelt, titalHint, propertyDes, s, 0u), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
		}
	}

	[CompilerGenerated]
	private sealed class JOMJOMMBALA
	{
		public float oldV;

		public Image bar;

		public LJCLNCFCLFE _003C_003E4__this;

		internal void LMBPNOGMIED(float x)
		{
			bar.fillAmount = x;
		}

		internal void GACABJNKINO()
		{
			if (_003C_003E4__this.PEJABEHDECC != null)
			{
				_003C_003E4__this.PEJABEHDECC.Kill();
				_003C_003E4__this.PEJABEHDECC = null;
			}
		}

		public JOMJOMMBALA()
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

		internal float JPEMOJGDFDE()
		{
			return oldV;
		}
	}

	[CompilerGenerated]
	private sealed class BGKIEHKICKP
	{
		public uint jumpId;

		public LJCLNCFCLFE _003C_003E4__this;

		public Action<object> _003C_003E9__5;

		internal void BFMOFECNLEB()
		{
			AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.ForceCloseEnhanceBlack = false;
			AVG3DMainSystem.IMEHFOJFKKB.JFBBAACJADL();
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
			_003C_003E4__this.OBBAHOMKLNP();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object oo) =>
			{
				Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD = false;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)jumpId);
			});
		}

		public BGKIEHKICKP()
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

		internal void IGLDANLJIPN(object oo)
		{
			Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)jumpId);
		}
	}

	private uint PDOJOGBPJDB;

	private int KGNNNKJAGBM;

	private int ACAELJPDDBP;

	private int OAOCLFIIIHG;

	private uint JOBDHNGEFJL;

	private uint BKFFKNILADP;

	private uint OIHGNNBIGOG;

	private uint OBDHLAEKBLJ;

	public bool GDLGFEMPFDB;

	private int KCIDMLFNMGL;

	private AJKNCHEJGEA MAPNILNBIDA;

	private bool MLLFPCKEDJI;

	private List<ANLICBIHLBP> AOIKJECDICF = new List<ANLICBIHLBP>();

	public static Dictionary<DevelopProperty, uint> OLPMHIMIOGC = new Dictionary<DevelopProperty, uint>
	{
		{
			DevelopProperty.Pow,
			100u
		},
		{
			DevelopProperty.ShieldArmor,
			101u
		},
		{
			DevelopProperty.MaxHp,
			102u
		},
		{
			DevelopProperty.ElementAddPhysics,
			200u
		},
		{
			DevelopProperty.ElementAddFire,
			201u
		},
		{
			DevelopProperty.ElementAddElectric,
			202u
		},
		{
			DevelopProperty.ElementAddIce,
			203u
		},
		{
			DevelopProperty.ElementAddPoison,
			204u
		},
		{
			DevelopProperty.ElementAddWater,
			205u
		},
		{
			DevelopProperty.ElementAddAll,
			231u
		}
	};

	public static Dictionary<uint, Sprite> PAFHINJCBPE = new Dictionary<uint, Sprite>();

	public static Dictionary<uint, DevelopProperty> EEIINNJGEEG = new Dictionary<uint, DevelopProperty>();

	private static Dictionary<string, uint> EOFJFJGPDDE = new Dictionary<string, uint>();

	private static Dictionary<DevelopProperty, int> LELPBFCPPCD = new Dictionary<DevelopProperty, int>();

	private List<ECJDBLKIBMN> GBLGNOBFEOG = new List<ECJDBLKIBMN>();

	private List<KLIHJEOJHKL> BNLFIABAMJM = new List<KLIHJEOJHKL>();

	private Dictionary<uint, int> PGFJHMOBIOO = new Dictionary<uint, int>();

	public ComScreenItemV2 DEHEFBAMMLN;

	private uint CHFELCFKMFB;

	private LNHECHIEIEM IDMLDKDNJPG;

	private Tween PEJABEHDECC;

	public bool DOGPBPJMODC;

	private uint LFPFGDDDMKN;

	private uint DNCFELHLFIF;

	private long PLAIBLJJEEE;

	private int DOJMMLCAIIH;

	private int HPFALMNHGCJ;

	private float MKAJNBGDNJH;

	private HEGCPBKNPCI NPCCBAOBGJA;

	private EBOKHIFNPPP GBABMABCIOM;

	private float KABNLJEHNFB;

	private DPGCEOGLKIB NEEBPPIPBBP;

	private static readonly int KDOLELPFJJM = 7;

	private DKOMJJBCCEL CDMAKNJFINA = DKOMJJBCCEL.Functional;

	private OOEDOMCFFAM CJJPIJOMNDO;

	private PCODPEIDJAH LFKMKHDANDG;

	private EOICOPLMKAL BHADJBBLBDL;

	public bool NAGFBGBIMCN;

	private bool BICNAOBJNFP;

	private bool DPOJMHHDGDE;

	private bool ILKMNAGECKD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IDMFIJOOBFF;

	private Text HCEELJKCHIG;

	private Text AIHOJJGGFOE;

	private Text ECAMPGGCBNN;

	private Text BALPIFAECBK;

	private Text CJANFHOCCAB;

	private Text IENAAEFILFK;

	private Button GDAFPBPJKPG;

	private GFButton CLGCPGOHAND;

	private GFButton KMCMCDFMDKJ;

	private Button JELLIJHLKJO;

	private Button MDOKDHOMPNJ;

	private ScrollListChild HKDMMOINGKK;

	private ScrollListChild MLJPFJFFIIA;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text DAJHDMDEDHA;

	private Image LBHEJMDLBEI;

	private RectTransform DADNMCNJMHB;

	private RectTransform JDKMMAFHIOE;

	private RectTransform HLPHBIFMDFN;

	private Image PFLMIFILLCD;

	private Image JMIFMGJCBAB;

	private RectTransform NOCCAJMECGB;

	private Image GJMJBJBOALH;

	private Text JFDPMKCGLGL;

	private RectTransform DPDNPHNFBGF;

	private RectTransform EPMPLPGCNAN;

	private RectTransform LMFILCEKANN;

	private RectTransform CBCOPACFBEC;

	private RectTransform EFCMLBLPNGO;

	private RectTransform BEGAAGOCPOH;

	private RectTransform GADPEJIEJKC;

	private RectTransform LNMBAIFCPNO;

	private RectTransform PDDMHNJJJDJ;

	private RectTransform HLOFCPMENPJ;

	private Text FAOONCFIPDE;

	private ScrollListChild FIIEFCKCCIL;

	private Button KBNPGNHFAML;

	private RectTransform AMIIGBAOOKK;

	private Image FCJKJEHOINH;

	private Animator KNLOEPNJDIK;

	private Animator PNHNELFEIMK;

	private RectTransform NBMMEGBMLDK;

	private ScrollRect ODDKEKFADEO;

	public DKOMJJBCCEL LGFOHOONDND => CDMAKNJFINA;

	public PCODPEIDJAH GOIGHHDIENL => LFKMKHDANDG;

	private void OIKMCHBNCAP(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		BICNAOBJNFP = false;
		DPOJMHHDGDE = false;
		ILKMNAGECKD = false;
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			if (PGFJHMOBIOO.Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803239)));
				return;
			}
			JKMJLBIODEN CS_0024_003C_003E8__locals15 = new JKMJLBIODEN();
			CS_0024_003C_003E8__locals15._003C_003E4__this = this;
			OAOCLFIIIHG = ACAELJPDDBP;
			CS_0024_003C_003E8__locals15.s = OAOCLFIIIHG;
			MEEPNICFFEB(JMIFMGJCBAB, JMIFMGJCBAB.fillAmount, PFLMIFILLCD.fillAmount);
			CS_0024_003C_003E8__locals15.tempOldPropertyLvl = OBDHLAEKBLJ;
			Singleton<JPDDBPPGNOC>.Instance.OJHEFMPEKJB(ICFIIDOHDNC(CMKMNMPAKDE), ODPKFAJAAFA.Property, LFKMKHDANDG.IHCHOJFOAAJ, (int msg) =>
			{
				if (msg == -1000001 && CS_0024_003C_003E8__locals15.tempOldPropertyLvl < CS_0024_003C_003E8__locals15._003C_003E4__this.OIHGNNBIGOG)
				{
					string text = JPKBLHJDOAI.MEKONCAOKFG(NFLEDAOCNHH(CS_0024_003C_003E8__locals15._003C_003E4__this.JOBDHNGEFJL, CS_0024_003C_003E8__locals15._003C_003E4__this.BKFFKNILADP).BFMLOLHOLPC);
					string bFMLOLHOLPC = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803253), CS_0024_003C_003E8__locals15._003C_003E4__this.LFKMKHDANDG.MOLMKCBPIAH.EFBNCCHMFCE, text);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendCompleteDialog, new CKJGNFJDPPB.ALOIGIFNONP(DKOMJJBCCEL.Functional, bFMLOLHOLPC, text, CS_0024_003C_003E8__locals15.s, CS_0024_003C_003E8__locals15._003C_003E4__this.JOBDHNGEFJL), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
			});
		}
		else
		{
			if (CDMAKNJFINA != DKOMJJBCCEL.Heartfelt)
			{
				return;
			}
			JLBBOFHHGBB CS_0024_003C_003E8__locals18 = new JLBBOFHHGBB();
			if (PGFJHMOBIOO.Count == 0)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803239)));
				return;
			}
			HPFALMNHGCJ = DOJMMLCAIIH;
			CS_0024_003C_003E8__locals18.s = HPFALMNHGCJ;
			MEEPNICFFEB(GJMJBJBOALH, GJMJBJBOALH.fillAmount, FCJKJEHOINH.fillAmount);
			CS_0024_003C_003E8__locals18.propertyDes = HOMJKCMHFCE.OEFJKLGKDEC(300003);
			CS_0024_003C_003E8__locals18.titalHint = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(803254), LFKMKHDANDG.MOLMKCBPIAH.EFBNCCHMFCE, CS_0024_003C_003E8__locals18.propertyDes);
			PLAIBLJJEEE += HPFALMNHGCJ;
			Singleton<JPDDBPPGNOC>.Instance.OJHEFMPEKJB(ICFIIDOHDNC(CMKMNMPAKDE), ODPKFAJAAFA.Love, LFKMKHDANDG.IHCHOJFOAAJ, (int msg) =>
			{
				if (msg == -1000001)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendCompleteDialog, new CKJGNFJDPPB.ALOIGIFNONP(DKOMJJBCCEL.Heartfelt, CS_0024_003C_003E8__locals18.titalHint, CS_0024_003C_003E8__locals18.propertyDes, CS_0024_003C_003E8__locals18.s, 0u), 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
			});
		}
	}

	private void EDJCHLJMMEF()
	{
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			if (NAGFBGBIMCN)
			{
				ILFOHJKNMAF(HAMJCPFIONN: true);
				NKBGIDAIOMB(HAMJCPFIONN: false);
			}
			else
			{
				ILFOHJKNMAF(PGFJHMOBIOO.Count != 0);
				NKBGIDAIOMB(PGFJHMOBIOO.Count == 0);
			}
			BEOBHKPPJDJ(HAMJCPFIONN: false);
		}
		else if (CDMAKNJFINA == DKOMJJBCCEL.Heartfelt)
		{
			BEOBHKPPJDJ(HAMJCPFIONN: true);
			ILFOHJKNMAF(HAMJCPFIONN: false);
			NKBGIDAIOMB(HAMJCPFIONN: false);
		}
	}

	private void ILFOHJKNMAF(bool HAMJCPFIONN)
	{
		PJMFIDGEIMD CS_0024_003C_003E8__locals7 = new PJMFIDGEIMD();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.isVisible = HAMJCPFIONN;
		JOIAMAPEEMI();
		if (CS_0024_003C_003E8__locals7.isVisible)
		{
			MAPNILNBIDA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object o) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.PDDMHNJJJDJ.KJKHOEOBEPE(CS_0024_003C_003E8__locals7.isVisible);
			});
		}
		else
		{
			PDDMHNJJJDJ.KJKHOEOBEPE(CS_0024_003C_003E8__locals7.isVisible);
		}
		if (!CS_0024_003C_003E8__locals7.isVisible)
		{
			KGNNNKJAGBM = 0;
			return;
		}
		if (JOBDHNGEFJL == 1)
		{
			PDOJOGBPJDB = BHADJBBLBDL.LPLECHGMALC((int)BKFFKNILADP);
		}
		else
		{
			PDOJOGBPJDB = BHADJBBLBDL.LPLECHGMALC(7);
		}
		uint num = PDOJOGBPJDB + (uint)KGNNNKJAGBM;
		Dictionary<uint, List<int>> dictionary = OONCIPLFBNG(JOBDHNGEFJL, BKFFKNILADP);
		int aCAELJPDDBP = 0;
		int num2 = 0;
		uint num3 = 0u;
		uint num4 = 0u;
		uint num5 = 0u;
		uint num6 = 0u;
		GDLGFEMPFDB = false;
		for (uint num7 = 1u; num7 <= dictionary.Count; num7++)
		{
			if (!dictionary.TryGetValue(num7, out var value))
			{
				continue;
			}
			num3 = num7;
			num2 += value.get_Item(0);
			aCAELJPDDBP = value.get_Item(1);
			if (num3 > 1)
			{
				num5 += (uint)dictionary.get_Item(num7 - 1).get_Item(0);
			}
			if (PDOJOGBPJDB < num2 && num6 == 0)
			{
				num6 = ((num3 != 1) ? (num6 + (uint)dictionary.get_Item(num7 - 1).get_Item(0)) : 0u);
			}
			if (num == num2)
			{
				if (num7 == dictionary.Count)
				{
					num3 = (uint)dictionary.Count;
					GDLGFEMPFDB = true;
					num4 = (uint)dictionary.get_Item((uint)dictionary.Count).get_Item(0);
				}
				else
				{
					num3 = num7;
					num4 = (uint)dictionary.get_Item(num7 + 1).get_Item(0);
					num5 += (uint)dictionary.get_Item(num7 + 1).get_Item(0);
				}
				break;
			}
			if (num < num2)
			{
				aCAELJPDDBP = ((num7 != 1) ? dictionary.get_Item(num7 - 1).get_Item(1) : 0);
				num3 = num7 - 1;
				num4 = (uint)value.get_Item(0);
				break;
			}
			if (num > num2 && num7 == dictionary.Count)
			{
				GDLGFEMPFDB = true;
				num4 = (uint)value.get_Item(0);
				break;
			}
		}
		ACAELJPDDBP = aCAELJPDDBP;
		IDMFIJOOBFF.text = LKPKEOCIFAI.FJHELPGOLFH(803250).NHIJNFCHPLL.EFBNCCHMFCE;
		if (KGNNNKJAGBM == 0)
		{
			if (PDOJOGBPJDB <= num5)
			{
				HCEELJKCHIG.text = $"{0}<color=#ce9100></color>/{num4}";
			}
			else
			{
				HCEELJKCHIG.text = $"{(int)(PDOJOGBPJDB - num5)}<color=#ce9100></color>/{num4}";
			}
		}
		else
		{
			HCEELJKCHIG.text = $"{(int)PDOJOGBPJDB}<color=#ce9100>+{KGNNNKJAGBM}</color>/{num4}";
		}
		if (PDOJOGBPJDB <= num5)
		{
			JMIFMGJCBAB.fillAmount = 0f;
		}
		else
		{
			JMIFMGJCBAB.fillAmount = (float)(PDOJOGBPJDB - num5) / (float)num4;
		}
		if (num <= num5)
		{
			PFLMIFILLCD.fillAmount = 0f;
		}
		else
		{
			PFLMIFILLCD.fillAmount = (float)(num - num5) / (float)num4;
		}
		FJEPCMPIFJH fJEPCMPIFJH = NFLEDAOCNHH(JOBDHNGEFJL, BKFFKNILADP);
		string text = "";
		if (fJEPCMPIFJH != null)
		{
			text = JPKBLHJDOAI.MEKONCAOKFG(fJEPCMPIFJH.BFMLOLHOLPC);
		}
		BALPIFAECBK.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (num3 != 0)
		{
			NOCCAJMECGB.KJKHOEOBEPE(JLDANEKNAAH: true);
			AIHOJJGGFOE.KJKHOEOBEPE(JLDANEKNAAH: true);
			ECAMPGGCBNN.KJKHOEOBEPE(JLDANEKNAAH: true);
			AIHOJJGGFOE.text = text;
			if (JOBDHNGEFJL == 2)
			{
				ECAMPGGCBNN.text = $"+{(float)ACAELJPDDBP / 1000f * 100f}%";
			}
			else
			{
				ECAMPGGCBNN.text = $"+{ACAELJPDDBP}";
			}
		}
		else
		{
			NOCCAJMECGB.KJKHOEOBEPE(JLDANEKNAAH: false);
			AIHOJJGGFOE.KJKHOEOBEPE(JLDANEKNAAH: false);
			ECAMPGGCBNN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		OIHGNNBIGOG = num3;
		OBDHLAEKBLJ = EHJLMMGNALD(PDOJOGBPJDB);
		NBMMEGBMLDK.KJKHOEOBEPE(OIHGNNBIGOG != OBDHLAEKBLJ);
		KCIDMLFNMGL = dictionary.Count;
		BALPIFAECBK.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(803251L).NHIJNFCHPLL), num3, dictionary.Count, text);
	}

	private void DDMEKACJLIA(PDEFFAPDPFG OIAPNLFMIFI)
	{
		if (PGFJHMOBIOO.ContainsKey(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM))
		{
			PGFJHMOBIOO.get_Item(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM)++;
		}
		else
		{
			PGFJHMOBIOO.set_Item(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM, 1);
		}
		ADBBGDNIGPL(OIAPNLFMIFI);
		OIAPNLFMIFI.AFFEFIPHJLP(AEGBDPPNNHC: true);
		BNJGNAKINDO();
	}

	private void GNKPNICFKLN()
	{
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			Transform transform = EIOLKJPFNDD.transform;
			for (int num = transform.childCount - 1; num >= 0; num--)
			{
				UnityEngine.Object.Destroy(transform.GetChild(num).gameObject);
			}
			DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.KADEGAJEBFE(EIOLKJPFNDD.gameObject, BNLFIABAMJM, GEMDNMEGLBE);
			DEHEFBAMMLN.IsMultipleChoice = false;
		}
		else if (CDMAKNJFINA == DKOMJJBCCEL.Heartfelt)
		{
			Transform transform2 = EIOLKJPFNDD.transform;
			for (int num2 = transform2.childCount - 1; num2 >= 0; num2--)
			{
				UnityEngine.Object.Destroy(transform2.GetChild(num2).gameObject);
			}
			DEHEFBAMMLN = Singleton<NNHAJKKJGGJ>.Instance.NKJEBDJNIJD(EIOLKJPFNDD.gameObject, BNLFIABAMJM, GEMDNMEGLBE);
			DEHEFBAMMLN.IsMultipleChoice = false;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void ENOBELNOHNN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ILKMNAGECKD = true;
		IKEOJODHFLF();
	}

	private void IKEOJODHFLF()
	{
		if (!DPOJMHHDGDE)
		{
			return;
		}
		if (BICNAOBJNFP)
		{
			if (OBDHLAEKBLJ == OIHGNNBIGOG)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(803252));
				PNHNELFEIMK.SetTrigger("Swipe");
			}
		}
		else
		{
			_ = ILKMNAGECKD;
		}
		NAGFBGBIMCN = true;
		JIPANPHFBJB();
		BNJGNAKINDO();
		ILNDBJKOMAE();
		ELJGLJKELFK();
		NAGFBGBIMCN = false;
	}

	private void MEEPNICFFEB(Image OLMDOLGNCOL, float FGCBJOLFKGN, float HFJICCIEGMG)
	{
		JOMJOMMBALA CS_0024_003C_003E8__locals8 = new JOMJOMMBALA();
		CS_0024_003C_003E8__locals8.oldV = FGCBJOLFKGN;
		CS_0024_003C_003E8__locals8.bar = OLMDOLGNCOL;
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CLMCIOJGFDL();
		PEJABEHDECC = DOTween.To(() => CS_0024_003C_003E8__locals8.oldV, (float x) =>
		{
			CS_0024_003C_003E8__locals8.bar.fillAmount = x;
		}, HFJICCIEGMG, 1f).SetEase(Ease.InOutSine).OnComplete(() =>
		{
			if (CS_0024_003C_003E8__locals8._003C_003E4__this.PEJABEHDECC != null)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.PEJABEHDECC.Kill();
				CS_0024_003C_003E8__locals8._003C_003E4__this.PEJABEHDECC = null;
			}
		});
	}

	private void ADBBGDNIGPL(PDEFFAPDPFG OIAPNLFMIFI)
	{
		KLIHJEOJHKL bIDCOAPNEHE = OIAPNLFMIFI.BIDCOAPNEHE;
		if (bIDCOAPNEHE.FKCKMFIFDGD == DKOMJJBCCEL.Functional)
		{
			PJKLHCGKIGH(OIAPNLFMIFI);
		}
		else if (bIDCOAPNEHE.FKCKMFIFDGD == DKOMJJBCCEL.Heartfelt)
		{
			AIAIADDMMKP(OIAPNLFMIFI);
		}
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CLGCPGOHAND).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MLLFPCKEDJI = true;
			ELJGLJKELFK();
		};
		MHCKECCEIAH.DCCGIKDBLPO(KBNPGNHFAML).onClick = (GameObject PJIBLJBPEAO) =>
		{
			MLLFPCKEDJI = false;
			ELJGLJKELFK();
		};
		MHCKECCEIAH.DCCGIKDBLPO(KMCMCDFMDKJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (BHADJBBLBDL.GNJKHHNHNDO != null)
			{
				MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800820), LFKMKHDANDG.MOLMKCBPIAH.EFBNCCHMFCE), null, (object BPHHALPPCME) =>
				{
					BGKIEHKICKP CS_0024_003C_003E8__locals5 = new BGKIEHKICKP();
					CS_0024_003C_003E8__locals5._003C_003E4__this = this;
					CS_0024_003C_003E8__locals5.jumpId = Singleton<CBKFICBBIIB>.Instance.FKPBBLLPLKM(BHADJBBLBDL.OMPKIALFHKL);
					if (CS_0024_003C_003E8__locals5.jumpId != 0)
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(2f, () =>
						{
							AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.ForceCloseEnhanceBlack = false;
							AVG3DMainSystem.IMEHFOJFKKB.JFBBAACJADL();
							Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
							CS_0024_003C_003E8__locals5._003C_003E4__this.OBBAHOMKLNP();
							Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object oo) =>
							{
								Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD = false;
								MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
								Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals5.jumpId);
							});
						});
					}
				}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}

	private void CJGCOINKMMO()
	{
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			BEGAAGOCPOH.KJKHOEOBEPE(JLDANEKNAAH: true);
			GADPEJIEJKC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else if (CDMAKNJFINA == DKOMJJBCCEL.Heartfelt)
		{
			BEGAAGOCPOH.KJKHOEOBEPE(JLDANEKNAAH: false);
			GADPEJIEJKC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void CLMCIOJGFDL()
	{
		if (PEJABEHDECC != null)
		{
			PEJABEHDECC.Kill();
			PEJABEHDECC = null;
		}
	}

	private void FCGHHKGPJKF()
	{
		BNLFIABAMJM.Clear();
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			LKPKEOCIFAI.LBKJBMCNJAH.ForcePreLoadAll();
			Dictionary<JPDDBPPGNOC.GMOHBPDKAIE, int> dictionary = Singleton<JPDDBPPGNOC>.Instance.PBENOPPKDJK;
			{
				foreach (NPDBADNNMIJ item in LKPKEOCIFAI.LBKJBMCNJAH.GetList())
				{
					foreach (KeyValuePair<JPDDBPPGNOC.GMOHBPDKAIE, int> item2 in dictionary)
					{
						if (item2.Key.HFECNFHCGGM == item.HFECNFHCGGM)
						{
							BNLFIABAMJM.Add(new KLIHJEOJHKL(item2.Key, item.HFECNFHCGGM, item2.Value, CDMAKNJFINA));
						}
					}
				}
				return;
			}
		}
		if (CDMAKNJFINA != DKOMJJBCCEL.Heartfelt)
		{
			return;
		}
		LKPKEOCIFAI.GECKAOLFKLM.ForcePreLoadAll();
		Dictionary<JPDDBPPGNOC.GMOHBPDKAIE, int> dictionary2 = Singleton<JPDDBPPGNOC>.Instance.PBENOPPKDJK;
		foreach (PABNADBNCOC item3 in LKPKEOCIFAI.GECKAOLFKLM.GetList())
		{
			foreach (KeyValuePair<JPDDBPPGNOC.GMOHBPDKAIE, int> item4 in dictionary2)
			{
				if (item4.Key.HFECNFHCGGM == item3.HFECNFHCGGM)
				{
					BNLFIABAMJM.Add(new KLIHJEOJHKL(item4.Key, item3.HFECNFHCGGM, item4.Value, CDMAKNJFINA));
				}
			}
		}
	}

	public static FJEPCMPIFJH NFLEDAOCNHH(uint PCHAGOEKBJC, uint ECNNNCPGHBK)
	{
		if (PCHAGOEKBJC == 0)
		{
			return null;
		}
		PPEELGIAONO dataById = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(PCHAGOEKBJC);
		if (dataById == null)
		{
			return null;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			FJEPCMPIFJH dataById2 = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(repeatedField[i]);
			if (dataById2.ECNNNCPGHBK == ECNNNCPGHBK)
			{
				return dataById2;
			}
		}
		return null;
	}

	private void CDCNNFAABNH()
	{
		Transform transform = MLJPFJFFIIA.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		KIJHDCDMCCF[] array = new KIJHDCDMCCF[2]
		{
			KIJHDCDMCCF.DineGiftProficiency,
			KIJHDCDMCCF.DineGiftLove
		};
		for (int j = 0; j < array.Length; j++)
		{
			DKOMJJBCCEL dKOMJJBCCEL = (DKOMJJBCCEL)array[j];
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? MLJPFJFFIIA.GHHMGPGKEBD() : transform.GetChild(num));
			ECJDBLKIBMN eCJDBLKIBMN = null;
			if (num < GBLGNOBFEOG.Count)
			{
				eCJDBLKIBMN = GBLGNOBFEOG.get_Item(num);
			}
			else
			{
				eCJDBLKIBMN = new ECJDBLKIBMN(transform2);
				GBLGNOBFEOG.Add(eCJDBLKIBMN);
			}
			eCJDBLKIBMN.PKBKGFGNFBL(new ECJDBLKIBMN.GDIELEEEONM(dKOMJJBCCEL));
			eCJDBLKIBMN.NKKEJDKGIKJ(CDMAKNJFINA == dKOMJJBCCEL);
			eCJDBLKIBMN.CJIGNPLGKCI(BLJFJJDBHPC);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	private void IAPHOFDJNGO()
	{
		Transform transform = FIIEFCKCCIL.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num = LFKMKHDANDG.FEEFMPNHIOM;
		int num2 = 0;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(1L).BJHIGAPDGBP;
		List<uint> list = new List<uint>();
		for (int j = 0; j < repeatedField.Count; j++)
		{
			FJEPCMPIFJH dataById = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(repeatedField[j]);
			if (!list.Contains(dataById.ECNNNCPGHBK))
			{
				PDFLJJEEALM(dataById, num2);
				list.Add(dataById.ECNNNCPGHBK);
				num2++;
			}
		}
		repeatedField = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(2L).BJHIGAPDGBP;
		list.Clear();
		for (int k = 0; k < repeatedField.Count; k++)
		{
			FJEPCMPIFJH dataById2 = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(repeatedField[k]);
			if (!list.Contains(dataById2.ECNNNCPGHBK) && dataById2.ECNNNCPGHBK == num)
			{
				PDFLJJEEALM(dataById2, num2);
				list.Add(dataById2.ECNNNCPGHBK);
				num2++;
			}
		}
	}

	public static Dictionary<KLIHJEOJHKL, int> IPGDCHAOBKP(SuperGridScrollerController AGJMLNJBCDG)
	{
		List<LoopGridViewItem> list = AGJMLNJBCDG.MPMPDFCPKKC();
		Dictionary<KLIHJEOJHKL, int> dictionary = new Dictionary<KLIHJEOJHKL, int>();
		for (int i = 0; i < list.Count; i++)
		{
			PDEFFAPDPFG pDEFFAPDPFG = list.get_Item(i).DMLAAAJAFLL as PDEFFAPDPFG;
			if (pDEFFAPDPFG.PLOJGEPEHHL != 0)
			{
				dictionary.set_Item(pDEFFAPDPFG.BIDCOAPNEHE, pDEFFAPDPFG.PLOJGEPEHHL);
			}
		}
		return dictionary;
	}

	private void GDMEBNIJCIO(PDEFFAPDPFG OIAPNLFMIFI)
	{
		KLIHJEOJHKL bIDCOAPNEHE = OIAPNLFMIFI.BIDCOAPNEHE;
		if (bIDCOAPNEHE.FKCKMFIFDGD == DKOMJJBCCEL.Functional)
		{
			IIEAIKNNHEM(OIAPNLFMIFI);
		}
		else if (bIDCOAPNEHE.FKCKMFIFDGD == DKOMJJBCCEL.Heartfelt)
		{
			FPIKKPLIPNH(OIAPNLFMIFI);
		}
	}

	protected void FPIKKPLIPNH(PDEFFAPDPFG OIAPNLFMIFI)
	{
		KLIHJEOJHKL bIDCOAPNEHE = OIAPNLFMIFI.BIDCOAPNEHE;
		foreach (PABNADBNCOC item in LKPKEOCIFAI.GECKAOLFKLM.GetList())
		{
			if (item.HFECNFHCGGM == bIDCOAPNEHE.HFECNFHCGGM)
			{
				DOJMMLCAIIH -= (int)item.EGNKMFPPLDL[bIDCOAPNEHE.IILPPJKCLIO];
				if (DOJMMLCAIIH < 0)
				{
					DOJMMLCAIIH = 0;
				}
				break;
			}
		}
	}

	protected void AIAIADDMMKP(PDEFFAPDPFG OIAPNLFMIFI)
	{
		KLIHJEOJHKL bIDCOAPNEHE = OIAPNLFMIFI.BIDCOAPNEHE;
		foreach (PABNADBNCOC item in LKPKEOCIFAI.GECKAOLFKLM.GetList())
		{
			if (item.HFECNFHCGGM == bIDCOAPNEHE.HFECNFHCGGM)
			{
				DOJMMLCAIIH += (int)item.EGNKMFPPLDL[bIDCOAPNEHE.IILPPJKCLIO];
				break;
			}
		}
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

	private void BNJGNAKINDO()
	{
		CJGCOINKMMO();
		EDJCHLJMMEF();
	}

	[CompilerGenerated]
	private void DICNANNKHGH(GameObject PJIBLJBPEAO)
	{
		if (BHADJBBLBDL.GNJKHHNHNDO == null)
		{
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800820), LFKMKHDANDG.MOLMKCBPIAH.EFBNCCHMFCE), null, (object BPHHALPPCME) =>
		{
			BGKIEHKICKP CS_0024_003C_003E8__locals5 = new BGKIEHKICKP();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.jumpId = Singleton<CBKFICBBIIB>.Instance.FKPBBLLPLKM(BHADJBBLBDL.OMPKIALFHKL);
			if (CS_0024_003C_003E8__locals5.jumpId != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(2f, () =>
				{
					AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.ForceCloseEnhanceBlack = false;
					AVG3DMainSystem.IMEHFOJFKKB.JFBBAACJADL();
					Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
					CS_0024_003C_003E8__locals5._003C_003E4__this.OBBAHOMKLNP();
					Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object oo) =>
					{
						Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD = false;
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
						Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals5.jumpId);
					});
				});
			}
		}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void PLHDJFLIGJI()
	{
		DAJHDMDEDHA.text = LFKMKHDANDG.DJALINLLLHN.EFBNCCHMFCE;
		Transform iIHMKDNGOAA = HKDMMOINGKK.JBJILGPFMHJ();
		NPCCBAOBGJA = new HEGCPBKNPCI(iIHMKDNGOAA);
		NPCCBAOBGJA.PKBKGFGNFBL(BHADJBBLBDL);
		LBHEJMDLBEI.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + CJJPIJOMNDO.FKDGELDHGHP);
	}

	public void LHBJGBMFIFO()
	{
		PAFHINJCBPE.Clear();
		EEIINNJGEEG.Clear();
		foreach (KeyValuePair<DevelopProperty, uint> item in OLPMHIMIOGC)
		{
			DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(item.Key.OCIGKCMKFJN());
			PAFHINJCBPE.set_Item(item.Value, APCFNMEIDEM.LJKFCBPIPDA(dOJMNCEFIOO.HJANMMINPGN));
			EEIINNJGEEG.set_Item(item.Value, item.Key);
		}
	}

	[CompilerGenerated]
	private void BMMEPPFHCMJ(GameObject PJIBLJBPEAO)
	{
		MLLFPCKEDJI = true;
		ELJGLJKELFK();
	}

	private void PDFLJJEEALM(FJEPCMPIFJH NDPOONIEMHK, int OAHICAMOEAH)
	{
		Dictionary<string, uint> dictionary = OPCMBODFJPC();
		Transform transform = FIIEFCKCCIL.transform;
		Transform transform2 = null;
		transform2 = ((transform.childCount <= OAHICAMOEAH) ? FIIEFCKCCIL.GHHMGPGKEBD() : transform.GetChild(OAHICAMOEAH));
		ANLICBIHLBP aNLICBIHLBP = null;
		if (OAHICAMOEAH < AOIKJECDICF.Count)
		{
			aNLICBIHLBP = AOIKJECDICF.get_Item(OAHICAMOEAH);
		}
		else
		{
			aNLICBIHLBP = new ANLICBIHLBP(transform2);
			AOIKJECDICF.Add(aNLICBIHLBP);
		}
		FJEPCMPIFJH fJEPCMPIFJH = NFLEDAOCNHH(JOBDHNGEFJL, BKFFKNILADP);
		uint num = 0u;
		FJEPCMPIFJH fJEPCMPIFJH2 = null;
		if (fJEPCMPIFJH == null || NDPOONIEMHK.LFGKLDPELDJ != fJEPCMPIFJH.BFMLOLHOLPC)
		{
			num = ((NDPOONIEMHK.PCHAGOEKBJC != 1) ? (BHADJBBLBDL.PANIMMFPKCB(KDOLELPFJJM)?.JJDBINEHHEK ?? 0) : (BHADJBBLBDL.PANIMMFPKCB((int)NDPOONIEMHK.ECNNNCPGHBK)?.JJDBINEHHEK ?? 0));
		}
		else
		{
			num = OIHGNNBIGOG;
			if (NDPOONIEMHK.PCHAGOEKBJC == 1)
			{
				fJEPCMPIFJH2 = BHADJBBLBDL.PANIMMFPKCB((int)NDPOONIEMHK.ECNNNCPGHBK);
			}
			else
			{
				fJEPCMPIFJH2 = BHADJBBLBDL.PANIMMFPKCB(KDOLELPFJJM);
			}
		}
		aNLICBIHLBP.PKBKGFGNFBL(new ANLICBIHLBP.LPBKBBGGBDF(OAHICAMOEAH, NDPOONIEMHK.PCHAGOEKBJC, NDPOONIEMHK.ECNNNCPGHBK, JPKBLHJDOAI.MEKONCAOKFG(NDPOONIEMHK.LFGKLDPELDJ), PGFJHMOBIOO, dictionary.get_Item(JPKBLHJDOAI.MEKONCAOKFG(NDPOONIEMHK.LFGKLDPELDJ)), num));
		transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void HNADAADEKAO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BICNAOBJNFP = true;
		IKEOJODHFLF();
	}

	private void OGDJEOJINGE()
	{
		DOJMMLCAIIH = 0;
		PLAIBLJJEEE = BHADJBBLBDL.GNJKHHNHNDO.KEBPCGHDCNO;
		LFPFGDDDMKN = BHADJBBLBDL.GNJKHHNHNDO.IKFEJIEOGIP;
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LFPFGDDDMKN);
		DNCFELHLFIF = GBABMABCIOM.KEBPCGHDCNO;
	}

	private void JIPANPHFBJB()
	{
		PGFJHMOBIOO.Clear();
		MJCNFHPHIEO();
		OGDJEOJINGE();
	}

	private static List<FFOHFCBKGON.OCOJLHJMIBH.FLLJCJCBNAN> ICFIIDOHDNC(SuperGridScrollerController AGJMLNJBCDG)
	{
		List<FFOHFCBKGON.OCOJLHJMIBH.FLLJCJCBNAN> list = new List<FFOHFCBKGON.OCOJLHJMIBH.FLLJCJCBNAN>();
		foreach (KeyValuePair<KLIHJEOJHKL, int> item in IPGDCHAOBKP(AGJMLNJBCDG))
		{
			KLIHJEOJHKL key = item.Key;
			int value = item.Value;
			FFOHFCBKGON.OCOJLHJMIBH.FLLJCJCBNAN fLLJCJCBNAN = new FFOHFCBKGON.OCOJLHJMIBH.FLLJCJCBNAN();
			fLLJCJCBNAN.HFECNFHCGGM = key.HFECNFHCGGM;
			fLLJCJCBNAN.IILPPJKCLIO = key.IILPPJKCLIO;
			fLLJCJCBNAN.DLNMMODBIIJ = (uint)value;
			list.Add(fLLJCJCBNAN);
		}
		return list;
	}

	public void IJKGHACDMJA()
	{
		LNMBAIFCPNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		LFPFGDDDMKN = BHADJBBLBDL.GNJKHHNHNDO.IKFEJIEOGIP;
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LFPFGDDDMKN);
		DNCFELHLFIF = GBABMABCIOM.KEBPCGHDCNO;
		JFDPMKCGLGL.text = $"{PLAIBLJJEEE}<color=#ce9100>+{DOJMMLCAIIH}</color>/{DNCFELHLFIF}";
		float num = DNCFELHLFIF;
		if (num == 0f)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1);
			if (dataById != null)
			{
				num = dataById.KEBPCGHDCNO;
			}
		}
		long num2 = PLAIBLJJEEE;
		if (LFPFGDDDMKN > 1 && LFPFGDDDMKN < LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
		{
			EBOKHIFNPPP dataById2 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LFPFGDDDMKN - 1);
			num2 = PLAIBLJJEEE - dataById2.KEBPCGHDCNO;
			num -= (float)dataById2.KEBPCGHDCNO;
		}
		KABNLJEHNFB = (float)num2 / num;
		MKAJNBGDNJH = KABNLJEHNFB + (float)DOJMMLCAIIH / num;
		float fillAmount = KABNLJEHNFB * 0.8f + 0.1f;
		float fillAmount2 = MKAJNBGDNJH * 0.8f + 0.1f;
		FCJKJEHOINH.fillAmount = fillAmount2;
		GJMJBJBOALH.fillAmount = fillAmount;
		if (MKAJNBGDNJH >= 1f)
		{
			DOGPBPJMODC = false;
		}
		else
		{
			DOGPBPJMODC = true;
		}
		if (DOJMMLCAIIH == 0)
		{
			bool flag = Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(BHADJBBLBDL.OMPKIALFHKL);
			if (LFPFGDDDMKN >= LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF && (!flag || !BHADJBBLBDL.GNJKHHNHNDO.HJHIMCMNHJD))
			{
				EBOKHIFNPPP dataById3 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 2);
				EBOKHIFNPPP dataById4 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF - 1);
				if (dataById3 != null && dataById4 != null)
				{
					uint num3 = dataById4.KEBPCGHDCNO - dataById3.KEBPCGHDCNO;
					JFDPMKCGLGL.text = $"{num3}/{num3}";
					GJMJBJBOALH.fillAmount = 1f;
				}
			}
			else if (LFPFGDDDMKN >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
			{
				EBOKHIFNPPP dataById5 = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL - 1);
				if (dataById5 != null)
				{
					JFDPMKCGLGL.text = $"{num2}/{dataById5.KEBPCGHDCNO}";
				}
			}
			else
			{
				JFDPMKCGLGL.text = $"{num2}/{num}";
			}
		}
		else
		{
			string arg = "<color=#EBB163>+" + DOJMMLCAIIH + "</color>";
			JFDPMKCGLGL.text = $"{num2}{arg}/{num}";
		}
	}

	private void BLJFJJDBHPC(ECJDBLKIBMN.GDIELEEEONM BLBAOLKJKLI)
	{
		CLMCIOJGFDL();
		KNLOEPNJDIK.SetTrigger("Switch");
		CDMAKNJFINA = BLBAOLKJKLI.FKCKMFIFDGD;
		PGFJHMOBIOO.Clear();
		BNJGNAKINDO();
		ILNDBJKOMAE();
		GNKPNICFKLN();
	}

	private void JOIAMAPEEMI()
	{
		if (MAPNILNBIDA != null)
		{
			MAPNILNBIDA.OFCHJEBIIKP();
			MAPNILNBIDA = null;
		}
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		PDEFFAPDPFG iMBDBDFDNLH = new PDEFFAPDPFG(ODDKEKFADEO, FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		NEEBPPIPBBP = MMCIMBBDCPD.CEGOMBCLFEM as DPGCEOGLKIB;
		if (NEEBPPIPBBP != null)
		{
			BHADJBBLBDL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(NEEBPPIPBBP.OMPKIALFHKL);
			uint item = Singleton<FHBNACNALEO>.Instance.PHJMIMBMIEN(NEEBPPIPBBP.OMPKIALFHKL).Item1;
			CJJPIJOMNDO = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item);
			LFKMKHDANDG = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(NEEBPPIPBBP.OMPKIALFHKL);
		}
	}

	private void MJCNFHPHIEO()
	{
		PDOJOGBPJDB = 0u;
		KGNNNKJAGBM = 0;
		ACAELJPDDBP = 0;
		OIHGNNBIGOG = 0u;
		KCIDMLFNMGL = 0;
		GDLGFEMPFDB = false;
	}

	private void GEMDNMEGLBE()
	{
		FKBLMJHOKOK();
		BIBCLPLCDGM();
	}

	private void BEOBHKPPJDJ(bool HAMJCPFIONN)
	{
		DADNMCNJMHB.KJKHOEOBEPE(HAMJCPFIONN);
		if (!HAMJCPFIONN)
		{
			DOJMMLCAIIH = 0;
			return;
		}
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			EFCMLBLPNGO.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (CDMAKNJFINA == DKOMJJBCCEL.Heartfelt)
		{
			EFCMLBLPNGO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Dorm))
		{
			EFCMLBLPNGO.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		bool flag = Singleton<CBKFICBBIIB>.Instance.CCKMLEKLIOA((uint)BHADJBBLBDL.BJHIGAPDGBP);
		EFCMLBLPNGO.KJKHOEOBEPE(flag);
		if (flag)
		{
			IJKGHACDMJA();
		}
	}

	private void NKBGIDAIOMB(bool HAMJCPFIONN)
	{
		EPMPLPGCNAN.KJKHOEOBEPE(HAMJCPFIONN);
		CJANFHOCCAB.text = HOMJKCMHFCE.OEFJKLGKDEC(803237);
	}

	private void NHHFNAENIPN()
	{
		JOIAMAPEEMI();
	}

	public void ALBBGBBNNEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DPOJMHHDGDE = true;
		IKEOJODHFLF();
	}

	private void FJMMGGADAHI()
	{
		LELPBFCPPCD.Clear();
		EOFJFJGPDDE.Clear();
	}

	private void ILNDBJKOMAE()
	{
		FCGHHKGPJKF();
		CDCNNFAABNH();
		FKBLMJHOKOK();
		BIBCLPLCDGM();
		MHCKECCEIAH.DCCGIKDBLPO(JELLIJHLKJO).onClick = OIKMCHBNCAP;
	}

	private void ELJGLJKELFK()
	{
		AMIIGBAOOKK.KJKHOEOBEPE(MLLFPCKEDJI);
		HLOFCPMENPJ.KJKHOEOBEPE(MLLFPCKEDJI);
		if (MLLFPCKEDJI)
		{
			IAPHOFDJNGO();
		}
	}

	private void GPKDBACAGPO()
	{
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		CMKMNMPAKDE.OOBMAFNFHCM();
		MHPMJKMPMPD();
		BJJOAHIINOM();
	}

	private void BIBCLPLCDGM()
	{
		CMKMNMPAKDE.FHFAPLPACHG(BNLFIABAMJM.Count);
		CMKMNMPAKDE.CHMBEHKCGJE(0);
		CMKMNMPAKDE.CHHMMJAGMHA();
		if (CDMAKNJFINA == DKOMJJBCCEL.Functional)
		{
			IENAAEFILFK.text = HOMJKCMHFCE.OEFJKLGKDEC(803269);
			LMFILCEKANN.KJKHOEOBEPE(BNLFIABAMJM.Count != 0);
			JELLIJHLKJO.KJKHOEOBEPE(BNLFIABAMJM.Count != 0);
			CBCOPACFBEC.KJKHOEOBEPE(BNLFIABAMJM.Count == 0);
		}
		else if (CDMAKNJFINA == DKOMJJBCCEL.Heartfelt)
		{
			if (BHADJBBLBDL != null && LFPFGDDDMKN >= LKPKEOCIFAI.EKOLJCJLCJM.ODHEEPAHILF && (!Singleton<CBKFICBBIIB>.Instance.LIMEBACAPIC(BHADJBBLBDL.OMPKIALFHKL) || !BHADJBBLBDL.GNJKHHNHNDO.HJHIMCMNHJD))
			{
				IENAAEFILFK.text = HOMJKCMHFCE.OEFJKLGKDEC(803267);
				LMFILCEKANN.KJKHOEOBEPE(JLDANEKNAAH: false);
				JELLIJHLKJO.KJKHOEOBEPE(JLDANEKNAAH: false);
				CBCOPACFBEC.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else if (PLAIBLJJEEE >= DNCFELHLFIF)
			{
				IENAAEFILFK.text = HOMJKCMHFCE.OEFJKLGKDEC(803267);
				LMFILCEKANN.KJKHOEOBEPE(JLDANEKNAAH: false);
				JELLIJHLKJO.KJKHOEOBEPE(JLDANEKNAAH: false);
				CBCOPACFBEC.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else if (LFPFGDDDMKN >= LKPKEOCIFAI.EKOLJCJLCJM.NNGJKGLBDDL)
			{
				IENAAEFILFK.text = HOMJKCMHFCE.OEFJKLGKDEC(803268);
				LMFILCEKANN.KJKHOEOBEPE(JLDANEKNAAH: false);
				JELLIJHLKJO.KJKHOEOBEPE(JLDANEKNAAH: false);
				CBCOPACFBEC.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				IENAAEFILFK.text = HOMJKCMHFCE.OEFJKLGKDEC(803269);
				LMFILCEKANN.KJKHOEOBEPE(BNLFIABAMJM.Count != 0);
				JELLIJHLKJO.KJKHOEOBEPE(BNLFIABAMJM.Count != 0);
				CBCOPACFBEC.KJKHOEOBEPE(BNLFIABAMJM.Count == 0);
			}
		}
	}

	public LJCLNCFCLFE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void DLEINKLBDJM(object BPHHALPPCME)
	{
		BGKIEHKICKP CS_0024_003C_003E8__locals5 = new BGKIEHKICKP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.jumpId = Singleton<CBKFICBBIIB>.Instance.FKPBBLLPLKM(BHADJBBLBDL.OMPKIALFHKL);
		if (CS_0024_003C_003E8__locals5.jumpId == 0)
		{
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(2f, () =>
		{
			AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.ForceCloseEnhanceBlack = false;
			AVG3DMainSystem.IMEHFOJFKKB.JFBBAACJADL();
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnNpcDialogInteractExit, null, null);
			CS_0024_003C_003E8__locals5._003C_003E4__this.OBBAHOMKLNP();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object oo) =>
			{
				Singleton<CBKFICBBIIB>.Instance.DFAPHOHCEJD = false;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals5.jumpId);
			});
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CGBMGEDJEOK.GIHGGCIHBLK(30143);
		FJMMGGADAHI();
		NHHFNAENIPN();
		NFEKKADCPNC();
		CJJPIJOMNDO = null;
		LFKMKHDANDG = null;
		BHADJBBLBDL = null;
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
		CMKMNMPAKDE.NBMOCKPCHGI();
		DEHEFBAMMLN.mBtn_TypeScreen.KJKHOEOBEPE(JLDANEKNAAH: false);
		DEHEFBAMMLN.mBtn_Close.onClick.Invoke();
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.MHEEICBDOEE();
		}
		DEHEFBAMMLN = null;
		BICNAOBJNFP = false;
		DPOJMHHDGDE = false;
		ILKMNAGECKD = false;
		Singleton<MessageSystemEx>.Instance.RemoveListener(42054u, HNADAADEKAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(42055u, ALBBGBBNNEP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41600u, ENOBELNOHNN);
		AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.BAECKMHJHKB.KMBPEBMHKDL.JIPMCCELHAN();
		AIOBKKKNLDF(JLDANEKNAAH: true);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGBMGEDJEOK.GIHGGCIHBLK(30142);
		AIOBKKKNLDF(JLDANEKNAAH: false);
		CDMAKNJFINA = DKOMJJBCCEL.Functional;
		LHBJGBMFIFO();
		JIPANPHFBJB();
		PLHDJFLIGJI();
		BNJGNAKINDO();
		GPKDBACAGPO();
		ILNDBJKOMAE();
		ELJGLJKELFK();
		Singleton<MessageSystemEx>.Instance.AddListener(42054u, HNADAADEKAO);
		Singleton<MessageSystemEx>.Instance.AddListener(42055u, ALBBGBBNNEP);
		Singleton<MessageSystemEx>.Instance.AddListener(41600u, ENOBELNOHNN);
	}

	public static Dictionary<string, uint> OPCMBODFJPC()
	{
		if (EOFJFJGPDDE.Count != 0)
		{
			return EOFJFJGPDDE;
		}
		EOFJFJGPDDE.Clear();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(1L).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			FJEPCMPIFJH dataById = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(repeatedField[i]);
			if (EOFJFJGPDDE.ContainsKey(JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ)))
			{
				if (EOFJFJGPDDE.get_Item(JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ)) < dataById.JJDBINEHHEK)
				{
					EOFJFJGPDDE.set_Item(JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ), dataById.JJDBINEHHEK);
				}
			}
			else
			{
				EOFJFJGPDDE.set_Item(JPKBLHJDOAI.MEKONCAOKFG(dataById.LFGKLDPELDJ), dataById.JJDBINEHHEK);
			}
		}
		repeatedField = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(2L).BJHIGAPDGBP;
		for (int j = 0; j < repeatedField.Count; j++)
		{
			FJEPCMPIFJH dataById2 = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(repeatedField[j]);
			if (EOFJFJGPDDE.ContainsKey(JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ)))
			{
				if (EOFJFJGPDDE.get_Item(JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ)) < dataById2.JJDBINEHHEK)
				{
					EOFJFJGPDDE.set_Item(JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ), dataById2.JJDBINEHHEK);
				}
			}
			else
			{
				EOFJFJGPDDE.set_Item(JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ), dataById2.JJDBINEHHEK);
			}
		}
		return EOFJFJGPDDE;
	}

	private void PJKLHCGKIGH(PDEFFAPDPFG OIAPNLFMIFI)
	{
		KLIHJEOJHKL bIDCOAPNEHE = OIAPNLFMIFI.BIDCOAPNEHE;
		if (bIDCOAPNEHE.FKCKMFIFDGD != DKOMJJBCCEL.Functional)
		{
			return;
		}
		foreach (NPDBADNNMIJ item in LKPKEOCIFAI.LBKJBMCNJAH.GetList())
		{
			if (item.HFECNFHCGGM == bIDCOAPNEHE.HFECNFHCGGM)
			{
				KGNNNKJAGBM += (int)item.AFCIMNGEEJG[bIDCOAPNEHE.IILPPJKCLIO];
				JOBDHNGEFJL = item.PCHAGOEKBJC;
				BKFFKNILADP = item.ECNNNCPGHBK;
				break;
			}
		}
		List<LoopGridViewItem> list = CMKMNMPAKDE.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			(list.get_Item(i).DMLAAAJAFLL as PDEFFAPDPFG).CPMHDLHLJKO(JOBDHNGEFJL, BKFFKNILADP);
		}
	}

	private void OCMIHHELHDJ(PDEFFAPDPFG OIAPNLFMIFI)
	{
		if (PGFJHMOBIOO.ContainsKey(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM))
		{
			PGFJHMOBIOO.get_Item(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM)--;
			if (PGFJHMOBIOO.get_Item(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM) == 0)
			{
				PGFJHMOBIOO.Remove(OIAPNLFMIFI.BIDCOAPNEHE.HFECNFHCGGM);
			}
		}
		GDMEBNIJCIO(OIAPNLFMIFI);
		if (OIAPNLFMIFI.PLOJGEPEHHL == 0)
		{
			OIAPNLFMIFI.AFFEFIPHJLP(AEGBDPPNNHC: false);
		}
		BNJGNAKINDO();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void AIOBKKKNLDF(bool JLDANEKNAAH)
	{
		AOMFIHOHBEE aOMFIHOHBEE = AVG3DMainSystem.IMEHFOJFKKB.DLEONICKLKD<AOMFIHOHBEE>();
		if (aOMFIHOHBEE != null)
		{
			if (JLDANEKNAAH)
			{
				aOMFIHOHBEE.JNGEEGEOFCI();
			}
			else
			{
				aOMFIHOHBEE.HEAHGBMBIPL();
			}
		}
	}

	private void IIEAIKNNHEM(PDEFFAPDPFG OIAPNLFMIFI)
	{
		KLIHJEOJHKL bIDCOAPNEHE = OIAPNLFMIFI.BIDCOAPNEHE;
		if (bIDCOAPNEHE.FKCKMFIFDGD == DKOMJJBCCEL.Functional)
		{
			foreach (NPDBADNNMIJ item in LKPKEOCIFAI.LBKJBMCNJAH.GetList())
			{
				if (item.HFECNFHCGGM == bIDCOAPNEHE.HFECNFHCGGM)
				{
					KGNNNKJAGBM -= (int)item.AFCIMNGEEJG[bIDCOAPNEHE.IILPPJKCLIO];
					break;
				}
			}
		}
		if (PGFJHMOBIOO.Count == 0)
		{
			KGNNNKJAGBM = 0;
			ACAELJPDDBP = 0;
			JOBDHNGEFJL = 0u;
			BKFFKNILADP = 0u;
		}
		List<LoopGridViewItem> list = CMKMNMPAKDE.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			(list.get_Item(i).DMLAAAJAFLL as PDEFFAPDPFG).CPMHDLHLJKO(JOBDHNGEFJL, BKFFKNILADP);
		}
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BNLFIABAMJM.Count && OIAPNLFMIFI.DMLAAAJAFLL is PDEFFAPDPFG pDEFFAPDPFG)
		{
			KLIHJEOJHKL kLIHJEOJHKL = BNLFIABAMJM.get_Item(JFDBEBMJNEE);
			if (kLIHJEOJHKL != null)
			{
				pDEFFAPDPFG.AJPNHAKJPKP(this, kLIHJEOJHKL, DDMEKACJLIA, OCMIHHELHDJ);
				pDEFFAPDPFG.IDHHLILEFDP();
			}
		}
	}

	public bool FFPHDKBGDIG(uint JOBDHNGEFJL, uint BKFFKNILADP)
	{
		if (PGFJHMOBIOO.Count != 0 && GDLGFEMPFDB)
		{
			return true;
		}
		uint num = 0u;
		int num2 = 0;
		Dictionary<uint, List<int>> dictionary = OONCIPLFBNG(JOBDHNGEFJL, BKFFKNILADP);
		num = ((JOBDHNGEFJL != 1) ? BHADJBBLBDL.LPLECHGMALC(7) : BHADJBBLBDL.LPLECHGMALC((int)BKFFKNILADP));
		for (uint num3 = 1u; num3 <= dictionary.Count; num3++)
		{
			if (dictionary.TryGetValue(num3, out var value))
			{
				num2 += value.get_Item(0);
				if (num == num2 && num3 == dictionary.Count)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void BJJOAHIINOM()
	{
		PLAIBLJJEEE = BHADJBBLBDL.GNJKHHNHNDO.KEBPCGHDCNO;
	}

	private void NFEKKADCPNC()
	{
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		IDMFIJOOBFF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrExpLv");
		HCEELJKCHIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrExpAdd");
		AIHOJJGGFOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrAttributeName");
		ECAMPGGCBNN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrAttributeNum");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		CJANFHOCCAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NoneText");
		IENAAEFILFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RightNoneText");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
		KMCMCDFMDKJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Dorm");
		JELLIJHLKJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSend");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		HKDMMOINGKK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DormLoveVow");
		MLJPFJFFIIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTab");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		DAJHDMDEDHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InfoName");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		DADNMCNJMHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VowBar");
		JDKMMAFHIOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTextLevel");
		HLPHBIFMDFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgressBar");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		JMIFMGJCBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarBefore");
		NOCCAJMECGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrAttribute");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		JFDPMKCGLGL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_VowBarNum");
		DPDNPHNFBGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VowBarImgIcon");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		LMFILCEKANN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightList");
		CBCOPACFBEC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRightNone");
		EFCMLBLPNGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DormLoveVow");
		BEGAAGOCPOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDetail");
		GADPEJIEJKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnDorm");
		LNMBAIFCPNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Remind");
		PDDMHNJJJDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChrExp");
		HLOFCPMENPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAttributeDetails");
		FAOONCFIPDE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttributeDetailsText");
		FIIEFCKCCIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content_AttributeDetails");
		KBNPGNHFAML = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_AttributeDetailsClose");
		AMIIGBAOOKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeDetailsClose");
		FCJKJEHOINH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBarAdd");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PNHNELFEIMK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root_ChrExp");
		NBMMEGBMLDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mask1");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
	}

	public static Dictionary<DevelopProperty, int> PJPIIDDJACM()
	{
		if (LELPBFCPPCD.Count != 0)
		{
			return LELPBFCPPCD;
		}
		LELPBFCPPCD.Clear();
		foreach (FJEPCMPIFJH item in LKPKEOCIFAI.OHLPHAPBCFE.GetList())
		{
			DevelopProperty key = DevelopProperty.None;
			PropertyData dataById = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(item.FOFDDIEMHCJ);
			if (dataById == null)
			{
				continue;
			}
			DevelopProperty[] array = NALGPDJGEOG.OPFBNANPLAJ;
			foreach (DevelopProperty developProperty in array)
			{
				if (dataById.NDJKIMIILAN(developProperty) != 0)
				{
					key = developProperty;
					break;
				}
			}
			if (LELPBFCPPCD.ContainsKey(key))
			{
				LELPBFCPPCD.get_Item(key)++;
			}
			else
			{
				LELPBFCPPCD.set_Item(key, 0);
			}
		}
		return LELPBFCPPCD;
	}

	[CompilerGenerated]
	private void HNHCOPJMCEI(GameObject PJIBLJBPEAO)
	{
		MLLFPCKEDJI = false;
		ELJGLJKELFK();
	}

	public static Dictionary<uint, List<int>> OONCIPLFBNG(uint PCHAGOEKBJC, uint ECNNNCPGHBK)
	{
		Dictionary<uint, List<int>> dictionary = new Dictionary<uint, List<int>>();
		if (PCHAGOEKBJC == 0)
		{
			return dictionary;
		}
		PPEELGIAONO dataById = LKPKEOCIFAI.JBBBFAJFIJB.GetDataById(PCHAGOEKBJC);
		if (dataById == null)
		{
			return dictionary;
		}
		RepeatedField<uint> repeatedField = dataById.BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			FJEPCMPIFJH dataById2 = LKPKEOCIFAI.OHLPHAPBCFE.GetDataById(repeatedField[i]);
			if (dataById2.ECNNNCPGHBK == ECNNNCPGHBK)
			{
				int item = FJKCFFMLNNK(dataById2);
				dictionary.set_Item(dataById2.JJDBINEHHEK, new List<int>
				{
					(int)dataById2.GOLBJICPKEE,
					item
				});
			}
		}
		return dictionary;
	}

	private void MHPMJKMPMPD()
	{
		GNKPNICFKLN();
	}

	public static int FJKCFFMLNNK(FJEPCMPIFJH FHMAHPLLGCK)
	{
		uint num = FHMAHPLLGCK.FOFDDIEMHCJ;
		PropertyData dataById = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(num);
		int num2 = 0;
		if (dataById != null)
		{
			uint key = FHMAHPLLGCK.PCHAGOEKBJC * 100 + FHMAHPLLGCK.ECNNNCPGHBK;
			if (EEIINNJGEEG.ContainsKey(key))
			{
				num2 = DHCBOKOAOOE.DBCGCFFKLEO(num, EEIINNJGEEG.get_Item(key));
			}
		}
		if (num2 == 0)
		{
			num2 = DHCBOKOAOOE.PNJKHELEABK(num);
		}
		return num2;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FKBLMJHOKOK()
	{
		if (DEHEFBAMMLN != null)
		{
			DEHEFBAMMLN.ELJBEGGFCNM(BNLFIABAMJM);
			DEHEFBAMMLN.LGCNDICBEGJ();
			if (DEHEFBAMMLN.FNOOFEDENDP() is List<KLIHJEOJHKL> bNLFIABAMJM)
			{
				BNLFIABAMJM = bNLFIABAMJM;
			}
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		NAGFBGBIMCN = true;
		JIPANPHFBJB();
		BNJGNAKINDO();
		ILNDBJKOMAE();
		ELJGLJKELFK();
		NAGFBGBIMCN = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private uint EHJLMMGNALD(uint ECEHEOAHPPL)
	{
		int num = 0;
		uint num2 = 0u;
		uint num3 = 0u;
		Dictionary<uint, List<int>> dictionary = OONCIPLFBNG(JOBDHNGEFJL, BKFFKNILADP);
		for (uint num4 = 1u; num4 <= dictionary.Count; num4++)
		{
			if (dictionary.TryGetValue(num4, out var value))
			{
				num2 = num4;
				num += value.get_Item(0);
				if (num2 > 1)
				{
					num3 += (uint)dictionary.get_Item(num4 - 1).get_Item(0);
				}
				if (ECEHEOAHPPL < num)
				{
					num2 = num4 - 1;
					break;
				}
				if (ECEHEOAHPPL == num)
				{
					num2 = num4;
					break;
				}
				if (ECEHEOAHPPL > num && num4 == dictionary.Count)
				{
					break;
				}
			}
		}
		return num2;
	}
}
