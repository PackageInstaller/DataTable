using System;

public class MKMOBCJMKND
{
	public const string KFKDANNJEJC = "bt_comp";

	public const string MFPPIOJJABF = "bt_exit";

	public const string OEMPLGAOKIM = "tls";

	public const string FEKDAKHIIKK = "lkp";

	public const string BGBKNNDAMID = "alert_score";

	public const string NANMNJOCJPM = "tar_list";

	public const string PGPANBPIGIF = "squad_bb";

	public const string EHDALCJPHND = "squad_lead";

	public const string PLKGOLBMLPF = "squad_member_list";

	public const string JOBFEFJCICO = "rec_tar";

	public const string LJEFFGLPOJF = "rec_tar_omni_time";

	public const string IMNFHNNHCJC = "rec_tar_omni_add_ms";

	public const string HLGKKGOAFIE = "combat_entry_pos";

	public const string PIMGOGOLKLB = "combat_return_pos";

	public static bool PJLPKNLMIEL<T>(DDAGPFOHOGC JMPFMEIHELG, string JJHIEGJDPCP, out T IMBDBDFDNLH)
	{
		IMBDBDFDNLH = default;
		if (JMPFMEIHELG == null || string.IsNullOrEmpty(JJHIEGJDPCP))
		{
			return false;
		}
		if (!JMPFMEIHELG.EJFKOLNJNDA(JJHIEGJDPCP, out var IMBDBDFDNLH2) || IMBDBDFDNLH2 == null)
		{
			return false;
		}
		if (IMBDBDFDNLH2 is T val)
		{
			IMBDBDFDNLH = val;
			return true;
		}
		try
		{
			Type typeFromHandle = typeof(T);
			if (typeFromHandle.IsEnum)
			{
				IMBDBDFDNLH = (T)Enum.ToObject(typeFromHandle, Convert.ToInt64(IMBDBDFDNLH2));
				return true;
			}
			IMBDBDFDNLH = (T)Convert.ChangeType(IMBDBDFDNLH2, typeFromHandle);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public MKMOBCJMKND()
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
