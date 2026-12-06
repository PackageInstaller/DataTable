using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public abstract class ABFDHFOAOCE<T> : NPMIPJEKLAP where T : class, BFOGILIOFDO
{
	[CompilerGenerated]
	private readonly T[] GNHAFPAMNLL__BackingField;

	private int KMFHLJJDFJB;

	private HashSet<(T, int)> BDFCOLAPMEF = new HashSet<(T, int)>();

	private HashSet<int> BMPEEOGNBIB = new HashSet<int>();

	public T[] OEJMCBJKCPO
	{
		[CompilerGenerated]
		get
		{
			return GNHAFPAMNLL__BackingField;
		}
	}

	public void EEOPEAFLOCC()
	{
		T[] array = OEJMCBJKCPO;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.Init();
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2, TArg3>(Action<TCom, TArg0, TArg1, TArg2, TArg3> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK, TArg3 KBPOAHCNKOE)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
				{
					EKKHGACDHMG(arg, EEFOLGDBFGN, AJHOHMNKFJH, MHKAFCPGLBK, KBPOAHCNKOE);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
	}

	public ABFDHFOAOCE(int NLLMELHCOKN)
	{
		GNHAFPAMNLL__BackingField = new T[NLLMELHCOKN];
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1, TArg2>(Action<TCom, TArg0, TArg1, TArg2> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH, TArg2 MHKAFCPGLBK)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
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

	public void CPJHIDCGFPG(float PHLIBECGKMO)
	{
		KMFHLJJDFJB++;
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is MHKMNHAKMMM mHKMNHAKMMM)
				{
					mHKMNHAKMMM.IAOCJCILBJF(PHLIBECGKMO);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		KMFHLJJDFJB--;
	}

	protected void BBLFBNKGGFJ(int JFDBEBMJNEE)
	{
		if (OEJMCBJKCPO[JFDBEBMJNEE] != null)
		{
			if (KMFHLJJDFJB > 0)
			{
				BMPEEOGNBIB.Add(JFDBEBMJNEE);
				return;
			}
			OEJMCBJKCPO[JFDBEBMJNEE].Destroy();
			OEJMCBJKCPO[JFDBEBMJNEE] = null;
		}
	}

	protected void NDIFLIFBMGF(int JFDBEBMJNEE, bool NMBFAHLNFFF)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < OEJMCBJKCPO.Length)
		{
			OEJMCBJKCPO[JFDBEBMJNEE].JHPBPHNNDNB = NMBFAHLNFFF;
		}
	}

	protected T KDKIIMDDIBM(T AAKDAINNPBB, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEJMCBJKCPO.Length)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0}组件超出组件数组范围", AAKDAINNPBB.GetType().Name);
			return null;
		}
		if (OEJMCBJKCPO[JFDBEBMJNEE] != null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0}组件存在重复添加或者残留", AAKDAINNPBB.GetType().Name);
		}
		if (KMFHLJJDFJB > 0)
		{
			BDFCOLAPMEF.Add((AAKDAINNPBB, JFDBEBMJNEE));
			return AAKDAINNPBB;
		}
		OEJMCBJKCPO[JFDBEBMJNEE] = AAKDAINNPBB;
		AAKDAINNPBB.JHPBPHNNDNB = true;
		return AAKDAINNPBB;
	}

	public void CEJIBLALNAK(float PHLIBECGKMO)
	{
		KMFHLJJDFJB++;
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is DAOMBDEIFKC dAOMBDEIFKC)
				{
					dAOMBDEIFKC.AMMKJEMOPGE(PHLIBECGKMO);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		KMFHLJJDFJB--;
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (var item in BDFCOLAPMEF)
			{
				OEJMCBJKCPO[item.Item2] = item.Item1;
				item.Item1.JHPBPHNNDNB = true;
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count <= 0)
		{
			return;
		}
		foreach (int item2 in BMPEEOGNBIB)
		{
			OEJMCBJKCPO[item2].Destroy();
			OEJMCBJKCPO[item2] = null;
		}
		BMPEEOGNBIB.Clear();
	}

	public void DJGIEFHKCNL<TCom>(Action<TCom> EKKHGACDHMG)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom obj)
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

	public void MNABFCMEBIM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		KMFHLJJDFJB++;
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is KJKCOMAABEA kJKCOMAABEA)
				{
					kJKCOMAABEA.GMLIDEGFIOM(PHLIBECGKMO, FFABEPFMOEI);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		KMFHLJJDFJB--;
	}

	protected T HFDJAMHIMAA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEJMCBJKCPO.Length)
		{
			return null;
		}
		return OEJMCBJKCPO[JFDBEBMJNEE];
	}

	public void DJGIEFHKCNL<TCom, TArg0>(Action<TCom, TArg0> EKKHGACDHMG, TArg0 EEFOLGDBFGN)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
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

	public void CFDLHNNMANG(ref JHBBJCFBLBE EEFOLGDBFGN)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val != null && val.JHPBPHNNDNB && val is IAOOPEPOJDO iAOOPEPOJDO)
			{
				try
				{
					iAOOPEPOJDO.PMJGEMOPFGI(ref EEFOLGDBFGN);
				}
				catch (Exception ex)
				{
					ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
				}
			}
		}
	}

	public void DJGIEFHKCNL<TCom, TArg0, TArg1>(Action<TCom, TArg0, TArg1> EKKHGACDHMG, TArg0 EEFOLGDBFGN, TArg1 AJHOHMNKFJH)
	{
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is TCom arg)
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

	public void EIFCGCHCANH(float PHLIBECGKMO)
	{
		KMFHLJJDFJB++;
		T[] array = OEJMCBJKCPO;
		foreach (T val in array)
		{
			if (val == null || !val.JHPBPHNNDNB)
			{
				continue;
			}
			try
			{
				if (val is DAOMBDEIFKC dAOMBDEIFKC)
				{
					dAOMBDEIFKC.BFAONBCJNCE(PHLIBECGKMO);
				}
			}
			catch (Exception ex)
			{
				ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
			}
		}
		KMFHLJJDFJB--;
	}

	protected bool OCKGAKBIJOF(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OEJMCBJKCPO.Length)
		{
			return false;
		}
		return OEJMCBJKCPO[JFDBEBMJNEE] != null;
	}

	public virtual void Destroy()
	{
		for (int i = 0; i < OEJMCBJKCPO.Length; i++)
		{
			if (OEJMCBJKCPO[i] != null)
			{
				try
				{
					OEJMCBJKCPO[i].Destroy();
				}
				catch (Exception ex)
				{
					ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
				}
				OEJMCBJKCPO[i] = null;
			}
		}
	}
}
