using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCFEDOLMPEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KLOKLNELIOD
	{
		public uint DLNMMODBIIJ;

		public KLOKLNELIOD()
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
	private sealed class KCFMMNCHGOC
	{
		public OCFEDOLMPEH _003C_003E4__this;

		public uint num;

		public KCFMMNCHGOC()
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

		internal void AFOEEGELKMK(int rtCode)
		{
			if (rtCode.PDGJBGCPCDD())
			{
				_003C_003E4__this.IFODCDNNMPI(num);
			}
		}
	}

	private uint PNLMNMDCEDA;

	private uint LNELHJPOFHG;

	private uint JKIHHMJHGJG;

	private uint HFHMAIPPHHB;

	private uint PHNIDOEDGHF;

	private uint INPIIIJDGAN;

	private List<CGFPIAFJKKJ> OHMPPOAEAIP = new List<CGFPIAFJKKJ>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController HCNFPNLKMPA;

	private RectTransform NFKIDPLLFGA;

	private RectTransform NBDJEHCKODH;

	private ScrollListChild BFEIOLJKCFL;

	private RectTransform MHFMBDAPIOF;

	private GFButton ODHIPBICGJH;

	private void OILNFIHAEIP()
	{
		HCNFPNLKMPA.FNDPOPNPFMI = MNNDBMKNLJD;
		HCNFPNLKMPA.PLPAJEHLGFB = LHBGKCCABLI;
		NKNENADENOD();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HCNFPNLKMPA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_TabList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		BFEIOLJKCFL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PlayerList");
		MHFMBDAPIOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_More");
		ODHIPBICGJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_More");
	}

	private void NKNENADENOD()
	{
		LNELHJPOFHG = Singleton<EFEPLNMFCBB>.Instance.KENOIEPMJFP();
		uint num = Singleton<EFEPLNMFCBB>.Instance.BDGIBBCAFHH();
		JKIHHMJHGJG = LKPKEOCIFAI.OICNMJGBONB.GetDataById(num)?.KGGMGNODPBD ?? 0;
		HFHMAIPPHHB = Singleton<EFEPLNMFCBB>.Instance.IHGDLIEPEHN();
		PHNIDOEDGHF = Singleton<EFEPLNMFCBB>.Instance.EJOGNHNMEDB(LNELHJPOFHG);
		int num2 = Math.Max(0, (int)(HFHMAIPPHHB - LKPKEOCIFAI.DPKOBDGJDNB.JHIFNEKKIKN + 1));
		bool flag = HFHMAIPPHHB == PHNIDOEDGHF;
		HCNFPNLKMPA.NDHGHLJMJKB = num2 + ((!flag) ? 1 : 0);
		HCNFPNLKMPA.OOBMAFNFHCM();
	}

	private void LHBGKCCABLI(int JFDBEBMJNEE, LoopGridViewItem DPIHLKPJEIH)
	{
		if (JKIHHMJHGJG != 0 && DPIHLKPJEIH.DMLAAAJAFLL is EKDHPLIKIFL eKDHPLIKIFL)
		{
			uint num = LKPKEOCIFAI.DPKOBDGJDNB.JHIFNEKKIKN + (uint)JFDBEBMJNEE;
			if (num <= HFHMAIPPHHB)
			{
				OLHHEFFNOKP oLHHEFFNOKP = EFEPLNMFCBB.BFGEOBCILMO(JKIHHMJHGJG, num);
				eKDHPLIKIFL.PKBKGFGNFBL(oLHHEFFNOKP, IPCFCDCMCOM);
				eKDHPLIKIFL.LIGEKHLIBHL(oLHHEFFNOKP.INBEPFFJIJG == INPIIIJDGAN);
			}
			else
			{
				eKDHPLIKIFL.PKBKGFGNFBL(null, IPCFCDCMCOM);
				eKDHPLIKIFL.LIGEKHLIBHL(INPIIIJDGAN == 0);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		foreach (CGFPIAFJKKJ item in OHMPPOAEAIP)
		{
			item.MHEEICBDOEE();
		}
		OHMPPOAEAIP.Clear();
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BNIKEJEGCGO();
		OILNFIHAEIP();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IFODCDNNMPI(PNLMNMDCEDA, LILPBIDEKOB: true);
	}

	[CompilerGenerated]
	private void BOEGHIMHMCL(GameObject BPHHALPPCME)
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

	private void IFODCDNNMPI(uint INBEPFFJIJG, bool LILPBIDEKOB = false)
	{
		INPIIIJDGAN = INBEPFFJIJG;
		if (INBEPFFJIJG == 0)
		{
			NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
			NBDJEHCKODH.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NBDJEHCKODH.KJKHOEOBEPE(JLDANEKNAAH: false);
			NBDJEHCKODH.KJKHOEOBEPE(JLDANEKNAAH: true);
			List<LHNGMPICPAA> list = Singleton<EFEPLNMFCBB>.Instance.LMLEOHCAIKP(LNELHJPOFHG, INBEPFFJIJG);
			for (int i = 0; i < 3; i++)
			{
				if (i >= OHMPPOAEAIP.Count)
				{
					OHMPPOAEAIP.Add(new CGFPIAFJKKJ(BFEIOLJKCFL.GHHMGPGKEBD()));
				}
				OHMPPOAEAIP.get_Item(i).PKBKGFGNFBL(i + 1, (i < list.Count) ? list.get_Item(i) : null);
			}
		}
		JPLHBFDLILE();
		if (LILPBIDEKOB)
		{
			HCNFPNLKMPA.CHMBEHKCGJE((int)(INPIIIJDGAN - LKPKEOCIFAI.DPKOBDGJDNB.JHIFNEKKIKN));
		}
	}

	private void BNIKEJEGCGO()
	{
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(ODHIPBICGJH).onClick = (GameObject BPHHALPPCME) =>
		{
			IFODCDNNMPI(0u);
		};
	}

	[CompilerGenerated]
	private void DDIGHIDFOIK(GameObject BPHHALPPCME)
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

	private void IPCFCDCMCOM(uint INBEPFFJIJG)
	{
		KCFMMNCHGOC CS_0024_003C_003E8__locals6 = new KCFMMNCHGOC();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.num = INBEPFFJIJG;
		if (CS_0024_003C_003E8__locals6.num == 0)
		{
			IFODCDNNMPI(0u);
			return;
		}
		uint cHHACEOEBDO = Math.Max(CS_0024_003C_003E8__locals6.num, LKPKEOCIFAI.DPKOBDGJDNB.JHIFNEKKIKN);
		Singleton<EFEPLNMFCBB>.Instance.FNLIMGKMBKM(LNELHJPOFHG, cHHACEOEBDO, 1u, 3u, (int rtCode) =>
		{
			if (rtCode.PDGJBGCPCDD())
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.IFODCDNNMPI(CS_0024_003C_003E8__locals6.num);
			}
		});
	}

	public OCFEDOLMPEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		PNLMNMDCEDA = (BLBAOLKJKLI.CEGOMBCLFEM as KLOKLNELIOD)?.DLNMMODBIIJ ?? 0;
	}

	private void JPLHBFDLILE()
	{
		foreach (LoopGridViewItem item in HCNFPNLKMPA.MPMPDFCPKKC())
		{
			if (item.DMLAAAJAFLL is EKDHPLIKIFL eKDHPLIKIFL)
			{
				eKDHPLIKIFL.LIGEKHLIBHL(eKDHPLIKIFL.LNACOANGAAM() == INPIIIJDGAN);
			}
		}
	}

	private void MNNDBMKNLJD(LoopGridViewItem FJBGLHBOJJI)
	{
		EKDHPLIKIFL iMBDBDFDNLH = new EKDHPLIKIFL(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void NGLMGGGPENC(GameObject BPHHALPPCME)
	{
		IFODCDNNMPI(0u);
	}
}
