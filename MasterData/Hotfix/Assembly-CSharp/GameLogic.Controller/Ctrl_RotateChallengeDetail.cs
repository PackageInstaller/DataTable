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

public class Ctrl_RotateChallengeDetail : UIController<RotateChallengeDetailModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateChallengeDetail_AdjustTeam>(CallBack_AdjustTeam);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateChallengeDetail_AdjustTeam>(CallBack_AdjustTeam);
	}

	public void RequestData()
	{
		FlushData_RefreshPanel();
		FlushData_RefreshTeam();
		FlushData_RefreshChip();
	}

	private void FlushData_RefreshPanel()
	{
		if (Model.RotationDungeon != null)
		{
			ProtoData_RotationActivity_ScoreInfo scoreInfo = Singleton<RotateActivityManager>.Get().GetScoreInfo(Model.RotationDungeon.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateChallengeDetail_RefreshPanel>()?.Invoke(Model.RotationDungeon, scoreInfo);
		}
	}

	private void FlushData_RefreshTeam()
	{
		if (Model.RotationDungeon != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateChallengeDetail_RefreshTeam>()?.Invoke(Model.GetTeamBuddyList(0), Model.GetTeamBuddyList(1));
		}
	}

	private void FlushData_RefreshChip()
	{
		if (Model.RotationDungeon != null)
		{
			List<int> chipsSetting = Model.RotationDungeon.SlotNum.ParseIntFromStr_noCache();
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateChallengeDetail_RefreshChip>()?.Invoke(Model.RotateChips, chipsSetting);
		}
	}

	private void CallBack_AdjustTeam(Buddy[] team)
	{
		if (team == null)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < team.Length; i++)
		{
			if (team[i] != null)
			{
				list.Add(team[i].ID);
			}
		}
		int dungeonId = Model.GetDungeonId(Model.CurrentGroup);
		Singleton<RotateActivityManager>.Get().SetRotationDungeonTeam(dungeonId, list);
		int dungeonId2 = Model.GetDungeonId(Model.OtherGroup);
		List<int> rotationDungeonTeam = Singleton<RotateActivityManager>.Get().GetRotationDungeonTeam(dungeonId2);
		bool flag = false;
		for (int num = rotationDungeonTeam.Count - 1; num >= 0; num--)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (rotationDungeonTeam.get_Item(num) == list.get_Item(j))
				{
					rotationDungeonTeam.RemoveAt(num);
					flag = true;
				}
			}
		}
		if (flag)
		{
			Singleton<RotateActivityManager>.Get().SetRotationDungeonTeam(dungeonId2, rotationDungeonTeam);
		}
		FlushData_RefreshTeam();
	}

	public void RP_SetTeam(Buddy buddy, int group)
	{
		if (Model.RotationDungeon != null)
		{
			Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(Model.RotationDungeon, group);
			Model.CurrentGroup = group;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
			Singleton<SignalManager>.Get().Find<Signal_UI__AdjustTeam>()?.Invoke(direct: false);
		}
	}

	public void RP_SelectRotateChip(int index)
	{
		if (Model.RotationDungeon != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateActivityChip });
			List<int> limitChips = Model.RotationDungeon.ChipId.ParseIntFromStr_noCache();
			List<int> openChips = Model.RotationDungeon.SlotNum.ParseIntFromStr_noCache();
			Singleton<SignalManager>.Get().Find<Signal_Flush_RotateActivityChip_RefreshPanel>()?.Invoke(Model.RotateChips, openChips, limitChips, index);
		}
	}

	public void RP_EquipChip(int index, int id)
	{
		if (Model.RotationDungeon == null || Model.RotateChips == null)
		{
			return;
		}
		if (id == 0)
		{
			Model.SetRotateChip(index, id);
			FlushData_RefreshChip();
			return;
		}
		GameData_RotationChip data = Singleton<DataHub>.Get().GetData<GameData_RotationChip>(id);
		if (data != null && data.SlotId == index + 1)
		{
			Model.SetRotateChip(index, id);
			FlushData_RefreshChip();
		}
	}

	public void RP_EnterDungeon()
	{
		if (Model.RotationDungeon == null || Model.RotationDungeon.DungeonIdList.IsNullOrEmpty())
		{
			return;
		}
		List<Buddy> team1 = Model.GetTeamBuddyList(0);
		List<Buddy> team2 = Model.GetTeamBuddyList(1);
		if (team1 == null || team1.Count == 0 || team2 == null || team2.Count == 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateChallengeDetailText8"));
			return;
		}
		List<int> dungeonId = Model.RotationDungeon.DungeonIdList.ParseIntFromStr_noCache();
		if (dungeonId.Count != 2)
		{
			return;
		}
		if (CheckRotateChipsEmpty())
		{
			CommonUI.ShowCommonTips(GLMisc.StringText("UI_RotateChallengeDetailText10"), null, () =>
			{
				Singleton<RotateActivityManager>.Get().CreateRotateTeam(dungeonId.get_Item(0), team1);
				Singleton<RotateActivityManager>.Get().CreateRotateTeam(dungeonId.get_Item(1), team2);
				Singleton<RotateActivityManager>.Get().RP_EnterRotationDungeon(Model.RotationDungeon, Model.RotateChips, team1, team2);
			});
		}
		else
		{
			Singleton<RotateActivityManager>.Get().CreateRotateTeam(dungeonId.get_Item(0), team1);
			Singleton<RotateActivityManager>.Get().CreateRotateTeam(dungeonId.get_Item(1), team2);
			Singleton<RotateActivityManager>.Get().RP_EnterRotationDungeon(Model.RotationDungeon, Model.RotateChips, team1, team2);
		}
	}

	public void RP_ClickEnemyInfo()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateEnemyInfo });
		Singleton<SignalManager>.Get().Find<Signal_Flush_RotateEnemyInfo_RefreshPanel>()?.Invoke(Model.RotationDungeon);
	}

	private bool CheckRotateChipsEmpty()
	{
		if (Model.RotateChips == null || Model.RotateChips.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < Model.RotateChips.Count; i++)
		{
			if (Model.RotateChips.get_Item(i) != 0)
			{
				return false;
			}
		}
		return true;
	}
}
