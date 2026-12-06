using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.Replay;
using LogEngine;

public static class DKFMJIMEKBK
{
	[CompilerGenerated]
	private sealed class GPOKNMGDDLJ
	{
		public string sourceDir;

		internal bool LDKIDJGJJIJ(string f)
		{
			return File.Exists(Path.Combine(sourceDir, f));
		}

		public GPOKNMGDDLJ()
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

	private static readonly string[] FILHMPHBFNK = new string[3] { "replay_file.rec", "last_battle.rec", "last_stageOther.rec" };

	public static bool DJMJJNAHNNO(string NGHAINGOLAF, string GMILNEJAJAN)
	{
		if (string.IsNullOrEmpty(NGHAINGOLAF) || string.IsNullOrEmpty(GMILNEJAJAN))
		{
			return false;
		}
		string a = Path.GetFullPath(NGHAINGOLAF).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string b = Path.GetFullPath(GMILNEJAJAN).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}

	public static void APBPGCIAAJM()
	{
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (lOADBBADNNB != null && lOADBBADNNB.DMLAAAJAFLL != null && lOADBBADNNB.DMLAAAJAFLL.CBPPBBIJIFP<bool>("BattleReplay"))
		{
			NOGNMPNCEHM();
		}
	}

	public static void LAJNKGJGNHL(string LJOKKHADJFE, ReplayFile NNHJEPJNHBO)
	{
		string directoryName = Path.GetDirectoryName(LJOKKHADJFE);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using FileStream fileStream = new FileStream(LJOKKHADJFE, FileMode.OpenOrCreate, FileAccess.Write);
		fileStream.SetLength(0L);
		using EPHFMGECLMJ ePHFMGECLMJ = new EPHFMGECLMJ(fileStream);
		ePHFMGECLMJ.LAJNKGJGNHL(NNHJEPJNHBO);
	}

	private static void NHDEOFOLAFD(string EAHFADPKEBL, string KDCGAKCOPOB, int GLHKALACOKP)
	{
		GPOKNMGDDLJ CS_0024_003C_003E8__locals5 = new GPOKNMGDDLJ();
		CS_0024_003C_003E8__locals5.sourceDir = EAHFADPKEBL;
		if (!Directory.Exists(CS_0024_003C_003E8__locals5.sourceDir))
		{
			Directory.CreateDirectory(CS_0024_003C_003E8__locals5.sourceDir);
		}
		if (!FILHMPHBFNK.Any((string f) => File.Exists(Path.Combine(CS_0024_003C_003E8__locals5.sourceDir, f))))
		{
			return;
		}
		CLNBBNLDDGM(KDCGAKCOPOB, GLHKALACOKP - 1);
		string path = $"{LELEIEIAIMM()}_BattleArchive";
		string text = Path.Combine(KDCGAKCOPOB, path);
		Directory.CreateDirectory(text);
		string[] fILHMPHBFNK = FILHMPHBFNK;
		foreach (string path2 in fILHMPHBFNK)
		{
			string text2 = Path.Combine(CS_0024_003C_003E8__locals5.sourceDir, path2);
			if (File.Exists(text2))
			{
				File.Copy(text2, Path.Combine(text, path2), overwrite: true);
			}
		}
	}

	public static ReplayFile KDNPNAFKJBP()
	{
		string fBIHLBMACFJ = Path.Combine(global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.KINIMGAOOGJ, "replay_file.rec");
		NLOILMGANEK bDGAMEFMKFG = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.BDGAMEFMKFG;
		return HCNACLAIJAB(fBIHLBMACFJ, bDGAMEFMKFG);
	}

	public static List<ReplayFile> KFMOOLGIFCH(bool KFHMDGKBKJH)
	{
		NLOILMGANEK bDGAMEFMKFG = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.BDGAMEFMKFG;
		string fKNNMGBMBLK = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.FKNNMGBMBLK;
		if (bDGAMEFMKFG == null)
		{
			return null;
		}
		if (!Directory.Exists(fKNNMGBMBLK))
		{
			LoggerHelper.Info("[Replay] " + fKNNMGBMBLK + "文件夹没有找到.");
			return null;
		}
		List<ReplayFile> list = new List<ReplayFile>();
		string[] directories = Directory.GetDirectories(fKNNMGBMBLK);
		for (int i = 0; i < directories.Length; i++)
		{
			string text = Path.Combine(directories[i], "replay_file.rec");
			ReplayFile replayFile = HCNACLAIJAB(text, bDGAMEFMKFG);
			if (replayFile != null)
			{
				if (KFHMDGKBKJH && replayFile.IsReplay)
				{
					File.Delete(text);
				}
				else
				{
					list.Add(replayFile);
				}
			}
		}
		return list;
	}

