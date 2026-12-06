using System;
using System.IO;
using System.IO.Compression;
using System.Threading;

public class GGNOHBDAMCO
{
	private byte[] JKILINCIACI;

	private byte[] PDCPNCHGPCL;

	private bool NJGKICPJIHN;

	private bool BBOIBFNNBPH;

	private CancellationTokenSource MGIKCNOADFB;

	public void GCOIBHGFMOC()
	{
		MGIKCNOADFB?.Cancel();
		MGIKCNOADFB = null;
		BBOIBFNNBPH = false;
		NJGKICPJIHN = false;
		JKILINCIACI = null;
		PDCPNCHGPCL = null;
	}

	public byte[] KOBMOFCIPGB()
	{
		return PDCPNCHGPCL;
	}

	private void KHEJEKMFFJN(object BPHHALPPCME)
	{
		CancellationToken cancellationToken = (CancellationToken)BPHHALPPCME;
		if (cancellationToken.IsCancellationRequested || JKILINCIACI == null)
		{
			return;
		}
		try
		{
			using MemoryStream stream = new MemoryStream(JKILINCIACI);
			using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
			using MemoryStream memoryStream = new MemoryStream();
			gZipStream.CopyTo(memoryStream);
			if (!cancellationToken.IsCancellationRequested)
			{
				PDCPNCHGPCL = memoryStream.ToArray();
				NJGKICPJIHN = true;
			}
		}
		catch (Exception)
		{
			BBOIBFNNBPH = true;
		}
	}

	public bool BEHJPHMPDJJ()
	{
		return BBOIBFNNBPH;
	}

	public static GGNOHBDAMCO CPHAJOBJLKL(byte[] CBGJPGEAHKH)
	{
		return new GGNOHBDAMCO(CBGJPGEAHKH);
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public void Start()
	{
		MGIKCNOADFB = new CancellationTokenSource();
		BBOIBFNNBPH = false;
		NJGKICPJIHN = false;
		ThreadPool.QueueUserWorkItem(KHEJEKMFFJN, MGIKCNOADFB.Token);
	}

	public GGNOHBDAMCO(byte[] BLBAOLKJKLI)
	{
		JKILINCIACI = BLBAOLKJKLI;
	}
}
