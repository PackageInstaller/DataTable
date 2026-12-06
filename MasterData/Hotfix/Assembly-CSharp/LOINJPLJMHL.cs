using System;
using System.IO;
using System.Threading;
using Ionic.Zip;
using UnityEngine;

public class LOINJPLJMHL
{
	public class IOFICNJFENJ
	{
		public string FBIHLBMACFJ;

		public string CLGOIOEBBPA;

		public byte[] CBGJPGEAHKH;

		public IOFICNJFENJ()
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

	public enum OEJCLKPBACH
	{
		None,
		Error,
		UnZipping,
		Success
	}

	private IOFICNJFENJ OGPHDOHJDGA;

	private OEJCLKPBACH GLNMPMPFPEH;

	private float ALNOFFAFHID;

	private const string JPCIMNHLPEP = "UnZipTempDir";

	private CancellationTokenSource DHMIKGOMCNN;

	public bool BOEAKNBLPJE;

	public OEJCLKPBACH BFNMHCFDELN => GLNMPMPFPEH;

	public bool EJDNGDNKGOK()
	{
		return GLNMPMPFPEH == OEJCLKPBACH.Success;
	}

	public static LOINJPLJMHL CPHAJOBJLKL(string FBIHLBMACFJ, string EJPGHAJGCPP)
	{
		return new LOINJPLJMHL(new IOFICNJFENJ
		{
			FBIHLBMACFJ = FBIHLBMACFJ,
			CLGOIOEBBPA = EJPGHAJGCPP,
			CBGJPGEAHKH = null
		});
	}

	public void OFCHJEBIIKP()
	{
		GLNMPMPFPEH = OEJCLKPBACH.None;
		DHMIKGOMCNN?.Cancel();
	}

	private void KHEJEKMFFJN(object BPHHALPPCME)
	{
		CancellationToken bPHHALPPCME = (CancellationToken)BPHHALPPCME;
		POEMPCIOKAO(bPHHALPPCME);
		KKCCCHGOFMB(bPHHALPPCME);
	}

