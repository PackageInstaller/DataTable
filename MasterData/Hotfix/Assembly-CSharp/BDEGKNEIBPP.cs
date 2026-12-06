using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDEGKNEIBPP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IIOLDIIEIBK
	{
		public long oldTotalExp;

		public uint upgradeExp;

		public long fullTotalExp;

		public AMONOMMLEJI season;

		public BDEGKNEIBPP _003C_003E4__this;

		internal void FEBBNHFFMPB(float totalExp)
		{
			int num = (int)(totalExp / (float)upgradeExp) + 1;
			float num2 = totalExp % (float)upgradeExp;
			if (totalExp >= (float)fullTotalExp)
			{
				num = (int)season.BNMOFKOHMOO;
				num2 = upgradeExp;
			}
			_003C_003E4__this.DCBAHOMAAIO.text = num.ToString();
			_003C_003E4__this.FMJMPKIFNBF.fillAmount = num2 / (float)upgradeExp;
			_003C_003E4__this.PLLFOGPFDOG.text = (int)num2 + "/" + upgradeExp;
		}

		internal float HANDPFGFBAK()
		{
			return oldTotalExp;
		}

		public IIOLDIIEIBK()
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

	private const float PKCIBOMEANH = 0.5f;

	private List<CPCHHGOFGPK.DFADGOHHMJC> MOLLBAIAKEA = new List<CPCHHGOFGPK.DFADGOHHMJC>();

	private Action ANJOHJCAHBJ;

	private bool OPHHLCKMMBN;

	private Action DFPPCAAKGGD;

	private Action OKPKIKKEOAB;

	private bool DJNGAABDCOA;

	private bool KDIGEFJLCOE;

	private Action<Action> OGBDGEMAMBL;

	private readonly List<OIJFLKHENML> FODIDFDGLEH = new List<OIJFLKHENML>();

	private readonly List<CBCGPNPIKAL> KKABKMHIAMB = new List<CBCGPNPIKAL>();

	private AJKNCHEJGEA CGKPEEFAKBI;

	private AJKNCHEJGEA DAJCDMAMFBD;

	private int HGICMPDBAPM;

	private LuaBindingNew EBPOFLJGDIC;

	private Component EGGFMCMCMOK;

	private Button GDAFPBPJKPG;

	private RectTransform IJHCBDGNDKO;

	private ScrollListChild AABKHJJJHIK;

	private ScrollListChild JLFJIOMAGMH;

	private SuperGridScrollerController DGCPPIEOFKP;

	private Button EKLHLCICAGO;

	private Text MDPHBEDHNFI;

	private ScrollListChild FGDOKNMPOGJ;

	private RectTransform HBJOOEGJGMF;

	private Button OJJKKIAIDJF;

	private Button HDIGLDJPCAF;

	private RectTransform JFIJGBDJFNL;

	private Text DCBAHOMAAIO;

	private Image FMJMPKIFNBF;

	private Text PLLFOGPFDOG;

	private Animator GFGOKMLKMPF;

	private Text DOAJLEEHMAH;

	private Text PNDCIAEAIHM;

	private Image GCLAMIDCKEG;

	[CompilerGenerated]
	private void CMDCNMIHFCH(object BPNAMLNEDMJ)
	{
		if (!KDIGEFJLCOE)
		{
			MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
			{
				ANAFJFGEGDI();
			};
			EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding BPHHALPPCME) =>
			{
				ANAFJFGEGDI();
			});
		}
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		(BPNAMLNEDMJ.DMLAAAJAFLL as CBCGPNPIKAL).PKBKGFGNFBL(MOLLBAIAKEA.get_Item(JFDBEBMJNEE).FFHELMIJJNE.HFECNFHCGGM, MOLLBAIAKEA.get_Item(JFDBEBMJNEE).FFHELMIJJNE.MBDABOECGJH);
	}

	protected unsafe void ANAFJFGEGDI()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0016: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)(nuint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (1u > 6u)
		{
			if ((int)/*Error near IL_0010: Stack underflow*/ > 3)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0018: Stack underflow*/ <= (nint)(*(IntPtr*)(nint)/*Error near IL_0016: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0018: starg 228 (out-of-bounds)*/;
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0021: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0023: Stack underflow*/ != /*Error near IL_0023: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ != /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0025: Unknown opcode: 0xED*/;
	}

	private void ODBPKBNFDHE()
	{
		if (CGKPEEFAKBI != null)
		{
			CGKPEEFAKBI.OFCHJEBIIKP();
			CGKPEEFAKBI = null;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private unsafe void ALDEDNLELFG()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0016: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)(nuint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (1u > 6u)
		{
			if ((int)/*Error near IL_0010: Stack underflow*/ > 3)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0015: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0018: Stack underflow*/ <= (nint)(*(IntPtr*)(nint)/*Error near IL_0016: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0018: starg 228 (out-of-bounds)*/;
			if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0021: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0023: Stack underflow*/ != /*Error near IL_0023: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ != /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0025: Unknown opcode: 0xED*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ANJOHJCAHBJ = null;
		DFPPCAAKGGD = null;
		OKPKIKKEOAB = null;
		DJNGAABDCOA = false;
		OGBDGEMAMBL = null;
		KDIGEFJLCOE = false;
		MOLLBAIAKEA.Clear();
		DGCPPIEOFKP.FNDPOPNPFMI = GKLOCCJHCMN;
		DGCPPIEOFKP.PLPAJEHLGFB = LHHHPBKIBJF;
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			if (MMCIMBBDCPD.CEGOMBCLFEM is PBAGCMJFFDJ pBAGCMJFFDJ)
			{
				OPHHLCKMMBN = pBAGCMJFFDJ.AGNDHMKHCAB;
				ANJOHJCAHBJ = pBAGCMJFFDJ.FLENMJFHPKK;
				DFPPCAAKGGD = pBAGCMJFFDJ.APMIGDHILLE;
				OKPKIKKEOAB = pBAGCMJFFDJ.GJNCJNCJIGG;
				DJNGAABDCOA = pBAGCMJFFDJ.BCANGKEJOAA;
				MOLLBAIAKEA = pBAGCMJFFDJ.NBGJBKAKGMN;
				NLCEOGLCJCH = pBAGCMJFFDJ.EMJFPDEDCPB;
				HGICMPDBAPM = pBAGCMJFFDJ.HDELJFCBLNC;
				KDIGEFJLCOE = pBAGCMJFFDJ.FEMADMMMNOC;
				OGBDGEMAMBL = pBAGCMJFFDJ.DMOKPDBFEEI;
			}
			else
			{
				Debug.LogError("UIParam.UserData is not UICommonReceivePanelParam in UICommonReceivePanel.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UserData == null in UICommonReceivePanel.OnInit()! Please Use UISystem.Instance.OpenCommonReceivePanel()");
		}
		if (HGICMPDBAPM == 2016023)
		{
			FCNCHBKAKLH(2016023, "UIRes/Atlas/ES/Props/Icon_ESPropsComReceive_Decompose");
		}
		else
		{
			FCNCHBKAKLH(2005041, "UIRes/Atlas/ES/Props/Icon_ESPropsComReceive_Props");
		}
		HBDFGPCNDPG();
		BKMOAIBIMHM();
		ODBPKBNFDHE();
		CGKPEEFAKBI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPNAMLNEDMJ) =>
		{
			if (!KDIGEFJLCOE)
			{
				MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
				{
					ANAFJFGEGDI();
				};
				EBPOFLJGDIC.ELDBBLFAKNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, (HIDInputActionBinding BPHHALPPCME) =>
				{
					ANAFJFGEGDI();
				});
			}
		});
	}

	[CompilerGenerated]
	private void NALLGMGIIEK(object BPNAMLNEDMJ)
	{
		EKLHLCICAGO.interactable = true;
		DLODMMBEMDK(NGADOECMJMP: true);
		if (OPHHLCKMMBN)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	[CompilerGenerated]
	private void JMIMOHDNNKO(GameObject BPHHALPPCME)
	{
		ANAFJFGEGDI();
	}

	private unsafe void HEGKMMIJBII()
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL(2f);
		if (OGBDGEMAMBL == null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			return;
		}
		OGBDGEMAMBL(() =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			//IL_000b: Invalid comparison between Unknown and I4
			//IL_0016: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)(nuint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (1u > 6u)
			{
				if ((int)/*Error near IL_0010: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0015: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0018: Stack underflow*/ <= (nint)(*(IntPtr*)(nint)/*Error near IL_0016: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0018: starg 228 (out-of-bounds)*/;
				if (/*Error near IL_001c: Stack underflow*/ <= /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0021: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
			}
			if (/*Error near IL_0023: Stack underflow*/ != /*Error near IL_0023: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0025: Stack underflow*/ != /*Error near IL_0025: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0025: Unknown opcode: 0xED*/;
		});
	}

	private void BKMOAIBIMHM()
	{
		IIOLDIIEIBK CS_0024_003C_003E8__locals36 = new IIOLDIIEIBK();
		CS_0024_003C_003E8__locals36._003C_003E4__this = this;
		MHJIIPMGNOD mHJIIPMGNOD = Singleton<MHJIIPMGNOD>.Instance;
		CS_0024_003C_003E8__locals36.season = mHJIIPMGNOD.LABKOPFMKLN;
		if (CS_0024_003C_003E8__locals36.season == null)
		{
			JFIJGBDJFNL.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		int num = mHJIIPMGNOD.JOHAKEGLHIA;
		int num2 = mHJIIPMGNOD.IADIADKBHEO;
		uint num3 = mHJIIPMGNOD.DNBHMJFBEAG;
		uint num4 = mHJIIPMGNOD.NHKEKDGBFDO;
		CS_0024_003C_003E8__locals36.upgradeExp = CS_0024_003C_003E8__locals36.season.POHKEEJENDH;
		if (num >= CS_0024_003C_003E8__locals36.season.BNMOFKOHMOO || (num == num2 && num3 == num4))
		{
			JFIJGBDJFNL.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		if (num2 > num)
		{
			GFGOKMLKMPF.SetTrigger("FadeIn01");
		}
		else
		{
			GFGOKMLKMPF.SetTrigger("FadeIn");
		}
		JFIJGBDJFNL.KJKHOEOBEPE(JLDANEKNAAH: true);
		CS_0024_003C_003E8__locals36.oldTotalExp = (num - 1) * CS_0024_003C_003E8__locals36.upgradeExp + num3;
		long num5 = (num2 - 1) * CS_0024_003C_003E8__locals36.upgradeExp + num4;
		CS_0024_003C_003E8__locals36.fullTotalExp = (long)CS_0024_003C_003E8__locals36.season.BNMOFKOHMOO * (long)CS_0024_003C_003E8__locals36.upgradeExp;
		if (num5 > CS_0024_003C_003E8__locals36.fullTotalExp)
		{
			num5 = CS_0024_003C_003E8__locals36.fullTotalExp;
		}
		if (CS_0024_003C_003E8__locals36.oldTotalExp >= CS_0024_003C_003E8__locals36.fullTotalExp)
		{
			CS_0024_003C_003E8__locals36.oldTotalExp = CS_0024_003C_003E8__locals36.fullTotalExp - CS_0024_003C_003E8__locals36.upgradeExp;
		}
		mHJIIPMGNOD.JOHAKEGLHIA = num2;
		mHJIIPMGNOD.DNBHMJFBEAG = num4;
		int num6 = (int)(CS_0024_003C_003E8__locals36.oldTotalExp / CS_0024_003C_003E8__locals36.upgradeExp) + 1;
		int num7 = (int)(CS_0024_003C_003E8__locals36.oldTotalExp % CS_0024_003C_003E8__locals36.upgradeExp);
		DCBAHOMAAIO.text = num6.ToString();
		FMJMPKIFNBF.fillAmount = (float)num7 * 1f / (float)CS_0024_003C_003E8__locals36.upgradeExp;
		PLLFOGPFDOG.text = num7 + "/" + CS_0024_003C_003E8__locals36.upgradeExp;
		DOTween.To(() => CS_0024_003C_003E8__locals36.oldTotalExp, (float totalExp) =>
		{
			int num8 = (int)(totalExp / (float)CS_0024_003C_003E8__locals36.upgradeExp) + 1;
			float num9 = totalExp % (float)CS_0024_003C_003E8__locals36.upgradeExp;
			if (totalExp >= (float)CS_0024_003C_003E8__locals36.fullTotalExp)
			{
				num8 = (int)CS_0024_003C_003E8__locals36.season.BNMOFKOHMOO;
				num9 = CS_0024_003C_003E8__locals36.upgradeExp;
			}
			CS_0024_003C_003E8__locals36._003C_003E4__this.DCBAHOMAAIO.text = num8.ToString();
			CS_0024_003C_003E8__locals36._003C_003E4__this.FMJMPKIFNBF.fillAmount = num9 / (float)CS_0024_003C_003E8__locals36.upgradeExp;
			CS_0024_003C_003E8__locals36._003C_003E4__this.PLLFOGPFDOG.text = (int)num9 + "/" + CS_0024_003C_003E8__locals36.upgradeExp;
		}, num5, 2f);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		EGGFMCMCMOK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void LBCCEJJHPBL()
	{
		if (MOLLBAIAKEA.Count > 0)
		{
			DGCPPIEOFKP.FHFAPLPACHG(MOLLBAIAKEA.Count);
			DGCPPIEOFKP.OOBMAFNFHCM();
		}
		EGGFMCMCMOK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void GLNKDDEFFNI(HIDInputActionBinding BPHHALPPCME)
	{
		ANAFJFGEGDI();
	}

	private void GKLOCCJHCMN(LoopGridViewItem BPNAMLNEDMJ)
	{
		CBCGPNPIKAL iMBDBDFDNLH = new CBCGPNPIKAL(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void FCNCHBKAKLH(int KFHKDLHKMLC, string PNGCMDKCJHK)
	{
		if (MDPHBEDHNFI != null)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		}
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.CBCCOEEJCOB(PNGCMDKCJHK);
		}
	}

	[CompilerGenerated]
	private void INADBLJCCEL(GameObject BPHHALPPCME)
	{
		HEGKMMIJBII();
	}

	private void HBDFGPCNDPG()
	{
		HBJOOEGJGMF.KJKHOEOBEPE(KDIGEFJLCOE);
		GDAFPBPJKPG.KJKHOEOBEPE(!KDIGEFJLCOE);
		DOAJLEEHMAH.KJKHOEOBEPE(!KDIGEFJLCOE);
		if (KDIGEFJLCOE)
		{
			EKLHLCICAGO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (KDIGEFJLCOE)
		{
			MHCKECCEIAH.DCCGIKDBLPO(OJJKKIAIDJF).onClick = (GameObject BPHHALPPCME) =>
			{
				ANAFJFGEGDI();
			};
			MHCKECCEIAH.DCCGIKDBLPO(HDIGLDJPCAF).onClick = (GameObject BPHHALPPCME) =>
			{
				HEGKMMIJBII();
			};
		}
	}

	public BDEGKNEIBPP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	[CompilerGenerated]
	private void CPMKJHAFIAE(GameObject PJIBLJBPEAO)
	{
		ANAFJFGEGDI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<KCCEOAPFOEH>.Instance.GJOFPCJDLCK();
		if (ANJOHJCAHBJ != null)
		{
			ANJOHJCAHBJ();
			ANJOHJCAHBJ = null;
		}
		DFPPCAAKGGD = null;
		OGBDGEMAMBL = null;
		ODBPKBNFDHE();
		DGNNIDKADBE();
		try
		{
			if (!DJNGAABDCOA)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1383u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(5000u, null);
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"Exception:{arg} in UICommonReceivePanel.OnClose()");
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!DJNGAABDCOA)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1601u, null);
		}
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
		EKLHLCICAGO.interactable = false;
		DLODMMBEMDK(NGADOECMJMP: false);
		LBCCEJJHPBL();
		DGNNIDKADBE();
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
		{
			EKLHLCICAGO.interactable = true;
			DLODMMBEMDK(NGADOECMJMP: true);
			if (OPHHLCKMMBN)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		});
		CanvasGroup component = EANLGNOHIBE.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.blocksRaycasts = true;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Content");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		IJHCBDGNDKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ItemList");
		AABKHJJJHIK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpWeaponProps");
		JLFJIOMAGMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemProps");
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		FGDOKNMPOGJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_ComItem");
		HBJOOEGJGMF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCompose");
		OJJKKIAIDJF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ComposeConfirm");
		HDIGLDJPCAF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ComposeAgain");
		JFIJGBDJFNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BPLv");
		DCBAHOMAAIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BPLv");
		FMJMPKIFNBF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BPProgressBar");
		PLLFOGPFDOG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BPNum");
		GFGOKMLKMPF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BPLv");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void DGNNIDKADBE()
	{
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
			DAJCDMAMFBD = null;
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (OKPKIKKEOAB != null)
		{
			OKPKIKKEOAB();
			OKPKIKKEOAB = null;
		}
	}
}
