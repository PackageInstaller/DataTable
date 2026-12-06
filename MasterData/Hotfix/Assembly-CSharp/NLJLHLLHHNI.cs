using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class NLJLHLLHHNI : IGDGJNOHABC
{
	public PNDKIMMLKGH GFPMIPKCCDN
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public bool CANKHMGGNKG(NJJIFINPNME ENJDHOKAKCC)
	{
		if (ENJDHOKAKCC.JCMDCMCCMAA != POCDCOEICMC.PlayerSide)
		{
			return false;
		}
		if (Singleton<EJNANJKMKOA>.Instance.CHDPHAJMCPC() < EFBEMALADAI.KOODHJPEOHI())
		{
			return false;
		}
		bool result = false;
		List<NJJIFINPNME> list = Singleton<EJNANJKMKOA>.Instance.ODBOLPHDKGD();
		for (int i = 0; i < list.Count; i++)
		{
			NJJIFINPNME nJJIFINPNME = list.get_Item(i);
			if (nJJIFINPNME.JCMDCMCCMAA == POCDCOEICMC.PlayerSide && nJJIFINPNME.DBDHBLGKOII == null && nJJIFINPNME.MDCLOOEMMDH == null)
			{
				OPMNBKMCBHA oPMNBKMCBHA = nJJIFINPNME.PBHFMDPNICM<OPMNBKMCBHA>();
				if (oPMNBKMCBHA != null && oPMNBKMCBHA.FHDDGKIGIJL(PNDKIMMLKGH.Teleport))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public NLJLHLLHHNI()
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

	public void EJJKBMDMLEO(uint ENCPFIOCOPG, NJJIFINPNME ENJDHOKAKCC)
	{
		OMKPKPMNJOC content = new OMKPKPMNJOC
		{
			CHMPLFFAEPM = ENCPFIOCOPG
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
	}
}
