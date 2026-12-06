using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CKJGNFJDPPB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ALOIGIFNONP
	{
		public LJCLNCFCLFE.DKOMJJBCCEL FKCKMFIFDGD = LJCLNCFCLFE.DKOMJJBCCEL.Functional;

		public string LFGKLDPELDJ = "";

		public string DBGOLOGCEBL = "";

		public int KICPPPEEEFD;

		public uint OJFHDCIPLDE;

		public ALOIGIFNONP(LJCLNCFCLFE.DKOMJJBCCEL GGFKMNJJDLE, string BFMLOLHOLPC, string MMFFNBMOIDG, int ACAELJPDDBP, uint JOBDHNGEFJL)
		{
			FKCKMFIFDGD = GGFKMNJJDLE;
			LFGKLDPELDJ = BFMLOLHOLPC;
			DBGOLOGCEBL = MMFFNBMOIDG;
			KICPPPEEEFD = ACAELJPDDBP;
			OJFHDCIPLDE = JOBDHNGEFJL;
		}
	}

	private ALOIGIFNONP NEEBPPIPBBP;

	private LJCLNCFCLFE.DKOMJJBCCEL DFFGLNJDONJ = LJCLNCFCLFE.DKOMJJBCCEL.Functional;

	private float MELMFGHILDN;

	private static readonly float BBPGFMJNAAI = 2f;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FABNCBGNNOM;

	private Text EPCMBLPKIEN;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private Text FAGDOMMECDK;

	private Text KBOMLNAKKAE;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MELMFGHILDN = Time.time;
		KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(803252);
		FABNCBGNNOM.text = NEEBPPIPBBP.LFGKLDPELDJ;
		EPCMBLPKIEN.text = NEEBPPIPBBP.DBGOLOGCEBL;
		if (NEEBPPIPBBP.OJFHDCIPLDE == 2)
		{
			ALECGJNLLNK.text = $"+{(float)NEEBPPIPBBP.KICPPPEEEFD / 1000f * 100f}%";
		}
		else
		{
			ALECGJNLLNK.text = "+" + NEEBPPIPBBP.KICPPPEEEFD;
		}
	}

	[CompilerGenerated]
	private void DAPFIPFEJFC(GameObject BPHHALPPCME)
	{
		if (!(Time.time - MELMFGHILDN <= BBPGFMJNAAI))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
	}

	public CKJGNFJDPPB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NEEBPPIPBBP = MMCIMBBDCPD.CEGOMBCLFEM as ALOIGIFNONP;
		if (NEEBPPIPBBP != null)
		{
			DFFGLNJDONJ = NEEBPPIPBBP.FKCKMFIFDGD;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		EAIELJDFLDI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MELMFGHILDN = 0f;
		NEEBPPIPBBP = null;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FABNCBGNNOM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttributeDes");
		EPCMBLPKIEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Attribute");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAGDOMMECDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextText");
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!(Time.time - MELMFGHILDN <= BBPGFMJNAAI))
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
		};
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
