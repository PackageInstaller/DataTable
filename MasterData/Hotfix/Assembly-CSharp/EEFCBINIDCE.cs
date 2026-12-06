using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEFCBINIDCE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class GOOPFJBOMFB
	{
		public EOICOPLMKAL EOICOPLMKAL;

		public GOOPFJBOMFB()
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

	private GOOPFJBOMFB IDGJLKCJKIE;

	private EOICOPLMKAL BHADJBBLBDL;

	private List<LBDOKNHKNHC> NFPIGNOIDJC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NAAHJCIMCLJ;

	private Text DIPELDNAGKI;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Image JLAOPHIJGLJ;

	private Image PFLMIFILLCD;

	private Text GAPBBEOBNKF;

	private Text EPCMBLPKIEN;

	private Text FHADKDCPOED;

	private Button GDAFPBPJKPG;

	private TextImgColorList FDBBOPGJFGJ;

	private Button GGMOOAPGDEF;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		PKBKGFGNFBL();
	}

	public EEFCBINIDCE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		IDGJLKCJKIE = (GOOPFJBOMFB)BLBAOLKJKLI.CEGOMBCLFEM;
		BHADJBBLBDL = IDGJLKCJKIE.EOICOPLMKAL;
	}

	[CompilerGenerated]
	private void CEFDIPBGJGE(GameObject PJIBLJBPEAO)
	{
		JHODECBDOIH dataById = LKPKEOCIFAI.PDOMDEBFFNM.GetDataById(BHADJBBLBDL.OMPKIALFHKL);
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.LEEOJJADBJO);
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject go) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GGMOOAPGDEF.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JHODECBDOIH dataById = LKPKEOCIFAI.PDOMDEBFFNM.GetDataById(BHADJBBLBDL.OMPKIALFHKL);
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)dataById.LEEOJJADBJO);
		};
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		OLKOBCNNAHO();
	}

	private void OLKOBCNNAHO()
	{
		NFPIGNOIDJC = new List<LBDOKNHKNHC>();
		long count = LKPKEOCIFAI.MFEEFNBBFCJ.Count;
		HNPDKPBBNJF.ABABFFDGNDJ(FAALMOIFKAC.transform, ECACABAAFDJ: false);
		for (int i = 0; i < count; i++)
		{
			Transform transform = ((i + 1 < FAALMOIFKAC.transform.childCount) ? FAALMOIFKAC.transform.GetChild(i + 1) : FAALMOIFKAC.GHHMGPGKEBD());
			transform.KJKHOEOBEPE(JLDANEKNAAH: true);
			LBDOKNHKNHC lBDOKNHKNHC = new LBDOKNHKNHC(transform);
			NFPIGNOIDJC.Add(lBDOKNHKNHC);
			bool oGLKPEKPCIA = BHADJBBLBDL.GNJKHHNHNDO != null && i < BHADJBBLBDL.GNJKHHNHNDO.IKFEJIEOGIP;
			KICLMHEJIFL kICLMHEJIFL = LKPKEOCIFAI.MFEEFNBBFCJ[i];
			lBDOKNHKNHC.PKBKGFGNFBL(kICLMHEJIFL, oGLKPEKPCIA);
			lBDOKNHKNHC.HLKBFNKBIAO(BHADJBBLBDL.GNJKHHNHNDO != null && BHADJBBLBDL.GNJKHHNHNDO.IKFEJIEOGIP == kICLMHEJIFL.JDPPFCPDKJL);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PKBKGFGNFBL()
	{
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(400004, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE.ToString());
		EPCMBLPKIEN.text = Singleton<MAIACLPCDLN>.Instance.CIIELBKFMHE;
		NAAHJCIMCLJ.text = BHADJBBLBDL.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
		if (BHADJBBLBDL.GNJKHHNHNDO == null)
		{
			DIPELDNAGKI.text = "0";
			FHADKDCPOED.text = HOMJKCMHFCE.OEFJKLGKDEC(400175);
		}
		else
		{
			DIPELDNAGKI.text = BHADJBBLBDL.PIGLACPFJPI.ToString();
			FHADKDCPOED.text = HOMJKCMHFCE.OEFJKLGKDEC(400086, BHADJBBLBDL.GNJKHHNHNDO.IKFEJIEOGIP);
		}
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", BHADJBBLBDL.FFHKAFDGNAD.EIKDDGKKAMG);
		PFLMIFILLCD.fillAmount = Singleton<MAIACLPCDLN>.Instance.NLHNOMGDCDH;
		PFLMIFILLCD.color = ((Math.Abs(PFLMIFILLCD.fillAmount - 1f) < 1E-06f) ? FDBBOPGJFGJ.ImageColor.get_Item(1) : FDBBOPGJFGJ.ImageColor.get_Item(0));
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NAAHJCIMCLJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Avatar");
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		FHADKDCPOED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunLv");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FDBBOPGJFGJ = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBar");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reward");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
