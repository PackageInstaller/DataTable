internal static class NHKHLLMKMPL
{
	public static bool DHJDJKKPLIN(GMKOGKNBNCK MDBGKGEPCJF, bool CBEPJGGIKFO, bool IKAGEMOMDKO, bool CLDNEJDFNFJ, bool GDIENFKIHDH, bool JAOLADJEBFL)
	{
		if (JAOLADJEBFL | GDIENFKIHDH | IKAGEMOMDKO)
		{
			return false;
		}
		switch (MDBGKGEPCJF)
		{
		case GMKOGKNBNCK.Interact:
			return true;
		case GMKOGKNBNCK.Boss:
			return true;
		case GMKOGKNBNCK.Npc:
			if (CBEPJGGIKFO)
			{
				return !CLDNEJDFNFJ;
			}
			return false;
		default:
			return false;
		}
	}

	public static KHOPJCHOAKM LFJCBJFIGNB(BJGJCOHLBAE JJHIEGJDPCP)
	{
		switch (JJHIEGJDPCP.DKGIBBBELLD)
		{
		case LCMMKKCAJMI.WorldServerObject:
		case LCMMKKCAJMI.WorldLocalObject:
			return KHOPJCHOAKM.WorldObjects;
		case LCMMKKCAJMI.CustomMarker:
			return KHOPJCHOAKM.CustomMarkers;
		case LCMMKKCAJMI.MapEvent:
			return KHOPJCHOAKM.MapEvents;
		default:
			return KHOPJCHOAKM.None;
		}
	}

	public static bool PNOCIDPMIFE(EKBHOIHCBHH IEELGIJIDAL)
	{
		if (!IEELGIJIDAL.ABDKPCKMDAI.AFFJPPPMDLD || IEELGIJIDAL.ABDKPCKMDAI.AFCKCGOPEPP != IEELGIJIDAL.AFCKCGOPEPP || IEELGIJIDAL.AFCKCGOPEPP == GMKOGKNBNCK.Quest)
		{
			return false;
		}
		if (IEELGIJIDAL.AFCKCGOPEPP == GMKOGKNBNCK.Npc)
		{
			if (IEELGIJIDAL.PNJFNFMIEAA != PABGMDOBDPM.Doing)
			{
				return IEELGIJIDAL.PNJFNFMIEAA != PABGMDOBDPM.CanFinish;
			}
			return false;
		}
		return true;
	}
}
