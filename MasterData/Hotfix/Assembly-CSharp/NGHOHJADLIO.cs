using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class NGHOHJADLIO : global::MMAJNENNFBA<NGHOHJADLIO>, EJLNEDMAALJ
{
	private readonly Dictionary<string, APPFKAFMJJA> NDFBJCONPFM;

	private HPJPJHPOHPP ACDKHBHFFDK;

	public int PLOJGEPEHHL => NDFBJCONPFM.Count;

	public NGHOHJADLIO()
	{
		NDFBJCONPFM = new Dictionary<string, APPFKAFMJJA>(StringComparer.Ordinal);
		ACDKHBHFFDK = null;
	}

	public void ONBJIEAGOFE(HPJPJHPOHPP AMDNKGGGFEL)
	{
		if (AMDNKGGGFEL == null)
		{
			throw new Exception("File system helper is invalid.");
		}
		ACDKHBHFFDK = AMDNKGGGFEL;
	}

	public JBMGDGGGIDD PGGGLEJCDLD(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH, int LLLPDEAEIHF, int BIDECOOCPDN)
	{
		if (ACDKHBHFFDK == null)
		{
			throw new Exception("File system helper is invalid.");
		}
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		switch (KFAPJKBMCHH)
		{
		case EGBIDPMOOIH.Unspecified:
			throw new Exception("Access is invalid.");
		case EGBIDPMOOIH.Read:
			throw new Exception("Access read is invalid.");
		default:
		{
			LAIGGDHAOMK = PMBOGLBKANM.FGFCFJOFAJM.GLNHAEHMHJM(LAIGGDHAOMK);
			if (NDFBJCONPFM.ContainsKey(LAIGGDHAOMK))
			{
				throw new Exception($"File system '{LAIGGDHAOMK}' is already exist.");
			}
			LKIMADEPCBK lKIMADEPCBK = ACDKHBHFFDK.BHBAEPMAEGO(LAIGGDHAOMK, KFAPJKBMCHH, NDDDAAMFJBO: true);
			if (lKIMADEPCBK == null)
			{
				throw new Exception($"Create file system stream for '{LAIGGDHAOMK}' failure.");
			}
			APPFKAFMJJA aPPFKAFMJJA = APPFKAFMJJA.CPHAJOBJLKL(LAIGGDHAOMK, KFAPJKBMCHH, lKIMADEPCBK, LLLPDEAEIHF, BIDECOOCPDN);
			if (aPPFKAFMJJA == null)
			{
				throw new Exception($"Create file system '{LAIGGDHAOMK}' failure.");
			}
			NDFBJCONPFM.Add(LAIGGDHAOMK, aPPFKAFMJJA);
			return aPPFKAFMJJA;
		}
		}
	}

	public JBMGDGGGIDD MNGBBACHPLM(string LAIGGDHAOMK)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		APPFKAFMJJA value = null;
		if (NDFBJCONPFM.TryGetValue(PMBOGLBKANM.FGFCFJOFAJM.GLNHAEHMHJM(LAIGGDHAOMK), out value))
		{
			return value;
		}
		return null;
	}

	public void EHELIGCLBBL(JBMGDGGGIDD KLNHMEDOAFO, bool JPBKGJINIHD)
	{
		if (KLNHMEDOAFO == null)
		{
			throw new Exception("File system is invalid.");
		}
		string text = KLNHMEDOAFO.LFHINKPFKOH;
		((APPFKAFMJJA)KLNHMEDOAFO).KDJGOAOGOLM();
		NDFBJCONPFM.Remove(text);
		if (JPBKGJINIHD && File.Exists(text))
		{
			File.Delete(text);
		}
	}

	public JBMGDGGGIDD[] OHNIMMJFPNL()
	{
		int num = 0;
		JBMGDGGGIDD[] array = new JBMGDGGGIDD[NDFBJCONPFM.Count];
		foreach (KeyValuePair<string, APPFKAFMJJA> item in NDFBJCONPFM)
		{
			array[num++] = item.Value;
		}
		return array;
	}

	internal void KDJGOAOGOLM()
	{
		while (NDFBJCONPFM.Count > 0)
		{
			using Dictionary<string, APPFKAFMJJA>.Enumerator enumerator = NDFBJCONPFM.GetEnumerator();
			if (enumerator.MoveNext())
			{
				EHELIGCLBBL(enumerator.Current.Value, JPBKGJINIHD: false);
			}
		}
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		KDJGOAOGOLM();
	}

	public bool JPFBONPICNN(string LAIGGDHAOMK)
	{
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		return NDFBJCONPFM.ContainsKey(PMBOGLBKANM.FGFCFJOFAJM.GLNHAEHMHJM(LAIGGDHAOMK));
	}

	internal void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
	}

	public void OHNIMMJFPNL(List<JBMGDGGGIDD> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		foreach (KeyValuePair<string, APPFKAFMJJA> item in NDFBJCONPFM)
		{
			JNPKKNPHAOK.Add(item.Value);
		}
	}

	public JBMGDGGGIDD CHNGNFIBBGG(string LAIGGDHAOMK, EGBIDPMOOIH KFAPJKBMCHH)
	{
		if (ACDKHBHFFDK == null)
		{
			throw new Exception("File system helper is invalid.");
		}
		if (string.IsNullOrEmpty(LAIGGDHAOMK))
		{
			throw new Exception("Full path is invalid.");
		}
		if (KFAPJKBMCHH == EGBIDPMOOIH.Unspecified)
		{
			throw new Exception("Access is invalid.");
		}
		LAIGGDHAOMK = PMBOGLBKANM.FGFCFJOFAJM.GLNHAEHMHJM(LAIGGDHAOMK);
		if (NDFBJCONPFM.ContainsKey(LAIGGDHAOMK))
		{
			throw new Exception($"File system '{LAIGGDHAOMK}' is already exist.");
		}
		LKIMADEPCBK lKIMADEPCBK = ACDKHBHFFDK.BHBAEPMAEGO(LAIGGDHAOMK, KFAPJKBMCHH, NDDDAAMFJBO: false);
		if (lKIMADEPCBK == null)
		{
			throw new Exception($"Create file system stream for '{LAIGGDHAOMK}' failure.");
		}
		try
		{
			APPFKAFMJJA aPPFKAFMJJA = APPFKAFMJJA.HCNACLAIJAB(LAIGGDHAOMK, KFAPJKBMCHH, lKIMADEPCBK);
			if (aPPFKAFMJJA == null)
			{
				lKIMADEPCBK.ENGADFKMDHK();
				throw new Exception($"Load file system '{LAIGGDHAOMK}' failure.");
			}
			NDFBJCONPFM.Add(LAIGGDHAOMK, aPPFKAFMJJA);
			return aPPFKAFMJJA;
		}
		catch (Exception ex)
		{
			lKIMADEPCBK.ENGADFKMDHK();
			throw new Exception($"Load file system '{LAIGGDHAOMK}' failure.  exception message: {ex.Message} ");
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		Update(Time.deltaTime, Time.unscaledTime);
	}
}
