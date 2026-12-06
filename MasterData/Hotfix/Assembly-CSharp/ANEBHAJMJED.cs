using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class ANEBHAJMJED : IGDGJNOHABC
{
	[CompilerGenerated]
	private sealed class MKINBNCEOLK
	{
		public uint playerUid;

		internal void PLINNEPLFCL(LLLAEFENGBB panel)
		{
			panel.HAEEMGGJGNI(playerUid);
		}

		public MKINBNCEOLK()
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

	public PNDKIMMLKGH GFPMIPKCCDN => PNDKIMMLKGH.RangeTransport;

	public bool CANKHMGGNKG(NJJIFINPNME ENJDHOKAKCC)
	{
		if (ENJDHOKAKCC.JCMDCMCCMAA != POCDCOEICMC.PlayerSide)
		{
			return false;
		}
		IFGHCNNJGAJ iFGHCNNJGAJ = ENJDHOKAKCC.PBHFMDPNICM<IFGHCNNJGAJ>();
		for (int i = 0; i < iFGHCNNJGAJ.EGFOMHMALOC.Count; i++)
		{
			NJJIFINPNME nJJIFINPNME = Singleton<EJNANJKMKOA>.Instance.FKPBLJHONKL(iFGHCNNJGAJ.EGFOMHMALOC.get_Item(i));
			if (nJJIFINPNME.DBDHBLGKOII == null && nJJIFINPNME.MDCLOOEMMDH == null)
			{
				return true;
			}
		}
		return false;
	}

	public void EJJKBMDMLEO(uint ENCPFIOCOPG, NJJIFINPNME ENJDHOKAKCC)
	{
		MKINBNCEOLK CS_0024_003C_003E8__locals2 = new MKINBNCEOLK();
		CS_0024_003C_003E8__locals2.playerUid = ENCPFIOCOPG;
		PLCJACLMOMK content = new PLCJACLMOMK
		{
			EPEJJECNEBJ = (LLLAEFENGBB panel) =>
			{
				panel.HAEEMGGJGNI(CS_0024_003C_003E8__locals2.playerUid);
			}
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
	}

	public ANEBHAJMJED()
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
