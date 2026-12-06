using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class DOGIIFOGEPL : MBDJBDCGFHJ
{
	[CompilerGenerated]
	private sealed class FENKEFCCHGH
	{
		public FPMEMJGMAJF callback;

		internal void IBOKEKGLFPM(int code)
		{
			try
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
				if (code == -1000001)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.DarKovRoundEnded, null, null);
				}
				callback?.Invoke(code);
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[DarKovMatchProxy] CS_DarkovExit callback exception: {arg}");
			}
		}

		public FENKEFCCHGH()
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
	}

	private Action<bool> PLLGPCPALHA;

	private uint CEOKJMLJIEC;

	private uint IOFNHLELJGM;

	public DOGIIFOGEPL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (nuint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xB0*/;
		}
	}

	private void AHFDMHAKCLN(DBIADKJGBHE BHEKFOOEJFF)
	{
		if (BHEKFOOEJFF != null)
		{
			Singleton<MHJIIPMGNOD>.Instance.FDHIKLLIHJB();
			KJEECLPKBHF kJEECLPKBHF = DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD;
			if (kJEECLPKBHF == null || !kJEECLPKBHF.EAFLKFDNPAG(BHEKFOOEJFF, CDAAPKDNFOD))
			{
				CDAAPKDNFOD(BHEKFOOEJFF);
			}
		}
	}

	private static void JKFMPGKODAD()
	{
		try
		{
			Singleton<OLOPEGPBALI>.Instance.GHEBOBABACM();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] CloseDarKovConnect exception: {arg}");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(1010005u, null);
	}

	private void KNJGIOCBEGD(bool KHGDJCMNIPP)
	{
		Action<bool> pLLGPCPALHA = PLLGPCPALHA;
		PLLGPCPALHA = null;
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
		IOFNHLELJGM = 0u;
		try
		{
			pLLGPCPALHA?.Invoke(KHGDJCMNIPP);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] MatchRequire callback exception: {arg}");
		}
	}

	private static bool CDAAPKDNFOD(DBIADKJGBHE BHEKFOOEJFF)
	{
		try
		{
			FOHDAFKDBMM.MLDPJLNNEDI(Singleton<AccountNetCmdHandler>.Instance.GetUID(), BHEKFOOEJFF.GICFPAGICGE);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] Handle map marker settlement exception: {arg}");
		}
		try
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
			if (LBKIEKEGODH.BCOCFAGENPN())
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
				return true;
			}
			if (DMAIBPDOCDD.GAHKHDMPEMM != null && DMAIBPDOCDD.GAHKHDMPEMM.FMJCAMCFCAI.NNCIHCIJIDJ())
			{
				bool flag = BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin;
				Singleton<FFCPJMPJBKK>.Instance.LGJHIEOCKKN = (flag ? 1 : 2);
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
				{
					LoggerHelper.Info($"[DarKovMatchProxy] 静默结算 win={flag},跳过结算面板直接退出场景");
				}
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
				return true;
			}
			if (DMAIBPDOCDD.GAHKHDMPEMM != null && DMAIBPDOCDD.GAHKHDMPEMM.FMJCAMCFCAI.DDDNMACACNL(BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin))
			{
				DMAIBPDOCDD.GAHKHDMPEMM.FMJCAMCFCAI.ODDOHPEHCDF();
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
				{
					LoggerHelper.Info("[DarKovMatchProxy] 关卡编排接管中,跳过结算面板");
				}
				return false;
			}
			DNGPEKOHODC.GILONHJEIKJ(BHEKFOOEJFF);
			return true;
		}
		catch (Exception arg2)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] ReceiveDarKovFinished exception: {arg2}");
			return false;
		}
	}

	private void CNHMPBNMLEO(ILMJJJOKEAL FJIJPJEHALB)
	{
		if (FJIJPJEHALB == null)
		{
			JKFMPGKODAD();
			return;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
		try
		{
			DMAIBPDOCDD.MHLBKMBMMJI?.KAIODCAECCC("ReceiveDarKovExit:" + FJIJPJEHALB.GENLCOMMHHO);
			DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.MNAJGOGIHFO(null, "ReceiveDarKovExit:" + FJIJPJEHALB.GENLCOMMHHO);
			DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.NMPEOFOCAEI(0uL);
			DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>()?.OIABGGFHNCL("ReceiveDarKovExit:" + FJIJPJEHALB.GENLCOMMHHO);
			switch (FJIJPJEHALB.GENLCOMMHHO)
			{
			case EDABJLJPCOI.ExitTypeNormal:
				Singleton<MessageSystemEx>.Instance.SendMessage(1010004u, null);
				JKFMPGKODAD();
				break;
			case EDABJLJPCOI.ExitTypeForce:
				JKFMPGKODAD();
				break;
			case EDABJLJPCOI.ExitTypeGm:
				JKFMPGKODAD();
				DMAIBPDOCDD.MHLBKMBMMJI?.BJABODABJCD?.GCCOABPDAPJ(FJIJPJEHALB.GENLCOMMHHO);
				break;
			default:
				JKFMPGKODAD();
				break;
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] ReceiveDarKovExit exception: {arg}");
			JKFMPGKODAD();
		}
	}

	public void KHNMHKEGMMP(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI != null && gBOPGKBJMFI.JLKAOBMDGLP == GBOPGKBJMFI.AFFGBMCACNC.Online)
		{
			AODDLAGFOLE(JJKNCOLEFOO);
			return;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
		ICIFEAOMCNI();
		JJKNCOLEFOO?.Invoke(-1000001);
	}

	private void LIENMEPGPEH(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			KNJGIOCBEGD(KHGDJCMNIPP: false);
		}
	}

	protected override void OONPKLNIDAK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(NMGEPGLEION.ReLoginSuccess, CAOFCCFPBEP);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ILMJJJOKEAL>(AFKDMDMGOAJ.MsgScDarkovExit, CNHMPBNMLEO);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DBIADKJGBHE>(AFKDMDMGOAJ.MsgScDarkovFinished, AHFDMHAKCLN);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<NADFLOMKIBN>(AFKDMDMGOAJ.MsgScDarkovGetReconnectInfo, JHNJEKMKFNE);
	}

	public void KLJELBOAECG(Action<bool> KMOBGOBFCLH = null)
	{
		_ = PLLGPCPALHA;
		IOFNHLELJGM = ++CEOKJMLJIEC;
		PLLGPCPALHA = KMOBGOBFCLH;
		try
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(new CDKPOFNNLJB(), LIENMEPGPEH);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] MatchRequire 发送异常: {arg}");
			KNJGIOCBEGD(KHGDJCMNIPP: false);
		}
	}

	private static void JAAAAOADMHP()
	{
		try
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] ReturnMain exception: {arg}");
		}
	}

	public void OIMLHLOBELD(EDABJLJPCOI PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		if (gBOPGKBJMFI != null && gBOPGKBJMFI.JLKAOBMDGLP == GBOPGKBJMFI.AFFGBMCACNC.Online)
		{
			EFEHHFPFKAA(PAPJDGEPNMB, JJKNCOLEFOO);
			return;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
		ICIFEAOMCNI();
		JJKNCOLEFOO?.Invoke(-1000001);
	}

	protected override void FAGHHFMMNLH()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(NMGEPGLEION.ReLoginSuccess, CAOFCCFPBEP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ILMJJJOKEAL>(AFKDMDMGOAJ.MsgScDarkovExit, CNHMPBNMLEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DBIADKJGBHE>(AFKDMDMGOAJ.MsgScDarkovFinished, AHFDMHAKCLN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NADFLOMKIBN>(AFKDMDMGOAJ.MsgScDarkovGetReconnectInfo, JHNJEKMKFNE);
	}

	private void CAOFCCFPBEP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DMAIBPDOCDD.MHLBKMBMMJI == null)
		{
			return;
		}
		try
		{
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info("[新暗区重连诊断] relogin 成功(ReLoginSuccess),触发热重连管线 ReconnectDarKovGame");
			}
			DMAIBPDOCDD.MHLBKMBMMJI.MLMGDJNHOIH();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[新暗区重连诊断] ReconnectDarKovGame exception: {arg}");
		}
	}

	private static string POICNDBGAAB()
	{
		GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
		NAOGBCEJCKK nAOGBCEJCKK = gBOPGKBJMFI?.CEHFLNFNONE;
		GDMJGFANEAM gDMJGFANEAM = nAOGBCEJCKK?.BDFOCHGIHLA;
		return $"entryMode={gBOPGKBJMFI?.JLKAOBMDGLP}, roomId={gDMJGFANEAM?.IDCDOBMGOKG ?? 0}, roomMapId={gDMJGFANEAM?.OBABGIKACIM ?? 0}, roomDifficulty={gDMJGFANEAM?.MMDABBJGEAC ?? 0}, targetMapId={nAOGBCEJCKK?.HJIANIHGBOK ?? 0}, sceneMapId={nAOGBCEJCKK?.AIFCEJLKKGL ?? 0}";
	}

	public void AODDLAGFOLE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HFLNGFMJJMC(EDABJLJPCOI.ExitTypeForce, JJKNCOLEFOO);
	}

	public void EFEHHFPFKAA(EDABJLJPCOI PAPJDGEPNMB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HFLNGFMJJMC(PAPJDGEPNMB, JJKNCOLEFOO);
	}

	private void HFLNGFMJJMC(EDABJLJPCOI AINKDMNLIOA, FPMEMJGMAJF JJKNCOLEFOO)
	{
		FENKEFCCHGH CS_0024_003C_003E8__locals3 = new FENKEFCCHGH();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		try
		{
			Singleton<AccountNetCmdHandler>.Instance?.BEGBNNFHKOA();
			BJDHEPIKIMG dKMPBDOFJNA = new BJDHEPIKIMG
			{
				GENLCOMMHHO = AINKDMNLIOA
			};
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int code) =>
			{
				try
				{
					IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
					if (code == -1000001)
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.DarKovRoundEnded, null, null);
					}
					CS_0024_003C_003E8__locals3.callback?.Invoke(code);
				}
				catch (Exception arg2)
				{
					LoggerHelper.Error($"[DarKovMatchProxy] CS_DarkovExit callback exception: {arg2}");
				}
			});
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] SendExitInternal exception: {arg}");
			CS_0024_003C_003E8__locals3.callback?.Invoke(-1);
		}
	}

	public static void MMBKPADCBAL()
	{
		try
		{
			DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.MNAJGOGIHFO(null, "LocalExitFallback");
			Singleton<OLOPEGPBALI>.Instance.GHEBOBABACM();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] LocalExitFallback exception: {arg}");
		}
		ICIFEAOMCNI();
	}

	private static void ICIFEAOMCNI()
	{
		DMAIBPDOCDD.MHLBKMBMMJI?.KAIODCAECCC("DoLocalExit");
		Singleton<MessageSystemEx>.Instance.SendMessage(1010004u, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(1010005u, null);
		JAAAAOADMHP();
	}

	private void JHNJEKMKFNE(NADFLOMKIBN HHECLJJOBNO)
	{
		try
		{
			DOINJOFPEKI dOINJOFPEKI = HHECLJJOBNO?.IMNMKKMKADP;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.LevelConfigTrace);
			if (dOINJOFPEKI == null || dOINJOFPEKI.IDCDOBMGOKG == 0L)
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match);
				DMAIBPDOCDD.MHLBKMBMMJI?.CEHFLNFNONE?.NMPEOFOCAEI(0uL);
				KNJGIOCBEGD(KHGDJCMNIPP: false);
				return;
			}
			GBOPGKBJMFI gBOPGKBJMFI = DMAIBPDOCDD.MHLBKMBMMJI;
			if (gBOPGKBJMFI == null)
			{
				KNJGIOCBEGD(KHGDJCMNIPP: false);
				return;
			}
			gBOPGKBJMFI.CEHFLNFNONE.NMPEOFOCAEI(dOINJOFPEKI.IDCDOBMGOKG);
			if (dOINJOFPEKI.ACDBIDFPPPC != null)
			{
				gBOPGKBJMFI.CEHFLNFNONE.FGHGKIBKNKH.PKBKGFGNFBL(dOINJOFPEKI.ACDBIDFPPPC);
			}
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
			{
				LoggerHelper.Info($"[DarKovMatchProxy] Reconnect info received RoomId={dOINJOFPEKI.IDCDOBMGOKG}; invoking callback with hasReconnect=true.");
			}
			KNJGIOCBEGD(KHGDJCMNIPP: true);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovMatchProxy] ReceiveGetReconnectInfo exception: {arg}");
			KNJGIOCBEGD(KHGDJCMNIPP: false);
		}
	}
}
