using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using Framework.Runtime;
using LogEngine;

public class CGLIBBFBEJG
{
	protected string MDKGHIFNNOA;

	protected string DEKFCBGKGHH;

	protected bool NJGKICPJIHN;

	private bool BBOIBFNNBPH;

	protected int MCENLPFECDN;

	protected int KNLAPGAHBEA;

	private FileSystemComponent BEFOIJEOCPB;

	private JBMGDGGGIDD ONMLNCLPDGJ;

	private JBMGDGGGIDD AAFPMEFMKOE;

	private CancellationTokenSource NFMLNEMHCGB;

	protected Dictionary<string, BINBOHGKFMG> FCDJLGPAEBN;

	protected readonly object MDACPPMJBIG = new object();

	protected bool MOHFGGHJNCP;

	protected void LPJKODEMDFM(object BPNAMLNEDMJ)
	{
		CancellationToken fLJLLILPOHI = (CancellationToken)BPNAMLNEDMJ;
		try
		{
			if (!fLJLLILPOHI.IsCancellationRequested)
			{
				AHFNHIHONID(fLJLLILPOHI);
				NJGKICPJIHN = true;
			}
		}
		catch (Exception ex)
		{
			BBOIBFNNBPH = true;
			LoggerHelper.Info(" CopyStreamingAsset Error " + ex.Message);
		}
	}

	public virtual void GCOIBHGFMOC()
	{
		NFMLNEMHCGB?.Cancel();
		NJGKICPJIHN = false;
		BBOIBFNNBPH = false;
		MOHFGGHJNCP = false;
	}

	protected void HPHOENHMBIK(ref JBMGDGGGIDD KLNHMEDOAFO, string OICLNGFHCKK)
	{
		string text = Path.Combine(MDKGHIFNNOA, OICLNGFHCKK + "_temp");
		if (EPBEKLJAAEO(Path.Combine(DEKFCBGKGHH, OICLNGFHCKK), text))
		{
			KLNHMEDOAFO = FJMDAEFGOMJ(text);
		}
	}

	public bool EJDNGDNKGOK()
	{
		if (!NJGKICPJIHN)
		{
			return BBOIBFNNBPH;
		}
		return true;
	}

	protected JBMGDGGGIDD FJMDAEFGOMJ(string FBIHLBMACFJ)
	{
		if (BEFOIJEOCPB == null)
		{
			return null;
		}
		JBMGDGGGIDD result = null;
		if (File.Exists(FBIHLBMACFJ))
		{
			lock (BEFOIJEOCPB)
			{
				try
				{
					result = BEFOIJEOCPB.CHNGNFIBBGG(FBIHLBMACFJ, EGBIDPMOOIH.ReadWrite);
				}
				catch (Exception ex)
				{
					LoggerHelper.Info("LoadFileSystemError:" + ex.Message);
				}
			}
		}
		else
		{
			lock (BEFOIJEOCPB)
			{
				try
				{
					result = BEFOIJEOCPB.PGGGLEJCDLD(FBIHLBMACFJ, EGBIDPMOOIH.ReadWrite, 51200, 51200);
				}
				catch (Exception ex2)
				{
					LoggerHelper.Info("CreateFileSystemError:" + ex2.Message);
				}
			}
		}
		return result;
	}

	protected bool EPBEKLJAAEO(string IMJEPJKHLDA, string BFMLOLHOLPC)
	{
		if (BFMLOLHOLPC.Length >= 240)
		{
			BFMLOLHOLPC = "\\\\?\\" + BFMLOLHOLPC;
		}
		if (!BetterStreamingAssets.FileExists(IMJEPJKHLDA))
		{
			LoggerHelper.Info("FileIsNotExits:" + IMJEPJKHLDA);
			return false;
		}
		byte[] bytes = BetterStreamingAssets.ReadAllBytes(IMJEPJKHLDA);
		string directoryName = Path.GetDirectoryName(BFMLOLHOLPC);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (File.Exists(BFMLOLHOLPC))
		{
			File.Delete(BFMLOLHOLPC);
		}
		File.WriteAllBytes(BFMLOLHOLPC, bytes);
		return true;
	}

	protected void PGLAIPHJMIG(JBMGDGGGIDD KLNHMEDOAFO, bool MFANCHECHHN = false)
	{
		if (BEFOIJEOCPB == null || KLNHMEDOAFO == null)
		{
			return;
		}
		lock (BEFOIJEOCPB)
		{
			lock (MDACPPMJBIG)
			{
				try
				{
					BEFOIJEOCPB.EHELIGCLBBL(KLNHMEDOAFO, MFANCHECHHN);
				}
				catch (Exception ex)
				{
					LoggerHelper.Info("Release File Error " + ex.Message);
				}
			}
		}
	}

	protected bool OAMPENJMAJN(string LPDEJPJJGNE, string GGDBFBHFHEA)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		string path = string.Format(LPDEJPJJGNE, MDKGHIFNNOA);
		if (File.Exists(path))
		{
			bool result = false;
			using (FileStream inputStream = File.OpenRead(path))
			{
				if (BitConverter.ToString(mD5CryptoServiceProvider.ComputeHash(inputStream)).Replace("-", "") == GGDBFBHFHEA)
				{
					result = true;
				}
			}
			return result;
		}
		return false;
	}

	public void Start(Dictionary<string, BINBOHGKFMG> JDLNLFFIBAF)
	{
		MCENLPFECDN = 0;
		KNLAPGAHBEA = 0;
		NJGKICPJIHN = false;
		BBOIBFNNBPH = false;
		MOHFGGHJNCP = false;
		FCDJLGPAEBN = JDLNLFFIBAF;
		NFMLNEMHCGB = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(LPJKODEMDFM, NFMLNEMHCGB.Token);
	}

	public bool JCENEDICKHN()
	{
		return MOHFGGHJNCP;
	}

	public int HLODMGCPMIP()
	{
		return MCENLPFECDN;
	}

	public int NAHNMIFFJEH()
	{
		return KNLAPGAHBEA;
	}

	protected virtual void AHFNHIHONID(CancellationToken FLJLLILPOHI)
	{
	}

	public virtual void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK)
	{
		BEFOIJEOCPB = DJHPIELCLFK;
		MDKGHIFNNOA = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		DEKFCBGKGHH = FFHMEDHDOCG.MKPLGHLIBOA;
	}
}
