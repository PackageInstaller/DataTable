using System;
using System.IO;
using System.Threading;
using LogEngine;

public class FHLNDCEFOHF
{
	public class FGEDBGBBLHL
	{
		public string[] ILKPGLOBBCD;

		public string[] OGEIFGAAJNI;

		public FGEDBGBBLHL(string[] GDDLPFCBAFB, string[] GFMNCOJJMHJ)
		{
			ILKPGLOBBCD = GDDLPFCBAFB;
			OGEIFGAAJNI = GFMNCOJJMHJ;
		}
	}

	private CancellationTokenSource DHMIKGOMCNN;

	private FGEDBGBBLHL MADBOIGKGOD;

	private bool NJGKICPJIHN;

	private bool BBOIBFNNBPH;

	public void GCOIBHGFMOC()
	{
		BBOIBFNNBPH = false;
		NJGKICPJIHN = false;
		MADBOIGKGOD = null;
		DHMIKGOMCNN?.Cancel();
	}

	public void Start()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(KNNHGFHIHAM, DHMIKGOMCNN.Token);
	}

	public FHLNDCEFOHF()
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

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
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
			if (cancellationToken.IsCancellationRequested)
			{
				return;
			}
			if (MADBOIGKGOD == null)
			{
				LoggerHelper.Info(" m_deleteParams ==null === false: ");
				NJGKICPJIHN = true;
				return;
			}
			if (MADBOIGKGOD.ILKPGLOBBCD != null)
			{
				string[] iLKPGLOBBCD = MADBOIGKGOD.ILKPGLOBBCD;
				foreach (string path in iLKPGLOBBCD)
				{
					if (Directory.Exists(path))
					{
						Directory.Delete(path, recursive: true);
					}
				}
			}
			if (MADBOIGKGOD.OGEIFGAAJNI != null)
			{
				string[] iLKPGLOBBCD = MADBOIGKGOD.OGEIFGAAJNI;
				foreach (string text in iLKPGLOBBCD)
				{
					if (File.Exists(text))
					{
						LoggerHelper.Info(" Delete  File Success " + text);
						File.Delete(text);
					}
					else
					{
						LoggerHelper.Info(" Delete Files File.Exist === false: " + text);
					}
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

	public bool BEHJPHMPDJJ()
	{
		return BBOIBFNNBPH;
	}

	public void LPGHBBNLIFA(FGEDBGBBLHL GMOCEHPEACN)
	{
		MADBOIGKGOD = GMOCEHPEACN;
	}
}
