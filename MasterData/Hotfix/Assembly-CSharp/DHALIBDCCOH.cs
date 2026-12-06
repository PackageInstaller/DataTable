using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Framework.Runtime;

public class DHALIBDCCOH : DABCKCKNHKB
{
	private volatile bool NJGKICPJIHN;

	private volatile bool FOIGLJFCNJI;

	private CancellationTokenSource DHMIKGOMCNN;

	private List<DDBLAPAAGLL> BNBBPBGDDPP;

	private string MIJMIFJCKLG;

	private string HGFFKDNALEH;

	private FileSystemComponent BEFOIJEOCPB;

	private List<DDBLAPAAGLL> MDGKDNDMMJP(CancellationToken FLJLLILPOHI, string HFBNKJDGGGL)
	{
		if (FLJLLILPOHI.IsCancellationRequested)
		{
			return null;
		}
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(HFBNKJDGGGL));
		string text = Convert.ToBase64String(mD5CryptoServiceProvider.Hash);
		string fileName = Path.GetFileName(text + ".d");
		string fileName2 = Path.GetFileName(text + "_collectTemp.d");
		string path = Path.Combine(MIJMIFJCKLG, fileName);
		string text2 = Path.Combine(HGFFKDNALEH, fileName2);
		try
		{
			if (!Directory.Exists(HGFFKDNALEH))
			{
				Directory.CreateDirectory(HGFFKDNALEH);
			}
			if (!BetterStreamingAssets.FileExists(path))
			{
				return null;
			}
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
			using FileStream destination = File.Create(text2);
			using Stream stream = BetterStreamingAssets.OpenRead(path);
			stream.CopyTo(destination);
		}
		catch (Exception)
		{
		}
		JBMGDGGGIDD KLNHMEDOAFO = null;
		DLFPGCDMLNA(ref KLNHMEDOAFO, text2);
		if (KLNHMEDOAFO == null)
		{
			return null;
		}
		List<DDBLAPAAGLL> list = new List<DDBLAPAAGLL>();
		try
		{
			LOLGDHBNENP[] array = KLNHMEDOAFO.DOEAJJMPADO();
			for (int i = 0; i < array.Length; i++)
			{
				LOLGDHBNENP lOLGDHBNENP = array[i];
				if (FLJLLILPOHI.IsCancellationRequested)
				{
					break;
				}
				byte[] bytes = KLNHMEDOAFO.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
				string dKFPBFLNCDB = Encoding.ASCII.GetString(bytes);
				list.Add(new DDBLAPAAGLL
				{
					BPOBEPCMNIC = lOLGDHBNENP.MOLMKCBPIAH,
					DKFPBFLNCDB = dKFPBFLNCDB
				});
			}
			PGLAIPHJMIG(ref KLNHMEDOAFO);
		}
		catch (Exception)
		{
		}
		return list;
	}

	public List<DDBLAPAAGLL> DAGDMEBLMNF()
	{
		if (!NJGKICPJIHN)
		{
			return null;
		}
		return BNBBPBGDDPP;
	}

	public void Start()
	{
		NJGKICPJIHN = false;
		FOIGLJFCNJI = false;
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(LPJKODEMDFM, DHMIKGOMCNN.Token);
	}

	public void GCOIBHGFMOC()
	{
		if (DHMIKGOMCNN != null)
		{
			DHMIKGOMCNN.Cancel();
			DHMIKGOMCNN = null;
		}
		if (BNBBPBGDDPP != null)
		{
			BNBBPBGDDPP.Clear();
		}
		FOIGLJFCNJI = true;
	}

	private void LPJKODEMDFM(object BPHHALPPCME)
	{
		CancellationToken fLJLLILPOHI = (CancellationToken)BPHHALPPCME;
		if (fLJLLILPOHI.IsCancellationRequested)
		{
			FOIGLJFCNJI = true;
			return;
		}
		List<DDBLAPAAGLL> list = MDGKDNDMMJP(fLJLLILPOHI, "AssetBundleVersion");
		if (fLJLLILPOHI.IsCancellationRequested)
		{
			FOIGLJFCNJI = true;
			return;
		}
		BNBBPBGDDPP = new List<DDBLAPAAGLL>();
		if (list != null)
		{
			BNBBPBGDDPP.AddRange(list);
		}
		List<DDBLAPAAGLL> list2 = MDGKDNDMMJP(fLJLLILPOHI, "CriWareResourceVersion");
		if (fLJLLILPOHI.IsCancellationRequested)
		{
			FOIGLJFCNJI = true;
			return;
		}
		if (list2 != null)
		{
			BNBBPBGDDPP.AddRange(list2);
		}
		NJGKICPJIHN = true;
	}

	public bool PMJDMEGEPDK()
	{
		return FOIGLJFCNJI;
	}

	public DHALIBDCCOH()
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

	protected void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
	{
		if (BEFOIJEOCPB == null)
		{
			return;
		}
		lock (BEFOIJEOCPB)
		{
			try
			{
				KLNHMEDOAFO = BEFOIJEOCPB.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
			}
			catch (Exception)
			{
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		BEFOIJEOCPB = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		MIJMIFJCKLG = FFHMEDHDOCG.MKPLGHLIBOA;
		HGFFKDNALEH = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
	}

	protected void PGLAIPHJMIG(ref JBMGDGGGIDD KLNHMEDOAFO)
	{
		if (BEFOIJEOCPB == null)
		{
			return;
		}
		lock (BEFOIJEOCPB)
		{
			try
			{
				BEFOIJEOCPB.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: true);
				KLNHMEDOAFO = null;
			}
			catch (Exception)
			{
			}
		}
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}
}
