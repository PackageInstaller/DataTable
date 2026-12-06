using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Model;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Respawn : UIController<EmptyModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_Cancel()
	{
		Singleton<SignalManager>.Get().Find<Signal_Dungeon__RespawnCancel>()?.Invoke();
	}

	public void RP_Respawn()
	{
		Singleton<SignalManager>.Get().Find<Signal_Dungeon__RespawnConfirm>()?.Invoke();
	}

	public void RP_Proto__respawnInfo()
	{
		string url = Proto_Dungeon_respawnInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_respawnInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
				if (dungeonContext != null && dungeonContext.DungeonGameData != null && dungeonContext.DungeonGameData.canRespawn == 1 && proto.RESPAWN_DATA != null && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Respawn))
				{
					Singleton<SignalManager>.Get().Find<Signal_Dungeon__RespawnInfo>()?.Invoke(proto.RESPAWN_DATA);
					Singleton<SignalManager>.Get().Find<Signal_Dungeon__RespawnRefresh>()?.Invoke(dungeonContext.DungeonGameData.respawnId);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				sendRespawnSignal(in_respawn: false);
			}
		});
	}

	public void RP_Proto__respawn()
	{
		string url = Proto_Dungeon_respawn.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_respawn proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto._USE_ITEMLIST);
				sendRespawnSignal(in_respawn: true);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				sendRespawnSignal(in_respawn: false);
			}
		});
	}

	public void sendRespawnSignal(bool in_respawn)
	{
		Singleton<SignalManager>.Get().Find<Signal_Combat__RespawnTeam>()?.Invoke(in_respawn);
		if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Respawn))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { "UI_Respawn" });
		}
	}
}
