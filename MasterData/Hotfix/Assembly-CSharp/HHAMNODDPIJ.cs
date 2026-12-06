using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Framework.Runtime;

public class HHAMNODDPIJ : BICBBOHDCEG
{
	private List<string> LGGMAJGKIKJ = new List<string>();

	private bool HEPCKHDEHMH(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (LGGMAJGKIKJ.Count == 0)
		{
			return false;
		}
		string[] array = ABPEFOGDPBE.BPOBEPCMNIC.Split('/');
		if (array.Length != 2)
		{
			return false;
		}
		if (LGGMAJGKIKJ.Contains(array[1]))
		{
			return true;
		}
		return false;
	}

	protected override bool KCMGPANNOKO(string OICLNGFHCKK)
	{
		if (!base.KCMGPANNOKO(OICLNGFHCKK))
		{
			return false;
		}
		if (ResUtils.LPFGDLLICLH != ResUtils.EKOAHJMFEOO.USE_LeBian && !BetterStreamingAssets.FileExists(string.Format(OICLNGFHCKK, EJJHLOPMGLG.TrimEnd('/'))))
		{
			return false;
		}
		return true;
	}

	public override void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK, string CLGOIOEBBPA)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
		PAONPEBKCLO = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		base.LPGHBBNLIFA(DJHPIELCLFK, CLGOIOEBBPA);
	}

	private void JFJAFHJOIFM()
	{
		if (ResUtils.CFFKNBEKIKM() != ResUtils.HALJBLCHNNH.None && JMJAHCFHCCI != null)
		{
			List<string> list = JMJAHCFHCCI.AMKCKOJFGLI();
			if (list != null)
			{
				LGGMAJGKIKJ.AddRange(list);
			}
		}
	}

	protected override void FAHJILPELEE()
	{
		base.FAHJILPELEE();
		JFJAFHJOIFM();
	}

	protected override bool NPMDFNJIGBI(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (HEPCKHDEHMH(ABPEFOGDPBE))
		{
			return false;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".bundle", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".json", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".bin", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".hash", StringComparison.Ordinal))
		{
			return true;
		}
		if (ABPEFOGDPBE.BPOBEPCMNIC.EndsWith(".cfg", StringComparison.Ordinal))
		{
			return true;
		}
		return base.NPMDFNJIGBI(ABPEFOGDPBE);
	}

	protected override bool HKCFPMJIDCH(OBOJLHAINBO ABPEFOGDPBE)
	{
		if (ALHHMHBGPNG == null)
		{
			return false;
		}
		if (File.Exists(ABPEFOGDPBE.ILGALCAHIDL) && ALHHMHBGPNG.CJDLCFCCHMN(ABPEFOGDPBE.BPOBEPCMNIC))
		{
			ALHHMHBGPNG.HMDHHDCNIGE(ABPEFOGDPBE.BPOBEPCMNIC, FDABHAKCBBL);
			if (Encoding.ASCII.GetString(FDABHAKCBBL) == ABPEFOGDPBE.DHJJFJMHEAJ)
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
		return false;
	}

	protected override bool KEKPPHJECED(string EEGDMEMKDAB, string OICLNGFHCKK)
	{
		if (!File.Exists(EEGDMEMKDAB))
		{
			return KCMGPANNOKO(OICLNGFHCKK);
		}
		return true;
	}
}
