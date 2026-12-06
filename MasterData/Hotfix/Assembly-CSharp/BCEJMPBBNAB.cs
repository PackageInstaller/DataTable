using System;
using CommonFrameWork;
using GF2.Message;
using IWanna;

public class BCEJMPBBNAB
{
	public static BCEJMPBBNAB IMEHFOJFKKB;

	public BCEJMPBBNAB()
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

	public bool CCDDGEKLKFM()
	{
		return FNOAEGPOJKD.ECOMNJFBICL;
	}

	public void HLIEKKMCHJK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == checked((byte)(/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > -27)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	private void KBBDAACIDNN()
	{
		CCDDGEKLKFM();
	}

	public void LPGHBBNLIFA()
	{
		IMEHFOJFKKB = this;
		KBBDAACIDNN();
	}

	public void IMEGODEIJCJ()
	{
		if (!CCDDGEKLKFM())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformSettlementDialog);
		}
	}

	public void JGJHDKEPGHE()
	{
		if (!CCDDGEKLKFM())
		{
			Singleton<OEFDBCLGLED>.Instance.ICECJHFBGOH(IWannaGameSave.Instance.GameSave.StartStage);
		}
	}

	public void CNMFLEIGPBE(bool MLONKKDPICO = false, Action MKHDLMMIPJG = null)
	{
		if (!CCDDGEKLKFM())
		{
			if (MLONKKDPICO)
			{
				FPJCJILFPEO.HEBOIBDPHHA hEBOIBDPHHA = new FPJCJILFPEO.HEBOIBDPHHA();
				hEBOIBDPHHA.MLONKKDPICO = MLONKKDPICO;
				hEBOIBDPHHA.JJKNCOLEFOO = MKHDLMMIPJG;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformLoadingPanel, hEBOIBDPHHA);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformLoadingPanel);
			}
		}
	}

	public void KCHDBFMDFFO()
	{
		if (!CCDDGEKLKFM())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformRefreshPanel);
		}
	}

	public void IFEGFFBNLGJ(uint HIBIJIINAPJ)
	{
		if (!CCDDGEKLKFM())
		{
			IWannaStageGroupSaveContext gameSave = IWannaGameSave.Instance.GameSave;
			LDIPGFPJHDH dJAAJNKDANC = default;
			GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(gameSave.StartStage);
			dJAAJNKDANC.AOKMAKJPDIE = (uint)gameSave.CollectCoin;
			dJAAJNKDANC.AEPPEPMONGD = gameSave.JumpTimes;
			dJAAJNKDANC.JHEFBGMLCMB = gameSave.KillCount;
			dJAAJNKDANC.GMNHPIOFFFK = gameSave.RebornTimes;
			dJAAJNKDANC.CFJEFFEMCNH = FNOAEGPOJKD.BOKBNACOEGG(gameSave.TotalTimeSinceStartup);
			dJAAJNKDANC.GENJPKEFLPN = gameSave.ShotTimes;
			dJAAJNKDANC.PLDNADKNAIA = HIBIJIINAPJ;
			dJAAJNKDANC.KOPEKKOAHAD = dataById.ENLMGGLOEFO;
			dJAAJNKDANC.FCOKPLKDGLF = OEFDBCLGLED.APFFOOCALJD;
			dJAAJNKDANC.AKLDKDNDKIP = gameSave.StartStage;
			OIIOOCMHDAO.DFODCGCCCOM(dJAAJNKDANC);
		}
	}

	public void FLCPDEJBPON()
	{
		if (!CCDDGEKLKFM())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(61002u);
		}
	}

	public void DGPMOGANEAG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(61003u);
	}

	public void ECDHPKPEJLA(bool OMLFDMBPECE)
	{
		if (!CCDDGEKLKFM())
		{
			IWannaStageGroupSaveContext gameSave = IWannaGameSave.Instance.GameSave;
			Singleton<OEFDBCLGLED>.Instance.LGHAJOBKAHJ(gameSave.StartStage, (uint)gameSave.TotalTimeSinceStartup, (uint)gameSave.CollectCoin, (uint)(gameSave.TotalTimeSinceStartup * 1000f), OMLFDMBPECE ? GLEEELENEEF.MiniGameWin : GLEEELENEEF.MiniGameLose);
		}
	}

	public void ANHMAGGKLGK()
	{
		if (!CCDDGEKLKFM() && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIPlatformRefreshPanel))
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPlatformRefreshPanel);
		}
	}

	public void OKJGGKGGEBL()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == checked((byte)(/*Error near IL_0003: Stack underflow*/ | /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > -27)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Invalid branch target*/;
	}

	public void FGMHMNPJKOF()
	{
		if (!CCDDGEKLKFM())
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformRollbackDialog);
		}
	}
}
