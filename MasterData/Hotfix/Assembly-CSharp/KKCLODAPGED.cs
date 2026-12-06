using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Framework.Runtime;
using LogEngine;

public class KKCLODAPGED : BICBBOHDCEG
{
	private JBMGDGGGIDD HELBOEABFPF;

	private string PMCCKGNPJIN;

	private JBMGDGGGIDD BHNHGOGGKIP;

	private List<string> NGHKKPHLILL;

	private List<string> CNAIPCCAHEJ;

	private bool DJPCHOIJMOP(string OICLNGFHCKK)
	{
		if (CNAIPCCAHEJ == null || CNAIPCCAHEJ.Count == 0)
		{
			return false;
		}
		if (CNAIPCCAHEJ.Contains(OICLNGFHCKK))
		{
			return true;
		}
		return false;
	}

	private void DJCNOHENHJF()
	{
		NGHKKPHLILL = ResUtils.LPCHPJABBJC();
	}

	private bool PBHGMBJFAMG(string OICLNGFHCKK)
	{
		if (NGHKKPHLILL == null || NGHKKPHLILL.Count == 0)
		{
			return false;
		}
		bool result = false;
		foreach (string item in NGHKKPHLILL)
		{
			if (OICLNGFHCKK.StartsWith(item))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		PGLAIPHJMIG(ref HELBOEABFPF);
		PGLAIPHJMIG(ref BHNHGOGGKIP);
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
			return true;
		}
		string text = array[1];
		if (PBHGMBJFAMG(text))
		{
			return false;
		}
		if (DJPCHOIJMOP(text))
		{
			return false;
		}
		if (KBEBLHEANKM.BAJCCPMCAIN() && array.Length >= 2 && (text.StartsWith("CN") || text.StartsWith("KR")))
		{
			return false;
		}
		return true;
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
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (text.Contains("08dfe7d89b6fe56375d6dfec87ffcc8a"))
				{
					if (!ResUtils.GIDIEEGAFIH(text, HKJABDNMBNG))
					{
						result = false;
						break;
					}
				}
				else if (!File.Exists(Path.Combine(HKJABDNMBNG, text)))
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

	public override void GMCLLBHDDGA()
	{
		base.GMCLLBHDDGA();
		PGLAIPHJMIG(ref HELBOEABFPF);
		PGLAIPHJMIG(ref BHNHGOGGKIP);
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
		string path = $"builtin_{ClientConfig.ClientVersion.Client}_{ResUtils.CEILOCIKAFC}_{PMCCKGNPJIN}";
		string text2 = Path.Combine(HKJABDNMBNG, path);
		if (File.Exists(text2))
		{
			DLFPGCDMLNA(ref BHNHGOGGKIP, text2);
		}
	}

	private void LPLBHDBLBGE()
	{
		List<string> list = ResUtils.KEDDAJKHPEF();
		if (list == null || list.Count == 0 || JMJAHCFHCCI == null)
		{
			return;
		}
		CNAIPCCAHEJ = new List<string>();
		foreach (string item in list)
		{
			List<string> list2 = JMJAHCFHCCI.FAKPCBHHFKF(item);
			if (list2 == null)
			{
				continue;
			}
			foreach (string item2 in list2)
			{
				string[] array = item2.Split(';');
				if (array.Length >= 2)
				{
					CNAIPCCAHEJ.Add(array[0]);
				}
			}
		}
	}

	protected override void FAHJILPELEE()
	{
		base.FAHJILPELEE();
		DJCNOHENHJF();
		LPLBHDBLBGE();
	}

	protected override bool KCMGPANNOKO(string OICLNGFHCKK)
	{
		bool flag = base.KCMGPANNOKO(OICLNGFHCKK);
		if (!flag)
		{
			return false;
		}
		if (ResUtils.LPFGDLLICLH != ResUtils.EKOAHJMFEOO.USE_LeBian)
		{
			if (BHNHGOGGKIP == null)
			{
				return false;
			}
			if (!BHNHGOGGKIP.CJDLCFCCHMN(OICLNGFHCKK))
			{
				return false;
			}
			byte[] array = BHNHGOGGKIP.HMDHHDCNIGE(OICLNGFHCKK);
			string text = Encoding.UTF8.GetString(array, 0, array.Length);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			if (OICLNGFHCKK.Contains("08dfe7d89b6fe56375d6dfec87ffcc8a"))
			{
				string[] array2 = text.Split(':');
				if (array2.Length == 2)
				{
					text = array2[0];
				}
			}
			string[] array3 = text.Split('\n');
			foreach (string text2 in array3)
			{
				if (!string.IsNullOrEmpty(text2))
				{
					string path = text2.Replace("\\", "/");
					if (!BetterStreamingAssets.FileExists(Path.Combine(EJJHLOPMGLG, path)))
					{
						return false;
					}
				}
			}
		}
		return flag;
	}

	protected override bool NPMDFNJIGBI(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (CAOJHKDDDIB(ABPEFOGDPBE.BPOBEPCMNIC))
		{
			return true;
		}
		return base.NPMDFNJIGBI(ABPEFOGDPBE);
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
		if (KCMGPANNOKO(ABPEFOGDPBE.BPOBEPCMNIC))
		{
			NBAPBMEJFKP.HMDHHDCNIGE(ABPEFOGDPBE.BPOBEPCMNIC, FDABHAKCBBL);
			if (Encoding.ASCII.GetString(FDABHAKCBBL) == ABPEFOGDPBE.DHJJFJMHEAJ)
			{
				return true;
			}
		}
		string[] array = ABPEFOGDPBE.BPOBEPCMNIC.Split('/');
		if (array.Length == 2)
		{
			string oICLNGFHCKK = array[1];
			if (ResUtils.KHKMIMCKGOI(oICLNGFHCKK) && !ResUtils.PCLCDMJEBFB(oICLNGFHCKK))
			{
				ResUtils.JDGMAGAEMFP(oICLNGFHCKK, ResUtils.APJHBOLHAGN.SkipDownload);
				return true;
			}
		}
		return false;
	}
}
