using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLFFEGALNMH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class NMNLMFKPFHJ
	{
		public PLFFEGALNMH _003C_003E4__this;

		public int i;

		public KNPICFKHPMM uiMultiDefenseListItem;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.PILCFNFJKNH(i, uiMultiDefenseListItem);
		}

		public NMNLMFKPFHJ()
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

	private List<FPNOAJFOKGN> PCNDLANGAFP;

	private uint PMNLBKAJLBF;

	private KNPICFKHPMM HKJDFHDDBHB;

	private TweenerCore<Vector2, Vector2, VectorOptions> CNGMDIBKBHG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button LNIGMFIGPME;

	private GFButton FBLDBOKPMJL;

	private Animator KNLOEPNJDIK;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button AMODDCGEIIO;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController PPBECADCAAH;

	private RectTransform KEHGLNKGCKO;

	private GFButton OHNCCLNPKLH;

	private Dictionary<uint, FPNOAJFOKGN> EFIJGHLLAMO => Singleton<MBFIJOJKPEA>.Instance.EFIJGHLLAMO;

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

	[CompilerGenerated]
	private void HABOJKGEMIN(GameObject PJIBLJBPEAO)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LNIGMFIGPME = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BattleClose");
		FBLDBOKPMJL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpChapter");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		AMODDCGEIIO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGuide");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PPBECADCAAH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChapter");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		OHNCCLNPKLH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Chapter");
	}

	private void HEGBEHGBEID()
	{
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		NMNLMFKPFHJ CS_0024_003C_003E8__locals15 = new NMNLMFKPFHJ();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.i = LMOJOLOLOCJ;
		CS_0024_003C_003E8__locals15.uiMultiDefenseListItem = FJBGLHBOJJI.DMLAAAJAFLL as KNPICFKHPMM;
		CS_0024_003C_003E8__locals15.uiMultiDefenseListItem.OCJHPGDFPFE(FMDHHEJLPML: false);
		CS_0024_003C_003E8__locals15.uiMultiDefenseListItem.IIIABFLBDOG(CS_0024_003C_003E8__locals15.i, PCNDLANGAFP.get_Item(CS_0024_003C_003E8__locals15.i), CS_0024_003C_003E8__locals15.i == PCNDLANGAFP.Count - 1);
		if (PCNDLANGAFP.get_Item(CS_0024_003C_003E8__locals15.i).BJHIGAPDGBP == PMNLBKAJLBF)
		{
			HKJDFHDDBHB?.OCJHPGDFPFE(FMDHHEJLPML: false);
			CS_0024_003C_003E8__locals15.uiMultiDefenseListItem.OCJHPGDFPFE(FMDHHEJLPML: true);
			HKJDFHDDBHB = CS_0024_003C_003E8__locals15.uiMultiDefenseListItem;
		}
		CS_0024_003C_003E8__locals15.uiMultiDefenseListItem.BIAOPJMJOEO(() =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.PILCFNFJKNH(CS_0024_003C_003E8__locals15.i, CS_0024_003C_003E8__locals15.uiMultiDefenseListItem);
		});
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		BBAHFHJFANH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (HKJDFHDDBHB != null)
		{
			HKJDFHDDBHB.OCJHPGDFPFE(FMDHHEJLPML: false);
		}
		PMNLBKAJLBF = 0u;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public PLFFEGALNMH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		BBAHFHJFANH();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(LNIGMFIGPME.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PPBECADCAAH.CLKJNOICLFK();
			LNIGMFIGPME.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMNLBKAJLBF = 0u;
			Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
			if (HKJDFHDDBHB != null)
			{
				HKJDFHDDBHB.OCJHPGDFPFE(FMDHHEJLPML: false);
			}
		};
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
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
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DMHJPHLPNHG();
		};
		ButtonEventTriggerListener.GMBACJEEACH(OHNCCLNPKLH.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			PPBECADCAAH.CLKJNOICLFK();
			LNIGMFIGPME.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMNLBKAJLBF = 0u;
			Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
			if (HKJDFHDDBHB != null)
			{
				HKJDFHDDBHB.OCJHPGDFPFE(FMDHHEJLPML: false);
			}
		};
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		KNPICFKHPMM iMBDBDFDNLH = new KNPICFKHPMM(FJBGLHBOJJI.transform);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		if (CNGMDIBKBHG != null)
		{
			UITweenManager.KIGGLBFMIML(CNGMDIBKBHG);
			CNGMDIBKBHG = null;
		}
		PPBECADCAAH.NENPBJGEFNC();
	}

	[CompilerGenerated]
	private void EOLDNCPKJEM(GameObject PJIBLJBPEAO)
	{
		PPBECADCAAH.CLKJNOICLFK();
		LNIGMFIGPME.KJKHOEOBEPE(JLDANEKNAAH: false);
		PMNLBKAJLBF = 0u;
		Singleton<MessageSystemEx>.Instance.SendMessage(1393u, null);
		if (HKJDFHDDBHB != null)
		{
			HKJDFHDDBHB.OCJHPGDFPFE(FMDHHEJLPML: false);
		}
	}

	private void PILCFNFJKNH(int JFDBEBMJNEE, KNPICFKHPMM GADGPJFNPCH)
	{
		LNIGMFIGPME.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (HKJDFHDDBHB != null)
		{
			HKJDFHDDBHB.OCJHPGDFPFE(FMDHHEJLPML: false);
		}
		HKJDFHDDBHB = GADGPJFNPCH;
		HKJDFHDDBHB.OCJHPGDFPFE(FMDHHEJLPML: true);
		BNCPIPNIBMA(HKJDFHDDBHB);
		PMNLBKAJLBF = HKJDFHDDBHB.FPNOAJFOKGN.BJHIGAPDGBP;
		HNOIJIAPLAD hPOFMLPILJM = HKJDFHDDBHB.FPNOAJFOKGN.HPOFMLPILJM;
		OJKLJBHFLLF lJFHMANBFNC = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hPOFMLPILJM.IHCHOJFOAAJ);
		CNIHEGJDDHA dOIHOGIHGIF = null;
		FKBLBPKCFMH.NOADJCCNJBJ(0u, 10050, hPOFMLPILJM, lJFHMANBFNC, dOIHOGIHGIF, KMPLDBMJEPL: true, (bool b) =>
		{
			CIOHFJDKPPI();
		}, JAEMDMDODPI: true, HKJDFHDDBHB.FPNOAJFOKGN);
		PPBECADCAAH.LIENBGFOBEN();
		PPBECADCAAH.OEHKGIICFEE(JFDBEBMJNEE);
	}

	private void NAEHLCJHIII()
	{
		if (EFIJGHLLAMO == null || EFIJGHLLAMO.Count == 0)
		{
			return;
		}
		PCNDLANGAFP = ((IEnumerable<FPNOAJFOKGN>)EFIJGHLLAMO.Values).OrderBy((Func<FPNOAJFOKGN, uint>)((FPNOAJFOKGN o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		})).ToList();
		PPBECADCAAH.FNDPOPNPFMI = IMEGMNLEKDE;
		PPBECADCAAH.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void DMHJPHLPNHG()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	internal static void CIOHFJDKPPI()
	{
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BBAHFHJFANH();
	}

	private void BNCPIPNIBMA(KNPICFKHPMM GADGPJFNPCH)
	{
		RectTransform target = PPBECADCAAH.NGKDJOAJPGD;
		RectTransform component = GADGPJFNPCH.IIOABMACGMK.GetComponent<RectTransform>();
		RectTransform component2 = PPBECADCAAH.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(component2);
		float endValue = component2.anchoredPosition.x - component.anchoredPosition.x + (component2.rect.width - FKBLBPKCFMH.LCEOGELPJIK) / 2f;
		if (CNGMDIBKBHG != null)
		{
			UITweenManager.KIGGLBFMIML(CNGMDIBKBHG);
			CNGMDIBKBHG = null;
		}
		CNGMDIBKBHG = target.DOAnchorPosX(endValue, 0.35f);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		NAEHLCJHIII();
	}

	[CompilerGenerated]
	private void JFLFIJBPJCD(GameObject PJIBLJBPEAO)
	{
		DMHJPHLPNHG();
	}

	private void BBAHFHJFANH()
	{
		PPBECADCAAH.NDHGHLJMJKB = PCNDLANGAFP.Count;
		PPBECADCAAH.OOBMAFNFHCM();
	}
}
