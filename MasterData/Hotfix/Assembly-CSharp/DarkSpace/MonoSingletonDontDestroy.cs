using UnityEngine;

namespace DarkSpace;

public class MonoSingletonDontDestroy<T> : MonoBehaviour where T : MonoSingletonDontDestroy<T>
{
	private static T HIBKCGELMJI;

	public static T IMEHFOJFKKB => HIBKCGELMJI;

	public MonoSingletonDontDestroy()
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

	public static void GCCMABMJBBD()
	{
		if (null != HIBKCGELMJI)
		{
			HIBKCGELMJI.BGEOHDGJPOC();
			Object.DestroyImmediate(HIBKCGELMJI.gameObject);
		}
		else
		{
			Debug.LogError("Repeat DestroyInstancce MonoSingletonDontDestroy" + typeof(T));
		}
	}

	protected virtual void CPHAJOBJLKL(params object[] PFCBMENNLMF)
	{
	}

	protected virtual void BGEOHDGJPOC()
	{
	}

	public static void DEHOBEDIHMI(params object[] PFCBMENNLMF)
	{
		if (null == HIBKCGELMJI)
		{
			HIBKCGELMJI = Object.FindObjectOfType<T>();
			if (null == HIBKCGELMJI)
			{
				HIBKCGELMJI = new GameObject($"MonoSingleton:{typeof(T).ToString()}").AddComponent<T>();
			}
			Object.DontDestroyOnLoad(HIBKCGELMJI);
			HIBKCGELMJI.CPHAJOBJLKL(PFCBMENNLMF);
		}
		else
		{
			Debug.LogError("Repeat CreateInstance MonoSingletonDontDestroy" + typeof(T));
		}
	}
}
