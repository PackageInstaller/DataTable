using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NAEBHMKPHOO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MLFCAMEAJCH
	{
		public float BDJMFPDEPJH;

		public int PDHEEPMJBLB;

		public int JFBKJGDLHGH;

		public int OEIDPOHHMGN;

		public int ICLAKKOKEKM;

		public MLFCAMEAJCH(float BDJMFPDEPJH, int PDHEEPMJBLB, int JFBKJGDLHGH, int EDJKLFHIFMB, int ICLAKKOKEKM)
		{
			this.BDJMFPDEPJH = BDJMFPDEPJH;
			this.PDHEEPMJBLB = PDHEEPMJBLB;
			this.JFBKJGDLHGH = JFBKJGDLHGH;
			OEIDPOHHMGN = EDJKLFHIFMB;
			this.ICLAKKOKEKM = ICLAKKOKEKM;
		}
	}

	public float GJFCJGGJDFM;

	public int MBGMOEDEHDJ;

	public int PIAOMCGLPNE;

	public int EDJKLFHIFMB;

	public int NIHJBFMBINM;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Component GDAFPBPJKPG;

	private Button NCEACEOBGAK;

	private Button EKLHLCICAGO;

	private Component KAJIADBBMCL;

	private ScrollListChild FAALMOIFKAC;

	private Text EPCMBLPKIEN;

	private Text JDKIEHGMKJN;

	private Text JHIGFGKCCNJ;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Text PHFCKFEONJG;

	private Text CJLOFDCNHOE;

	private RectTransform HAMIOCAPJIL;

	private RectTransform OPIAMCINHNL;

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void PLMEHDIEJMB(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_Close");
		NCEACEOBGAK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Retry");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<Component>("mScrollListChild_GrpList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		JDKIEHGMKJN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute_1");
		JHIGFGKCCNJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute_2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		PHFCKFEONJG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_2");
		CJLOFDCNHOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TexTip");
		HAMIOCAPJIL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRewardList");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EEDEOLNDCFF>.Instance?.KJHPHEEFAOK();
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
		EPCMBLPKIEN.text = HOMJKCMHFCE.OEFJKLGKDEC(275156);
		MIFDJNKHAEC.text = TimeSpan.FromSeconds(GJFCJGGJDFM).ToString("mm\\:ss");
		JHIGFGKCCNJ.text = HOMJKCMHFCE.OEFJKLGKDEC(275157);
		ALECGJNLLNK.text = MBGMOEDEHDJ.ToString();
		JDKIEHGMKJN.text = HOMJKCMHFCE.OEFJKLGKDEC(275166);
		PHFCKFEONJG.text = PIAOMCGLPNE.ToString();
		_ = LKPKEOCIFAI.MEMFGCNAAMO.KGEPCACAAFB;
		bool flag = false;
		uint num = LKPKEOCIFAI.MEMFGCNAAMO.EKMLBGPKBFK;
		uint num2 = LKPKEOCIFAI.MEMFGCNAAMO.KGEPCACAAFB;
		if (EDJKLFHIFMB > num)
		{
			EDJKLFHIFMB = (int)num;
			flag = true;
		}
		if (NIHJBFMBINM + EDJKLFHIFMB > num2)
		{
			EDJKLFHIFMB = (int)num2 - NIHJBFMBINM;
			flag = true;
		}
		FAALMOIFKAC.PNIJEOPHBEE();
		uint num3 = Singleton<LMAIIFAKIDH>.Instance.MHKACDHELAI.BECFPODMHFC;
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num3);
		CJLOFDCNHOE.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (EDJKLFHIFMB > 0)
		{
			OPIAMCINHNL.KJKHOEOBEPE(JLDANEKNAAH: true);
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ());
			mJHJCPICCOD.AGBIEHDPONB(dataById, EDJKLFHIFMB, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
		}
		else
		{
			OPIAMCINHNL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CJLOFDCNHOE.KJKHOEOBEPE(JLDANEKNAAH: true);
			CJLOFDCNHOE.text = HOMJKCMHFCE.OEFJKLGKDEC(275165);
		}
		if (flag)
		{
			CJLOFDCNHOE.KJKHOEOBEPE(JLDANEKNAAH: true);
			CJLOFDCNHOE.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275147), dataById.LOFOELMBDBM.EFBNCCHMFCE);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PCPANOLKFGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NCEACEOBGAK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIKittyCafeMakePanel);
		};
	}

	public NAEBHMKPHOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM is MLFCAMEAJCH mLFCAMEAJCH)
		{
			GJFCJGGJDFM = mLFCAMEAJCH.BDJMFPDEPJH;
			MBGMOEDEHDJ = mLFCAMEAJCH.PDHEEPMJBLB;
			PIAOMCGLPNE = mLFCAMEAJCH.JFBKJGDLHGH;
			EDJKLFHIFMB = mLFCAMEAJCH.OEIDPOHHMGN;
			NIHJBFMBINM = mLFCAMEAJCH.ICLAKKOKEKM;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
	}
}
