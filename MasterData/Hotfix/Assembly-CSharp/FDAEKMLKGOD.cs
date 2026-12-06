using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using ICSharpCode.SharpZipLib.Zip;
using Ionic.Zip;
using LogEngine;
using UnityEngine;

public class FDAEKMLKGOD
{
	public class IHFDAADEFGD
	{
		public string FBIHLBMACFJ;

		public string EJPGHAJGCPP;

		public byte[] CBGJPGEAHKH;

		public bool ECHFBPNCLGM;

		public IHFDAADEFGD()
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

	public enum ONHKAFMNPJM
	{
		None,
		Error,
		UnZipping,
		Success
	}

	private IHFDAADEFGD HHMJEGLJFEN;

	private ONHKAFMNPJM OKIJGDOHOKO;

	private float CJKIMHCCNEJ;

	private const string KBNJKAMEICC = "UnZipTempDir";

	private CancellationTokenSource FFHGDKFMBKG;

	private bool JKHFKECFPEN;

	public ONHKAFMNPJM BFNMHCFDELN => OKIJGDOHOKO;

	public static FDAEKMLKGOD CPHAJOBJLKL(byte[] CBGJPGEAHKH, string EJPGHAJGCPP)
	{
		return new FDAEKMLKGOD(new IHFDAADEFGD
		{
			FBIHLBMACFJ = "",
			CBGJPGEAHKH = CBGJPGEAHKH,
			EJPGHAJGCPP = EJPGHAJGCPP,
			ECHFBPNCLGM = false
		});
	}

	private Stream HLDNKMMABIO(byte[] CBGJPGEAHKH, string FBIHLBMACFJ)
	{
		Stream result = null;
		if (CBGJPGEAHKH != null)
		{
			result = new MemoryStream(CBGJPGEAHKH);
		}
		else if (!string.IsNullOrEmpty(FBIHLBMACFJ))
		{
			result = File.OpenRead(FBIHLBMACFJ);
		}
		return result;
	}

