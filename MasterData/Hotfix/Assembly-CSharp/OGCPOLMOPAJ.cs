using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class OGCPOLMOPAJ : FFKENNGPGKI
{
	public override LGAFFKLLECD PGCPEMEDFHF
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override void OFCHJEBIIKP()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		LoggerHelper.Info($"[LobbyTutorial] CommanderMessage: msgId={JPOCADNPBHI.AEFGIBDDDPM[0]}");
		Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.OnLobbyTutorialShowCommanderTalk, JPOCADNPBHI.AEFGIBDDDPM[0], JPOCADNPBHI.AEFGIBDDDPM);
		PEFMBBAICOH(PLDNADKNAIA: true);
	}

	protected override void FAGHHFMMNLH()
	{
	}

	protected override void MHEEICBDOEE()
	{
	}
}
