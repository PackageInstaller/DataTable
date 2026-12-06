using System;
using System.Buffers;
using UnityEngine;

public class FBKDIGGMDFP
{
	public struct GBAPCDCLAOH<T>(int MCDAKDBJJPP) : IDisposable
	{
		private readonly T[] NAIOFBIHNHJ = ArrayPool<T>.Shared.Rent(MCDAKDBJJPP);

		public T[] DNKINNAGKKE => NAIOFBIHNHJ;

		public void Dispose()
		{
			ArrayPool<T>.Shared.Return(DNKINNAGKKE);
		}
	}

	public FBKDIGGMDFP()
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

	public static GBAPCDCLAOH<T> DJAIDPDLEAI<T>(int MCDAKDBJJPP)
	{
		return new GBAPCDCLAOH<T>(MCDAKDBJJPP);
	}

	private static void KOPEFMIMJMK()
	{
		int num = 1000;
		GBAPCDCLAOH<Vector3> gBAPCDCLAOH = DJAIDPDLEAI<Vector3>(num);
		for (int i = 0; i < num; i++)
		{
			gBAPCDCLAOH.DNKINNAGKKE[i] = Vector3.zero;
		}
		gBAPCDCLAOH.Dispose();
		using GBAPCDCLAOH<byte> gBAPCDCLAOH2 = DJAIDPDLEAI<byte>(num);
		for (int j = 0; j < num; j++)
		{
			gBAPCDCLAOH2.DNKINNAGKKE[j] = (byte)(j % 256);
		}
	}
}
