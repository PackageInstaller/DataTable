using System;
using System.Collections.Generic;
using LitJson;

public sealed class HGMDAIPMIGB
{
	private readonly object IIEDBKJCKGO = new object();

	private readonly Dictionary<string, JKBLABJLAID> PEHEMJHOEKL = new Dictionary<string, JKBLABJLAID>(StringComparer.Ordinal);

	public const int IGNHJDNHOAG = 0;

	public const int GKOOEPPCLAN = -1;

	public const int HKGNIDLEPIK = -2;

	public const int OHGABAAPFOO = -3;

	public const int BIJNBJEJPGB = -4;

	public const int ANPGGJHMLHG = -5;

	public int HBADCEFODGB(string LMEPHOAPDJI, JKBLABJLAID BKBECJGLENL)
	{
		if (string.IsNullOrWhiteSpace(LMEPHOAPDJI))
		{
			return -1;
		}
		if (BKBECJGLENL == null)
		{
			return -2;
		}
		lock (IIEDBKJCKGO)
		{
			if (PEHEMJHOEKL.ContainsKey(LMEPHOAPDJI))
			{
				return -3;
			}
			PEHEMJHOEKL.set_Item(LMEPHOAPDJI, BKBECJGLENL);
			return 0;
		}
	}

	public int BMKDJHJDHHA(string LMEPHOAPDJI, IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ, out GEIPEGNNEFI BKAAJALFCPE, PHKIDNIIPKM EGGMLHAMKEM = null)
	{
		EGGMLHAMKEM = EGGMLHAMKEM ?? FKDKHAPECOI.IMEHFOJFKKB;
		BKAAJALFCPE = null;
		JKBLABJLAID value;
		lock (IIEDBKJCKGO)
		{
			if (!PEHEMJHOEKL.TryGetValue(LMEPHOAPDJI, out value))
			{
				return -4;
			}
		}
		try
		{
			BKAAJALFCPE = value.CPHAJOBJLKL(HPAFDLBKJEA, EANBKMBGOBJ);
			return 0;
		}
		catch (Exception arg)
		{
			EGGMLHAMKEM.CMHFCBLMKEL(AAILEJPJKEC.Error, $"[EventHandlerRegistry] CreateHandler factory exception. handlerType={LMEPHOAPDJI}, ex={arg}");
			return -5;
		}
	}
}
