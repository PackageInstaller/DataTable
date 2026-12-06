using System.Runtime.CompilerServices;

internal sealed class MPPNLDGLEPP : GBDDIGDGDGI
{
	[CompilerGenerated]
	private sealed class LOABHKIIDMP
	{
		public bool callbackInvoked;

		public FPMEMJGMAJF callback;

		public LOABHKIIDMP()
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

		internal void LICMLNPAHJL(int errorCode)
		{
			if (!callbackInvoked)
			{
				callbackInvoked = true;
				callback(errorCode);
			}
		}
	}

	public bool KEOEILEBBKO(PNENLNAKJDJ FJOHFBDLKDH, FPMEMJGMAJF JJKNCOLEFOO)
	{
		LOABHKIIDMP CS_0024_003C_003E8__locals6 = new LOABHKIIDMP();
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		if (CS_0024_003C_003E8__locals6.callback == null)
		{
			return IFDFPIGHBAG.LBNEBCGOFEG<CLGJLNEABNN>()?.FEFCMDCNIAL(FJOHFBDLKDH.NIBPOOJFOBN, (uint)FJOHFBDLKDH.APDEAGJFCDI).KACFPBGMEPG() ?? false;
		}
		CS_0024_003C_003E8__locals6.callbackInvoked = false;
		FPMEMJGMAJF fPMEMJGMAJF = (int errorCode) =>
		{
			if (!CS_0024_003C_003E8__locals6.callbackInvoked)
			{
				CS_0024_003C_003E8__locals6.callbackInvoked = true;
				CS_0024_003C_003E8__locals6.callback(errorCode);
			}
		};
		CLGJLNEABNN cLGJLNEABNN = IFDFPIGHBAG.LBNEBCGOFEG<CLGJLNEABNN>();
		if (cLGJLNEABNN == null || !cLGJLNEABNN.FEFCMDCNIAL(FJOHFBDLKDH.NIBPOOJFOBN, (uint)FJOHFBDLKDH.APDEAGJFCDI, fPMEMJGMAJF).KACFPBGMEPG())
		{
			fPMEMJGMAJF(-1);
			return false;
		}
		return true;
	}

	public MPPNLDGLEPP()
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
