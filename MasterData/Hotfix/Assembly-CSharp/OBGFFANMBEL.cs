using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OBGFFANMBEL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class PGIAEOPNBLP
	{
		public IList<uint> BMNDAIPEMIP;

		public long ICEBJNJNENE;

		public Action IAHHPJOPKEJ;

		public PGIAEOPNBLP()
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

	private readonly PGIAEOPNBLP JPCDKDEOKMG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button NPLHBCPBHEM;

	private Button FOMLGNMAFPJ;

	private RectTransform OKLDBLBAHGG;

	private SuperGridScrollerController CMKMNMPAKDE;

	private UICountdown BGLCKEEHDLF;

	private void HNDEIMMOGPO()
	{
		bool flag = JPCDKDEOKMG != null && JPCDKDEOKMG.ICEBJNJNENE <= DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (NPLHBCPBHEM != null)
		{
			NPLHBCPBHEM.KJKHOEOBEPE(flag);
			NPLHBCPBHEM.interactable = flag;
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
	}

	[CompilerGenerated]
	private void KCMFHKOFPDI(GameObject PJIBLJBPEAO)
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
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Continue");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Restart");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		BGLCKEEHDLF = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountDown_ActionTime");
	}

	private void NKJBJPJHPIL(bool DMABCFMOFHP)
	{
		RectTransform oKLDBLBAHGG = OKLDBLBAHGG;
		if ((object)oKLDBLBAHGG != null)
		{
			oKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		HNDEIMMOGPO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Button gDAFPBPJKPG = GDAFPBPJKPG;
		if ((object)gDAFPBPJKPG != null)
		{
			gDAFPBPJKPG.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		Button nPLHBCPBHEM = NPLHBCPBHEM;
		if ((object)nPLHBCPBHEM != null)
		{
			nPLHBCPBHEM.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
			{
				CAEBIIHMHNN();
			});
		}
		Button fOMLGNMAFPJ = FOMLGNMAFPJ;
		if ((object)fOMLGNMAFPJ != null)
		{
			fOMLGNMAFPJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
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
		NHFBMHMJGBH();
		HNDEIMMOGPO();
		ODCGBBDLNKE();
	}

	private void NHFBMHMJGBH()
	{
		if (!(CMKMNMPAKDE == null))
		{
			RectTransform rectTransform = CMKMNMPAKDE.NGKDJOAJPGD;
			if (rectTransform != null && rectTransform.childCount > 0)
			{
				rectTransform.GetChild(0).gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
			CMKMNMPAKDE.NDHGHLJMJKB = JPCDKDEOKMG?.BMNDAIPEMIP?.Count ?? 0;
			CMKMNMPAKDE.OOBMAFNFHCM();
		}
	}

	public OBGFFANMBEL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		JPCDKDEOKMG = BLBAOLKJKLI.CEGOMBCLFEM as PGIAEOPNBLP;
	}

	protected override void FALCDMCOLAO()
	{
		BGLCKEEHDLF?.OEFAIECECGB();
		if (CMKMNMPAKDE != null)
		{
			CMKMNMPAKDE.FNDPOPNPFMI = null;
			CMKMNMPAKDE.PLPAJEHLGFB = null;
			CMKMNMPAKDE.NBMOCKPCHGI();
		}
		base.FALCDMCOLAO();
	}

	private void ODCGBBDLNKE()
	{
		if (!(BGLCKEEHDLF == null))
		{
			BGLCKEEHDLF.OEFAIECECGB();
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			bool flag = JPCDKDEOKMG != null && JPCDKDEOKMG.ICEBJNJNENE > num;
			OKLDBLBAHGG?.KJKHOEOBEPE(flag);
			if (flag)
			{
				BGLCKEEHDLF.ONOAKCNHNOI(2025033);
				BGLCKEEHDLF.CPMCBPFCNGL(1);
				BGLCKEEHDLF.LANABCFKEAD(NKJBJPJHPIL);
				BGLCKEEHDLF.GMBABDPHHIL(JPCDKDEOKMG.ICEBJNJNENE);
			}
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		Text text = OIAPNLFMIFI?.HEBBAPGFALO?.Find("Text_Des")?.GetComponent<Text>();
		if (!(text == null))
		{
			IList<uint> list = JPCDKDEOKMG?.BMNDAIPEMIP;
			if (list == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= list.Count || list.get_Item(JFDBEBMJNEE) == 0 || list.get_Item(JFDBEBMJNEE) > int.MaxValue)
			{
				text.text = string.Empty;
				return;
			}
			uint num = list.get_Item(JFDBEBMJNEE);
			text.text = ((LKPKEOCIFAI.GJBEGBIIAGH.GetDataById((int)num) == null) ? string.Empty : (HOMJKCMHFCE.OEFJKLGKDEC((int)num) ?? string.Empty));
		}
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF(GameObject PJIBLJBPEAO)
	{
		CAEBIIHMHNN();
	}

	private void CAEBIIHMHNN()
	{
		if (JPCDKDEOKMG == null || JPCDKDEOKMG.ICEBJNJNENE > DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
		{
			HNDEIMMOGPO();
			return;
		}
		Singleton<MHJIIPMGNOD>.Instance.IJCHMLNINLL();
		OBBAHOMKLNP();
		JPCDKDEOKMG.IAHHPJOPKEJ?.Invoke();
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject PJIBLJBPEAO)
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
}
