using System;
using System.Collections.Generic;
using UnityEngine;

public class DEOIBHBBLMJ : KEACCMCJOOH
{
	private readonly Dictionary<string, object> ELPCHDDGFPI = new Dictionary<string, object>();

	public void FBPJAHNEDMG()
	{
		foreach (KeyValuePair<string, object> item in ELPCHDDGFPI)
		{
			if (item.Value is KEACCMCJOOH gPOBGIEPJFC)
			{
				gPOBGIEPJFC.MGBABOEPEIH();
			}
		}
		ELPCHDDGFPI.Clear();
	}

	public bool AEACLBMCOGB()
	{
		return true;
	}

	public void JHAGODECEDK<T>(string JJHIEGJDPCP, T IMBDBDFDNLH) where T : class
	{
		if (ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value) && value is KEACCMCJOOH gPOBGIEPJFC)
		{
			gPOBGIEPJFC.MGBABOEPEIH();
		}
		ELPCHDDGFPI.set_Item(JJHIEGJDPCP, (object)IMBDBDFDNLH);
	}

	public T PJJMNKGBKFB<T>(string JJHIEGJDPCP) where T : struct
	{
		if (!ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			throw new Exception("btenv not found key: " + JJHIEGJDPCP + " " + typeof(T).FullName);
		}
		try
		{
			return ((global::MHIBLNPJMLL<T>)value).DNKINNAGKKE;
		}
		catch (InvalidCastException innerException)
		{
			throw new Exception($"不能把{value.GetType()}转换为{typeof(T)}", innerException);
		}
	}

	public T FFIDBACBGBP<T>(string JJHIEGJDPCP) where T : class
	{
		if (!ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			Debug.LogWarning("btenv not found key: " + JJHIEGJDPCP + " " + typeof(T).FullName);
			return null;
		}
		try
		{
			return value as T;
		}
		catch (InvalidCastException innerException)
		{
			throw new Exception($"不能把{value.GetType()}转换为{typeof(T)}", innerException);
		}
	}

	public bool FECPDCGHPEG(string JJHIEGJDPCP)
	{
		return ELPCHDDGFPI.ContainsKey(JJHIEGJDPCP);
	}

	public bool KHDNOAGFLFD(string JJHIEGJDPCP)
	{
		return ELPCHDDGFPI.Remove(JJHIEGJDPCP);
	}

	public void GADGCNEMIBJ<T>(string JJHIEGJDPCP, T IMBDBDFDNLH) where T : struct
	{
		if (ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value))
		{
			(value as global::ABHMPFBCHCG<T>).HEFNMPNECFI(IMBDBDFDNLH);
			return;
		}
		global::ABHMPFBCHCG<T> value2 = global::ABHMPFBCHCG<T>.CPHAJOBJLKL(IMBDBDFDNLH);
		ELPCHDDGFPI.set_Item(JJHIEGJDPCP, (object)value2);
	}

	public void JNENBJJEHDC(string JJHIEGJDPCP)
	{
		if (ELPCHDDGFPI.TryGetValue(JJHIEGJDPCP, out var value) && value is KEACCMCJOOH gPOBGIEPJFC)
		{
			gPOBGIEPJFC.MGBABOEPEIH();
		}
		ELPCHDDGFPI.set_Item(JJHIEGJDPCP, (object)null);
	}

	public void NIJCKENBIHJ()
	{
		ELPCHDDGFPI.Clear();
	}
}
