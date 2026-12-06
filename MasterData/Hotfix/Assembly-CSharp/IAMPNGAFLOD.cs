using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;

public class IAMPNGAFLOD : FFKENNGPGKI
{
	[CompilerGenerated]
	private sealed class JHEOEMKABMF
	{
		public IAMPNGAFLOD _003C_003E4__this;

		public NAGCNFOLHHM commanderData;

		internal void FHNEBGJLKHM()
		{
			LoggerHelper.Info($"[LobbyTutorial] CommanderAction 移动完成, pageId={_003C_003E4__this.JPOCADNPBHI.IHCHOJFOAAJ}");
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BPILAHNIGPC(NMBFAHLNFFF: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(41501u, commanderData.IEFEGJGGKMH);
			_003C_003E4__this.PEFMBBAICOH(PLDNADKNAIA: true);
		}

		public JHEOEMKABMF()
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
			/*Error: Invalid branch target*/;
		}
	}

	public override void OFCHJEBIIKP()
	{
	}

	protected override void HPEMFOAJBLD()
	{
		JHEOEMKABMF CS_0024_003C_003E8__locals11 = new JHEOEMKABMF();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.commanderData = LKPKEOCIFAI.JGLOGOIFIOC.GetDataById(JPOCADNPBHI.AEFGIBDDDPM[0]);
		if (CS_0024_003C_003E8__locals11.commanderData == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] CommanderAction: 找不到 CommanderData id={JPOCADNPBHI.AEFGIBDDDPM[0]}");
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		LoggerHelper.Info($"[LobbyTutorial] CommanderAction: spotId={CS_0024_003C_003E8__locals11.commanderData.IEFEGJGGKMH}, roomId={CS_0024_003C_003E8__locals11.commanderData.IDCDOBMGOKG}");
		uint num = CS_0024_003C_003E8__locals11.commanderData.IDCDOBMGOKG;
		if (num == 0)
		{
			LoggerHelper.Error("[LobbyTutorial] CommanderAction: RoomId == 0, 使用默认 102");
			num = 102u;
		}
		KIFAHDCJPML dataById = LKPKEOCIFAI.GCCFAOAADKO.GetDataById(CS_0024_003C_003E8__locals11.commanderData.IEFEGJGGKMH);
		if (dataById == null)
		{
			LoggerHelper.Error($"[LobbyTutorial] CommanderAction: 找不到 SpotData spotId={CS_0024_003C_003E8__locals11.commanderData.IEFEGJGGKMH}");
			PEFMBBAICOH(PLDNADKNAIA: true);
			return;
		}
		Vector3 oPADFCOKLIM = new Vector3(dataById.KHIIAHDOGJN.get_Item(0), dataById.KHIIAHDOGJN.get_Item(1), dataById.KHIIAHDOGJN.get_Item(2));
		Vector3 gNGPBFGMHDI = new Vector3(dataById.CAEKEIIOBAJ.get_Item(0), dataById.CAEKEIIOBAJ.get_Item(1), dataById.CAEKEIIOBAJ.get_Item(2));
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BPILAHNIGPC(NMBFAHLNFFF: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.JAINKKKOMDH(num, oPADFCOKLIM, gNGPBFGMHDI, () =>
		{
			LoggerHelper.Info($"[LobbyTutorial] CommanderAction 移动完成, pageId={CS_0024_003C_003E8__locals11._003C_003E4__this.JPOCADNPBHI.IHCHOJFOAAJ}");
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BPILAHNIGPC(NMBFAHLNFFF: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(41501u, CS_0024_003C_003E8__locals11.commanderData.IEFEGJGGKMH);
			CS_0024_003C_003E8__locals11._003C_003E4__this.PEFMBBAICOH(PLDNADKNAIA: true);
		});
	}

	protected override void FAGHHFMMNLH()
	{
	}

	protected override void MHEEICBDOEE()
	{
	}
}