	private void KKCCCHGOFMB(CancellationToken BPHHALPPCME)
	{
		if (BPHHALPPCME.IsCancellationRequested)
		{
			return;
		}
		if (OGPHDOHJDGA.CBGJPGEAHKH != null)
		{
			using (MemoryStream zipStream = new MemoryStream(OGPHDOHJDGA.CBGJPGEAHKH))
			{
				bool flag = false;
				using ZipFile zipFile = ZipFile.Read(zipStream);
				foreach (string entryFileName in zipFile.EntryFileNames)
				{
					if ((OGPHDOHJDGA.CLGOIOEBBPA + "/" + entryFileName).Length > 240)
					{
						flag = true;
						break;
					}
				}
				string text = OGPHDOHJDGA.CLGOIOEBBPA;
				if (flag)
				{
					text = Path.GetPathRoot(OGPHDOHJDGA.CLGOIOEBBPA) + "/UnZipTempDir/Bytes";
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
								string iHGGDAAAJIO = Path.Combine(OGPHDOHJDGA.CLGOIOEBBPA, entryFileName2);
								BMGACFOFHMJ.NPLHDJANGAI(text2, iHGGDAAAJIO);
							}
						}
					}
				}
				catch (Exception ex)
				{
					GLNMPMPFPEH = OEJCLKPBACH.Error;
					Debug.LogError(" UnZip Error:  " + ex.Message);
				}
				if (flag)
				{
					BMGACFOFHMJ.LGDDEBMJAOD(text);
				}
				return;
			}
		}
		if (OGPHDOHJDGA.FBIHLBMACFJ == null)
		{
			return;
		}
		bool flag2 = false;
		string text3 = OGPHDOHJDGA.CLGOIOEBBPA;
		string text4 = OGPHDOHJDGA.FBIHLBMACFJ;
		if (OGPHDOHJDGA.FBIHLBMACFJ.Length > 240)
		{
			flag2 = true;
		}
		if (!flag2)
		{
			using ZipFile zipFile2 = ZipFile.Read(OGPHDOHJDGA.FBIHLBMACFJ);
			foreach (string entryFileName3 in zipFile2.EntryFileNames)
			{
				if ((OGPHDOHJDGA.CLGOIOEBBPA + "/" + entryFileName3).Length > 240)
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2)
		{
			string fileName = Path.GetFileName(OGPHDOHJDGA.FBIHLBMACFJ);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(OGPHDOHJDGA.FBIHLBMACFJ);
			text3 = Path.GetPathRoot(OGPHDOHJDGA.FBIHLBMACFJ) + "/UnZipTempDir/" + fileNameWithoutExtension;
			BMGACFOFHMJ.LGDDEBMJAOD(text3);
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			text4 = Path.Combine(text3, fileName);
			new FileInfo("\\\\?\\" + OGPHDOHJDGA.FBIHLBMACFJ).CopyTo("\\\\?\\" + text4, overwrite: true);
		}
		using (ZipFile zipFile3 = ZipFile.Read(text4))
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
							string iHGGDAAAJIO2 = Path.Combine(OGPHDOHJDGA.CLGOIOEBBPA, entryFileName4);
							BMGACFOFHMJ.NPLHDJANGAI(text5, iHGGDAAAJIO2);
						}
					}
				}
			}
			catch (Exception ex2)
			{
				GLNMPMPFPEH = OEJCLKPBACH.Error;
				Debug.LogError(" UnZip Error:  " + ex2.Message);
			}
		}
		if (flag2)
		{
			BMGACFOFHMJ.LGDDEBMJAOD(text3);
		}
	}

	public void Start()
	{
		DHMIKGOMCNN = new CancellationTokenSource();
		GLNMPMPFPEH = OEJCLKPBACH.UnZipping;
		ThreadPool.QueueUserWorkItem(KHEJEKMFFJN, DHMIKGOMCNN.Token);
	}

	public float ALOPDJDECOA()
	{
		return ALNOFFAFHID;
	}

	public static LOINJPLJMHL CPHAJOBJLKL(byte[] CBGJPGEAHKH, string EJPGHAJGCPP)
	{
		return new LOINJPLJMHL(new IOFICNJFENJ
		{
			FBIHLBMACFJ = "",
			CBGJPGEAHKH = CBGJPGEAHKH,
			CLGOIOEBBPA = EJPGHAJGCPP
		});
	}

	private void POEMPCIOKAO(CancellationToken BPHHALPPCME)
	{
		string path = OGPHDOHJDGA.CLGOIOEBBPA;
		if (!string.IsNullOrEmpty(OGPHDOHJDGA.FBIHLBMACFJ) && !BOEAKNBLPJE)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(OGPHDOHJDGA.FBIHLBMACFJ);
			path = Path.Combine(OGPHDOHJDGA.CLGOIOEBBPA, fileNameWithoutExtension);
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
				if ((text.EndsWith(".tmp") || text.EndsWith(".PendingOverwrite")) && File.Exists(text))
				{
					File.Delete(text);
				}
				continue;
			}
			break;
		}
	}

	public LOINJPLJMHL(IOFICNJFENJ BLBAOLKJKLI)
	{
		OGPHDOHJDGA = BLBAOLKJKLI;
	}

	private void GPLPDGOJGLH(object KLEKEKBHFIK, ExtractProgressEventArgs ILCDDLDDHCM)
	{
		if (DHMIKGOMCNN.Token.IsCancellationRequested)
		{
			ILCDDLDDHCM.Cancel = true;
		}
		else if (ILCDDLDDHCM.EventType == ZipProgressEventType.Extracting_AfterExtractAll)
		{
			GLNMPMPFPEH = OEJCLKPBACH.Success;
		}
		else if (ILCDDLDDHCM.EventType == ZipProgressEventType.Extracting_AfterExtractEntry)
		{
			ALNOFFAFHID = (float)ILCDDLDDHCM.EntriesExtracted * 1f / (float)ILCDDLDDHCM.EntriesTotal;
		}
	}
}
