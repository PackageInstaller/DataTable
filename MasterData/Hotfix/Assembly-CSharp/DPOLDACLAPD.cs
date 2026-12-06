using System;
using System.IO;
using System.Threading;
using LogEngine;

public class DPOLDACLAPD
{
	private string FOHNEMCCMLF;

	private CancellationTokenSource DHMIKGOMCNN;

	private bool NJGKICPJIHN;

	private bool BBOIBFNNBPH;

	private string[] PODLBKBBCEF;

	public void Start()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(KNNHGFHIHAM, DHMIKGOMCNN.Token);
	}

	public void GCOIBHGFMOC()
	{
		BBOIBFNNBPH = false;
		NJGKICPJIHN = false;
		DHMIKGOMCNN?.Cancel();
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public bool BEHJPHMPDJJ()
	{
		return BBOIBFNNBPH;
	}

	public DPOLDACLAPD()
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

	public void LPGHBBNLIFA(string HJLOLBKCMOJ, string[] HJDDHLOLFMI)
	{
		FOHNEMCCMLF = HJLOLBKCMOJ;
		PODLBKBBCEF = HJDDHLOLFMI;
	}

	private void KNNHGFHIHAM(object BPHHALPPCME)
	{
		CancellationToken cancellationToken = (CancellationToken)BPHHALPPCME;
		if (cancellationToken.IsCancellationRequested)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(FOHNEMCCMLF))
			{
				NJGKICPJIHN = true;
				return;
			}
			if (cancellationToken.IsCancellationRequested)
			{
				return;
			}
			string[] fileSystemEntries = Directory.GetFileSystemEntries(FOHNEMCCMLF, "*", SearchOption.AllDirectories);
			foreach (string path in fileSystemEntries)
			{
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				if (PODLBKBBCEF != null)
				{
					bool flag = false;
					string fileName = Path.GetFileName(path);
					string[] pODLBKBBCEF = PODLBKBBCEF;
					foreach (string value in pODLBKBBCEF)
					{
						if (fileName.StartsWith(value))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						continue;
					}
				}
				if (File.Exists(path))
				{
					File.Delete(path);
				}
			}
		}
		catch (Exception ex)
		{
			BBOIBFNNBPH = true;
			LoggerHelper.Info(" Delete Files Error: " + ex.Message);
		}
		if (!BBOIBFNNBPH)
		{
			NJGKICPJIHN = true;
		}
	}
}
