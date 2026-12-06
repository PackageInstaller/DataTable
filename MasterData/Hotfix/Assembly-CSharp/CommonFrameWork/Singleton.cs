using System;
using UnityEngine;

namespace CommonFrameWork;

public abstract class Singleton<T> where T : class, new()
{
	protected static T MJOMJIHFBFF;

	public static T Instance
	{
		get
		{
			if (MJOMJIHFBFF == null)
			{
				MJOMJIHFBFF = new T();
			}
			return MJOMJIHFBFF;
		}
	}

	protected Singleton()
	{
		if (MJOMJIHFBFF != null)
		{
			throw new Exception("This " + typeof(T).ToString() + " Singleton Instance is not null !!!");
		}
		AJDJGIBPJBJ();
	}

	protected virtual void PPDFDNHBAIB()
	{
	}

	protected virtual void AJDJGIBPJBJ()
	{
	}

	public void HHDHEEPJKHB()
	{
		PPDFDNHBAIB();
		MJOMJIHFBFF = null;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ResetStatics()
	{
		MJOMJIHFBFF = null;
	}
}
