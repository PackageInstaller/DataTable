using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public class PBOCPNLHHAM<T> where T : class
{
	[CompilerGenerated]
	private List<T> GNHAFPAMNLL__BackingField = new List<T>();

	public List<T> OEJMCBJKCPO
	{
		[CompilerGenerated]
		get
		{
			return GNHAFPAMNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHAFPAMNLL__BackingField = value;
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2, TArg3>(Action<TCom, TArg0, TArg1, TArg2, TArg3> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK, TArg3 KBPOAHCNKOE)
	{
		foreach (T item in OEJMCBJKCPO)
		{
			if (item == null)
			{
				continue;
			}
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK, KBPOAHCNKOE);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1>(Action<TCom, TArg0, TArg1> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH)
	{
		foreach (T item in OEJMCBJKCPO)
		{
			if (item == null)
			{
				continue;
			}
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void DJGIEFHKCNL<TCom>(Action<TCom> EKKHGACDHMG)
	{
		foreach (T item in OEJMCBJKCPO)
		{
			if (item == null)
			{
				continue;
			}
			try
			{
				if (item is TCom obj)
				{
					EKKHGACDHMG(obj);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0>(Action<TCom, TArg0> EKKHGACDHMG, TArg0 EEFOLGDBFGN)
	{
		foreach (T item in OEJMCBJKCPO)
		{
			if (item == null)
			{
				continue;
			}
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public void BGEOHDGJPOC()
	{
		OEJMCBJKCPO.Clear();
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2>(Action<TCom, TArg0, TArg1, TArg2> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK)
	{
		foreach (T item in OEJMCBJKCPO)
		{
			if (item == null)
			{
				continue;
			}
			try
			{
				if (item is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public TComp KDKIIMDDIBM<TComp>(TComp AAKDAINNPBB) where TComp : T
	{
		if (OEJMCBJKCPO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0} Add Failed Components is null", AAKDAINNPBB.GetType().Name);
			return default;
		}
		OEJMCBJKCPO.Add((T)(object)AAKDAINNPBB);
		return AAKDAINNPBB;
	}
}
