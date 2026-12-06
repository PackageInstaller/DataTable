using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_BuddyPlay : UIController<BuddyPlayModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_BuddyPlay_RefreshData>()?.Invoke(Model.BuddyPlay, Model.Current);
		FlushData_RefreshRewardHistory();
		Proto_GetRewardHistory(() =>
		{
			FlushData_RefreshRewardHistory();
		});
	}

	public void RP_PlayBuddy()
	{
		if (Model.BuddyPlay.Valid())
		{
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(Model.BuddyPlay.Data.dungeonId);
			if (data != null)
			{
				Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(data.ID);
				if (team != null && team.Standings[0] != null)
				{
					MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(data.ID, EnumDungeonType.BuddyPlay);
					return;
				}
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_Team_CantEmpty",
					string.Empty
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					"UI_BuddyPlay_NoDungeon",
					string.Empty
				});
			}
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_BuddyPlay_NoData",
				string.Empty
			});
		}
	}

	public void RP_CheckInfo()
	{
		if (Model.Current != null)
		{
			CommonUI.ShowCatalogCharacterView(Model.Current.ID);
		}
	}

	public void RP_GetRewards()
	{
		if (!Model.BuddyPlay.Valid())
		{
			return;
		}
		int iD = Model.BuddyPlay.Data.ID;
		string url = Proto_BuddyPlay_GetReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BuddyPlay_GetReward proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				Model.GotReward = true;
				CommonUI.ShowRewardList(proto.DATA);
				FlushData_RefreshRewardHistory();
			}
			else
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			}
		}, iD);
	}

	private void FlushData_RefreshRewardHistory()
	{
		if (Model.BuddyPlay.Valid())
		{
			int dungeonId = Model.BuddyPlay.Data.dungeonId;
			_ = Model.BuddyPlay.Data.ID;
			int state = (Model.GotReward ? 2 : (Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonId) ? 1 : 0));
			Singleton<SignalManager>.Get().Find<Signal_Flush_BuddyPlay_RefreshRewards>()?.Invoke(state);
		}
	}

	private void Proto_GetRewardHistory(Action finish)
	{
		if (!Model.BuddyPlay.Valid())
		{
			return;
		}
		int id = Model.BuddyPlay.Data.ID;
		string url = Proto_BuddyPlay_GetRewardHistory.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BuddyPlay_GetRewardHistory proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ProtoData_BuddyPlay_ActInfo dATA = proto.DATA;
				if (dATA != null && dATA.rewards != null)
				{
					Model.GotReward = dATA.rewards.ArrayContains(id);
				}
				finish?.Invoke();
			}
			else
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			}
		}, Model.BuddyPlay.Activity.csvData.ID);
	}
}
