using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Dispatch : UIController<DispatchModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_ChangeDispatch>(CallBack_ChangeDispatch);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_ApRecover>(CallBack_UpdateApRecover);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dispatch_ApRecoverTime>(CallBack_UpdateApRecoverTime);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Dispatch_RewardRed>(CallBack_RefreshDispatchRed);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_ChangeDispatch>(CallBack_ChangeDispatch);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_ApRecover>(CallBack_UpdateApRecover);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dispatch_ApRecoverTime>(CallBack_UpdateApRecoverTime);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Dispatch_RewardRed>(CallBack_RefreshDispatchRed);
	}

	public void RP_RequestData()
	{
		Model.RefreshLocalData(1);
		FlushData_RefreshMap();
		FlushData_RefreshArea();
		Model.RefreshProtoData(() =>
		{
			FlushData_RefreshEntry();
			FlushData_RefreshAp();
			FlushData_RefreshTeamCount();
			FlushData_RefreshRedPoint();
			int currentMinutes = Singleton<DispatchManager>.Get().CurrentMinutes;
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshApTime>()?.Invoke(currentMinutes);
		});
	}

	public void RP_RefreshArea(int areaId, Action<int> finish)
	{
		if (Model.Area.ID == areaId)
		{
			return;
		}
		GameData_DispatchArea data = Singleton<DataHub>.Get().GetData<GameData_DispatchArea>(areaId);
		if (data == null)
		{
			return;
		}
		bool flag = Singleton<PlayerManager>.Get().Master.Level >= data.playerLevel;
		bool flag2 = Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.dungeonId);
		if (flag & flag2)
		{
			Model.RefreshLocalData(areaId);
			Model.RefreshDispatchArea();
			FlushData_RefreshMap();
			FlushData_RefreshEntry();
			finish?.Invoke(areaId);
			return;
		}
		GameData_Dungeon data2 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(data.dungeonId);
		string text = data.dungeonId.ToString();
		if (data2 != null)
		{
			text = data2.name;
		}
		if (!flag && !flag2)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Dispatch_AreaLockTip3"), data.playerLevel, text));
		}
		else if (!flag)
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Dispatch_AreaLockTip1"), data.playerLevel));
		}
		else
		{
			CommonUI.ShowFloatText(string.Format(Localization.Get("UI_Dispatch_AreaLockTip2"), text));
		}
	}

	public void RP_SwitchLeft(Action<int> finish)
	{
		if (Model.Area != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
			if (dataList != null && dataList.Count != 0)
			{
				int iD = Model.Area.ID;
				iD = ((iD > 1) ? (Model.Area.ID - 1) : dataList.Count);
				RP_RefreshArea(iD, finish);
			}
		}
	}

	public void RP_SwitchRight(Action<int> finish)
	{
		if (Model.Area != null)
		{
			Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
			if (dataList != null && dataList.Count != 0)
			{
				int iD = Model.Area.ID;
				iD = ((iD >= dataList.Count) ? 1 : (Model.Area.ID + 1));
				RP_RefreshArea(iD, finish);
			}
		}
	}

	public void RP_SetEntry(CompDispatch data)
	{
		if (!data.Valid())
		{
			return;
		}
		int buddyId = 0;
		if (data.DispatchCharacter != null && data.Team != null && data.Team.Count > 0 && data.Team.get_Item(0) != null)
		{
			buddyId = data.Team.get_Item(0).ID;
		}
		if (data.Rest <= 0 && data.Team != null && data.Team.Count > 0)
		{
			Singleton<DispatchManager>.Get().Proto_GetDispatchRewards(data.ID, buddyId, (ProtoData_Item[] rewards) =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_DispatchFinish });
				Singleton<SignalManager>.Get().Find<Signal_Flush_DispatchFinish_RefreshInfo>()?.Invoke(data, data.Team, new List<ProtoData_Item>(rewards));
				SSReport.DispatchReward(data, rewards);
				CheckBuddyShardOverflow(rewards);
				Model.RefreshDispatchArea();
				FlushData_RefreshEntry();
				FlushData_RefreshTeamCount();
			});
		}
		else
		{
			Singleton<DataModelManager>.Get().GetModel<DispatchEntranceModel>().SetCurrent(data);
			if (data.Dispatch != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DispatchEntrance });
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DispatchEntranceShard });
			}
		}
	}

	private void CallBack_ChangeDispatch()
	{
		Model.RefreshDispatchArea();
		FlushData_RefreshEntry();
		FlushData_RefreshAp();
		FlushData_RefreshTeamCount();
	}

	private void CallBack_UpdateApRecover(int ap)
	{
		FlushData_RefreshAp();
	}

	private void CallBack_UpdateApRecoverTime(int minutes)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshApTime>()?.Invoke(minutes);
	}

	private void CallBack_RefreshDispatchRed()
	{
		FlushData_RefreshRedPoint();
	}

	private void FlushData_RefreshArea()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
		List<bool> list = new List<bool>();
		for (int i = 0; i < dataList.Count; i++)
		{
			bool item = false;
			if (Singleton<PlayerManager>.Get().Master.Level >= dataList.get_Item(i).playerLevel && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataList.get_Item(i).dungeonId))
			{
				item = true;
			}
			list.Add(item);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshArea>()?.Invoke(dataList, list);
	}

	private void FlushData_RefreshMap()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshMap>()?.Invoke(Model.Area);
	}

	private void FlushData_RefreshEntry()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshEntry>()?.Invoke(Model.Entrys);
	}

	private void FlushData_RefreshAp()
	{
		int aP = Singleton<DispatchManager>.Get().AP;
		int maxAP = Singleton<DispatchManager>.Get().MaxAP;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshAp>()?.Invoke(aP, maxAP);
	}

	private void FlushData_RefreshTeamCount()
	{
		int teamCount = Singleton<DispatchManager>.Get().TeamCount;
		int maxTeamCount = Singleton<DispatchManager>.Get().MaxTeamCount;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshTeamCount>()?.Invoke(teamCount, maxTeamCount);
	}

	private void FlushData_RefreshRedPoint()
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			int iD = dataList.get_Item(i).ID;
			bool showRed = Singleton<RedManager>.Get().CheckAreaDispatchRewardRed(iD);
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_RefreshAreaRedPoint>()?.Invoke(iD, showRed);
		}
	}

	private void CheckBuddyShardOverflow(ProtoData_Item[] rewards)
	{
		if (rewards == null || rewards.Length == 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < rewards.Length; i++)
		{
			if (rewards[i].Csv.itemType == 33)
			{
				int characterAwakenMaxNeedShard = DataMisc.GetCharacterAwakenMaxNeedShard(rewards[i].cItemId);
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(rewards[i].cItemId) >= characterAwakenMaxNeedShard)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Dispatch_ShardConvert"));
		}
	}
}
