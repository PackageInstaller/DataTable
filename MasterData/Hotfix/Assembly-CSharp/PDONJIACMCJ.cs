using System.Collections.Generic;

internal static class PDONJIACMCJ<T>
{
	private static readonly Stack<Stack<T>> BIDAOKJLHHC = new Stack<Stack<T>>(16);

	public static Stack<T> GMBACJEEACH()
	{
		lock (BIDAOKJLHHC)
		{
			if (BIDAOKJLHHC.Count > 0)
			{
				return BIDAOKJLHHC.Pop();
			}
		}
		return new Stack<T>(256);
	}

	public static void GCOIBHGFMOC(Stack<T> ILNNHDBMNMF)
	{
		ILNNHDBMNMF.Clear();
		lock (BIDAOKJLHHC)
		{
			BIDAOKJLHHC.Push(ILNNHDBMNMF);
		}
	}
}
