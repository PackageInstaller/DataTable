using System;
using System.Collections.Generic;
using UnityEngine;

public static class CPGDEPAHGBP
{
	private static WaitForEndOfFrame EBCLGPEFMAN = new WaitForEndOfFrame();

	private static WaitForFixedUpdate BEHAAAGPNEJ = new WaitForFixedUpdate();

	private static Dictionary<string, WaitForSeconds> KHBPJCCFFOL = new Dictionary<string, WaitForSeconds>();

	private static Dictionary<string, WaitForSecondsRealtime> HHAIGINDFLF = new Dictionary<string, WaitForSecondsRealtime>();

	public static WaitForSecondsRealtime KOBBBELLNPJ(float HDONKAAPFGN)
	{
		string key = HDONKAAPFGN.ToString("F2");
		if (!HHAIGINDFLF.ContainsKey(key))
		{
			HHAIGINDFLF.Add(key, new WaitForSecondsRealtime(HDONKAAPFGN));
		}
		return HHAIGINDFLF.get_Item(key);
	}

	public static WaitUntil GLGAKLGECAI(Func<bool> LDGMPMNJILM)
	{
		return new WaitUntil(LDGMPMNJILM);
	}

	public static WaitForEndOfFrame BBMJEPKMCLM()
	{
		return EBCLGPEFMAN;
	}

	public static WaitForFixedUpdate HBAPIPDMALJ()
	{
		return BEHAAAGPNEJ;
	}

	public static WaitForSeconds LDCAOPEKOHE(float HDONKAAPFGN)
	{
		string key = HDONKAAPFGN.ToString("F2");
		if (!KHBPJCCFFOL.ContainsKey(key))
		{
			KHBPJCCFFOL.Add(key, new WaitForSeconds(HDONKAAPFGN));
		}
		return KHBPJCCFFOL.get_Item(key);
	}

	public static void IBONBCKGFGB()
	{
		KHBPJCCFFOL.Clear();
		HHAIGINDFLF.Clear();
	}

	public static WaitWhile ECAAMGEHEOL(Func<bool> LDGMPMNJILM)
	{
		return new WaitWhile(LDGMPMNJILM);
	}
}
