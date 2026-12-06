using UnityEngine;

namespace CommonFrameWork;

public class MonoSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static T HIBKCGELMJI;

	public static T IMEHFOJFKKB => HIBKCGELMJI;

	public MonoSingleton()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Awake()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = this as T;
		}
		else
		{
			Debug.LogError("Repeat XComponentSingleton" + typeof(T));
		}
	}

	public virtual void OnDestroy()
	{
		HIBKCGELMJI = null;
	}
}
