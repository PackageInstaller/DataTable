using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPPFJGDDPHG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class LKHDBDPPNIF
	{
		public List<MHJIIPMGNOD.JEAMNEOFEDK> FJCKKPPFOEF;

		public LKHDBDPPNIF()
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
	private sealed class FHPNHHFKMKJ
	{
		public NPPFJGDDPHG _003C_003E4__this;

		public CBCGPNPIKAL data;

		public MHJIIPMGNOD.JEAMNEOFEDK repairInfo;

		internal void ABFEGJCACLH(CBCGPNPIKAL o)
		{
			_003C_003E4__this.FBLPDDKHNCK?.NHLDJLPAAAP(HKFCBABODJJ: false);
			_003C_003E4__this.FBLPDDKHNCK = o;
			_003C_003E4__this.FBLPDDKHNCK?.NHLDJLPAAAP(HKFCBABODJJ: true);
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = data.IIOABMACGMK.transform,
				ICEEOKIEEPA = repairInfo.BBIPLPPPFFN
			});
		}

		public FHPNHHFKMKJ()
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

	private List<MHJIIPMGNOD.JEAMNEOFEDK> FJCKKPPFOEF = new List<MHJIIPMGNOD.JEAMNEOFEDK>();

	private CBCGPNPIKAL FBLPDDKHNCK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController DGCPPIEOFKP;

	private Text MDPHBEDHNFI;

	private Image GCLAMIDCKEG;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void ALOHINJCNFG()
	{
		ANKHKMGHHOB.INOHKOKCDFB(MJNHLHOIFMD, ANKHKMGHHOB.JJPPFNCJNIA.RepairSuccess, null);
		base.ALOHINJCNFG();
		DGCPPIEOFKP.NDHGHLJMJKB = ((FJCKKPPFOEF != null) ? FJCKKPPFOEF.Count : 0);
		DGCPPIEOFKP.OOBMAFNFHCM();
	}

	public void CNOJEBGJKCK()
	{
		if (FJCKKPPFOEF == null)
		{
			return;
		}
		foreach (MHJIIPMGNOD.JEAMNEOFEDK item in FJCKKPPFOEF)
		{
			if (item != null)
			{
				item.BBIPLPPPFFN = Singleton<MHJIIPMGNOD>.Instance.LBHFJAEFBBA(item.MHKODMDMAPH, (uint)item.DMPHBCMIKDG, item.OMPKIALFHKL, out var _, 0uL);
			}
		}
	}

	public NPPFJGDDPHG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is LKHDBDPPNIF { FJCKKPPFOEF: not null } lKHDBDPPNIF)
		{
			FJCKKPPFOEF = lKHDBDPPNIF.FJCKKPPFOEF;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		FCNCHBKAKLH(2005017, "UIRes/Atlas/ES/Props/Icon_ESPropsComReceive_Repair");
		CNOJEBGJKCK();
		SuperGridScrollerController dGCPPIEOFKP = DGCPPIEOFKP;
		dGCPPIEOFKP.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(dGCPPIEOFKP.FNDPOPNPFMI, new Action<LoopGridViewItem>(FNDPOPNPFMI));
		SuperGridScrollerController dGCPPIEOFKP2 = DGCPPIEOFKP;
		dGCPPIEOFKP2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(dGCPPIEOFKP2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PLPAJEHLGFB));
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		Singleton<MessageSystemEx>.Instance.AddListener(43015u, MBIEPMJIFBL);
	}

	public void MBIEPMJIFBL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DGCPPIEOFKP.OOBMAFNFHCM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private unsafe void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (*(bool*)(nint)/*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_000f: Stack underflow*/% /*Error near IL_000f: Stack underflow*/;
		/*Error near IL_000f: Not a type handle*/;
	}

	[CompilerGenerated]
	private void NKDNKJPEONN(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(43015u, MBIEPMJIFBL);
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		FHPNHHFKMKJ CS_0024_003C_003E8__locals16 = new FHPNHHFKMKJ();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FJCKKPPFOEF.Count)
		{
			return;
		}
		CS_0024_003C_003E8__locals16.data = OIAPNLFMIFI.DMLAAAJAFLL as CBCGPNPIKAL;
		if (CS_0024_003C_003E8__locals16.data == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals16.repairInfo = FJCKKPPFOEF.get_Item(JFDBEBMJNEE);
		if (CS_0024_003C_003E8__locals16.repairInfo == null || CS_0024_003C_003E8__locals16.repairInfo.BBIPLPPPFFN == null)
		{
			LoggerHelper.Error("repairInfo null!");
			return;
		}
		CS_0024_003C_003E8__locals16.data.PKBKGFGNFBL(CS_0024_003C_003E8__locals16.repairInfo.BBIPLPPPFFN, JFDBEBMJNEE);
		CS_0024_003C_003E8__locals16.data.FCHMONJOOKD(FMDHHEJLPML: false);
		CS_0024_003C_003E8__locals16.data.NHLDJLPAAAP(HKFCBABODJJ: false);
		CS_0024_003C_003E8__locals16.data.BLIEONLPDPM((CBCGPNPIKAL o) =>
		{
			CS_0024_003C_003E8__locals16._003C_003E4__this.FBLPDDKHNCK?.NHLDJLPAAAP(HKFCBABODJJ: false);
			CS_0024_003C_003E8__locals16._003C_003E4__this.FBLPDDKHNCK = o;
			CS_0024_003C_003E8__locals16._003C_003E4__this.FBLPDDKHNCK?.NHLDJLPAAAP(HKFCBABODJJ: true);
			ANKHKMGHHOB.HPLJKFPDDLE(new ANKHKMGHHOB.HAMFMEHIKFN
			{
				NGIAFEBEBLH = CS_0024_003C_003E8__locals16.data.IIOABMACGMK.transform,
				ICEEOKIEEPA = CS_0024_003C_003E8__locals16.repairInfo.BBIPLPPPFFN
			});
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DGCPPIEOFKP = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpItemList");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
