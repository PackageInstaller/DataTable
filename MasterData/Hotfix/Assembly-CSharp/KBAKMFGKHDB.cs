using System;
using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KBAKMFGKHDB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Image NGOGCHFGOMB;

	private Image NALGFEGIOJM;

	private Text AEAEMNGPIFA;

	private Image EAECEDDFNCN;

	private Image OPPCODDCKEM;

	private Button GDAFPBPJKPG;

	private GFButton OEBBOMKBAPE;

	private GFButton BCMMFFHPJFD;

	private Text FFKMOKONHPF;

	private RectTransform OKDDFIBONLK;

	private Image BPFMJGFLCLJ;

	private Image IHIGKADGKHJ;

	private RectTransform PLOGGGCDHBK;

	private Text LDIMAGLOLCN;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(OEBBOMKBAPE).onClick = FJPNGLEPIMB;
		ButtonEventTriggerListener.GMBACJEEACH(BCMMFFHPJFD).onClick = OOEJFNHBKEA;
		PLOGGGCDHBK.KJKHOEOBEPE(JLDANEKNAAH: false);
		float curGameTime = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		uint num = 0u;
		LCEEHEILKCH lCEEHEILKCH = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.DHEDBNHHBBA(out var _);
		if (lCEEHEILKCH != null)
		{
			num = lCEEHEILKCH.LLHOLOLDGHL;
			LAAOOEIGHKJ.EGLKJCPBMCJ(NALGFEGIOJM, NGOGCHFGOMB, lCEEHEILKCH.LLHOLOLDGHL);
		}
		int num2 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HMAGKDKDAEM();
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Defense && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
		{
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 1)
			{
				AEAEMNGPIFA.text = num2 + "%";
			}
			else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 2)
			{
				AEAEMNGPIFA.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JIJGMBOJGGH().ToString();
			}
		}
		else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Score)
		{
			AEAEMNGPIFA.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OAHCNFKCEAL.ToString();
		}
		else
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(curGameTime);
			string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			AEAEMNGPIFA.text = text;
		}
		LDIMAGLOLCN.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.NHFCKBIMINK.EFBNCCHMFCE;
		uint num3 = Singleton<JEJFJPOIEMN>.Instance.LOOPDJFGLIH(TpsShootGameManager.levelId);
		bool flag = false;
		if (num > num3)
		{
			flag = true;
			num3 = num;
		}
		else if (num == num3)
		{
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Defense && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
			{
				uint num4 = Singleton<JEJFJPOIEMN>.Instance.BFDGBFLMHAF(TpsShootGameManager.levelId);
				if (num2 > num4)
				{
					flag = true;
				}
			}
			else
			{
				uint num5 = Singleton<JEJFJPOIEMN>.Instance.HPGBMBOMGND(TpsShootGameManager.levelId);
				if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
				{
					if (curGameTime < (float)num5)
					{
						flag = true;
					}
				}
				else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Endless && curGameTime > (float)num5)
				{
					flag = true;
				}
			}
		}
		uint lLHOLOLDGHL = 0u;
		foreach (LCEEHEILKCH tpsshootEvaluationData in MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.tpsshootEvaluationDatas)
		{
			if (tpsshootEvaluationData.LLHOLOLDGHL == num3)
			{
				lLHOLOLDGHL = tpsshootEvaluationData.LLHOLOLDGHL;
				break;
			}
		}
		OKDDFIBONLK.KJKHOEOBEPE(flag);
		LAAOOEIGHKJ.EGLKJCPBMCJ(OPPCODDCKEM, EAECEDDFNCN, lLHOLOLDGHL);
		if (flag)
		{
			Color color = new Color32(225, 58, 58, 204);
			BPFMJGFLCLJ.color = color;
			IHIGKADGKHJ.color = color;
		}
		else
		{
			Color color2 = new Color32(201, 200, 206, 13);
			BPFMJGFLCLJ.color = color2;
			IHIGKADGKHJ.color = color2;
		}
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.CFDGEBCHHAC(OMLFDMBPECE: true);
	}

	private void FJPNGLEPIMB(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xC9*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NGOGCHFGOMB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RatingShadow");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		EAECEDDFNCN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_HistoryShadow");
		OPPCODDCKEM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_History");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OEBBOMKBAPE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnAgain");
		BCMMFFHPJFD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnGameOver");
		FFKMOKONHPF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextWin");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		BPFMJGFLCLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RatingBg");
		IHIGKADGKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_TimeBg");
		PLOGGGCDHBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHistoricalHigh");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	public KBAKMFGKHDB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private unsafe void OOEJFNHBKEA(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I8
		if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}
}
