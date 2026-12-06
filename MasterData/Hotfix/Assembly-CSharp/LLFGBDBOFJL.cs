using System;
using System.Collections.Generic;
using UnityEngine;

public class LLFGBDBOFJL
{
	public static LLFGBDBOFJL IMEHFOJFKKB;

	private Dictionary<string, Delegate> JPNKHDOIHPA = new Dictionary<string, Delegate>();

	public void LPGHBBNLIFA()
	{
		IMEHFOJFKKB = this;
	}

	public void FKBEHNIDJED()
	{
		NIJCKENBIHJ();
	}

	public void MODICEEOPPK<T>(string DINDLIEBJGP, Action<T> FGNENDIPBHM)
	{
		if (JPNKHDOIHPA.TryGetValue(DINDLIEBJGP, out var value))
		{
			Delegate obj = Delegate.Remove(value, FGNENDIPBHM);
			if ((object)obj == null)
			{
				JPNKHDOIHPA.Remove(DINDLIEBJGP);
			}
			else
			{
				JPNKHDOIHPA.set_Item(DINDLIEBJGP, obj);
			}
		}
	}

	public void BKLNOBHICGJ<T>(string DINDLIEBJGP, Action<T> FGNENDIPBHM)
	{
		if (JPNKHDOIHPA.TryGetValue(DINDLIEBJGP, out var value))
		{
			if (!(value is Action<T>))
			{
				throw new InvalidOperationException("事件 '" + DINDLIEBJGP + "' 已存在且参数类型不同！" + $"现有类型：{value.GetType().GenericTypeArguments[0]}，尝试添加：{typeof(T)}");
			}
			JPNKHDOIHPA.set_Item(DINDLIEBJGP, Delegate.Combine(value, FGNENDIPBHM));
		}
		else
		{
			JPNKHDOIHPA.set_Item(DINDLIEBJGP, (Delegate)FGNENDIPBHM);
		}
	}

	public void NIJCKENBIHJ()
	{
		JPNKHDOIHPA.Clear();
	}

	public void KPOBJBNKLJP<T>(string DINDLIEBJGP, T CHLOOJCBMLD)
	{
		if (JPNKHDOIHPA.TryGetValue(DINDLIEBJGP, out var value))
		{
			if (value is Action<T> action)
			{
				action?.Invoke(CHLOOJCBMLD);
			}
			else
			{
				Debug.LogWarning("事件 '" + DINDLIEBJGP + "' 的类型不匹配！" + $"实际存储类型：{value.GetType().GenericTypeArguments[0]}，触发类型：{typeof(T)}");
			}
		}
	}

	public void IGPLKOAMICI(string DINDLIEBJGP)
	{
		JPNKHDOIHPA.Remove(DINDLIEBJGP);
	}
}
