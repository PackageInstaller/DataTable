using System;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf;

public static class POAKOALJNFE
{
	public interface MJPAOOFMGHE
	{
		ulong GHNELLAAEHG();

		ulong CHAJKPNCBBH();
	}

	private class KAPAMEOIOCC : MJPAOOFMGHE
	{
		public ulong CHAJKPNCBBH()
		{
			return DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.NHBKJMMFOEO;
		}

		public KAPAMEOIOCC()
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

		public ulong GHNELLAAEHG()
		{
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0006: Unsupported input type for neg.
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if ((int)/*Error near IL_0004: Stack underflow*/ > 5)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= 0 - /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Unknown opcode: 0xE9*/;
		}
	}

	private static MJPAOOFMGHE FACCBIEDKIJ = new KAPAMEOIOCC();

	public static async Task<(TRes, OOBABDMOAKP)> BODECLBLEPL<TRes, TReq>(TReq DKMPBDOFJNA) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		return await Singleton<OLOPEGPBALI>.Instance.ALFBHIOOCCK<TRes, TReq>(DKMPBDOFJNA);
	}

	public static void DPGJCKDALFH(MJPAOOFMGHE MKEOJELDMHD)
	{
		FACCBIEDKIJ = MKEOJELDMHD ?? new KAPAMEOIOCC();
	}

	public static void HAHKPDIBMAI()
	{
		NJPJFHCHIMP(new LPLGKLCNECD
		{
			IDCDOBMGOKG = FACCBIEDKIJ.GHNELLAAEHG(),
			EEKPIJAHOFK = FACCBIEDKIJ.CHAJKPNCBBH()
		}, (int c) =>
		{
			if (c == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ReLoginSuccess, null, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ReLoginFailed, null, null);
			}
		});
	}

	public static void MAGIOHFNPJF()
	{
		NJPJFHCHIMP(new LPLGKLCNECD
		{
			IDCDOBMGOKG = FACCBIEDKIJ.GHNELLAAEHG(),
			EEKPIJAHOFK = FACCBIEDKIJ.CHAJKPNCBBH()
		}, (int c) =>
		{
			if (c == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.LoginSuc, null, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.LoginFailed, null, null);
			}
		});
	}

	public static void KGENMICNKGG<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> BAGFIFOMEOC) where T : IMessage, new()
	{
		Singleton<OLOPEGPBALI>.Instance.FNLJCPIAHAA(KCLMEGHNBAH, BAGFIFOMEOC);
	}

	public static async Task<BFCJMANMJJF> BODECLBLEPL<T>(T DKMPBDOFJNA) where T : IMessage<T>, DJNHOCIIBMF
	{
		return await Singleton<OLOPEGPBALI>.Instance.ALFBHIOOCCK(DKMPBDOFJNA);
	}

	public static void DHOCOAHDNHP<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> MGBCKFCODLG) where T : IMessage, new()
	{
		Singleton<OLOPEGPBALI>.Instance.KEMKLMMMDIH(KCLMEGHNBAH, MGBCKFCODLG);
	}

	public static ushort NJPJFHCHIMP<T>(T DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		return Singleton<OLOPEGPBALI>.Instance.AAGCOHCJPID(DKMPBDOFJNA, JJKNCOLEFOO);
	}
}
