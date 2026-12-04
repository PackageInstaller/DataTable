#define LOG_WARNING
using System.Diagnostics;
using CSnap.Core;
using UnityEngine;

namespace Main.Client;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
	private static T mInstance;

	private bool _applicationIsQuitting;

	public static T Instance
	{
		get
		{
			if (mInstance == null)
			{
				mInstance = Object.FindObjectOfType(typeof(T)) as T;
				if (mInstance == null)
				{
					GameObject gameObject = new GameObject(typeof(T).Name);
					mInstance = gameObject.AddComponent<T>();
					GameObject gameObject2 = GameObject.Find("Boot");
					if (gameObject2 == null)
					{
						gameObject2 = new GameObject("Boot");
						gameObject2.transform.position = new Vector3(10000f, 0f, 0f);
						Object.DontDestroyOnLoad(gameObject2);
					}
					if (gameObject2 != null)
					{
						gameObject.transform.parent = gameObject2.transform;
						gameObject.transform.localPosition = Vector3.zero;
					}
				}
			}
			if (mInstance._applicationIsQuitting)
			{
				return null;
			}
			return mInstance;
		}
	}

	public static bool HasInstance()
	{
		return mInstance != null;
	}

	private void Awake()
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		if (mInstance == null)
		{
			mInstance = this as T;
		}
		Object.DontDestroyOnLoad(gameObject);
		Init();
		stopwatch.Stop();
		Log.Warning("{0} Awake used {1}", GetType().ToString(), stopwatch.Elapsed.TotalSeconds.ToString());
	}

	public void Startup()
	{
	}

	protected virtual void Init()
	{
	}

	public void Destroy()
	{
		Dispose();
		mInstance = null;
		Object.Destroy(gameObject);
	}

	protected abstract void Dispose();

	public virtual void OnDestroy()
	{
		_applicationIsQuitting = true;
	}
}
