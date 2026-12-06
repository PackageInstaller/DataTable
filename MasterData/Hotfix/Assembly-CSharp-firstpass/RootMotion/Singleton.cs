using UnityEngine;

namespace RootMotion;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
	private static T JDDLCHJDABB;

	public static T BJNGHCLFJAL => JDDLCHJDABB;

	protected virtual void Awake()
	{
		if (JDDLCHJDABB != null)
		{
			Debug.LogError(name + "error: already initialized", this);
		}
		JDDLCHJDABB = (T)this;
	}
}
