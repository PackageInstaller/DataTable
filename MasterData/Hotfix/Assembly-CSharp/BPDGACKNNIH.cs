using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class BPDGACKNNIH : OIDHGFNNGGL
{
	[CompilerGenerated]
	private sealed class MBAJKFJEJJP
	{
		public EGEBICHCFIF config;

		public MBAJKFJEJJP()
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

		internal void GPEDHCFNGOH(int errorCode)
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, config.PEPBEAFNFPJ);
			}
		}
	}

	public float IJILLMPIOLP(EGEBICHCFIF OHOBGIGFMNL)
	{
		return Singleton<PDAFHONNGIH>.Instance.NPLBILNJJGI ? 1 : 0;
	}

	public void PHFHIEMKNMH(EGEBICHCFIF OHOBGIGFMNL, float IMBDBDFDNLH)
	{
		MBAJKFJEJJP CS_0024_003C_003E8__locals2 = new MBAJKFJEJJP();
		CS_0024_003C_003E8__locals2.config = OHOBGIGFMNL;
		ALJIFCFJHPI aLJIFCFJHPI = new ALJIFCFJHPI();
		aLJIFCFJHPI.FJMEDBFNJHF = IMBDBDFDNLH > 0f;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aLJIFCFJHPI, (int errorCode) =>
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, CS_0024_003C_003E8__locals2.config.PEPBEAFNFPJ);
			}
		});
	}

	public BPDGACKNNIH()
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

	public bool BKMHMDGCDIF(EGEBICHCFIF OHOBGIGFMNL)
	{
		return true;
	}
}
