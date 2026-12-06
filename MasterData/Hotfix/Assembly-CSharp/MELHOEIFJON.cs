using CommonFrameWork;
using LogEngine;

public class MELHOEIFJON : FFKENNGPGKI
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

	protected override void FAGHHFMMNLH()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		bool flag = JPOCADNPBHI.AEFGIBDDDPM[0] != 0;
		LoggerHelper.Info($"[LobbyTutorial] BlockLobbyLevelUp: isBlock={flag}");
		Singleton<KCCEOAPFOEH>.Instance.ODHACJOKFLL(flag);
		if (flag)
		{
			FGCLOMIKALL.AHGCMILAJGO((int)PGCPEMEDFHF, NFIICGIABKD);
		}
		else
		{
			FGCLOMIKALL?.DEHLEELAIHP((int)PGCPEMEDFHF);
		}
		PEFMBBAICOH(PLDNADKNAIA: true);
	}

	public override void OFCHJEBIIKP()
	{
	}

	private static void NFIICGIABKD()
	{
		Singleton<KCCEOAPFOEH>.Instance.ODHACJOKFLL(GNPEIJIEMJM: false);
	}
}
