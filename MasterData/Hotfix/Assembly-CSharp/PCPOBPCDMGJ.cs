using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class PCPOBPCDMGJ
{
	private static uint LPFEOIJPJND;

	private readonly Dictionary<string, List<MHBCEFDFAKJ>> DAENBCOBOPO = new Dictionary<string, List<MHBCEFDFAKJ>>();

	public T KIOMHMGBHLJ<T>(string PMJNOBKECCA) where T : MHBCEFDFAKJ, new()
	{
		T val = null;
		if (DAENBCOBOPO.TryGetValue(PMJNOBKECCA, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value.get_Item(num) is T val2)
				{
					value.RemoveAt(value.Count - 1);
					val = val2;
					break;
				}
			}
		}
		if (val == null)
		{
			val = new T();
		}
		val.LPGHBBNLIFA(LPFEOIJPJND++, PMJNOBKECCA);
		return val;
	}

	public void LPGHBBNLIFA()
	{
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<string, List<MHBCEFDFAKJ>> item in DAENBCOBOPO)
		{
			List<MHBCEFDFAKJ> value = item.Value;
			if (value == null)
			{
				continue;
			}
			foreach (MHBCEFDFAKJ item2 in value)
			{
				item2.BGEOHDGJPOC();
			}
			value.Clear();
		}
		DAENBCOBOPO.Clear();
	}

	public void HBFLEFJPIAD<T>(List<string> DCCLKIAKKLG, Action JOIDHFJIKJP = null) where T : MHBCEFDFAKJ, new()
	{
		if (DCCLKIAKKLG == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("PoolEffect Preload Error");
			return;
		}
		List<MHBCEFDFAKJ> list = new List<MHBCEFDFAKJ>();
		Dictionary<MHBCEFDFAKJ, List<MHBCEFDFAKJ>> dictionary = new Dictionary<MHBCEFDFAKJ, List<MHBCEFDFAKJ>>();
		foreach (string item in DCCLKIAKKLG)
		{
			bool flag = false;
			if (DAENBCOBOPO.TryGetValue(item, out var value))
			{
				for (int num = value.Count - 1; num >= 0; num--)
				{
					if (value.get_Item(num) is T val && !val.MPFNGOKDOIA())
					{
						value.RemoveAt(num);
						dictionary.Add(val, value);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				T val2 = new T
				{
					FKDGELDHGHP = item
				};
				list.Add(val2);
				Singleton<JIHMNDGPNMF>.Instance.GOLBIFBBINH(item, FAKIKBLEAFA, new object[3] { val2, list, JOIDHFJIKJP });
			}
		}
		foreach (KeyValuePair<MHBCEFDFAKJ, List<MHBCEFDFAKJ>> item2 in dictionary)
		{
			item2.Value.Add(item2.Key);
		}
		if (list.Count == 0)
		{
			JOIDHFJIKJP?.Invoke();
		}
	}

	private void FAKIKBLEAFA(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		object[] array = (object[])LCHDHKPOFMB;
		MHBCEFDFAKJ mHBCEFDFAKJ = (MHBCEFDFAKJ)array[0];
		List<MHBCEFDFAKJ> list = (List<MHBCEFDFAKJ>)array[1];
		Action action = (Action)array[2];
		GameObject gameObject = (GameObject)BPNAMLNEDMJ;
		if (gameObject == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("PoolEffect PreloadCallback Error: " + LJOKKHADJFE);
		}
		mHBCEFDFAKJ.MPAHDBDCAMC(gameObject);
		mHBCEFDFAKJ.PBOBPOPLJPO();
		mHBCEFDFAKJ.FJOPLHGEGCC();
		gameObject.transform.SetParent(Singleton<INILNBIPACN>.Instance.MEDCNDBNIPD);
		NALMLFBHNBK(mHBCEFDFAKJ);
		list.Remove(mHBCEFDFAKJ);
		if (list.Count == 0)
		{
			action?.Invoke();
		}
	}

	public void NALMLFBHNBK(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		if (!OEHBJHOIKDN.MPFNGOKDOIA())
		{
			if (!DAENBCOBOPO.TryGetValue(OEHBJHOIKDN.FKDGELDHGHP, out var value))
			{
				value = new List<MHBCEFDFAKJ>();
				DAENBCOBOPO.Add(OEHBJHOIKDN.FKDGELDHGHP, value);
			}
			if (!value.Contains(OEHBJHOIKDN))
			{
				value.Add(OEHBJHOIKDN);
			}
			else
			{
				Debug.LogError("PoolEffect Recycle Error");
			}
		}
	}
}
