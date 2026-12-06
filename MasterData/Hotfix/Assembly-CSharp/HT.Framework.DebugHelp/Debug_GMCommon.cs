using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

namespace HT.Framework.DebugHelp;

public class Debug_GMCommon : MonoBehaviour
{
	public string gmStr = string.Empty;

	private string GALGCAFLECD = string.Empty;

	private object EEIGLOEJKJM = new object();

	private void LOCNMFIHGJB()
	{
		if (uint.TryParse(gmStr, out var result))
		{
			OAFCDALCGPN($"GMRougeV2AddChip@600004@{result}");
		}
	}

	public void HLGHDJCAJJP(object BPNAMLNEDMJ)
	{
		MPLDCGBFKIF mPLDCGBFKIF = (MPLDCGBFKIF)BPNAMLNEDMJ;
		Debug.LogError($"|{mPLDCGBFKIF.LCHEENAAGGA}| 开始执行 耗时 {(float)DateTime.Now.Second - mPLDCGBFKIF.GBCDHGCNHLD}");
		lock (EEIGLOEJKJM)
		{
			Thread.Sleep(1000);
		}
	}

	private void OCBIFFOGJPK()
	{
		KFBGFGGEFOE kFBGFGGEFOE = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL;
		FKOJHNAGDJG fKOJHNAGDJG = kFBGFGGEFOE.DIPIFKBFLEK(kFBGFGGEFOE.IMAHLBHBNAM);
		GCKIFJJBDKO gCKIFJJBDKO = kFBGFGGEFOE.FJBGECHODDB(kFBGFGGEFOE.IMAHLBHBNAM);
		ICGIBJMKKJL.HCACLDKOOCC($"当前节点ID:{kFBGFGGEFOE.IMAHLBHBNAM}");
		if (gCKIFJJBDKO != null && gCKIFJJBDKO.CHBHOPHEGHL)
		{
			if (!uint.TryParse(fKOJHNAGDJG.KNHKDNILIGG.Split(',').First(), out var result))
			{
				return;
			}
			fKOJHNAGDJG = kFBGFGGEFOE.DIPIFKBFLEK(result);
		}
		if (fKOJHNAGDJG != null && fKOJHNAGDJG.KNHKDNILIGG.Length != 0 && uint.TryParse(fKOJHNAGDJG.KNHKDNILIGG.Split(',').First(), out var result2))
		{
			OAFCDALCGPN($"GMRougeV2JumpToNode@600004@{result2}");
		}
	}

	private void OLCBMDDJNMK()
	{
		ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
		{
			BJCJGFONDCH = "GMRougeV2NextLayer@600004"
		}, (int o) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41616u, false);
		}));
	}

	private void DLNGCKLADHF()
	{
		if (uint.TryParse(gmStr, out var result))
		{
			OAFCDALCGPN($"GMRougeV2NodeSetEventId@600004@{result}");
		}
	}

	public void KGIGKAIFHKO()
	{
		ThreadPool.GetMinThreads(out var workerThreads, out var completionPortThreads);
		Debug.LogError($"多线程测试 启动 workerThreads = {workerThreads}  completionPortThreads = {completionPortThreads}");
		ThreadPool.SetMinThreads(1000, 100);
		ThreadPool.GetMinThreads(out var workerThreads2, out var completionPortThreads2);
		Debug.LogError($"多线程测试 启动 workerThreads = {workerThreads2}  completionPortThreads = {completionPortThreads2}");
		int num = 100;
		int num2 = num;
		while (--num2 > 0)
		{
			string text = $"tag{num - num2}";
			MPLDCGBFKIF mPLDCGBFKIF = new MPLDCGBFKIF();
			mPLDCGBFKIF.LCHEENAAGGA = text;
			mPLDCGBFKIF.GBCDHGCNHLD = DateTime.Now.Second;
			Debug.LogError(text + " 启动 ");
			ThreadPool.QueueUserWorkItem(HLGHDJCAJJP, mPLDCGBFKIF);
		}
	}

	private void ILEEDBMJPAC()
	{
		if (uint.TryParse(gmStr, out var result))
		{
			OAFCDALCGPN($"GMRougeV2AddPrecious@600004@{result}");
		}
	}

	private void EECBKPDFHIK()
	{
		if (uint.TryParse(gmStr, out var result))
		{
			OAFCDALCGPN($"GMRougeV2AddBuff@600004@{result}");
		}
	}

	private unsafe void IODGCLJCLGD()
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

	private void COGIFCPCMAD(int IKNIIJBFJOC)
	{
		if (IKNIIJBFJOC != -1000001)
		{
			Debug.LogError("<color=red>GM命令失败!!!</color>");
			PDOCNHDPILG.DLPJCGHFIBL("执行GM命令失败！");
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL("执行" + GALGCAFLECD + "命令！");
		}
	}

	private void DKPPGDDFACH()
	{
		if (string.IsNullOrWhiteSpace(gmStr))
		{
			LoggerHelper.Error("GM为null");
		}
		else
		{
			OAFCDALCGPN(gmStr);
		}
	}

	private void LMBOCDFCHNF()
	{
		foreach (string item in new List<string> { "GMRougeV2UnlockEndingCollection@600004@ending", "GMRougeV2UnlockEventCollection@600004@ending", "GMRougeV2UnlockChipCollection@600004@ending", "GMRougeV2UnlockPreciousCollection@600004@ending" })
		{
			ECNFMICNNBG.CGOLMBEAJIA(new global::NFAFDIIFOCP<HGLGKEONNKK>(new HGLGKEONNKK
			{
				BJCJGFONDCH = item
			}));
		}
	}

	private void MHDHBGDDMKG()
	{
		if (uint.TryParse(gmStr, out var result))
		{
			GCKIFJJBDKO gCKIFJJBDKO = IKNJDCOHGPN.GMBACJEEACH().EJCBONLLKJL.FJBGECHODDB(result);
			if (gCKIFJJBDKO != null)
			{
				OAFCDALCGPN(gCKIFJJBDKO.CHBHOPHEGHL ? $"GMRougeV2NodeReset@600004@{result}" : $"GMRougeV2JumpToNode@600004@{result}");
			}
		}
	}

	public void OAFCDALCGPN(string EFAOABPGIJN)
	{
	}

	private unsafe void HAEKGPIOBIP()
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
