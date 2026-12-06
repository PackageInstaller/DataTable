using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOGJAIHBLPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct CAODEIDDDED
	{
		public uint JBNLGMDCFFI;

		public uint GLMHFKJLMDP;
	}

	private uint FEKFMOEGPFJ;

	private uint FPFOLIDNJCA;

	private List<PICCAADLCED> OALGOFEOJGL = new List<PICCAADLCED>();

	private OJDOHEDOMIJ PLGBIBGOJLK;

	private uint BENOCHKKFLC;

	private uint AEOLGAIGNPK;

	private ILDEBLHHEEI JHECIMBMKEC;

	private ILDEBLHHEEI HMMAAOLLJDB;

	private ILDEBLHHEEI FEJGFMOMPED;

	private ILDEBLHHEEI CECPGGMJEDC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController ACMHOLFIKCH;

	private ScrollListChild FAALMOIFKAC;

	private void KJFKOMLDANH()
	{
		OALGOFEOJGL.Clear();
		DECNAKOAMAE dataById = LKPKEOCIFAI.FGLJLEFLBNP.GetDataById(FEKFMOEGPFJ);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.AHIMLLJCLLP.Count; i++)
			{
				PICCAADLCED dataById2 = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(dataById.AHIMLLJCLLP[i]);
				OALGOFEOJGL.Add(dataById2);
			}
		}
		if (FPFOLIDNJCA == 0)
		{
			return;
		}
		for (int j = 0; j < OALGOFEOJGL.Count; j++)
		{
			if (FPFOLIDNJCA == OALGOFEOJGL.get_Item(j).IHCHOJFOAAJ)
			{
				BENOCHKKFLC = (uint)j;
			}
		}
	}

	private void CBODFPHILIG(OJDOHEDOMIJ OIAPNLFMIFI)
	{
		if (PLGBIBGOJLK != null)
		{
			PLGBIBGOJLK.NKKEJDKGIKJ(GFDABLKFBKG: false);
		}
		PLGBIBGOJLK = OIAPNLFMIFI;
		PLGBIBGOJLK.NKKEJDKGIKJ(GFDABLKFBKG: true);
		GAFAPPHPFPO(OIAPNLFMIFI.FOBCKJFECND);
	}

	public OOGJAIHBLPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			CAODEIDDDED cAODEIDDDED = (CAODEIDDDED)BLBAOLKJKLI.CEGOMBCLFEM;
			FEKFMOEGPFJ = cAODEIDDDED.JBNLGMDCFFI;
			FPFOLIDNJCA = cAODEIDDDED.GLMHFKJLMDP;
		}
	}

	protected override void FALCDMCOLAO()
	{
		if (JHECIMBMKEC != null)
		{
			JHECIMBMKEC.MHEEICBDOEE();
			JHECIMBMKEC = null;
		}
		if (HMMAAOLLJDB != null)
		{
			HMMAAOLLJDB.MHEEICBDOEE();
			HMMAAOLLJDB = null;
		}
		if (FEJGFMOMPED != null)
		{
			FEJGFMOMPED.MHEEICBDOEE();
			FEJGFMOMPED = null;
		}
		if (CECPGGMJEDC != null)
		{
			CECPGGMJEDC.MHEEICBDOEE();
			CECPGGMJEDC = null;
		}
	}

	private void EAIELJDFLDI()
	{
		GDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		MDOKDHOMPNJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		});
		ACMHOLFIKCH.FNDPOPNPFMI = KFPHNKPNIPP;
		ACMHOLFIKCH.PLPAJEHLGFB = IBKHNIKNMJB;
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		ACMHOLFIKCH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChrList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	[CompilerGenerated]
	private void JLANHMLFMND(GameObject PJIBLJBPEAO)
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		KJFKOMLDANH();
		BLNADMDHGNK();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		OJDOHEDOMIJ oJDOHEDOMIJ = FJBGLHBOJJI.DMLAAAJAFLL as OJDOHEDOMIJ;
		oJDOHEDOMIJ.PKBKGFGNFBL(OALGOFEOJGL.get_Item(JFDBEBMJNEE), CBODFPHILIG);
		oJDOHEDOMIJ.MKHOMKGKKHK(KNFEIEGADEF: false);
		if (BENOCHKKFLC == JFDBEBMJNEE)
		{
			CBODFPHILIG(oJDOHEDOMIJ);
		}
	}

	[CompilerGenerated]
	private void BCDOALMEMDO(GameObject PJIBLJBPEAO)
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

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		OJDOHEDOMIJ iMBDBDFDNLH = new OJDOHEDOMIJ(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void GAFAPPHPFPO(PICCAADLCED IOMJJOIODFH)
	{
		uint cMIJCFHPPEM = Singleton<IKLGPGLPCHM>.Instance.LPGKJIIEAGP(IOMJJOIODFH.IHCHOJFOAAJ);
		JHECIMBMKEC.AGHHMENBCAK(IDJOLHPECMD: true);
		JHECIMBMKEC.OEHEAAEPNHH(IOMJJOIODFH.IHCHOJFOAAJ, cMIJCFHPPEM);
		uint num = Singleton<IKLGPGLPCHM>.Instance.JNBAFCLLJKI(IOMJJOIODFH.IHCHOJFOAAJ, PBLLDDPJBOL.FunctionA);
		uint num2 = Singleton<IKLGPGLPCHM>.Instance.JNBAFCLLJKI(IOMJJOIODFH.IHCHOJFOAAJ, PBLLDDPJBOL.FunctionB);
		if (num != 0 || num2 != 0)
		{
			HMMAAOLLJDB.AGHHMENBCAK(IDJOLHPECMD: true);
			List<PBLLDDPJBOL> list = new List<PBLLDDPJBOL>();
			if (num != 0)
			{
				list.Add(PBLLDDPJBOL.FunctionA);
			}
			if (num2 != 0)
			{
				list.Add(PBLLDDPJBOL.FunctionB);
			}
			HMMAAOLLJDB.LMFFAAFBLNF(IOMJJOIODFH.IHCHOJFOAAJ, list);
		}
		else
		{
			HMMAAOLLJDB.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (Singleton<IKLGPGLPCHM>.Instance.JNBAFCLLJKI(IOMJJOIODFH.IHCHOJFOAAJ, PBLLDDPJBOL.ExclusiveFunction) != 0)
		{
			FEJGFMOMPED.AGHHMENBCAK(IDJOLHPECMD: true);
			FEJGFMOMPED.LMFFAAFBLNF(IOMJJOIODFH.IHCHOJFOAAJ, new List<PBLLDDPJBOL> { PBLLDDPJBOL.ExclusiveFunction });
		}
		else
		{
			FEJGFMOMPED.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		if (Singleton<IKLGPGLPCHM>.Instance.JNBAFCLLJKI(IOMJJOIODFH.IHCHOJFOAAJ, PBLLDDPJBOL.AttributeFunction) != 0)
		{
			CECPGGMJEDC.AGHHMENBCAK(IDJOLHPECMD: true);
			CECPGGMJEDC.LMFFAAFBLNF(IOMJJOIODFH.IHCHOJFOAAJ, new List<PBLLDDPJBOL> { PBLLDDPJBOL.AttributeFunction });
		}
		else
		{
			CECPGGMJEDC.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void BLNADMDHGNK()
	{
		ACMHOLFIKCH.NDHGHLJMJKB = OALGOFEOJGL.Count;
		ACMHOLFIKCH.OOBMAFNFHCM();
		if (JHECIMBMKEC == null)
		{
			JHECIMBMKEC = new ILDEBLHHEEI(FAALMOIFKAC.GHHMGPGKEBD());
		}
		JHECIMBMKEC.AGHHMENBCAK(IDJOLHPECMD: false);
		if (HMMAAOLLJDB == null)
		{
			HMMAAOLLJDB = new ILDEBLHHEEI(FAALMOIFKAC.GHHMGPGKEBD());
		}
		HMMAAOLLJDB.AGHHMENBCAK(IDJOLHPECMD: false);
		if (FEJGFMOMPED == null)
		{
			FEJGFMOMPED = new ILDEBLHHEEI(FAALMOIFKAC.GHHMGPGKEBD());
		}
		FEJGFMOMPED.AGHHMENBCAK(IDJOLHPECMD: false);
		if (CECPGGMJEDC == null)
		{
			CECPGGMJEDC = new ILDEBLHHEEI(FAALMOIFKAC.GHHMGPGKEBD());
		}
		CECPGGMJEDC.AGHHMENBCAK(IDJOLHPECMD: false);
	}
}
