using System;

internal static class DCDDPDHCHOL
{
	private sealed class DJMLGBLCOKG : IDisposable
	{
		private bool LOALNFOHCMF;

		public void Dispose()
		{
			if (!LOALNFOHCMF)
			{
				LOALNFOHCMF = true;
				if (--MEKMLIPJKEF == 0)
				{
					OCMKMMFMIAG?.Invoke();
				}
			}
		}

		public DJMLGBLCOKG()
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
	}

	private static int MEKMLIPJKEF;

	internal static bool JMPMDLNJKKJ => MEKMLIPJKEF > 0;

	internal static event Action OCMKMMFMIAG;

	internal static IDisposable DPKIFEBIKEK()
	{
		MEKMLIPJKEF++;
		return new DJMLGBLCOKG();
	}
}
