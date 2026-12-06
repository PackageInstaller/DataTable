using System;
using System.Collections.Generic;
using LitJson;

public sealed class MJIEIJDPCHK
{
	public const int IGNHJDNHOAG = 0;

	public const int GKOOEPPCLAN = -1;

	public const int HKGNIDLEPIK = -2;

	public const int OHGABAAPFOO = -3;

	private readonly object IIEDBKJCKGO = new object();

	private readonly Dictionary<string, MJBMKMKFBBC> PEHEMJHOEKL = new Dictionary<string, MJBMKMKFBBC>(StringComparer.Ordinal);

	private static string JABIDNJOMHO(JsonData EANBKMBGOBJ)
	{
		if (EANBKMBGOBJ == null)
		{
			return string.Empty;
		}
		if (!EANBKMBGOBJ.IsObject)
		{
			return string.Empty;
		}
		if (!EANBKMBGOBJ.Keys.Contains("script_key"))
		{
			return string.Empty;
		}
		return (EANBKMBGOBJ.get_Item("script_key")?.ToString())?.Trim() ?? string.Empty;
	}

	public LLFAHCMBBCK FAFJONBEKHG(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ)
	{
		string text = JABIDNJOMHO(EANBKMBGOBJ);
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		MJBMKMKFBBC value;
		lock (IIEDBKJCKGO)
		{
			if (!PEHEMJHOEKL.TryGetValue(text, out value))
			{
				return null;
			}
		}
		try
		{
			return value.FAFJONBEKHG(HPAFDLBKJEA, EANBKMBGOBJ);
		}
		catch
		{
			return null;
		}
	}

	public int NAIJNJKFNJF(string PCOHMGBDGCB, MJBMKMKFBBC BKBECJGLENL)
	{
		if (string.IsNullOrWhiteSpace(PCOHMGBDGCB))
		{
			return -1;
		}
		if (BKBECJGLENL == null)
		{
			return -2;
		}
		lock (IIEDBKJCKGO)
		{
			if (PEHEMJHOEKL.ContainsKey(PCOHMGBDGCB))
			{
				return -3;
			}
			PEHEMJHOEKL.set_Item(PCOHMGBDGCB, BKBECJGLENL);
			return 0;
		}
	}
}
