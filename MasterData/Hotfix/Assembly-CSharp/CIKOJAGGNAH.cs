using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using LogEngine;

public class CIKOJAGGNAH : Singleton<CIKOJAGGNAH>
{
	[CompilerGenerated]
	private sealed class BECKBLAEFBJ
	{
		public TaskCompletionSource<bool> tcs;

		public BECKBLAEFBJ()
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

	[CompilerGenerated]
	private sealed class LHIGLFLMLKL
	{
		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF skipUI;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF topDialogUI;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF topPanelUI;

		public BECKBLAEFBJ CS_0024_003C_003E8__locals1;

		internal void JFFOLNONGFI()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
			topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
			topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
			Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
			BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
			BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
			BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
			CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
		}

		public LHIGLFLMLKL()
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

		internal void ABOIMJMDDJK(BarrackTrainingTimelineBase.PNBBIBINLHI phaseType, BarrackTimelineManager.FJDHLMIJDGC timingType)
		{
			switch (phaseType)
			{
			case BarrackTrainingTimelineBase.PNBBIBINLHI.EnemyEntry:
				if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
				{
					skipUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
				}
				break;
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
				if (timingType == BarrackTimelineManager.FJDHLMIJDGC.WillEnd && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
				break;
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Ending:
				if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
				{
					NMNKPDEDGCA.FALLKEDBDLL lCHDHKPOFMB = new NMNKPDEDGCA.FALLKEDBDLL(NMNKPDEDGCA.KDMAFMKCBFH.BottomTipsSkip, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
						topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
						topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
						Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
						BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
						BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
						BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
						Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
						CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
					});
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private sealed class NCFALGHIEHP
	{
		public TaskCompletionSource<bool> tcs;

		public NCFALGHIEHP()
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

	[CompilerGenerated]
	private sealed class MBGGMDNEHHB
	{
		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF skipUI;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF topDialogUI;

		public KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF topPanelUI;

		public NCFALGHIEHP CS_0024_003C_003E8__locals1;

		internal void BLHLBGFOMGE(BarrackTrainingTimelineBase.PNBBIBINLHI phaseType, BarrackTimelineManager.FJDHLMIJDGC timingType)
		{
			switch (phaseType)
			{
			case BarrackTrainingTimelineBase.PNBBIBINLHI.EnemyEntry:
				if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
				{
					skipUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
				}
				break;
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
				if (timingType == BarrackTimelineManager.FJDHLMIJDGC.WillEnd && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI))
				{
					Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
				break;
			case BarrackTrainingTimelineBase.PNBBIBINLHI.Ending:
				if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
				{
					NMNKPDEDGCA.FALLKEDBDLL lCHDHKPOFMB = new NMNKPDEDGCA.FALLKEDBDLL(NMNKPDEDGCA.KDMAFMKCBFH.BottomTipsSkip, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
						topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
						topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
						Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
						BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
						BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
						BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
						Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
						CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
					});
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				}
				break;
			}
		}

		public MBGGMDNEHHB()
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

		internal void AOPAONNLKGC()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
			topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
			topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
			Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
			BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
			BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
			BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
			CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
		}
	}

	private readonly List<TaskCompletionSource<bool>> IPHPEKGJPCE = new List<TaskCompletionSource<bool>>();

	public async Task OACGHDDHOKL(uint GLMHFKJLMDP)
	{
		BECKBLAEFBJ bECKBLAEFBJ = new BECKBLAEFBJ();
		bECKBLAEFBJ.tcs = new TaskCompletionSource<bool>();
		IPHPEKGJPCE.Add(bECKBLAEFBJ.tcs);
		try
		{
			LHIGLFLMLKL CS_0024_003C_003E8__locals15 = new LHIGLFLMLKL();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = bECKBLAEFBJ;
			EOICOPLMKAL gunCmdData = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
			if (gunCmdData == null)
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, null, BFGGLOHJBIB: true);
			await Task.Delay(210);
			HOMDCANMIOI oGPFOJIEJMD = new HOMDCANMIOI(GLMHFKJLMDP, gunCmdData.BOHJCMEPBHO, BKKAJGFFAHG.OverviewToUpgrade, PPPHJMJIPGE: true);
			await Singleton<IHNCCNCGBBM>.Instance.GGBAHENBMOM(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
			CS_0024_003C_003E8__locals15.topDialogUI = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
			CS_0024_003C_003E8__locals15.topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: false);
			CS_0024_003C_003E8__locals15.topPanelUI = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
			CS_0024_003C_003E8__locals15.topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: false);
			BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: true);
			await BarrackHelper.NKMDEEJLBJH.IBPIGMINGLN(gunCmdData);
			PJOKPBJCEIJ.AGLCFCFLHEA();
			NMNKPDEDGCA.FALLKEDBDLL lCHDHKPOFMB = new NMNKPDEDGCA.FALLKEDBDLL(NMNKPDEDGCA.KDMAFMKCBFH.AniSkip, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
				CS_0024_003C_003E8__locals15.topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
				CS_0024_003C_003E8__locals15.topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
				Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
				BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
				BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
				BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
			});
			await Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI).LFCIBIJEMJO(CancellationToken.None);
			CS_0024_003C_003E8__locals15.skipUI = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			CS_0024_003C_003E8__locals15.skipUI?.FCHGPGONDMM(KGLHBNLBMMA: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
			BarrackHelper.NKMDEEJLBJH.DHOHNEGDCJL(gunCmdData, (BarrackTrainingTimelineBase.PNBBIBINLHI phaseType, BarrackTimelineManager.FJDHLMIJDGC timingType) =>
			{
				switch (phaseType)
				{
				case BarrackTrainingTimelineBase.PNBBIBINLHI.EnemyEntry:
					if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
					{
						CS_0024_003C_003E8__locals15.skipUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
					}
					break;
				case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
					if (timingType == BarrackTimelineManager.FJDHLMIJDGC.WillEnd && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI))
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					}
					break;
				case BarrackTrainingTimelineBase.PNBBIBINLHI.Ending:
					if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
					{
						NMNKPDEDGCA.FALLKEDBDLL lCHDHKPOFMB2 = new NMNKPDEDGCA.FALLKEDBDLL(NMNKPDEDGCA.KDMAFMKCBFH.BottomTipsSkip, () =>
						{
							Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
							CS_0024_003C_003E8__locals15.topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
							CS_0024_003C_003E8__locals15.topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
							Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
							BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
							BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
							BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
							Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
							CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
						});
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterSkipPanel, lCHDHKPOFMB2, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					}
					break;
				}
			});
			await CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.tcs.Task;
		}
		catch (Exception message)
		{
			bECKBLAEFBJ.tcs.TrySetResult(result: false);
			LoggerHelper.Error(message);
		}
		finally
		{
			IPHPEKGJPCE.Remove(bECKBLAEFBJ.tcs);
		}
	}

	public async Task KOOHJGPAKNF(uint GLMHFKJLMDP)
	{
		NCFALGHIEHP nCFALGHIEHP = new NCFALGHIEHP();
		nCFALGHIEHP.tcs = new TaskCompletionSource<bool>();
		IPHPEKGJPCE.Add(nCFALGHIEHP.tcs);
		try
		{
			MBGGMDNEHHB CS_0024_003C_003E8__locals15 = new MBGGMDNEHHB();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = nCFALGHIEHP;
			EOICOPLMKAL gunCmdData = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
			if (gunCmdData == null)
			{
				return;
			}
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, null, BFGGLOHJBIB: true);
			await Task.Delay(210);
			HOMDCANMIOI oGPFOJIEJMD = new HOMDCANMIOI(GLMHFKJLMDP, gunCmdData.BOHJCMEPBHO, BKKAJGFFAHG.OverviewToUpgrade, PPPHJMJIPGE: true);
			await Singleton<IHNCCNCGBBM>.Instance.GGBAHENBMOM(OPAIOHOAACK.Barrack, oGPFOJIEJMD);
			CS_0024_003C_003E8__locals15.topDialogUI = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
			CS_0024_003C_003E8__locals15.topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: false);
			CS_0024_003C_003E8__locals15.topPanelUI = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
			CS_0024_003C_003E8__locals15.topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: false);
			BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: true);
			await BarrackHelper.NKMDEEJLBJH.HILGLCBBJNB(gunCmdData);
			PJOKPBJCEIJ.AGLCFCFLHEA();
			NMNKPDEDGCA.FALLKEDBDLL lCHDHKPOFMB = new NMNKPDEDGCA.FALLKEDBDLL(NMNKPDEDGCA.KDMAFMKCBFH.AniSkip, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
				CS_0024_003C_003E8__locals15.topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
				CS_0024_003C_003E8__locals15.topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
				Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
				BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
				BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
				BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
			});
			await Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI).LFCIBIJEMJO(CancellationToken.None);
			CS_0024_003C_003E8__locals15.skipUI = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF>(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			CS_0024_003C_003E8__locals15.skipUI?.FCHGPGONDMM(KGLHBNLBMMA: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
			BarrackHelper.NKMDEEJLBJH.DOEBGNKJAKH(gunCmdData, (BarrackTrainingTimelineBase.PNBBIBINLHI phaseType, BarrackTimelineManager.FJDHLMIJDGC timingType) =>
			{
				switch (phaseType)
				{
				case BarrackTrainingTimelineBase.PNBBIBINLHI.EnemyEntry:
					if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
					{
						CS_0024_003C_003E8__locals15.skipUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
					}
					break;
				case BarrackTrainingTimelineBase.PNBBIBINLHI.Training:
					if (timingType == BarrackTimelineManager.FJDHLMIJDGC.WillEnd && Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI))
					{
						Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					}
					break;
				case BarrackTrainingTimelineBase.PNBBIBINLHI.Ending:
					if (timingType == BarrackTimelineManager.FJDHLMIJDGC.Started)
					{
						NMNKPDEDGCA.FALLKEDBDLL lCHDHKPOFMB2 = new NMNKPDEDGCA.FALLKEDBDLL(NMNKPDEDGCA.KDMAFMKCBFH.BottomTipsSkip, () =>
						{
							Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
							CS_0024_003C_003E8__locals15.topDialogUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
							CS_0024_003C_003E8__locals15.topPanelUI?.FCHGPGONDMM(KGLHBNLBMMA: true);
							Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
							BarrackHelper.NKMDEEJLBJH.EKELMLFAEFL(MBCINFLIBIN: false, IIDABAFDPJF: true);
							BarrackHelper.GMOEDEAPDJM.KAHFMCOGNKG(KGLHBNLBMMA: false);
							BarrackHelper.JPLAOKPLEJF.INOFPJEPAJG(NMBFAHLNFFF: false);
							Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
							CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.tcs.TrySetResult(result: true);
						});
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterSkipPanel, lCHDHKPOFMB2, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
					}
					break;
				}
			});
			await CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.tcs.Task;
		}
		catch (Exception message)
		{
			nCFALGHIEHP.tcs.TrySetResult(result: false);
			LoggerHelper.Error(message);
		}
		finally
		{
			IPHPEKGJPCE.Remove(nCFALGHIEHP.tcs);
		}
	}

	public void EFMIHFBCBBP()
	{
		foreach (TaskCompletionSource<bool> item in IPHPEKGJPCE.ToList())
		{
			item?.TrySetResult(result: false);
		}
		IPHPEKGJPCE.Clear();
	}
}
