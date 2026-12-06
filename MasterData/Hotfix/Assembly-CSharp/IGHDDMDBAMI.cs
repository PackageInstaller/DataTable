using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class IGHDDMDBAMI
{
	[CompilerGenerated]
	private sealed class FFMHDNPJGLM
	{
		public ulong uid;

		public uint id;

		public uint gunFormationId;

		internal void PHEHAKNFNAO(int ret)
		{
			CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(uid, id, gunFormationId);
			if (cEAEFDODDFO != null)
			{
				EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
				eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO, uid != Singleton<AccountNetCmdHandler>.Instance.GetUID());
				Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(eOICOPLMKAL);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
			}
		}

		public FFMHDNPJGLM()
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

	public static JKJMBBELLHG BBJIAFDMCAF;

	public static JKJMBBELLHG OFFDEEJPOFD;

	public static void ABHOEMAOEBL(ulong FJLPDJOIEAI, uint IHCHOJFOAAJ, int IHGGHEGNJIJ, uint MMCPMPPMPFD)
	{
		FFMHDNPJGLM CS_0024_003C_003E8__locals8 = new FFMHDNPJGLM();
		CS_0024_003C_003E8__locals8.uid = FJLPDJOIEAI;
		CS_0024_003C_003E8__locals8.id = IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals8.gunFormationId = MMCPMPPMPFD;
		Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(CS_0024_003C_003E8__locals8.uid, IHGGHEGNJIJ, (int ret) =>
		{
			CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals8.uid, CS_0024_003C_003E8__locals8.id, CS_0024_003C_003E8__locals8.gunFormationId);
			if (cEAEFDODDFO != null)
			{
				EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
				eOICOPLMKAL.PKBKGFGNFBL(cEAEFDODDFO, CS_0024_003C_003E8__locals8.uid != Singleton<AccountNetCmdHandler>.Instance.GetUID());
				Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(eOICOPLMKAL);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
			}
		});
	}

	public IGHDDMDBAMI()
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
