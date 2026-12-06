using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EKCPCBJJFGB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private OAHHBHPLKLK IEHJGDFOIFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text CPJHDCPIFBI;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private RectTransform BCHLNIEJCAC;

	private Text EGGFMCMCMOK;

	private RectTransform OIPBBKAMALJ;

	private RectTransform DANNEDJEKFI;

	private Button DEHLNLBPPPI;

	private Button FHCGJIAONOE;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		CPJHDCPIFBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PalyerNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		BCHLNIEJCAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpMember");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		OIPBBKAMALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction");
		DANNEDJEKFI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction_Fan");
		DEHLNLBPPPI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm_Fan");
		FHCGJIAONOE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel_Fan");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void MDOKJFMOHDI(GameObject PJIBLJBPEAO)
	{
		ENGADFKMDHK();
		IEHJGDFOIFB.EGMBNMCPHKO?.Invoke();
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

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = MDOKJFMOHDI;
		MHCKECCEIAH.DCCGIKDBLPO(FHCGJIAONOE).onClick = MDOKJFMOHDI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = MDOKJFMOHDI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = MDOKJFMOHDI;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = NHLOMINDDPJ;
		MHCKECCEIAH.DCCGIKDBLPO(DEHLNLBPPPI).onClick = NHLOMINDDPJ;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void ENGADFKMDHK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CNCMJJGDIDN();
	}

	private void CNCMJJGDIDN()
	{
		MDPHBEDHNFI.text = IEHJGDFOIFB.GOLAOIABNFD;
		EGGFMCMCMOK.alignment = IEHJGDFOIFB.JNGLEAMMPGM;
		EGGFMCMCMOK.text = IEHJGDFOIFB.NGKDJOAJPGD;
		CPJHDCPIFBI.text = IEHJGDFOIFB.NHEHHJCIAKE;
		BCHLNIEJCAC.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.NHEHHJCIAKE.Length > 0);
		OIPBBKAMALJ.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.LHIACEMAHEA == 1);
		DANNEDJEKFI.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.LHIACEMAHEA == 2);
		EFNGIBDCLCK.transform.parent.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.JGADKJFLAGN);
		FHCGJIAONOE.transform.parent.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.JGADKJFLAGN);
		MDOKDHOMPNJ.transform.parent.gameObject.JMHGAPHAOEO(IEHJGDFOIFB.JGADKJFLAGN);
		GDAFPBPJKPG.interactable = IEHJGDFOIFB.JGADKJFLAGN;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		ENGADFKMDHK();
		IEHJGDFOIFB.OFLMODLFFIJ?.Invoke();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	public EKCPCBJJFGB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as OAHHBHPLKLK;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
