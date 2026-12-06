using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OGEBCOFCCGH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public enum LLDEHOCFBLH
	{
		LevelUp = 1,
		Break
	}

	private LLDEHOCFBLH DAFBKODGFBI;

	private Action BKFNEKKHELN;

	private LuaBindingNew EBPOFLJGDIC;

	private Button HAPHBIGIMBG;

	private GFButton INADDIKEGLM;

	private Text IFGBBALIPOJ;

	private Image AFHJMEJDGOA;

	private RectTransform GPIEPMLFKAI;

	private GFButton LCDNKKKLHAA;

	private GFButton FGGHLNEHCHH;

	private RectTransform FPKBBHPOEKB;

	private RectTransform OPAKNOAFOML;

	private CanvasGroup PMDFKBAOELD;

	private RectTransform EEEIHPMLMNN;

	private RectTransform MJLHIJKFCMH;

	private RectTransform FGLOGIKDOMD;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(HAPHBIGIMBG).onClick = NOMHCGKFOFA;
		INADDIKEGLM.EJIOKCJNFOL(JMIBAFKJDJF: false);
		IFGBBALIPOJ.text = HOMJKCMHFCE.OEFJKLGKDEC(109003);
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HAPHBIGIMBG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgSkip");
		INADDIKEGLM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_IconSkip");
		IFGBBALIPOJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skip");
		AFHJMEJDGOA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Skip");
		GPIEPMLFKAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NextTips");
		LCDNKKKLHAA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NormalSkip");
		FGGHLNEHCHH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllSkip");
		FPKBBHPOEKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TouchPad");
		OPAKNOAFOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Drag");
		PMDFKBAOELD = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GashaponSkipPanelV2");
		EEEIHPMLMNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_AniSkip");
		MJLHIJKFCMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHintContainer_TextNextTips_PS");
		FGLOGIKDOMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mHintContainer_Open_PS");
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HAPHBIGIMBG.EJIOKCJNFOL(JMIBAFKJDJF: true);
		GPIEPMLFKAI.EJIOKCJNFOL(JMIBAFKJDJF: true);
	}

	public OGEBCOFCCGH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is NJOOMDJPOKC nJOOMDJPOKC)
		{
			DAFBKODGFBI = nJOOMDJPOKC.BDFBENAMIND;
			BKFNEKKHELN = nJOOMDJPOKC.KMCHOBEKBMD;
		}
	}

	public void NOMHCGKFOFA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITrainingSkipPanel);
		CGBMGEDJEOK.GIHGGCIHBLK(1050076);
		BKFNEKKHELN?.Invoke();
	}
}
