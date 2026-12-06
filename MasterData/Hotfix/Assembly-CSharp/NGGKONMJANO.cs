using System;
using System.Collections.Generic;

public static class NGGKONMJANO
{
	public static void POGMEHPDBOA<TCom, TList, TArg0, TArg1>(this List<TList> JPFCMHEDDEJ, Action<TCom, TArg0, TArg1> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH)
	{
		if (JPFCMHEDDEJ == null || JPFCMHEDDEJ.Count == 0)
		{
			return;
		}
		foreach (TList item in JPFCMHEDDEJ)
		{
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public static void POGMEHPDBOA<TCom, TList>(this List<TList> JPFCMHEDDEJ, Action<TCom> EKKHGACDHMG)
	{
		if (JPFCMHEDDEJ == null || JPFCMHEDDEJ.Count == 0)
		{
			return;
		}
		foreach (TList item in JPFCMHEDDEJ)
		{
			try
			{
				if (item is TCom obj)
				{
					EKKHGACDHMG(obj);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public static void POGMEHPDBOA<TCom, TList, TArg0, TArg1, TArg2>(this List<TList> JPFCMHEDDEJ, Action<TCom, TArg0, TArg1, TArg2> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK)
	{
		if (JPFCMHEDDEJ == null || JPFCMHEDDEJ.Count == 0)
		{
			return;
		}
		foreach (TList item in JPFCMHEDDEJ)
		{
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public static void POGMEHPDBOA<TCom, TList, TArg0>(this List<TList> JPFCMHEDDEJ, Action<TCom, TArg0> EKKHGACDHMG, TArg0 EEFOLGDBFGN)
	{
		if (JPFCMHEDDEJ == null || JPFCMHEDDEJ.Count == 0)
		{
			return;
		}
		foreach (TList item in JPFCMHEDDEJ)
		{
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}
}
