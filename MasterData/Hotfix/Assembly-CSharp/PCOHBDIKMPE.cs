using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using Framework.Runtime;
using LogEngine;

public class PCOHBDIKMPE : GLCCCDLNBFP
{
	public enum FNHOKMNEGFO
	{
		VoiceType,
		Chapter,
		All
	}

	[CompilerGenerated]
	private FNHOKMNEGFO JMOIMINBCLL__BackingField;

	[CompilerGenerated]
	private List<DMKMMCGGAKC> CHHIDGBKEPC__BackingField;

	private JBMGDGGGIDD HELBOEABFPF;

	private string PMCCKGNPJIN;

	[CompilerGenerated]
	private List<string> BMNGBFICOIJ__BackingField;

	[CompilerGenerated]
	private List<string> GCIFENNHNDL__BackingField;

	public FNHOKMNEGFO BDIADAMEEDL
	{
		[CompilerGenerated]
		get
		{
			return JMOIMINBCLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JMOIMINBCLL__BackingField = value;
		}
	}

	public List<DMKMMCGGAKC> KMMKJIJNEHA
	{
		[CompilerGenerated]
		get
		{
			return CHHIDGBKEPC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CHHIDGBKEPC__BackingField = value;
		}
	}

	public List<string> EJHOFFMLLEP
	{
		[CompilerGenerated]
		get
		{
			return BMNGBFICOIJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BMNGBFICOIJ__BackingField = value;
		}
	}

	public List<string> BMMGBOGMLKI
	{
		[CompilerGenerated]
		get
		{
			return GCIFENNHNDL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GCIFENNHNDL__BackingField = value;
		}
	}

	protected override void CCJCMMIDCJH()
	{
		base.CCJCMMIDCJH();
		if (BDIADAMEEDL != FNHOKMNEGFO.Chapter && BDIADAMEEDL != FNHOKMNEGFO.All)
		{
			return;
		}
		Queue<OBOJLHAINBO> queue = new Queue<OBOJLHAINBO>();
		foreach (string item in EJHOFFMLLEP)
		{
			foreach (OBOJLHAINBO item2 in GJBMALIMPME)
			{
				if (item2.BPOBEPCMNIC.Contains(item))
				{
					queue.Enqueue(item2);
				}
			}
		}
		if (queue.Count != GJBMALIMPME.Count)
		{
			foreach (OBOJLHAINBO item3 in GJBMALIMPME)
			{
				if (!queue.Contains(item3))
				{
					queue.Enqueue(item3);
				}
			}
		}
		GJBMALIMPME = queue;
	}

	protected override bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (ALHHMHBGPNG == null || HELBOEABFPF == null)
		{
			return false;
		}
		if (ALHHMHBGPNG.CJDLCFCCHMN(ABPEFOGDPBE.BPOBEPCMNIC))
		{
			ALHHMHBGPNG.HMDHHDCNIGE(ABPEFOGDPBE.BPOBEPCMNIC, FDABHAKCBBL);
			bool flag = Encoding.ASCII.GetString(FDABHAKCBBL) == ABPEFOGDPBE.DHJJFJMHEAJ;
			bool flag2 = HELBOEABFPF.CJDLCFCCHMN(ABPEFOGDPBE.BPOBEPCMNIC);
			if ((flag & flag2) && LNANLEFOACN(ABPEFOGDPBE.BPOBEPCMNIC))
			{
				return true;
			}
		}
		return false;
	}

	private bool LNANLEFOACN(string OICLNGFHCKK)
	{
		if (HELBOEABFPF == null)
		{
			return false;
		}
		bool result = true;
		try
		{
			byte[] array = HELBOEABFPF.HMDHHDCNIGE(OICLNGFHCKK);
			string[] array2 = Encoding.UTF8.GetString(array, 0, array.Length).Split(FOLNGIKNDAM.AMCLHIDDLND);
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text) && !File.Exists(Path.Combine(HKJABDNMBNG, text)))
				{
					result = false;
					break;
				}
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Info(" UnzipFile Check Error:  FileName " + OICLNGFHCKK + "  Message:  " + ex.Message + " ");
			result = false;
		}
		return result;
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		PGLAIPHJMIG(ref HELBOEABFPF);
	}

	public PCOHBDIKMPE()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)checked((nuint)(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void GMCLLBHDDGA()
	{
		base.GMCLLBHDDGA();
		PGLAIPHJMIG(ref HELBOEABFPF);
	}

	public override void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK, string CLGOIOEBBPA)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
		PAONPEBKCLO = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
		PMCCKGNPJIN = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		base.LPGHBBNLIFA(DJHPIELCLFK, CLGOIOEBBPA);
		string text = Path.Combine(HKJABDNMBNG, PMCCKGNPJIN);
		if (File.Exists(text))
		{
			DLFPGCDMLNA(ref HELBOEABFPF, text);
		}
	}

	private bool HCOHOFNEINF(string DKPHONMLHLC)
	{
		if (BMMGBOGMLKI != null && BMMGBOGMLKI.Count > 0 && BMMGBOGMLKI.Contains(DKPHONMLHLC))
		{
			return false;
		}
		foreach (DMKMMCGGAKC item in KMMKJIJNEHA)
		{
			switch (item)
			{
			case DMKMMCGGAKC.CN:
				if (DKPHONMLHLC.StartsWith("CN"))
				{
					return true;
				}
				break;
			case DMKMMCGGAKC.JA_JP:
				if (DKPHONMLHLC.StartsWith("JP"))
				{
					return true;
				}
				break;
			case DMKMMCGGAKC.KO_KR:
				if (DKPHONMLHLC.StartsWith("KR"))
				{
					return true;
				}
				break;
			}
		}
		return false;
	}

	private bool CAOJHKDDDIB(string OICLNGFHCKK)
	{
		if (!OICLNGFHCKK.EndsWith(".gf", StringComparison.Ordinal))
		{
			return false;
		}
		string[] array = OICLNGFHCKK.Split('/');
		if (array.Length != 2)
		{
			return false;
		}
		string text = array[1];
		if (BDIADAMEEDL == FNHOKMNEGFO.VoiceType)
		{
			if (!HCOHOFNEINF(text))
			{
				return false;
			}
		}
		else if (BDIADAMEEDL == FNHOKMNEGFO.Chapter)
		{
			if (!EJHOFFMLLEP.Contains(text))
			{
				return false;
			}
		}
		else if (BDIADAMEEDL == FNHOKMNEGFO.All)
		{
			if (HCOHOFNEINF(text))
			{
				return true;
			}
			if (EJHOFFMLLEP.Contains(text))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	protected override bool NPMDFNJIGBI(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (CAOJHKDDDIB(ABPEFOGDPBE.BPOBEPCMNIC))
		{
			return true;
		}
		return base.NPMDFNJIGBI(ABPEFOGDPBE);
	}
}
