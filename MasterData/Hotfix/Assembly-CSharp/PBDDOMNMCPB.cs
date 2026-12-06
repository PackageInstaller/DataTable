using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBDDOMNMCPB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DPECOCMGJEG
	{
		public uint EICKOKPLAJM;

		public uint DKLCKECKGAK;

		public Action OBEDKLNBJGK;

		public DPECOCMGJEG()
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

	private uint EICKOKPLAJM;

	private uint DKLCKECKGAK;

	private Action OBEDKLNBJGK;

	private readonly List<BCGMHNPHFGM> GFDDGFLIAEI = new List<BCGMHNPHFGM>();

	private EFABNLHEGMB NAPNMOBHPDG;

	private EFABNLHEGMB DONLMNOAJOK;

	private AJKNCHEJGEA PDKMBDCAAHN;

	private bool NHLHNBGMFEA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private RectTransform OPLPOKJCACG;

	private RectTransform HHOMDHGGJCC;

	private RectTransform KJIPFPLIPNE;

	private RectTransform HMBDOFNFGNE;

	private RectTransform FCIHFDDLGIH;

	private RectTransform HMEDCOPNLIJ;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild GFOBNDBDNGL;

	private ScrollListChild NHECEGOLBID;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		NHLHNBGMFEA = true;
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.interactable = false;
		}
		PDKMBDCAAHN?.OFCHJEBIIKP();
		PDKMBDCAAHN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			PDKMBDCAAHN = null;
			NHLHNBGMFEA = false;
			if (GDAFPBPJKPG != null)
			{
				GDAFPBPJKPG.interactable = true;
			}
		});
	}

	public PBDDOMNMCPB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is DPECOCMGJEG dPECOCMGJEG)
		{
			EICKOKPLAJM = dPECOCMGJEG.EICKOKPLAJM;
			DKLCKECKGAK = dPECOCMGJEG.DKLCKECKGAK;
			OBEDKLNBJGK = dPECOCMGJEG.OBEDKLNBJGK;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NEHALCOOGIC()
	{
		BKOOEEFFAKD();
		if (FAALMOIFKAC == null)
		{
			return;
		}
		FAALMOIFKAC.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		uint cJMOHNKPPKA = dataById.BMEIDPOBFAE + 1;
		uint gLMHFKJLMDP = dataById.HFEHAIICHFN;
		HJMPGCNIDCM hJMPGCNIDCM = MHJIIPMGNOD.LLBMBJJKAPH(cJMOHNKPPKA);
		if (hJMPGCNIDCM?.MOMEFAKPFBL != null)
		{
			for (int i = 0; i < hJMPGCNIDCM.MOMEFAKPFBL.Count; i++)
			{
				BCGMHNPHFGM bCGMHNPHFGM = new BCGMHNPHFGM(FAALMOIFKAC.GHHMGPGKEBD());
				bCGMHNPHFGM.HFJGLEJPHJJ(JFHJAGKCGNK(hJMPGCNIDCM.MOMEFAKPFBL[i], gLMHFKJLMDP, cJMOHNKPPKA));
				GFDDGFLIAEI.Add(bCGMHNPHFGM);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		PDKMBDCAAHN?.OFCHJEBIIKP();
		PDKMBDCAAHN = null;
		BKOOEEFFAKD();
		NAPNMOBHPDG?.MHEEICBDOEE();
		NAPNMOBHPDG = null;
		DONLMNOAJOK?.MHEEICBDOEE();
		DONLMNOAJOK = null;
		OBEDKLNBJGK?.Invoke();
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OPLPOKJCACG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarL1");
		HHOMDHGGJCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarL2");
		KJIPFPLIPNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarL3");
		HMBDOFNFGNE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarR1");
		FCIHFDDLGIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarR2");
		HMEDCOPNLIJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_StarR3");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GFOBNDBDNGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQualityL");
		NHECEGOLBID = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQualityR");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NHLHNBGMFEA = true;
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.interactable = false;
			MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
			{
				if (!NHLHNBGMFEA)
				{
					OBBAHOMKLNP();
				}
			};
		}
		PDCBPDPOBAG();
		NEHALCOOGIC();
	}

	private static string JFHJAGKCGNK(uint KFHKDLHKMLC, uint GLMHFKJLMDP, uint CJMOHNKPPKA)
	{
		OILNKGPJIBE dataById = LKPKEOCIFAI.MENOFIGCNCJ.GetDataById(KFHKDLHKMLC, ignoreEmpty: true);
		string text = ((dataById?.ICBMOLFPHOF != null) ? dataById.ICBMOLFPHOF.EFBNCCHMFCE : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (KFHKDLHKMLC == 4 || KFHKDLHKMLC == 6)
		{
			string arg = MHJIIPMGNOD.DHJJLAPENIP(GLMHFKJLMDP, CJMOHNKPPKA);
			return string.Format(text, arg);
		}
		return text;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GMKAGGFNHEJ()
	{
		if (NAPNMOBHPDG == null && GFOBNDBDNGL != null)
		{
			GFOBNDBDNGL.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
			NAPNMOBHPDG = new EFABNLHEGMB(GFOBNDBDNGL.GHHMGPGKEBD());
			NAPNMOBHPDG.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		if (DONLMNOAJOK == null && NHECEGOLBID != null)
		{
			NHECEGOLBID.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
			DONLMNOAJOK = new EFABNLHEGMB(NHECEGOLBID.GHHMGPGKEBD());
			DONLMNOAJOK.AGHHMENBCAK(IDJOLHPECMD: true);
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

	private void BKOOEEFFAKD()
	{
		for (int i = 0; i < GFDDGFLIAEI.Count; i++)
		{
			GFDDGFLIAEI.get_Item(i)?.MHEEICBDOEE();
		}
		GFDDGFLIAEI.Clear();
	}

	[CompilerGenerated]
	private void NCLIEBLJGMP(object BPHHALPPCME)
	{
		PDKMBDCAAHN = null;
		NHLHNBGMFEA = false;
		if (GDAFPBPJKPG != null)
		{
			GDAFPBPJKPG.interactable = true;
		}
	}

	private void PDCBPDPOBAG()
	{
		PPGOHCILCML dataById = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		uint num = dataById?.BMEIDPOBFAE ?? 0;
		uint num2 = num + 1;
		OPLPOKJCACG.KJKHOEOBEPE(num >= 1);
		HHOMDHGGJCC.KJKHOEOBEPE(num >= 2);
		KJIPFPLIPNE.KJKHOEOBEPE(num >= 3);
		HMBDOFNFGNE.KJKHOEOBEPE(num2 >= 1);
		FCIHFDDLGIH.KJKHOEOBEPE(num2 >= 2);
		HMEDCOPNLIJ.KJKHOEOBEPE(num2 >= 3);
		GMKAGGFNHEJ();
		if (NAPNMOBHPDG != null)
		{
			NAPNMOBHPDG.PKBKGFGNFBL(EICKOKPLAJM, PAKENBFMBAL: true, DKLCKECKGAK);
		}
		uint num3 = 0u;
		if (dataById != null)
		{
			num3 = MHJIIPMGNOD.CGNBCNILFLP(dataById.HFEHAIICHFN, num2)?.BJHIGAPDGBP ?? 0;
		}
		if (DONLMNOAJOK != null)
		{
			if (num3 != 0)
			{
				DONLMNOAJOK.PKBKGFGNFBL(num3, PAKENBFMBAL: true, 1u);
			}
			else
			{
				DONLMNOAJOK.LHIJBCPMLDH(num2, PAKENBFMBAL: true);
			}
		}
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(GameObject BPHHALPPCME)
	{
		if (!NHLHNBGMFEA)
		{
			OBBAHOMKLNP();
		}
	}
}
