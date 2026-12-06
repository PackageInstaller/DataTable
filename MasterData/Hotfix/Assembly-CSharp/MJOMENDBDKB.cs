using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;

public class MJOMENDBDKB : FFKENNGPGKI
{
	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void MHEEICBDOEE()
	{
	}

	private static void MMIJGLMMOFD()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.InputMgr?.DPNAMPEBAKL?.AHCPHMNBJIM(PDDDDAPJKJM.LobbyTutorialBlock);
	}

	protected override void HPEMFOAJBLD()
	{
		bool flag = JPOCADNPBHI.AEFGIBDDDPM[0] != 0;
		LoggerHelper.Info($"[LobbyTutorial][Action] BlockCommanderInput isBlock={flag}, page={JPOCADNPBHI.IHCHOJFOAAJ}");
		if (flag)
		{
			KHLNNDIIKFC kHLNNDIIKFC = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr?.DPNAMPEBAKL;
			if (kHLNNDIIKFC != null)
			{
				kHLNNDIIKFC.JGMHBDFODND(PDDDDAPJKJM.LobbyTutorialBlock, EBALAKAHFCL.All);
				FGCLOMIKALL?.AHGCMILAJGO((int)PGCPEMEDFHF, MMIJGLMMOFD);
				Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyMainPanelBlockClick, 1u, null);
			}
		}
		else
		{
			MMIJGLMMOFD();
			FGCLOMIKALL?.DEHLEELAIHP((int)PGCPEMEDFHF);
		}
		PEFMBBAICOH(PLDNADKNAIA: true);
	}

	protected override void FAGHHFMMNLH()
	{
	}

	public override void OFCHJEBIIKP()
	{
		MMIJGLMMOFD();
		FGCLOMIKALL?.DEHLEELAIHP((int)PGCPEMEDFHF);
	}
}
