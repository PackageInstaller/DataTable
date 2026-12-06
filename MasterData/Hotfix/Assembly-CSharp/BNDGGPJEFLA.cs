using System;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf;

public static class BNDGGPJEFLA
{
	public interface ENEEFMMHOGM
	{
		ulong GHNELLAAEHG();

		ulong CHAJKPNCBBH();
	}

	private class EAHFIPNEAOD : ENEEFMMHOGM
	{
		public EAHFIPNEAOD()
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
			return DMAIBPDOCDD.MHLBKMBMMJI.CEHFLNFNONE.BDFOCHGIHLA.IDCDOBMGOKG;
		}

		public ulong CHAJKPNCBBH()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Invalid comparison between Unknown and Obj
			if (/*Error near IL_0007: Stack underflow*/ > (/*Error near IL_0002: Stack underflow*/ & 3))
			{
				/*Error: Invalid branch target*/;
			}
			if ((object)/*Error near IL_000a: Stack underflow*/ != ((object[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	private static ENEEFMMHOGM FACCBIEDKIJ = new EAHFIPNEAOD();

	public static void ECOAEOONBOL()
	{
		PJJDODHEOAJ(new LPLGKLCNECD
		{
			IDCDOBMGOKG = FACCBIEDKIJ.GHNELLAAEHG(),
			EEKPIJAHOFK = FACCBIEDKIJ.CHAJKPNCBBH(),
			KECLKMKPPIC = LPLGKLCNECD.FHJCNKJJHAG.KNBFBCOIHCE.Darkov
		}, (int c) =>
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
			if (c == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.LoginSuc, null, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.LoginFailed, null, null);
			}
		});
	}

	public static async Task<(TRes, OOBABDMOAKP)> OGFHOPDKPGI<TRes, TReq>(TReq DKMPBDOFJNA) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		return await Singleton<OLOPEGPBALI>.Instance.FHDDIKPKBJI<TRes, TReq>(DKMPBDOFJNA);
	}

	public static void GGBAEPMBPOH<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> BAGFIFOMEOC) where T : IMessage, new()
	{
		Singleton<OLOPEGPBALI>.Instance.DBOPODNCDBJ(KCLMEGHNBAH, BAGFIFOMEOC);
	}

	public static void DPGJCKDALFH(ENEEFMMHOGM MKEOJELDMHD)
	{
		FACCBIEDKIJ = MKEOJELDMHD ?? new EAHFIPNEAOD();
	}

	public static async Task<BFCJMANMJJF> OGFHOPDKPGI<T>(T DKMPBDOFJNA) where T : IMessage<T>, DJNHOCIIBMF
	{
		return await Singleton<OLOPEGPBALI>.Instance.FHDDIKPKBJI(DKMPBDOFJNA);
	}

	public static ushort PJJDODHEOAJ<T>(T DKMPBDOFJNA, FPMEMJGMAJF JJKNCOLEFOO = null) where T : IMessage<T>, DJNHOCIIBMF
	{
		return Singleton<OLOPEGPBALI>.Instance.KOBCNEKLFNO(DKMPBDOFJNA, JJKNCOLEFOO);
	}

	public static void LAJFHCIHOJL<T>(AFKDMDMGOAJ KCLMEGHNBAH, Action<T> MGBCKFCODLG) where T : IMessage, new()
	{
		Singleton<OLOPEGPBALI>.Instance.DEFAPKIAIML(KCLMEGHNBAH, MGBCKFCODLG);
	}

	public static void LIPCLEGOHKB()
	{
		PJJDODHEOAJ(new LPLGKLCNECD
		{
			IDCDOBMGOKG = FACCBIEDKIJ.GHNELLAAEHG(),
			EEKPIJAHOFK = FACCBIEDKIJ.CHAJKPNCBBH(),
			KECLKMKPPIC = LPLGKLCNECD.FHJCNKJJHAG.KNBFBCOIHCE.Darkov
		}, (int c) =>
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Network);
			if (c == -1000001)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ReLoginSuccess, null, null);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(NMGEPGLEION.ReLoginFailed, c, null);
			}
		});
	}
}
