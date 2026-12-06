using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FONDLMHCOOE
{
	private int NAIOFBIHNHJ;

	private int APCNEEDIDPM;

	private int FKILCEFOHKC;

	private Action<int> LDPMOJKPAKN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDBOEIJIIGF;

	private Text JHLCGCEPODD;

	private GFButton DODANKLOPFJ;

	private GFButton BBFLFFAIFLJ;

	private Slider FDFENBKFLKN;

	private Text BALPIFAECBK;

	public FONDLMHCOOE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		NAIOFBIHNHJ = 0;
		APCNEEDIDPM = 0;
		FKILCEFOHKC = 0;
		LPGHBBNLIFA();
	}

	private void LKFGHHLGAEB()
	{
		EICAFGMJFOP(APCNEEDIDPM);
	}

	public int BDCJABPHONE()
	{
		return NAIOFBIHNHJ;
	}

	public void ABOHFCGKDEA(int AHODKMPDNEP, int HIDMHKCBMGC)
	{
		FDFENBKFLKN.onValueChanged.AddListener(EICAFGMJFOP);
		APCNEEDIDPM = AHODKMPDNEP;
		FKILCEFOHKC = HIDMHKCBMGC;
		MDBOEIJIIGF.text = APCNEEDIDPM.ToString();
		JHLCGCEPODD.text = FKILCEFOHKC.ToString();
		FDFENBKFLKN.minValue = APCNEEDIDPM;
		FDFENBKFLKN.maxValue = FKILCEFOHKC;
		LKFGHHLGAEB();
	}

	public void KJACKGFNAAG(Action<int> EKKHGACDHMG)
	{
		LDPMOJKPAKN = EKKHGACDHMG;
	}

	private void DJKJIMBEKJJ(int LNMBPJHDCHD)
	{
		EICAFGMJFOP(NAIOFBIHNHJ + LNMBPJHDCHD);
	}

	private void LPGHBBNLIFA()
	{
		PCPANOLKFGF();
	}

	private void OABFGHHMFJB()
	{
		BALPIFAECBK.text = $"{HOMJKCMHFCE.OEFJKLGKDEC(660171)} {NAIOFBIHNHJ}";
	}

	private void EICAFGMJFOP(float ONFIHEPMCAI)
	{
		NAIOFBIHNHJ = Mathf.Clamp(Mathf.RoundToInt(ONFIHEPMCAI), APCNEEDIDPM, FKILCEFOHKC);
		DMGLLIDENOI();
		OPPGIICLJGD();
		OABFGHHMFJB();
		LDPMOJKPAKN?.Invoke(NAIOFBIHNHJ);
	}

	private void OPPGIICLJGD()
	{
		BBFLFFAIFLJ.interactable = NAIOFBIHNHJ < FKILCEFOHKC;
		DODANKLOPFJ.interactable = NAIOFBIHNHJ > 1;
	}

	[CompilerGenerated]
	private void KNKCFELDPIG(GameObject BPHHALPPCME)
	{
		DJKJIMBEKJJ(-1);
	}

	[CompilerGenerated]
	private void JHDHBDNGHPA(GameObject BPHHALPPCME)
	{
		DJKJIMBEKJJ(1);
	}

	private void HIGCNPDMGJN()
	{
		EICAFGMJFOP(FKILCEFOHKC);
	}

	private void DMGLLIDENOI()
	{
		FDFENBKFLKN.SetValueWithoutNotify(NAIOFBIHNHJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDBOEIJIIGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Min");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		DODANKLOPFJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reduce");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_Bar");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(BBFLFFAIFLJ).onClick = (GameObject BPHHALPPCME) =>
		{
			DJKJIMBEKJJ(1);
		};
		ButtonEventTriggerListener.GMBACJEEACH(DODANKLOPFJ).onClick = (GameObject BPHHALPPCME) =>
		{
			DJKJIMBEKJJ(-1);
		};
	}

	public void FALCDMCOLAO()
	{
		FDFENBKFLKN.onValueChanged.RemoveListener(EICAFGMJFOP);
	}
}
