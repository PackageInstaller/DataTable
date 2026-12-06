using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Framework.Runtime;
using UnityEngine;

public class FDOHHJKKPMO
{
	public List<OBOJLHAINBO> PALAPFHOJCA = new List<OBOJLHAINBO>();

	private MD5CryptoServiceProvider CCLJABIPMMB;

	private string FDPFJMMCLCG;

	[CompilerGenerated]
	private int FKIMPJPBBAA__BackingField;

	private JBMGDGGGIDD HCNACPFLJGP;

	private bool NJGKICPJIHN;

	private CancellationTokenSource DHMIKGOMCNN;

	private string GILNGJDCDAF;

	private string OMMLLCIBLEJ;

	private string JPGJJOOAKAG;

	protected string KMLBAHAOIKP;

	protected string MOHDBNGJDJN;

	protected string LHMKPBFNBDG;

	public int BBHNAIEALAD
	{
		[CompilerGenerated]
		get
		{
			return FKIMPJPBBAA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FKIMPJPBBAA__BackingField = value;
		}
	}

	private Dictionary<string, OBOJLHAINBO> JECKLONMBDE(string FBIHLBMACFJ)
	{
		Dictionary<string, OBOJLHAINBO> dictionary = new Dictionary<string, OBOJLHAINBO>();
		foreach (string item in File.ReadLines(FBIHLBMACFJ))
		{
			string[] array = item.Split(FOLNGIKNDAM.MGNBHHBDMLM);
			string text = array[0];
			long lAFMMFKCGPP = long.Parse(array[2]);
			OBOJLHAINBO value = default;
			string arg = MOHDBNGJDJN;
			if (array.Length >= 4)
			{
				string text2 = array[3];
				arg = LHMKPBFNBDG + text2;
			}
			string hDFJHJGLEGA = string.Format(text, arg);
			string text3 = string.Format(text, FDPFJMMCLCG);
			value.HDFJHJGLEGA = hDFJHJGLEGA;
			value.BPOBEPCMNIC = text;
			value.ILGALCAHIDL = text3;
			value.LAFMMFKCGPP = lAFMMFKCGPP;
			value.DHJJFJMHEAJ = array[1];
			string fileName = Path.GetFileName(text3);
			dictionary.Add(fileName, value);
		}
		return dictionary;
	}

