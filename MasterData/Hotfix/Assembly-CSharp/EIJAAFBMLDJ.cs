using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIJAAFBMLDJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BMIJDKENAIG
	{
		public uint EBIKBKEKOHI;

		public List<uint> NNJLAEGLGPI;

		public BMIJDKENAIG()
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

	private uint JJIONPCFDKG;

	private int AFAIAHOHDHJ;

	private List<uint> NNJLAEGLGPI;

	private List<EGJCJLKGIDB> LMIBPHFIBDL = new List<EGJCJLKGIDB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MIAIMHOFENJ;

	private Text OLIPIBDMCBA;

	private GFButton FCMNOBCFLKI;

	private TextImgColorList FLMCNCGCNAD;

	private RectTransform OFOBCHFAACL;

	private RectTransform KGAKKNBHNFN;

	private GFButton MLMJHHKEDPC;

	private GFButton KBBKHOIBNHB;

	private RectTransform GFFPOCLNKAM;

	private GFButton GIIFDHAADFK;

	private ScrollListChild MHNGDMILCPK;

	private Text BONPENLKMNB;

	private RectTransform PHLGPLNPAKN;

	private RectTransform PHLLOPIFKAO;

	private RectTransform DLMEPDGILCL;

	private void GIJAHLALKAN(GameObject ILBHDFODPJI)
	{
		GGIOECJCBEL(AFAIAHOHDHJ - 1);
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FCMNOBCFLKI).onClick = HMKGLPHBJLK;
		MHCKECCEIAH.DCCGIKDBLPO(GIIFDHAADFK).onClick = HMKGLPHBJLK;
		MHCKECCEIAH.DCCGIKDBLPO(MLMJHHKEDPC).onClick = FEKJLABLJBL;
		MHCKECCEIAH.DCCGIKDBLPO(KBBKHOIBNHB).onClick = GIJAHLALKAN;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is BMIJDKENAIG bMIJDKENAIG)
		{
			JJIONPCFDKG = bMIJDKENAIG.EBIKBKEKOHI;
			NNJLAEGLGPI = bMIJDKENAIG.NNJLAEGLGPI;
		}
		if (NNJLAEGLGPI == null || NNJLAEGLGPI.Count <= 0)
		{
			OFOBCHFAACL.KJKHOEOBEPE(JLDANEKNAAH: true);
			KGAKKNBHNFN.KJKHOEOBEPE(JLDANEKNAAH: false);
			NBJMHOBEHJM(JJIONPCFDKG);
			return;
		}
		OFOBCHFAACL.KJKHOEOBEPE(JLDANEKNAAH: false);
		KGAKKNBHNFN.KJKHOEOBEPE(JLDANEKNAAH: true);
		GFFPOCLNKAM.KJKHOEOBEPE(NNJLAEGLGPI.Count > 1);
		for (int i = 0; i < NNJLAEGLGPI.Count; i++)
		{
			EGJCJLKGIDB eGJCJLKGIDB = new EGJCJLKGIDB(MHNGDMILCPK.JBJILGPFMHJ());
			LMIBPHFIBDL.Add(eGJCJLKGIDB);
			eGJCJLKGIDB.OCJHPGDFPFE(AEGBDPPNNHC: false);
		}
		DLMEPDGILCL.KJKHOEOBEPE(NNJLAEGLGPI.Count > 1);
		for (int j = 0; j < NNJLAEGLGPI.Count; j++)
		{
			if (NNJLAEGLGPI.get_Item(j) == JJIONPCFDKG)
			{
				AFAIAHOHDHJ = j;
				break;
			}
		}
		GGIOECJCBEL(AFAIAHOHDHJ);
	}

	private void GGIOECJCBEL(int IEAEKFOHJFC)
	{
		IEAEKFOHJFC = Mathf.Clamp(IEAEKFOHJFC, 0, NNJLAEGLGPI.Count - 1);
		LMIBPHFIBDL.get_Item(AFAIAHOHDHJ).OCJHPGDFPFE(AEGBDPPNNHC: false);
		AFAIAHOHDHJ = IEAEKFOHJFC;
		LMIBPHFIBDL.get_Item(AFAIAHOHDHJ).OCJHPGDFPFE(AEGBDPPNNHC: true);
		JJIONPCFDKG = NNJLAEGLGPI.get_Item(AFAIAHOHDHJ);
		HFGOMCBNPIP();
		NBJMHOBEHJM(JJIONPCFDKG);
	}

	private void NBJMHOBEHJM(uint EBIKBKEKOHI)
	{
		JJIONPCFDKG = EBIKBKEKOHI;
		IPHGNMLLIOO dataById = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(EBIKBKEKOHI);
		if (dataById != null)
		{
			MIAIMHOFENJ.text = dataById.OBDIMOACNBE.EFBNCCHMFCE;
			OLIPIBDMCBA.text = dataById.JKMBNMKMHMA.EFBNCCHMFCE;
			BONPENLKMNB.text = dataById.FODCPHJECNI.EFBNCCHMFCE;
			switch (dataById.GNFADNMGKFA)
			{
			case 1:
				FLMCNCGCNAD.JPMGGLICMPB(0);
				break;
			case 2:
				FLMCNCGCNAD.JPMGGLICMPB(1);
				break;
			case 3:
				FLMCNCGCNAD.JPMGGLICMPB(2);
				break;
			}
		}
	}

	private void FEKJLABLJBL(GameObject ILBHDFODPJI)
	{
		GGIOECJCBEL(AFAIAHOHDHJ + 1);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FCMNOBCFLKI).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GIIFDHAADFK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MLMJHHKEDPC).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KBBKHOIBNHB).onClick = null;
	}

	public EIJAAFBMLDJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = true;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MIAIMHOFENJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventName");
		OLIPIBDMCBA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventContent");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		FLMCNCGCNAD = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mConfig_QualityColor");
		OFOBCHFAACL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TriggerEvent");
		KGAKKNBHNFN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventReview");
		MLMJHHKEDPC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NextEvent");
		KBBKHOIBNHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LastEvent");
		GFFPOCLNKAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EventArrow");
		GIIFDHAADFK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ReviewCheck");
		MHNGDMILCPK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_ReviewDot");
		BONPENLKMNB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EventEffectDescription");
		PHLGPLNPAKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LastEvent");
		PHLLOPIFKAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NextEvent");
		DLMEPDGILCL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReviewDot");
	}

	private void HMKGLPHBJLK(GameObject ILBHDFODPJI)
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
		GIJKHKOKNJF();
		MHNGDMILCPK.PNIJEOPHBEE();
		base.FALCDMCOLAO();
	}

	private void HFGOMCBNPIP()
	{
		PHLGPLNPAKN.KJKHOEOBEPE(AFAIAHOHDHJ > 0);
		PHLLOPIFKAO.KJKHOEOBEPE(AFAIAHOHDHJ < NNJLAEGLGPI.Count - 1);
	}
}
