using System;
using System.IO;
using CriWare;
using GF.DarKov.AVG;
using UnityEngine;

internal sealed class NJNODALOCCK : LIDFFAJJMIN
{
	private GameObject DBALMICKDJE;

	private CriAtomSource JNBLCLJNEKN;

	private bool PPPLGLCJFGK(string BDIEBJOKKBI, string IPOOHDCBDBG, string ACCPPFCJFKG, bool LHFIKKOOGOC, bool AKAHFJHHCML, float NGIIIJKBPKB, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			PGJKIKKCAPJ = "CRI 音频系统未初始化，sheet=" + BDIEBJOKKBI + ", cue=" + IPOOHDCBDBG;
			return false;
		}
		if (string.IsNullOrWhiteSpace(BDIEBJOKKBI) || string.IsNullOrWhiteSpace(IPOOHDCBDBG))
		{
			PGJKIKKCAPJ = "CRI 音频配置不完整，sheet=" + BDIEBJOKKBI + ", cue=" + IPOOHDCBDBG;
			return false;
		}
		if (!CriWareAudioController.JLFPOIIBFIG)
		{
			PGJKIKKCAPJ = "ACF 切换门禁已关闭，跳过 CRI 播放，sheet=" + BDIEBJOKKBI + ", cue=" + IPOOHDCBDBG;
			return false;
		}
		ACCPPFCJFKG = (string.IsNullOrWhiteSpace(ACCPPFCJFKG) ? "AVG" : ACCPPFCJFKG);
		CriWareAudioController.DDLOPNNMMJE(BDIEBJOKKBI, ACCPPFCJFKG, LHFIKKOOGOC);
		if (CriAtom.GetCueSheet(BDIEBJOKKBI) == null)
		{
			PGJKIKKCAPJ = $"CRI CueSheet 加载失败，sheet={BDIEBJOKKBI}, dir={ACCPPFCJFKG}, streaming={LHFIKKOOGOC}";
			return false;
		}
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story))
		{
			Debug.Log(string.Format("[DarKovAVG] 播放音频 channel={0}, sheet={1}, cue={2}, dir={3}, streaming={4}", AKAHFJHHCML ? "BGM" : "Sound", BDIEBJOKKBI, IPOOHDCBDBG, ACCPPFCJFKG, LHFIKKOOGOC));
		}
		if (AKAHFJHHCML)
		{
			DACMEIKELEL(BDIEBJOKKBI, IPOOHDCBDBG, NGIIIJKBPKB);
		}
		else
		{
			CriWareAudioController.AMKNLFKIFDO(BDIEBJOKKBI, IPOOHDCBDBG, null, null, null, null, null, null, LHFIKKOOGOC);
		}
		return true;
	}

	public NJNODALOCCK()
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

	private static void CBDJJOKGKHC(string NLNIODAMACF, float NGIIIJKBPKB)
	{
		if (string.Equals(NLNIODAMACF, "Bgm", StringComparison.OrdinalIgnoreCase))
		{
			CriWareAudioController.DCPFMGHBIND(NGIIIJKBPKB);
		}
		else
		{
			CriWareAudioController.DAFGJFLFHLM(NGIIIJKBPKB);
		}
	}

	private static float EMNDFIBKDBE(DarKovAVGCommandData IPGDKGJKDNO, string JJHIEGJDPCP, float HHENFOPAKGD = 0f)
	{
		return EMNDFIBKDBE(IPGDKGJKDNO.Get(JJHIEGJDPCP), HHENFOPAKGD);
	}

	private void DACMEIKELEL(string BDIEBJOKKBI, string IPOOHDCBDBG, float NGIIIJKBPKB)
	{
		if (CriWareAudioController.JLFPOIIBFIG)
		{
			JEEAHPJFGLN();
			if (JNBLCLJNEKN == null)
			{
				JNBLCLJNEKN = DBALMICKDJE.AddComponent<CriAtomSource>();
				CriWareAudioController.ACJLFCMNEOL(JNBLCLJNEKN, "DarKovAVG");
			}
			HKGGAKPKCEK.PFCBKLLFGKP(this, "DarKovAVG.BgmStop", JNBLCLJNEKN, "BGM", DBALMICKDJE);
			JNBLCLJNEKN.cueSheet = BDIEBJOKKBI;
			JNBLCLJNEKN.cueName = IPOOHDCBDBG;
			JNBLCLJNEKN.loop = true;
			JNBLCLJNEKN.volume = NGIIIJKBPKB;
			HKGGAKPKCEK.EDBFGLNCFLC(this, JNBLCLJNEKN, DBALMICKDJE, BDIEBJOKKBI, IPOOHDCBDBG, NGIIIJKBPKB);
		}
	}

	private static float EMNDFIBKDBE(string IMBDBDFDNLH, float HHENFOPAKGD = 0f)
	{
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)((byte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0015: Stack underflow*/ <= 3)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0018: Stack underflow*/ != 2)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	internal static bool CEKFPMPKFCN(DarKovAVGCommandData IPGDKGJKDNO, out string BDIEBJOKKBI, out string IPOOHDCBDBG, out string ACCPPFCJFKG, out bool LHFIKKOOGOC, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		BDIEBJOKKBI = IPGDKGJKDNO.GetResolved("audioSheet");
		IPOOHDCBDBG = IPGDKGJKDNO.GetResolved("audioCue");
		ACCPPFCJFKG = IPGDKGJKDNO.GetResolved("audioDir", "AVG");
		LHFIKKOOGOC = HMJGALHBBFB(IPGDKGJKDNO.GetResolved("audioStreaming"), HHENFOPAKGD: false);
		if (!string.IsNullOrWhiteSpace(BDIEBJOKKBI) && !string.IsNullOrWhiteSpace(IPOOHDCBDBG))
		{
			return true;
		}
		string text = IPGDKGJKDNO.Get("Arg1");
		if (CJACPHEBFFH.EJFKOLNJNDA(text, out var DMLAAAJAFLL))
		{
			BDIEBJOKKBI = DMLAAAJAFLL.CueSheet;
			IPOOHDCBDBG = DMLAAAJAFLL.FileName;
			ACCPPFCJFKG = DMLAAAJAFLL.Dir;
			LHFIKKOOGOC = !string.Equals(ACCPPFCJFKG, "AVG", StringComparison.OrdinalIgnoreCase);
			return true;
		}
		string HEBLKCKHGKI = IPGDKGJKDNO.GetResolved("audioPath");
		ACCPPFCJFKG = "Sound";
		LHFIKKOOGOC = true;
		bool flag = int.TryParse(text, out var result) && result > 0;
		if (flag)
		{
			if (!CGBMGEDJEOK.BIGFBIMBBLH(result, out HEBLKCKHGKI, out var BEBFPFAFNNB))
			{
				PGJKIKKCAPJ = $"AVG BGM 无法解析 Audio ID：{result}";
				return false;
			}
			string text2;
			switch (BEBFPFAFNNB)
			{
			default:
				text2 = "Sound";
				break;
			case PIHHLFFNOCK.BattleSound:
			case PIHHLFFNOCK.BattleNoSpeedUp:
				text2 = "Battle";
				break;
			case PIHHLFFNOCK.Voice:
				text2 = "Voice";
				break;
			}
			ACCPPFCJFKG = text2;
			LHFIKKOOGOC = BEBFPFAFNNB == PIHHLFFNOCK.BGMSound || BEBFPFAFNNB == PIHHLFFNOCK.StreamingSound;
		}
		string[] array = (HEBLKCKHGKI ?? string.Empty).Split(';');
		foreach (string text3 in array)
		{
			string[] array2 = text3.Replace('\\', '/').Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length < 2)
			{
				PGJKIKKCAPJ = "AVG BGM 音频路径无效：" + text3;
				return false;
			}
			BDIEBJOKKBI = array2[array2.Length - 2];
			IPOOHDCBDBG = (flag ? array2[array2.Length - 1] : Path.GetFileNameWithoutExtension(array2[array2.Length - 1]));
		}
		return true;
	}

	private bool DKHJHPCBNON(DarKovAVGCommandData IPGDKGJKDNO, bool AKAHFJHHCML, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		float nGIIIJKBPKB = Mathf.Clamp01(EMNDFIBKDBE(IPGDKGJKDNO, "Arg3", 1f));
		if (AKAHFJHHCML)
		{
			if (!CEKFPMPKFCN(IPGDKGJKDNO, out var BDIEBJOKKBI, out var IPOOHDCBDBG, out var ACCPPFCJFKG, out var LHFIKKOOGOC, out PGJKIKKCAPJ))
			{
				return false;
			}
			return PPPLGLCJFGK(BDIEBJOKKBI, IPOOHDCBDBG, ACCPPFCJFKG, LHFIKKOOGOC, AKAHFJHHCML: true, nGIIIJKBPKB, out PGJKIKKCAPJ);
		}
		string resolved = IPGDKGJKDNO.GetResolved("audioSheet");
		string resolved2 = IPGDKGJKDNO.GetResolved("audioCue");
		if (!string.IsNullOrWhiteSpace(resolved) && !string.IsNullOrWhiteSpace(resolved2))
		{
			return PPPLGLCJFGK(resolved, resolved2, IPGDKGJKDNO.GetResolved("audioDir", "AVG"), HMJGALHBBFB(IPGDKGJKDNO.GetResolved("audioStreaming"), HHENFOPAKGD: false), AKAHFJHHCML, nGIIIJKBPKB, out PGJKIKKCAPJ);
		}
		string text = IPGDKGJKDNO.Get("Arg1");
		if (CJACPHEBFFH.EJFKOLNJNDA(text, out var DMLAAAJAFLL))
		{
			return PPPLGLCJFGK(DMLAAAJAFLL.CueSheet, DMLAAAJAFLL.FileName, DMLAAAJAFLL.Dir, !string.Equals(DMLAAAJAFLL.Dir, "AVG", StringComparison.OrdinalIgnoreCase), AKAHFJHHCML, nGIIIJKBPKB, out PGJKIKKCAPJ);
		}
		if (!int.TryParse(text, out var result) || result <= 0)
		{
			string[] array = IPGDKGJKDNO.GetResolved("audioPath").Replace('\\', '/').Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= 2)
			{
				string bDIEBJOKKBI = array[array.Length - 2];
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(array[array.Length - 1]);
				CriWareAudioController.AMKNLFKIFDO(bDIEBJOKKBI, fileNameWithoutExtension);
				return true;
			}
			PGJKIKKCAPJ = "音频指令无法解析 Audio ID 或 Adv Sound 路径，当前=" + text;
			return false;
		}
		CGBMGEDJEOK.GIHGGCIHBLK(result);
		return true;
	}

	private void JEEAHPJFGLN()
	{
		if (DBALMICKDJE == null)
		{
			DBALMICKDJE = new GameObject("DarKovAVGAudio");
		}
	}

	public void HHBIKEHCDKD()
	{
		OIJCHNIKNPC();
		if (JNBLCLJNEKN != null)
		{
			CriWareAudioController.HNLHDJHLMDP(JNBLCLJNEKN);
			JNBLCLJNEKN = null;
		}
		if (DBALMICKDJE != null)
		{
			UnityEngine.Object.Destroy(DBALMICKDJE);
			DBALMICKDJE = null;
		}
	}

	private void OIJCHNIKNPC()
	{
		if (JNBLCLJNEKN != null)
		{
			HKGGAKPKCEK.PFCBKLLFGKP(this, "DarKovAVG.BgmStop", JNBLCLJNEKN, "BGM", DBALMICKDJE);
		}
	}

	private static bool HMJGALHBBFB(string IMBDBDFDNLH, bool HHENFOPAKGD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xC1*/;
	}

	public bool DGFCIHCNDKP(DarKovAVGCommandData IPGDKGJKDNO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		switch (IPGDKGJKDNO.commandId)
		{
		case "Bgm":
			return DKHJHPCBNON(IPGDKGJKDNO, AKAHFJHHCML: true, out PGJKIKKCAPJ);
		case "Se":
		case "Ambient":
			return DKHJHPCBNON(IPGDKGJKDNO, AKAHFJHHCML: false, out PGJKIKKCAPJ);
		case "StopBgm":
			OIJCHNIKNPC();
			return true;
		case "StopSe":
			CriWareAudioController.DEAHJBBIMOH();
			return true;
		case "StopAmbient":
			CriWareAudioController.KKHPCEEADGK();
			return true;
		case "ChangeSoundVolume":
			CBDJJOKGKHC(IPGDKGJKDNO.Get("Arg1"), EMNDFIBKDBE(IPGDKGJKDNO, "Arg2", 1f));
			return true;
		default:
			PGJKIKKCAPJ = "不是音频指令：" + IPGDKGJKDNO.commandId;
			return false;
		}
	}
}
