using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using StaticTable;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HONMAONNIHA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private JICNGKIMNMN JPNFHNICIIC;

	private bool LCDCJGGPKIN;

	private Text BFDBOIFOODE;

	private bool NJGKICPJIHN;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Text AMFPGGLMNAH;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private SmoothMask FDFENBKFLKN;

	[CompilerGenerated]
	private void IDOJCNKNPDH(object BPHHALPPCME)
	{
		JPNFHNICIIC?.ENGADFKMDHK();
		JPNFHNICIIC = null;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
	}

	public HONMAONNIHA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		JPNFHNICIIC = BLBAOLKJKLI.CEGOMBCLFEM as JICNGKIMNMN;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void EPPGEEBNNAK(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (NJGKICPJIHN)
		{
			return;
		}
		if (JPNFHNICIIC != null)
		{
			if (JPNFHNICIIC.CCLNFHBHAFC)
			{
				KOJIGPCDJPM();
				return;
			}
			long num = JPNFHNICIIC.EKLEGKFHHJK();
			string text = ResUtils.PAPCJAMLOBH((ulong)num);
			float num2 = 0f;
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (JPNFHNICIIC.EJDNGDNKGOK())
			{
				num2 = 1f;
				empty2 = text;
				empty = "100%";
				EFNGIBDCLCK.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				BFDBOIFOODE.text = HOMJKCMHFCE.OEFJKLGKDEC(18);
				ALECGJNLLNK.text = $"{empty2}/{text}";
				NJGKICPJIHN = true;
				JPNFHNICIIC = null;
			}
			else
			{
				long num3 = JPNFHNICIIC.MPMLPIAHFLJ();
				if (num != 0L)
				{
					num2 = (float)num3 * 1f / (float)num;
				}
				empty2 = ResUtils.PAPCJAMLOBH((ulong)num3);
				empty = Math.Round(num2 * 100f, 2).ToString("0.00") + "%";
				string arg = ResUtils.FCNBJEIGJLK(JPNFHNICIIC.BGHKDKCMNKO());
				ALECGJNLLNK.text = $"{empty2}/{text}({arg})";
			}
			FDFENBKFLKN.FillAmount = num2;
			if (LCDCJGGPKIN)
			{
				AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(104306), empty);
			}
			else
			{
				AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(104304), empty);
			}
		}
		else
		{
			FDFENBKFLKN.FillAmount = 0f;
			ALECGJNLLNK.text = "";
			AMFPGGLMNAH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(104304), 0);
		}
	}

	[CompilerGenerated]
	private void LKGDLFOFJJM(object BPHHALPPCME)
	{
		JPNFHNICIIC.IDJNHAKHMFE();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
	}

	private void BELMFFBCGBO()
	{
		JPNFHNICIIC?.FANBMNGPLKC();
		string content = HOMJKCMHFCE.OEFJKLGKDEC(104325);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, (object BPHHALPPCME) =>
		{
			JPNFHNICIIC.IDJNHAKHMFE();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
		}, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Read out of bounds.*/;
		});
	}

	private void KOJIGPCDJPM()
	{
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
		});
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

	[CompilerGenerated]
	private void JALICJKFHLK(GameObject PJIBLJBPEAO)
	{
		BELMFFBCGBO();
	}

	[CompilerGenerated]
	private void NFBCMEBPFGI(GameObject PJIBLJBPEAO)
	{
		if (NJGKICPJIHN)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
			return;
		}
		LCDCJGGPKIN = !LCDCJGGPKIN;
		if (LCDCJGGPKIN)
		{
			JPNFHNICIIC.FANBMNGPLKC();
			BFDBOIFOODE.text = HOMJKCMHFCE.OEFJKLGKDEC(104307);
		}
		else
		{
			JPNFHNICIIC.EKELMLFAEFL();
			BFDBOIFOODE.text = HOMJKCMHFCE.OEFJKLGKDEC(104326);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
	}

	[CompilerGenerated]
	private void KHKKANLFDJI(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC1*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BFDBOIFOODE = AHPKDCHMMLK.transform.Find("Root/GrpText/Text_Name").GetComponent<Text>();
		LCDCJGGPKIN = false;
		NJGKICPJIHN = false;
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC1*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC1*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BELMFFBCGBO();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (NJGKICPJIHN)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
			}
			else
			{
				LCDCJGGPKIN = !LCDCJGGPKIN;
				if (LCDCJGGPKIN)
				{
					JPNFHNICIIC.FANBMNGPLKC();
					BFDBOIFOODE.text = HOMJKCMHFCE.OEFJKLGKDEC(104307);
				}
				else
				{
					JPNFHNICIIC.EKELMLFAEFL();
					BFDBOIFOODE.text = HOMJKCMHFCE.OEFJKLGKDEC(104326);
				}
			}
		};
		BFDBOIFOODE.text = HOMJKCMHFCE.OEFJKLGKDEC(104326);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (JPNFHNICIIC != null)
		{
			JPNFHNICIIC.ENGADFKMDHK();
		}
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC1*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void MJGKMGEJKIF(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	private void PMFPKGHKKNI()
	{
		if (NJGKICPJIHN)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
			return;
		}
		if (!LCDCJGGPKIN)
		{
			JPNFHNICIIC?.FANBMNGPLKC();
		}
		string content = HOMJKCMHFCE.OEFJKLGKDEC(104324);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), content, null, (object BPHHALPPCME) =>
		{
			JPNFHNICIIC?.ENGADFKMDHK();
			JPNFHNICIIC = null;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIDownLoadDialog);
		}, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Read out of bounds.*/;
		});
	}
}