	private void MPPMDBPKEKK(CancellationToken FLJLLILPOHI)
	{
		if (FLJLLILPOHI.IsCancellationRequested)
		{
			return;
		}
		PALAPFHOJCA.Clear();
		Dictionary<string, OBOJLHAINBO> dictionary = new Dictionary<string, OBOJLHAINBO>();
		if (File.Exists(OMMLLCIBLEJ) && File.Exists(GILNGJDCDAF))
		{
			Dictionary<string, OBOJLHAINBO> dictionary2 = JECKLONMBDE(GILNGJDCDAF);
			foreach (KeyValuePair<string, OBOJLHAINBO> item in JECKLONMBDE(OMMLLCIBLEJ))
			{
				if (dictionary2.TryGetValue(item.Key, out var value))
				{
					if (value.DHJJFJMHEAJ != item.Value.DHJJFJMHEAJ)
					{
						dictionary.Add(item.Key, item.Value);
					}
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		if (File.Exists(JPGJJOOAKAG))
		{
			foreach (string item2 in File.ReadLines(JPGJJOOAKAG))
			{
				if (FLJLLILPOHI.IsCancellationRequested)
				{
					break;
				}
				string[] array = item2.Split(FOLNGIKNDAM.MGNBHHBDMLM);
				if (array.Length >= 3)
				{
					OBOJLHAINBO.COPIBFDNLLC nEIDNKFENOL = default;
					string text = array[0];
					nEIDNKFENOL.AEBLALNFAHP = string.Format(text, MOHDBNGJDJN);
					nEIDNKFENOL.BPOBEPCMNIC = text;
					nEIDNKFENOL.GOKPNPOEGEA = string.Format(text, FDPFJMMCLCG) + "_diff";
					nEIDNKFENOL.EPFEHJOOPNG = long.Parse(array[2]);
					nEIDNKFENOL.DHJJFJMHEAJ = array[1];
					string fileName = Path.GetFileName(text);
					if (dictionary.TryGetValue(fileName, out var value2))
					{
						value2.NEIDNKFENOL = nEIDNKFENOL;
						dictionary.set_Item(fileName, value2);
					}
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, OBOJLHAINBO> item3 in dictionary)
		{
			if (item3.Value.BPOBEPCMNIC.EndsWith(".gf", StringComparison.Ordinal))
			{
				string[] array2 = item3.Value.BPOBEPCMNIC.Split('/');
				if (array2.Length == 2)
				{
					string oICLNGFHCKK = array2[1];
					if (ResUtils.KHKMIMCKGOI(oICLNGFHCKK) && !ResUtils.PCLCDMJEBFB(oICLNGFHCKK))
					{
						continue;
					}
				}
			}
			PALAPFHOJCA.Add(item3.Value);
		}
	}

	private void GMCLLBHDDGA(CancellationToken FLJLLILPOHI)
	{
		FCEIFFEPILG(FLJLLILPOHI);
		BBACOIJODHK();
	}

	private bool FMGFMDKHAHC(OBOJLHAINBO FHOJDMCONPC, string EEGDMEMKDAB)
	{
		if (CCLJABIPMMB == null)
		{
			CCLJABIPMMB = new MD5CryptoServiceProvider();
		}
		using (FileStream inputStream = File.OpenRead(EEGDMEMKDAB))
		{
			string text = BitConverter.ToString(CCLJABIPMMB.ComputeHash(inputStream)).Replace("-", "");
			if (FHOJDMCONPC.EGENFPPNOPC)
			{
				if (FHOJDMCONPC.NEIDNKFENOL.DHJJFJMHEAJ == text)
				{
					return true;
				}
			}
			else if (FHOJDMCONPC.DHJJFJMHEAJ == text)
			{
				return true;
			}
		}
		return false;
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public void LPGHBBNLIFA()
	{
		FDPFJMMCLCG = ResUtils.CJKFDPLKFIL();
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		MOHDBNGJDJN = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{BBHNAIEALAD}";
		LHMKPBFNBDG = FFHMEDHDOCG.BHGBKIDALJL() + FFHMEDHDOCG.MKPLGHLIBOA;
		KMLBAHAOIKP = Path.Combine(path, FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		GILNGJDCDAF = Path.Combine(path, "Version_CurRes.txt");
		OMMLLCIBLEJ = Path.Combine(path, "Version_PreRes.txt");
		JPGJJOOAKAG = Path.Combine(path, "Version_PreResDiff.txt");
		CCLJABIPMMB = new MD5CryptoServiceProvider();
		CCLJABIPMMB.ComputeHash(Encoding.UTF8.GetBytes("LocalDownloadPreResVersion"));
		string fileName = Path.GetFileName(Convert.ToBase64String(CCLJABIPMMB.Hash) + ".d");
		string text = Path.Combine(FDPFJMMCLCG, fileName);
		FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		if (!File.Exists(text))
		{
			return;
		}
		try
		{
			if (fileSystemComponent != null)
			{
				HCNACPFLJGP = fileSystemComponent.CHNGNFIBBGG(text, EGBIDPMOOIH.ReadWrite);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Load local download pre res index file error: " + ex.Message);
		}
	}

	public void GCOIBHGFMOC()
	{
		DHMIKGOMCNN?.Cancel();
		DHMIKGOMCNN = null;
		BBACOIJODHK();
	}

	public void Start()
	{
		NJGKICPJIHN = false;
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(LPJKODEMDFM, DHMIKGOMCNN.Token);
	}

	private void LPJKODEMDFM(object BPHHALPPCME)
	{
		CancellationToken fLJLLILPOHI = (CancellationToken)BPHHALPPCME;
		if (!fLJLLILPOHI.IsCancellationRequested)
		{
			MPPMDBPKEKK(fLJLLILPOHI);
			GMCLLBHDDGA(fLJLLILPOHI);
			NJGKICPJIHN = true;
		}
	}

	private void FCEIFFEPILG(CancellationToken FLJLLILPOHI)
	{
		if (FLJLLILPOHI.IsCancellationRequested)
		{
			return;
		}
		try
		{
			byte[] array = new byte[32];
			if (!Directory.Exists(FDPFJMMCLCG))
			{
				return;
			}
			List<OBOJLHAINBO> list = new List<OBOJLHAINBO>();
			string[] files = Directory.GetFiles(FDPFJMMCLCG, "*", SearchOption.AllDirectories);
			foreach (string text in files)
			{
				string text2 = Path.GetFileName(text);
				if (text2.EndsWith("_diff"))
				{
					text2 = text2.Replace("_diff", "");
				}
				foreach (OBOJLHAINBO item in PALAPFHOJCA)
				{
					string[] array2 = item.BPOBEPCMNIC.Split('/');
					if (array2.Length != 2 || !(array2[1] == text2))
					{
						continue;
					}
					if (HCNACPFLJGP != null)
					{
						if (!HCNACPFLJGP.CJDLCFCCHMN(item.BPOBEPCMNIC))
						{
							continue;
						}
						HCNACPFLJGP.HMDHHDCNIGE(item.BPOBEPCMNIC, array);
						string text3 = Encoding.ASCII.GetString(array);
						if (item.EGENFPPNOPC)
						{
							if (text3 == item.NEIDNKFENOL.DHJJFJMHEAJ)
							{
								list.Add(item);
							}
						}
						else if (text3 == item.DHJJFJMHEAJ)
						{
							list.Add(item);
						}
					}
					else if (FMGFMDKHAHC(item, text))
					{
						list.Add(item);
					}
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			foreach (OBOJLHAINBO item2 in list)
			{
				PALAPFHOJCA.Remove(item2);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("CheckLocalDownloadedResource error: " + ex.Message);
		}
	}

	private void BBACOIJODHK()
	{
		try
		{
			if (HCNACPFLJGP != null)
			{
				EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>()?.EHELIGCLBBL(HCNACPFLJGP, JPBKGJINIHD: false);
				HCNACPFLJGP = null;
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}
}