	private void KKCCCHGOFMB(CancellationToken BPHHALPPCME)
	{
		if (BPHHALPPCME.IsCancellationRequested)
		{
			return;
		}
		if (HHMJEGLJFEN.CBGJPGEAHKH != null)
		{
			using (MemoryStream zipStream = new MemoryStream(HHMJEGLJFEN.CBGJPGEAHKH))
			{
				bool flag = false;
				using Ionic.Zip.ZipFile zipFile = Ionic.Zip.ZipFile.Read(zipStream);
				foreach (string entryFileName in zipFile.EntryFileNames)
				{
					if ((HHMJEGLJFEN.EJPGHAJGCPP + "/" + entryFileName).Length > 240)
					{
						flag = true;
						break;
					}
				}
				string text = HHMJEGLJFEN.EJPGHAJGCPP;
				if (flag)
				{
					text = Path.GetPathRoot(HHMJEGLJFEN.EJPGHAJGCPP) + "/UnZipTempDir/Bytes";
					BMGACFOFHMJ.LGDDEBMJAOD(text);
				}
				try
				{
					zipFile.ExtractProgress += GPLPDGOJGLH;
					zipFile.ExtractAll(text, ExtractExistingFileAction.OverwriteSilently);
					if (flag)
					{
						foreach (string entryFileName2 in zipFile.EntryFileNames)
						{
							string text2 = Path.Combine(text, entryFileName2);
							if (!Directory.Exists(text2))
							{
								string iHGGDAAAJIO = Path.Combine(HHMJEGLJFEN.EJPGHAJGCPP, entryFileName2);
								BMGACFOFHMJ.NPLHDJANGAI(text2, iHGGDAAAJIO);
							}
						}
					}
				}
				catch (Exception ex)
				{
					OKIJGDOHOKO = ONHKAFMNPJM.Error;
					Debug.LogError(" UnZip Error:  " + ex.Message);
				}
				if (flag)
				{
					BMGACFOFHMJ.LGDDEBMJAOD(text);
				}
				return;
			}
		}
		if (HHMJEGLJFEN.FBIHLBMACFJ == null)
		{
			return;
		}
		bool flag2 = false;
		string text3 = HHMJEGLJFEN.EJPGHAJGCPP;
		string text4 = HHMJEGLJFEN.FBIHLBMACFJ;
		if (HHMJEGLJFEN.FBIHLBMACFJ.Length > 240)
		{
			flag2 = true;
		}
		if (!flag2)
		{
			using Ionic.Zip.ZipFile zipFile2 = Ionic.Zip.ZipFile.Read(HHMJEGLJFEN.FBIHLBMACFJ);
			foreach (string entryFileName3 in zipFile2.EntryFileNames)
			{
				if ((HHMJEGLJFEN.EJPGHAJGCPP + "/" + entryFileName3).Length > 240)
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2)
		{
			string fileName = Path.GetFileName(HHMJEGLJFEN.FBIHLBMACFJ);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(HHMJEGLJFEN.FBIHLBMACFJ);
			text3 = Path.GetPathRoot(HHMJEGLJFEN.FBIHLBMACFJ) + "/UnZipTempDir/" + fileNameWithoutExtension;
			BMGACFOFHMJ.LGDDEBMJAOD(text3);
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			text4 = Path.Combine(text3, fileName);
			new FileInfo("\\\\?\\" + HHMJEGLJFEN.FBIHLBMACFJ).CopyTo("\\\\?\\" + text4, overwrite: true);
		}
		using (Ionic.Zip.ZipFile zipFile3 = Ionic.Zip.ZipFile.Read(text4))
		{
			try
			{
				zipFile3.ExtractProgress += GPLPDGOJGLH;
				zipFile3.ExtractAll(text3, ExtractExistingFileAction.OverwriteSilently);
				if (flag2)
				{
					foreach (string entryFileName4 in zipFile3.EntryFileNames)
					{
						string text5 = Path.Combine(text3, entryFileName4);
						if (!Directory.Exists(text5))
						{
							string iHGGDAAAJIO2 = Path.Combine(HHMJEGLJFEN.EJPGHAJGCPP, entryFileName4);
							BMGACFOFHMJ.NPLHDJANGAI(text5, iHGGDAAAJIO2);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				OKIJGDOHOKO = ONHKAFMNPJM.Error;
				Debug.LogError(" UnZip Error:  " + ex2.Message);
			}
		}
		if (flag2)
		{
			BMGACFOFHMJ.LGDDEBMJAOD(text3);
		}
	}

	public void OFCHJEBIIKP()
	{
		OKIJGDOHOKO = ONHKAFMNPJM.None;
		FFHGDKFMBKG?.Cancel();
	}

	public FDAEKMLKGOD(IHFDAADEFGD BLBAOLKJKLI)
	{
		HHMJEGLJFEN = BLBAOLKJKLI;
	}

	public void Start()
	{
		FFHGDKFMBKG = new CancellationTokenSource();
		OKIJGDOHOKO = ONHKAFMNPJM.UnZipping;
		ThreadPool.QueueUserWorkItem(KHEJEKMFFJN, FFHGDKFMBKG.Token);
	}

	private void GPLPDGOJGLH(object KLEKEKBHFIK, ExtractProgressEventArgs ILCDDLDDHCM)
	{
		if (FFHGDKFMBKG.Token.IsCancellationRequested)
		{
			ILCDDLDDHCM.Cancel = true;
		}
		else if (ILCDDLDDHCM.EventType == ZipProgressEventType.Extracting_AfterExtractAll)
		{
			OKIJGDOHOKO = ONHKAFMNPJM.Success;
		}
		else if (ILCDDLDDHCM.EventType == ZipProgressEventType.Extracting_AfterExtractEntry)
		{
			CJKIMHCCNEJ = (float)ILCDDLDDHCM.EntriesExtracted * 1f / (float)ILCDDLDDHCM.EntriesTotal;
		}
	}

	public float ALOPDJDECOA()
	{
		return CJKIMHCCNEJ;
	}

	private bool FBKLICOKOOD()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(HHMJEGLJFEN.FBIHLBMACFJ) && HHMJEGLJFEN.FBIHLBMACFJ.Length > 240)
		{
			flag = true;
		}
		if (!flag)
		{
			using ICSharpCode.SharpZipLib.Zip.ZipInputStream zipInputStream = new ICSharpCode.SharpZipLib.Zip.ZipInputStream(HLDNKMMABIO(HHMJEGLJFEN.CBGJPGEAHKH, HHMJEGLJFEN.FBIHLBMACFJ));
			ICSharpCode.SharpZipLib.Zip.ZipEntry nextEntry;
			while ((nextEntry = zipInputStream.GetNextEntry()) != null)
			{
				if ((HHMJEGLJFEN.EJPGHAJGCPP + "/" + nextEntry.Name).Length > 240)
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	public bool EJDNGDNKGOK()
	{
		return OKIJGDOHOKO == ONHKAFMNPJM.Success;
	}

	private void COFKGDILBGJ(CancellationToken BPHHALPPCME)
	{
		if (BPHHALPPCME.IsCancellationRequested)
		{
			return;
		}
		long num = 0L;
		long num2 = 0L;
		try
		{
			bool flag = false;
			string text = HHMJEGLJFEN.EJPGHAJGCPP;
			string text2 = HHMJEGLJFEN.FBIHLBMACFJ;
			flag = FBKLICOKOOD();
			if (flag)
			{
				if (HHMJEGLJFEN.CBGJPGEAHKH != null)
				{
					text = Path.GetPathRoot(HHMJEGLJFEN.EJPGHAJGCPP) + "/UnZipTempDir/Bytes";
					BMGACFOFHMJ.LGDDEBMJAOD(text);
				}
				else
				{
					string fileName = Path.GetFileName(HHMJEGLJFEN.FBIHLBMACFJ);
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(HHMJEGLJFEN.FBIHLBMACFJ);
					text = Path.GetPathRoot(HHMJEGLJFEN.FBIHLBMACFJ) + "/UnZipTempDir/" + fileNameWithoutExtension;
					BMGACFOFHMJ.LGDDEBMJAOD(text);
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					text2 = Path.Combine(text, fileName);
					new FileInfo("\\\\?\\" + HHMJEGLJFEN.FBIHLBMACFJ).CopyTo("\\\\?\\" + text2, overwrite: true);
				}
			}
			using (ICSharpCode.SharpZipLib.Zip.ZipInputStream zipInputStream = new ICSharpCode.SharpZipLib.Zip.ZipInputStream(HLDNKMMABIO(HHMJEGLJFEN.CBGJPGEAHKH, text2)))
			{
				ICSharpCode.SharpZipLib.Zip.ZipEntry nextEntry;
				while ((nextEntry = zipInputStream.GetNextEntry()) != null)
				{
					if (BPHHALPPCME.IsCancellationRequested)
					{
						return;
					}
					num2 += nextEntry.Size;
				}
			}
			using (ICSharpCode.SharpZipLib.Zip.ZipInputStream zipInputStream2 = new ICSharpCode.SharpZipLib.Zip.ZipInputStream(HLDNKMMABIO(HHMJEGLJFEN.CBGJPGEAHKH, text2)))
			{
				byte[] array = new byte[2048];
				List<string> list = new List<string>();
				ICSharpCode.SharpZipLib.Zip.ZipEntry nextEntry2;
				while ((nextEntry2 = zipInputStream2.GetNextEntry()) != null)
				{
					if (BPHHALPPCME.IsCancellationRequested)
					{
						return;
					}
					if (flag)
					{
						list.Add(nextEntry2.Name);
					}
					if (string.IsNullOrEmpty(Path.GetFileName(nextEntry2.Name)))
					{
						continue;
					}
					string path = Path.Combine(text, nextEntry2.Name);
					string directoryName = Path.GetDirectoryName(path);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					if (nextEntry2.IsDirectory)
					{
						continue;
					}
					using FileStream fileStream = File.Create(path);
					while (true)
					{
						int num3 = zipInputStream2.Read(array, 0, array.Length);
						if (num3 > 0)
						{
							fileStream.Write(array, 0, num3);
							num += num3;
							if (num2 != 0L)
							{
								CJKIMHCCNEJ = (float)num * 1f / (float)num2;
							}
							continue;
						}
						break;
					}
				}
				if (flag)
				{
					foreach (string item in list)
					{
						string text3 = Path.Combine(text, item);
						if (!Directory.Exists(text3))
						{
							string iHGGDAAAJIO = Path.Combine(HHMJEGLJFEN.EJPGHAJGCPP, item);
							BMGACFOFHMJ.NPLHDJANGAI(text3, iHGGDAAAJIO);
						}
					}
				}
			}
			if (flag)
			{
				BMGACFOFHMJ.LGDDEBMJAOD(text);
			}
			OKIJGDOHOKO = ONHKAFMNPJM.Success;
		}
		catch (Exception ex)
		{
			LoggerHelper.Info("UnzipFileError:" + ex.Message);
			OKIJGDOHOKO = ONHKAFMNPJM.Error;
		}
	}

	private void KHEJEKMFFJN(object BPHHALPPCME)
	{
		CancellationToken bPHHALPPCME = (CancellationToken)BPHHALPPCME;
		if (HHMJEGLJFEN.ECHFBPNCLGM)
		{
			POEMPCIOKAO(bPHHALPPCME);
			KKCCCHGOFMB(bPHHALPPCME);
		}
		else
		{
			COFKGDILBGJ(bPHHALPPCME);
		}
	}

	public static FDAEKMLKGOD CPHAJOBJLKL(string FBIHLBMACFJ, string EJPGHAJGCPP, bool ECHFBPNCLGM = false)
	{
		return new FDAEKMLKGOD(new IHFDAADEFGD
		{
			FBIHLBMACFJ = FBIHLBMACFJ,
			EJPGHAJGCPP = EJPGHAJGCPP,
			CBGJPGEAHKH = null,
			ECHFBPNCLGM = ECHFBPNCLGM
		});
	}

	private void POEMPCIOKAO(CancellationToken BPHHALPPCME)
	{
		string path = HHMJEGLJFEN.EJPGHAJGCPP;
		if (!string.IsNullOrEmpty(HHMJEGLJFEN.FBIHLBMACFJ))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(HHMJEGLJFEN.FBIHLBMACFJ);
			path = Path.Combine(HHMJEGLJFEN.EJPGHAJGCPP, fileNameWithoutExtension);
		}
		if (!Directory.Exists(path))
		{
			return;
		}
		string[] fileSystemEntries = Directory.GetFileSystemEntries(path, "*", SearchOption.AllDirectories);
		foreach (string text in fileSystemEntries)
		{
			if (!BPHHALPPCME.IsCancellationRequested)
			{
				if ((text.EndsWith(".tmp", StringComparison.Ordinal) || text.EndsWith(".PendingOverwrite", StringComparison.Ordinal)) && File.Exists(text))
				{
					File.Delete(text);
				}
				continue;
			}
			break;
		}
	}
}
