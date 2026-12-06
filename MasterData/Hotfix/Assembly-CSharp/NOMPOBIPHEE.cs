using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOMPOBIPHEE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CELCHKNHOEB.FJKJHKNCNAD CBJNHMPKKCN;

	private int CFPDINLKEEA;

	private bool PINDHFHPBEO;

	private int BIKOKPIFGGN;

	private int CDEDAPAFMPH = AOGLCHJDKLP.CDEDAPAFMPH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Button GDAFPBPJKPG;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform NDKDJMEBOGA;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	private void LNDPINBLLDM(GameObject PJIBLJBPEAO)
	{
		Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
	}

	private void MILKEOMDAOE(GameObject PJIBLJBPEAO)
	{
		Singleton<NBKALKLCGJC>.Instance.CINDMMCNCKP((int o) =>
		{
			if (o == -1000001)
			{
				Singleton<FBMILMFLJFI>.Instance.COPJEHPHKFD();
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			}
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BIKOKPIFGGN = (int)Singleton<CELCHKNHOEB>.Instance.MGOPBLGIHCE;
		if (CFPDINLKEEA > CDEDAPAFMPH)
		{
			CFPDINLKEEA = CDEDAPAFMPH;
		}
		ALECGJNLLNK.text = $"{CFPDINLKEEA}";
		if (PINDHFHPBEO)
		{
			MIFDJNKHAEC.text = $"{CFPDINLKEEA}";
			NDKDJMEBOGA.gameObject.SetActive(value: true);
		}
		else
		{
			MIFDJNKHAEC.text = $"{BIKOKPIFGGN}";
		}
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = MILKEOMDAOE;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = LNDPINBLLDM;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (CFPDINLKEEA > BIKOKPIFGGN)
		{
			NDKDJMEBOGA.gameObject.SetActive(value: true);
		}
	}

	public NOMPOBIPHEE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		CBJNHMPKKCN = (CELCHKNHOEB.FJKJHKNCNAD)BLBAOLKJKLI.CEGOMBCLFEM;
		CFPDINLKEEA = CBJNHMPKKCN.CFPDINLKEEA;
		PINDHFHPBEO = CBJNHMPKKCN.CDOMJFJOLIM;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
