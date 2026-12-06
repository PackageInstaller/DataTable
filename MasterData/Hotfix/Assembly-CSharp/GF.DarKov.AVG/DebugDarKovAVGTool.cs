using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace GF.DarKov.AVG;

public sealed class DebugDarKovAVGTool : DarKovMonoDebugBase<DebugDarKovAVGTool>
{
	[CompilerGenerated]
	private sealed class FIDLLIGMLFO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FPMDKMGFNJP system;

		public string expectedPlotId;

		public uint requestedAvgId;

		public DebugDarKovAVGTool _003C_003E4__this;

		private float _003Cdeadline_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ < *(double*)6)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ < *(double*)6)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FIDLLIGMLFO(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DebugDarKovAVGTool debugDarKovAVGTool = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cdeadline_003E5__2 = Time.realtimeSinceStartup + 15f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (Time.realtimeSinceStartup < _003Cdeadline_003E5__2)
			{
				LNBFEPOACDO lNBFEPOACDO = system.HFIIKLOKECD();
				if (string.IsNullOrEmpty(lNBFEPOACDO.JELGLMDOMKP))
				{
					if (!lNBFEPOACDO.GCKEKIHDCJN || (!string.IsNullOrEmpty(expectedPlotId) && !(lNBFEPOACDO.PGOIBKFGLIA == expectedPlotId)))
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 1;
						return true;
					}
					JPCGFLHOBKB.CFAGEAGKLIM(requestedAvgId);
				}
			}
			debugDarKovAVGTool.HAJBKPPEJPF = null;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const string MDIJBGKIAIB = "AVG运行时测试";

	private const string NGHHBEKGBID = "运行状态";

	private const float PEDLGKBMCJJ = 15f;

	private Coroutine HAJBKPPEJPF;

	public string plotId = "T00101";

	public uint avgId = 100101u;

	public List<uint> queuedAvgIds = new List<uint> { 100101u, 100102u };

	public string statusText = "点击刷新状态";

	public string lastOperation = "-";

	public int optionIndex;

	private void KFIPKMINJPB()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.MCHDLFOLIFB();
			lastOperation = "下一句";
			OJHGAFLCGFF();
		}
	}

	private void GMJOLPHAPIC()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.GMJOLPHAPIC();
			lastOperation = "已清空待播队列（当前 AVG 不受影响）";
			OJHGAFLCGFF();
		}
	}

	private void IOINMGKJOFF()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.IOINMGKJOFF(optionIndex);
			lastOperation = $"选择选项 {optionIndex}";
			OJHGAFLCGFF();
		}
	}

	private void CMMIPECMEPE()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.NFKAKDEFIBM(avgId);
			lastOperation = $"AVG id={avgId} 已加入播放队列";
			OJHGAFLCGFF();
		}
	}

	private void DOFKPEDMMJF()
	{
		JNCGLGHODPN();
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.OFCHJEBIIKP();
			lastOperation = "停止 AVG";
			OJHGAFLCGFF();
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	private static string ICNDJMENIBD(LNBFEPOACDO MJCKAFAFJCH)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine($"IsPlaying: {MJCKAFAFJCH.GCKEKIHDCJN}");
		stringBuilder.AppendLine($"IsPaused: {MJCKAFAFJCH.GABIINNFGKN}");
		stringBuilder.AppendLine($"PlaybackMode: {MJCKAFAFJCH.AGGCKEHJILL}");
		stringBuilder.AppendLine("PlotId: " + MJCKAFAFJCH.PGOIBKFGLIA);
		stringBuilder.AppendLine($"Line: {MJCKAFAFJCH.GLLCHDDIAPA + 1}/{MJCKAFAFJCH.LLJEHEONHAH}");
		stringBuilder.AppendLine("LineId: " + MJCKAFAFJCH.OAHMOBBHIMK);
		stringBuilder.AppendLine("DisplayName: " + MJCKAFAFJCH.KPHIHNFHHIM);
		stringBuilder.AppendLine("Speaker: " + MJCKAFAFJCH.FHOCHHDIFHH);
		stringBuilder.AppendLine($"IsTextTyping: {MJCKAFAFJCH.OJACHNFHIDJ}");
		stringBuilder.AppendLine($"VoiceId: {MJCKAFAFJCH.FBENCFKBLLJ}");
		stringBuilder.AppendLine($"IsVoicePlaying: {MJCKAFAFJCH.JGFCMPIDEGA}");
		stringBuilder.AppendLine("LastVoiceError: " + MJCKAFAFJCH.KFOCIFGMMBM);
		stringBuilder.AppendLine("LastError: " + MJCKAFAFJCH.JELGLMDOMKP);
		stringBuilder.AppendLine("PageId: " + MJCKAFAFJCH.BABLHNJIEMO);
		stringBuilder.AppendLine("WaitState: " + MJCKAFAFJCH.HKJGKKDBGIK);
		stringBuilder.AppendLine("Options: " + string.Join(" | ", MJCKAFAFJCH.ADKHMNNFFGE ?? new string[0]));
		stringBuilder.AppendLine("ActiveCommands: " + string.Join(", ", MJCKAFAFJCH.EAEGONGDJAC ?? new string[0]));
		stringBuilder.AppendLine($"LastFinishReason: {MJCKAFAFJCH.PBEJHPEPEMJ}");
		stringBuilder.AppendLine($"LastInterruptReason: {MJCKAFAFJCH.BNBHNLLHAGO}");
		stringBuilder.AppendLine($"QueuedPlaybackCount: {MJCKAFAFJCH.OKLHLPMFEBE}");
		return stringBuilder.ToString();
	}

	[IteratorStateMachine(typeof(FIDLLIGMLFO))]
	private IEnumerator BKJEMDOHFJJ(FPMDKMGFNJP HLIPHBIPNJE, uint EFFGBHKFFNH, string IMJFEBPHJDN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new FIDLLIGMLFO(0)
		{
			_003C_003E4__this = this,
			system = HLIPHBIPNJE,
			requestedAvgId = EFFGBHKFFNH,
			expectedPlotId = IMJFEBPHJDN
		};
	}

	private void OnDisable()
	{
		JNCGLGHODPN();
	}

	private void FMPODOCCAND()
	{
		JNCGLGHODPN();
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.FMPODOCCAND();
			lastOperation = "重新加载索引";
			OJHGAFLCGFF();
		}
	}

	private void ADDNBIBPCLA(FPMDKMGFNJP HLIPHBIPNJE, uint EFFGBHKFFNH)
	{
		if (HLIPHBIPNJE == null || EFFGBHKFFNH == 0)
		{
			return;
		}
		LNBFEPOACDO lNBFEPOACDO = HLIPHBIPNJE.HFIIKLOKECD();
		if (string.IsNullOrEmpty(lNBFEPOACDO.JELGLMDOMKP))
		{
			if (lNBFEPOACDO.GCKEKIHDCJN)
			{
				JPCGFLHOBKB.CFAGEAGKLIM(EFFGBHKFFNH);
			}
			else
			{
				HAJBKPPEJPF = StartCoroutine(BKJEMDOHFJJ(HLIPHBIPNJE, EFFGBHKFFNH, lNBFEPOACDO.PGOIBKFGLIA));
			}
		}
	}

	private void MJCGJPPMLNB()
	{
		JNCGLGHODPN();
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.PADJHECFOCO(plotId);
			lastOperation = "播放 AVG id=" + plotId;
			OJHGAFLCGFF();
		}
	}

	private FPMDKMGFNJP KHAHMJFMMEO()
	{
		FPMDKMGFNJP fPMDKMGFNJP = PMOPOAMOAHO.KKEFBKJAOGA<FPMDKMGFNJP>();
		if (fPMDKMGFNJP != null)
		{
			return fPMDKMGFNJP;
		}
		lastOperation = "DarKovAVGSystem 未初始化";
		statusText = lastOperation;
		return null;
	}

	private void BCOAMIJLBMG()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			uint[] array = queuedAvgIds?.ToArray() ?? new uint[0];
			uint[] array2 = array;
			foreach (uint kANBFHACCCK in array2)
			{
				fPMDKMGFNJP.NFKAKDEFIBM(kANBFHACCCK);
			}
			lastOperation = ((array.Length == 0) ? "顺序播放列表为空" : string.Format("已按顺序入队 {0} 条 AVG：{1}", array.Length, string.Join(", ", array)));
			OJHGAFLCGFF();
		}
	}

	private void JNCGLGHODPN()
	{
		if (HAJBKPPEJPF != null)
		{
			StopCoroutine(HAJBKPPEJPF);
			HAJBKPPEJPF = null;
		}
	}

	private void OJHGAFLCGFF()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			statusText = ICNDJMENIBD(fPMDKMGFNJP.HFIIKLOKECD());
			statusText = statusText + "HudGate: " + (DMAIBPDOCDD.FGBACJJCFIB?.ACMGIJMDJAG ?? "-");
			statusText += $"\nNormalQueued: {fPMDKMGFNJP.JKIBHKHFDJL(CCKAKICGKCH.Normal)}";
			statusText += $"\nNestedQueued: {fPMDKMGFNJP.JKIBHKHFDJL(CCKAKICGKCH.Nested)}";
			statusText += $"\nPlaybackActive: {fPMDKMGFNJP.FOKJCICPHJH}";
			statusText = statusText + "\n" + (JLIMJEELNFH.IMEHFOJFKKB?.DOIDMMLBOFG() ?? "stage=none");
		}
	}

	private void GBMEOGJLGLA()
	{
		JNCGLGHODPN();
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			uint num = avgId;
			fPMDKMGFNJP.PADJHECFOCO(num);
			ADDNBIBPCLA(fPMDKMGFNJP, num);
			lastOperation = $"按 es_avg_plot 播放 AVG id={num}";
			OJHGAFLCGFF();
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "AVG运行时测试";
	}

	private void OJBIFMIGAIL()
	{
		FPMDKMGFNJP fPMDKMGFNJP = KHAHMJFMMEO();
		if (fPMDKMGFNJP != null)
		{
			fPMDKMGFNJP.IMCEAAIMCFL();
			lastOperation = "跳过当前页";
			OJHGAFLCGFF();
		}
	}
}
