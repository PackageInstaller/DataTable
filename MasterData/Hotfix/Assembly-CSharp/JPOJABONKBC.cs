using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using LogEngine;

public class JPOJABONKBC : FFKENNGPGKI
{
	[CompilerGenerated]
	private sealed class ELCKJOFDGAJ
	{
		public FOEPPLDEJJE tutorialSceneData;

		public JPOJABONKBC _003C_003E4__this;

		internal void FHNEBGJLKHM()
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(tutorialSceneData.HBLLANIANHO)?.PBGFKLPHAOP(!tutorialSceneData.LKHEGHDHKDB);
			_003C_003E4__this.PEFMBBAICOH(PLDNADKNAIA: true);
		}

		public ELCKJOFDGAJ()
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

	protected override void MHEEICBDOEE()
	{
	}

	protected override void FAGHHFMMNLH()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		ELCKJOFDGAJ CS_0024_003C_003E8__locals12 = new ELCKJOFDGAJ();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.tutorialSceneData = LKPKEOCIFAI.HNPKLNCIAIA.GetDataById(JPOCADNPBHI.AEFGIBDDDPM[0]);
		if (CS_0024_003C_003E8__locals12.tutorialSceneData == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] SceneAction: 找不到 SceneData id={JPOCADNPBHI.AEFGIBDDDPM[0]}");
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		LoggerHelper.Info($"[LobbyTutorial] SceneAction: objectId={CS_0024_003C_003E8__locals12.tutorialSceneData.HBLLANIANHO}, isHidden={CS_0024_003C_003E8__locals12.tutorialSceneData.LKHEGHDHKDB}");
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH != CS_0024_003C_003E8__locals12.tutorialSceneData.HBLLANIANHO / 100)
		{
			uint cPODAAABELI = CS_0024_003C_003E8__locals12.tutorialSceneData.HBLLANIANHO / 100;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.PLAKOPLDFLN(cPODAAABELI, () =>
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(CS_0024_003C_003E8__locals12.tutorialSceneData.HBLLANIANHO)?.PBGFKLPHAOP(!CS_0024_003C_003E8__locals12.tutorialSceneData.LKHEGHDHKDB);
				CS_0024_003C_003E8__locals12._003C_003E4__this.PEFMBBAICOH(PLDNADKNAIA: true);
			});
		}
		else
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(CS_0024_003C_003E8__locals12.tutorialSceneData.HBLLANIANHO)?.PBGFKLPHAOP(!CS_0024_003C_003E8__locals12.tutorialSceneData.LKHEGHDHKDB);
			PEFMBBAICOH(PLDNADKNAIA: true);
		}
	}
}
