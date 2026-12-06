using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COHDOLBACIH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JFABAMOKFAN
	{
		public List<IFJCCKIFPHC> EEKPJNEHJMF = new List<IFJCCKIFPHC>();
	}

	private JFABAMOKFAN JPCDKDEOKMG;

	private List<IFJCCKIFPHC> CEBHKHBNEBP = new List<IFJCCKIFPHC>();

	private List<ECLPJGHIIMA> HBJCMMGKDJA = new List<ECLPJGHIIMA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button JGOCPJKCONC;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private Text KBOMLNAKKAE;

	private ScrollRect ODDKEKFADEO;

	private void LFHCHPDIDPD()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (IFJCCKIFPHC item in CEBHKHBNEBP)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num));
			ECLPJGHIIMA eCLPJGHIIMA = null;
			if (num < HBJCMMGKDJA.Count)
			{
				eCLPJGHIIMA = HBJCMMGKDJA.get_Item(num);
			}
			else
			{
				eCLPJGHIIMA = new ECLPJGHIIMA(transform2);
				HBJCMMGKDJA.Add(eCLPJGHIIMA);
			}
			eCLPJGHIIMA?.PKBKGFGNFBL(this, item, num, BPPJJHGHIME);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	[CompilerGenerated]
	private void KGOEENFBLDO(GameObject PJIBLJBPEAO)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LBCCEJJHPBL()
	{
		List<IFJCCKIFPHC> eEKPJNEHJMF = JPCDKDEOKMG.EEKPJNEHJMF;
		if (eEKPJNEHJMF != null)
		{
			CEBHKHBNEBP.Clear();
			CEBHKHBNEBP.AddRange(eEKPJNEHJMF);
			KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(180200);
			LFHCHPDIDPD();
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JGOCPJKCONC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_PS");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JPCDKDEOKMG = MMCIMBBDCPD.CEGOMBCLFEM as JFABAMOKFAN;
		PEFEECLIDJG();
	}

	public COHDOLBACIH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void PEFEECLIDJG()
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
	}

	[CompilerGenerated]
	private void JFOMBDJPAKF(GameObject PJIBLJBPEAO)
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public void BPPJJHGHIME(int OAHICAMOEAH, ECLPJGHIIMA OIAPNLFMIFI)
	{
		foreach (ECLPJGHIIMA item in HBJCMMGKDJA)
		{
			if (item != OIAPNLFMIFI && item.EHPNLPFLEPN)
			{
				item.GENMOOOCOLC();
			}
		}
		Canvas.ForceUpdateCanvases();
		ODDKEKFADEO.normalizedPosition = ODDKEKFADEO.JBPKHAOKDEN(OIAPNLFMIFI.IIOABMACGMK.gameObject.AJCPPGBMDJO(), 5f);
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
		base.HEIOIBOCHLK();
		LBCCEJJHPBL();
	}
}
