using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

internal sealed class IKJEANOHODD : JBHKPCPGEEO
{
	private sealed class HBOCLDPCFKF : IDisposable
	{
		private AJKNCHEJGEA DAJCDMAMFBD;

		public HBOCLDPCFKF(AJKNCHEJGEA IGGJIGCDGHA)
		{
			DAJCDMAMFBD = IGGJIGCDGHA;
		}

		public void Dispose()
		{
			DAJCDMAMFBD?.CMDIPCEEPHO();
			DAJCDMAMFBD = null;
		}
	}

	[CompilerGenerated]
	private sealed class FEBLIJFMFHG
	{
		public Action callback;

		internal void NGLNKIOEMCK(object _)
		{
			callback?.Invoke();
		}

		public FEBLIJFMFHG()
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

	public IKJEANOHODD()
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

	public IDisposable POPPCEFMANC(float GADOOMLKCJC, Action JJKNCOLEFOO)
	{
		FEBLIJFMFHG CS_0024_003C_003E8__locals2 = new FEBLIJFMFHG();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		return new HBOCLDPCFKF(Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(GADOOMLKCJC, (object _) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		}));
	}
}
