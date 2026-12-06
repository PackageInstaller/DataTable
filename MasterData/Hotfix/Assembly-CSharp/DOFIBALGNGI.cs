using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DOFIBALGNGI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<PAHINOPLKBK> IJOJEPKCNEK = new List<PAHINOPLKBK>();

	private LuaBindingNew EBPOFLJGDIC;

	private Image HOGCFPHKAKH;

	private Image GBFOHBFDIOM;

	private Text CPGLICKIPLC;

	private Text HPIHAOOECGM;

	private Text MBDILMMLNHD;

	private Text DDMNFKHGCPJ;

	private Text EHGFKIENAKF;

	private Text EMPLIKMJILL;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private GFButton OEBBOMKBAPE;

	private GFButton BCMMFFHPJFD;

	private Slider OONEBGHJFBO;

	private Text LDIMAGLOLCN;

	private Text AEAEMNGPIFA;

	private Text GMKMFJMJLDD;

	private ScrollListChild DMNCHCJABBO;

	public DOFIBALGNGI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(OEBBOMKBAPE).onClick = FBFDCCKDONP;
		ButtonEventTriggerListener.GMBACJEEACH(BCMMFFHPJFD).onClick = OOEJFNHBKEA;
		CBOKDOGKFIB();
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HEAHGBMBIPL();
		LCEEHEILKCH lCEEHEILKCH = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.DHEDBNHHBBA(out var _);
		if (lCEEHEILKCH != null)
		{
			LAAOOEIGHKJ.EGLKJCPBMCJ(GBFOHBFDIOM, HOGCFPHKAKH, lCEEHEILKCH.LLHOLOLDGHL);
		}
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Defense && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
		{
			int num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HMAGKDKDAEM();
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 1)
			{
				CPGLICKIPLC.text = num + "%";
			}
			else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 2)
			{
				CPGLICKIPLC.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JIJGMBOJGGH().ToString();
			}
		}
		else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Score)
		{
			CPGLICKIPLC.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OAHCNFKCEAL.ToString();
		}
		else
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime);
			string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			CPGLICKIPLC.text = text;
		}
		GMKMFJMJLDD.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.NHFCKBIMINK.EFBNCCHMFCE;
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(410057);
		}
		else
		{
			LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(410022);
		}
		HPIHAOOECGM.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.MDLCHPNDAOD().ToString();
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType != OOEMDLNBMFK.Defense || MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel != DJAKJIGMLPP.Normal)
		{
			_ = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType;
			_ = 2;
		}
		AEAEMNGPIFA.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.NHFCKBIMINK.EFBNCCHMFCE;
		List<LCEEHEILKCH> list = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.tpsshootEvaluationDatas.ToList();
		if (list.Count < 4)
		{
			return;
		}
		list.Sort((LCEEHEILKCH a, LCEEHEILKCH b) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		});
		MBDILMMLNHD.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(0).NJLPJEPKELD);
		DDMNFKHGCPJ.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(1).NJLPJEPKELD);
		EHGFKIENAKF.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(2).NJLPJEPKELD);
		EMPLIKMJILL.text = JPKBLHJDOAI.MEKONCAOKFG(list.get_Item(3).NJLPJEPKELD);
	}

	[CompilerGenerated]
	private void HBFLPJPDNDL(float IMBDBDFDNLH)
	{
		ALECGJNLLNK.text = $"{IMBDBDFDNLH * 100f:0}%";
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.EGBJCMFIBAC = 0.2f + 0.8f * IMBDBDFDNLH;
		Singleton<JEJFJPOIEMN>.Instance.BBOFOKJLDJD = IMBDBDFDNLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HOGCFPHKAKH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Shadow");
		GBFOHBFDIOM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Deco");
		CPGLICKIPLC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_State_1");
		HPIHAOOECGM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_State_2");
		MBDILMMLNHD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time1");
		DDMNFKHGCPJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time2");
		EHGFKIENAKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time3");
		EMPLIKMJILL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time4");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		OEBBOMKBAPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnAgain");
		BCMMFFHPJFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnGameOver");
		OONEBGHJFBO = EBPOFLJGDIC.GMBACJEEACH<Slider>("mSlider_GrpSlider");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		DMNCHCJABBO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSettingLayout");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		TpsShootGameManager.HBGHGKJEBNF();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CBOKDOGKFIB()
	{
		_ = new float[2] { 0.2f, 1f };
		OONEBGHJFBO.onValueChanged.AddListener((float IMBDBDFDNLH) =>
		{
			ALECGJNLLNK.text = $"{IMBDBDFDNLH * 100f:0}%";
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.EGBJCMFIBAC = 0.2f + 0.8f * IMBDBDFDNLH;
			Singleton<JEJFJPOIEMN>.Instance.BBOFOKJLDJD = IMBDBDFDNLH;
		});
		OONEBGHJFBO.value = Singleton<JEJFJPOIEMN>.Instance.BBOFOKJLDJD;
		ALECGJNLLNK.text = $"{OONEBGHJFBO.value * 100f:0}%";
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.EGBJCMFIBAC = 0.2f + 0.8f * OONEBGHJFBO.value;
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: true);
		DMNCHCJABBO.PNIJEOPHBEE();
		IJOJEPKCNEK.Clear();
		PAHINOPLKBK pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.BHKKHKMGLIB();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
		pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.IDGKLNMBIFO();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
		pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.FAIBFHKOGIN();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
		pAHINOPLKBK = new PAHINOPLKBK(DMNCHCJABBO.JBJILGPFMHJ());
		pAHINOPLKBK.BLIMOPENKNN();
		IJOJEPKCNEK.Add(pAHINOPLKBK);
	}

	private void OOEJFNHBKEA(GameObject PJIBLJBPEAO)
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Endless)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(410066), HOMJKCMHFCE.OEFJKLGKDEC(410068), null, (object a) =>
			{
				MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LDPFKIMEGBI();
			}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
			return;
		}
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(410066), HOMJKCMHFCE.OEFJKLGKDEC(410067), null, (object a) =>
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.CFDGEBCHHAC(OMLFDMBPECE: false);
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		Singleton<JEJFJPOIEMN>.Instance.NNAEFHOJEJJ = IJOJEPKCNEK.get_Item(0).MMABMKNFHBL;
		Singleton<JEJFJPOIEMN>.Instance.AFPHFKPJJGH = IJOJEPKCNEK.get_Item(1).MMABMKNFHBL;
		Singleton<JEJFJPOIEMN>.Instance.JGHOKAJKIJA = IJOJEPKCNEK.get_Item(2).MMABMKNFHBL;
		Singleton<JEJFJPOIEMN>.Instance.CLONOENCNFM = IJOJEPKCNEK.get_Item(3).MMABMKNFHBL;
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JNGEEGEOFCI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
