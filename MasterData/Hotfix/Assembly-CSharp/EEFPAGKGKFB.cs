using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEFPAGKGKFB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class PEIJIAEIGED
	{
		public uint LMHDAELCOLA;

		public Action<bool> FLENMJFHPKK;

		public PEIJIAEIGED()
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
	private sealed class IPFGMLOLNEN
	{
		public EEFPAGKGKFB _003C_003E4__this;

		public bool isUnlock;

		public IPFGMLOLNEN()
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

		internal void CDGPEDOMLBH(object o)
		{
			_003C_003E4__this.KNLOEPNJDIK.SetBool(FIKGBBEJGEI, !isUnlock);
		}
	}

	private static readonly int FIKGBBEJGEI = Animator.StringToHash("State");

	private PEIJIAEIGED PMPAIBDPJIO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Button GDAFPBPJKPG;

	private ScrollListChild LHLAAEDHKGI;

	private RectTransform EFEMBBBECLD;

	private RectTransform KOIABIFAFBG;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.ABKMCKCGHPF(NLDOADIGHNG);
		PMPAIBDPJIO = (PEIJIAEIGED)MMCIMBBDCPD.CEGOMBCLFEM;
		IPNFKGMIGKJ();
	}

	private void NLDOADIGHNG()
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xE4*/;
	}

	public EEFPAGKGKFB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.SendMessage(41309u, null);
		PMPAIBDPJIO?.FLENMJFHPKK?.Invoke(obj: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LHLAAEDHKGI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAttributeList");
		EFEMBBBECLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextLvUp");
		KOIABIFAFBG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextLock");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void IPNFKGMIGKJ()
	{
		IPFGMLOLNEN CS_0024_003C_003E8__locals7 = new IPFGMLOLNEN();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		LMHDAELCOLA lMHDAELCOLA = Singleton<ELCLECKEIGP>.Instance.BHBFLCLOHOL(PMPAIBDPJIO.LMHDAELCOLA);
		DCLHIBHKHKB.text = lMHDAELCOLA.OCOOAOBGNGM;
		LHLAAEDHKGI.PNIJEOPHBEE();
		FMPMCGNJNPB fMPMCGNJNPB = new FMPMCGNJNPB(LHLAAEDHKGI.JBJILGPFMHJ());
		GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/Buff/{lMHDAELCOLA.JBIEBLGOLKF}"));
		fMPMCGNJNPB.BGHBFEPJFGG(lMHDAELCOLA);
		CS_0024_003C_003E8__locals7.isUnlock = lMHDAELCOLA.CBLHHMLLKCE <= 1;
		KOIABIFAFBG.KJKHOEOBEPE(CS_0024_003C_003E8__locals7.isUnlock);
		EFEMBBBECLD.KJKHOEOBEPE(!CS_0024_003C_003E8__locals7.isUnlock);
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(55) + ((!CS_0024_003C_003E8__locals7.isUnlock) ? lMHDAELCOLA.CBLHHMLLKCE.ToString() : 1.ToString());
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.KNLOEPNJDIK.SetBool(FIKGBBEJGEI, !CS_0024_003C_003E8__locals7.isUnlock);
		});
	}
}
