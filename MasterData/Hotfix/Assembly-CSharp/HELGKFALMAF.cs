using CommonFrameWork;
using GF2.Message;

public class HELGKFALMAF
{
	private static bool HHHABHCJLJF;

	private static NBKMIBNNJHL OOPBKOINELO;

	public static void ENGADFKMDHK()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1012u, null);
		OOPBKOINELO?.ENGADFKMDHK();
	}

	public static void HHDHEEPJKHB()
	{
		OOPBKOINELO?.HHDHEEPJKHB();
	}

	public static void FJCKNDEFDKB(string FMBBPDFFBOA, DBCBNIIACHO NCKJEFLCKJB = DBCBNIIACHO.Normal)
	{
		if (NCKJEFLCKJB == DBCBNIIACHO.OutSourceURL)
		{
			ClientTools.OpenURL(FMBBPDFFBOA);
			return;
		}
		if (!HHHABHCJLJF)
		{
			NPDMGKJOMDO();
		}
		OOPBKOINELO?.FJCKNDEFDKB(FMBBPDFFBOA, NCKJEFLCKJB);
		Singleton<MessageSystemEx>.Instance.SendMessage(1011u, null);
	}

	public static void NPDMGKJOMDO()
	{
		if (OOPBKOINELO == null)
		{
			OOPBKOINELO = new BAAJAHGEGEH();
			OOPBKOINELO?.NPDMGKJOMDO();
			HHHABHCJLJF = true;
		}
	}

	public HELGKFALMAF()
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
