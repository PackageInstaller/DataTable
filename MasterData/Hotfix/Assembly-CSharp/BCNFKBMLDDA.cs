using System;
using System.IO;
using System.Threading;
using LogEngine;

public class BCNFKBMLDDA
{
	private string NBFBEPPDGMJ;

	private string FOHNEMCCMLF;

	private CancellationTokenSource DHMIKGOMCNN;

	private bool NJGKICPJIHN;

	private bool BBOIBFNNBPH;

	private bool DIHIFIJOPBF;

	public void GCOIBHGFMOC()
	{
		BBOIBFNNBPH = false;
		NJGKICPJIHN = false;
		DHMIKGOMCNN?.Cancel();
	}

	public void LPGHBBNLIFA(string OIBDBCDEAOI, string HJLOLBKCMOJ, bool OEEPFFJLGBK = true)
	{
		NBFBEPPDGMJ = OIBDBCDEAOI;
		FOHNEMCCMLF = HJLOLBKCMOJ;
		DIHIFIJOPBF = OEEPFFJLGBK;
	}

	public BCNFKBMLDDA()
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

	private void PGNIHPKKCNO(object BPHHALPPCME)
	{
		CancellationToken cancellationToken = (CancellationToken)BPHHALPPCME;
		if (cancellationToken.IsCancellationRequested)
		{
			return;
		}
		try
		{
			string fOHNEMCCMLF = FOHNEMCCMLF;
			if (DIHIFIJOPBF && Directory.Exists(fOHNEMCCMLF))
			{
				new DirectoryInfo(fOHNEMCCMLF).Delete(recursive: true);
			}
			if (!Directory.Exists(fOHNEMCCMLF))
			{
				Directory.CreateDirectory(fOHNEMCCMLF);
			}
			if (cancellationToken.IsCancellationRequested)
			{
				return;
			}
			string nBFBEPPDGMJ = NBFBEPPDGMJ;
			string[] fileSystemEntries = Directory.GetFileSystemEntries(nBFBEPPDGMJ, "*", SearchOption.AllDirectories);
			foreach (string text in fileSystemEntries)
			{
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				if (File.Exists(text))
				{
					string text2 = text.Replace(nBFBEPPDGMJ, fOHNEMCCMLF);
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
					string directoryName = Path.GetDirectoryName(text2);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					File.Move(text, text2);
				}
			}
			if (Directory.Exists(nBFBEPPDGMJ))
			{
				new DirectoryInfo(nBFBEPPDGMJ).Delete(recursive: true);
			}
		}
		catch (Exception ex)
		{
			BBOIBFNNBPH = true;
			LoggerHelper.Info(" Move File Error: " + ex.Message);
		}
		if (!BBOIBFNNBPH)
		{
			NJGKICPJIHN = true;
		}
	}

	public void Start()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(PGNIHPKKCNO, DHMIKGOMCNN.Token);
	}

	public bool BEHJPHMPDJJ()
	{
		return BBOIBFNNBPH;
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}
}
