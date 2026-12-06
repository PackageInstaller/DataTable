using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DMJPFJGPGKH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JBEOIFJDKKK
	{
		public uint MHNEDBJJAJC;

		public JBEOIFJDKKK(uint MHNEDBJJAJC)
		{
			this.MHNEDBJJAJC = MHNEDBJJAJC;
		}
	}

	private JBEOIFJDKKK IDFBMBLBLPB;

	private NHELLOFIBCL DLGBICJHPKB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GAPBBEOBNKF;

	private Text ACGNCFKMIPG;

	private Text KAMJLOEJBPM;

	private Text IBLPPOGDIHK;

	private Text CKFJJCNKIKG;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private Image NKLPOIGLNND;

	private RectTransform ABDALNLHEPI;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		DCLHIBHKHKB.text = DLGBICJHPKB.LOFOELMBDBM.EFBNCCHMFCE;
		GAPBBEOBNKF.text = DLGBICJHPKB.NKDHEEHKKIH.EFBNCCHMFCE;
		NKLPOIGLNND.sprite = APCFNMEIDEM.CBCCOEEJCOB(DLGBICJHPKB.KOEOHACHIOF);
		ACGNCFKMIPG.text = DLGBICJHPKB.FCMIKMJNIHE;
		KAMJLOEJBPM.text = DLGBICJHPKB.IPIAKJDNMFI;
		IBLPPOGDIHK.text = DLGBICJHPKB.ONCJFJLKAPM;
		CKFJJCNKIKG.text = DLGBICJHPKB.JPMFBDFJDLO;
		ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: true);
		FAALMOIFKAC.PNIJEOPHBEE();
		if (DLGBICJHPKB.PAICNDDONKG.Count > 0)
		{
			foreach (uint item in DLGBICJHPKB.PAICNDDONKG)
			{
				new AGOMPKDEFKF(FAALMOIFKAC.JBJILGPFMHJ()).PKBKGFGNFBL(item, AGOMPKDEFKF.KJCAHGNBFKO.Skill);
			}
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (DLGBICJHPKB.MFKCLFLNIFI != 0)
		{
			new AGOMPKDEFKF(FAALMOIFKAC.JBJILGPFMHJ()).PKBKGFGNFBL(DLGBICJHPKB.MFKCLFLNIFI, AGOMPKDEFKF.KJCAHGNBFKO.Passive);
			ABDALNLHEPI.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public DMJPFJGPGKH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CAEBIIHMHNN(GameObject PJIBLJBPEAO)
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
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		KAMJLOEJBPM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_2");
		IBLPPOGDIHK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_3");
		CKFJJCNKIKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_4");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NKLPOIGLNND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Boss");
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IDFBMBLBLPB = MMCIMBBDCPD.CEGOMBCLFEM as JBEOIFJDKKK;
		DLGBICJHPKB = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(IDFBMBLBLPB.MHNEDBJJAJC);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = CAEBIIHMHNN;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = CAEBIIHMHNN;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
