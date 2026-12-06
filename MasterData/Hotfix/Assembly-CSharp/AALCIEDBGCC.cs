using UnityEngine;

public class AALCIEDBGCC<T> where T : global::AALCIEDBGCC<T>, new()
{
	private static T HIBKCGELMJI;

	public static T IMEHFOJFKKB => HIBKCGELMJI;

	protected virtual void CPHAJOBJLKL(params object[] PFCBMENNLMF)
	{
	}

	public static void DEHOBEDIHMI(params object[] PFCBMENNLMF)
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = new T();
			HIBKCGELMJI.CPHAJOBJLKL(PFCBMENNLMF);
		}
		else
		{
			Debug.LogError("Repeat CreateInstance MonoSingletonDontDestroy" + typeof(T));
		}
	}

	protected virtual void BGEOHDGJPOC()
	{
	}

	protected AALCIEDBGCC()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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
		if (HIBKCGELMJI != null)
		{
			HIBKCGELMJI.BGEOHDGJPOC();
			HIBKCGELMJI = null;
		}
		else
		{
			Debug.LogError("Repeat DestroyInstancce MonoSingletonDontDestroy" + typeof(T));
		}
	}
}