	private static void LPFDNGCCHFJ(string EAHFADPKEBL, string GANHALEILAJ)
	{
		if (!Directory.Exists(EAHFADPKEBL))
		{
			LoggerHelper.Info("CopyDirectory sourceDir:" + EAHFADPKEBL + "不存在!");
			return;
		}
		if (!Directory.Exists(GANHALEILAJ))
		{
			Directory.CreateDirectory(GANHALEILAJ);
		}
		DirectoryInfo directoryInfo = new DirectoryInfo(EAHFADPKEBL);
		FileInfo[] files = directoryInfo.GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string destFileName = Path.Combine(GANHALEILAJ, fileInfo.Name);
			fileInfo.CopyTo(destFileName, overwrite: true);
		}
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo directoryInfo2 in directories)
		{
			string gANHALEILAJ = Path.Combine(GANHALEILAJ, directoryInfo2.Name);
			LPFDNGCCHFJ(directoryInfo2.FullName, gANHALEILAJ);
		}
	}

	public static void NOGNMPNCEHM()
	{
		string kINIMGAOOGJ = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.KINIMGAOOGJ;
		if (!Directory.Exists(kINIMGAOOGJ))
		{
			return;
		}
		try
		{
			Directory.Delete(kINIMGAOOGJ, recursive: true);
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
		}
	}

	private static void CLNBBNLDDGM(string AJMMBIGEACI, int EFBJOMFJHHC)
	{
		if (!Directory.Exists(AJMMBIGEACI))
		{
			return;
		}
		foreach (DirectoryInfo item in (from d in new DirectoryInfo(AJMMBIGEACI).GetDirectories()
			orderby d.CreationTime descending
			select d).ToList().Skip(EFBJOMFJHHC))
		{
			try
			{
				Directory.Delete(item.FullName, recursive: true);
				LoggerHelper.Info("已删除: " + item.FullName);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("删除失败: " + item.FullName + " - " + ex.Message);
			}
		}
	}

	public static void BLLCCJKDHNO(string ODALINPEEOG)
	{
		string kINIMGAOOGJ = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.KINIMGAOOGJ;
		if (!DJMJJNAHNNO(ODALINPEEOG, kINIMGAOOGJ))
		{
			if (Directory.Exists(kINIMGAOOGJ))
			{
				Directory.Delete(kINIMGAOOGJ, recursive: true);
			}
			Directory.CreateDirectory(kINIMGAOOGJ);
			LPFDNGCCHFJ(ODALINPEEOG, kINIMGAOOGJ);
		}
	}

	public static void LLGNIKKGLKI()
	{
		ReplayFile replayFile = KDNPNAFKJBP();
		if (replayFile != null)
		{
			replayFile.IsReplay = true;
			string text = Path.Combine(global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.KINIMGAOOGJ, "replay_file.rec");
			File.Delete(text);
			LAJNKGJGNHL(text, replayFile);
		}
	}

	private static long LELEIEIAIMM()
	{
		return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
	}

	private static ReplayFile HCNACLAIJAB(string FBIHLBMACFJ, NLOILMGANEK MLBMGINPGMH)
	{
		if (!File.Exists(FBIHLBMACFJ))
		{
			LoggerHelper.Info("[Replay] " + FBIHLBMACFJ + "文件没有找到.");
			return null;
		}
		byte[] cBGJPGEAHKH = File.ReadAllBytes(FBIHLBMACFJ);
		ReplayFile replayFile = MLBMGINPGMH.KAHDGHAEOPC(cBGJPGEAHKH);
		replayFile.FilePath = FBIHLBMACFJ;
		return replayFile;
	}

	public static void KDJNIGDBLJJ()
	{
		string kINIMGAOOGJ = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.KINIMGAOOGJ;
		string fKNNMGBMBLK = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.FKNNMGBMBLK;
		int lHHJGFOHFFI = global::FOPNFGLPHPP<AKDOPCENKFL>.IMEHFOJFKKB.LHHJGFOHFFI;
		NHDEOFOLAFD(kINIMGAOOGJ, fKNNMGBMBLK, lHHJGFOHFFI);
	}
}
