using System.Globalization;
using UnityEngine;

internal sealed class FBNIEMPCCLJ : CEMOOMEMLMF
{
	private const string PGFJBIKJMCC = "DarKov.PlayerDetails.Map.MarkerTrack.";

	public static readonly FBNIEMPCCLJ IMEHFOJFKKB = new FBNIEMPCCLJ();

	public bool JHMKOHKHPFB(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		if (OOBKKGPNJOK == 0L || PAPNJOHELJJ == 0)
		{
			return false;
		}
		string key = MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ);
		if (!PlayerPrefs.HasKey(key))
		{
			return false;
		}
		PlayerPrefs.DeleteKey(key);
		PlayerPrefs.Save();
		return true;
	}

	public bool KLFOPOFAHDH(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, out BJGJCOHLBAE JJHIEGJDPCP)
	{
		JJHIEGJDPCP = default;
		if (OOBKKGPNJOK == 0L || PAPNJOHELJJ == 0)
		{
			return false;
		}
		string text = PlayerPrefs.GetString(MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ), string.Empty);
		if (COENBJAJIHK.JJGMGPPKDDG(text, out JJHIEGJDPCP))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(text))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[PlayerDetailsMap] invalid marker track save removed: stage={PAPNJOHELJJ}");
		}
		JHMKOHKHPFB(OOBKKGPNJOK, PAPNJOHELJJ);
		JJHIEGJDPCP = default;
		return false;
	}

	public void EMIPHNEDBMN(ulong OOBKKGPNJOK, uint PAPNJOHELJJ, BJGJCOHLBAE JJHIEGJDPCP)
	{
		if (OOBKKGPNJOK != 0L && PAPNJOHELJJ != 0 && JJHIEGJDPCP.AFFJPPPMDLD)
		{
			PlayerPrefs.SetString(MDMDEEPPIJM(OOBKKGPNJOK, PAPNJOHELJJ), COENBJAJIHK.NDOOMPLEEBK(JJHIEGJDPCP));
			PlayerPrefs.Save();
		}
	}

	internal static string MDMDEEPPIJM(ulong OOBKKGPNJOK, uint PAPNJOHELJJ)
	{
		return "DarKov.PlayerDetails.Map.MarkerTrack." + OOBKKGPNJOK.ToString(CultureInfo.InvariantCulture) + "." + PAPNJOHELJJ.ToString(CultureInfo.InvariantCulture);
	}

	private FBNIEMPCCLJ()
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
