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

namespace GameLogic.Controller;

public class Ctrl_RogueEntrance : UIController<RogueEntranceModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueTeamSetting_RefreshTeam>(CallBack_RefreshTeam);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueTeamSetting_RefreshTeam>(CallBack_RefreshTeam);
	}

	public void RP_RequestData()
	{
		FlushData_RefreshDungeonInfo();
		FlushData_RefreshBossInfo();
		FlushData_RefreshEnemyInfo();
		FlushData_RefreshTeamInfo();
	}

	public void RP_CheckEnemyInfo(GameData_DungeonEnemy enemyData)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonInfo });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_EnemyInfo>()?.Invoke(Model.GetDogueEnemy());
		Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_ShowEnemyInfo>()?.Invoke(enemyData);
	}

	public void RP_CheckBossInfo()
	{
		RP_CheckEnemyInfo(Model.Boss);
	}

	public void RP_SetTeam()
	{
		if (Model.Rogue != null && Model.Rogue.Difficulty != 0)
		{
			Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(Model.Rogue);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
			Singleton<SignalManager>.Get().Find<Signal_UI__AdjustTeam>()?.Invoke(direct: false);
		}
	}

	private void CallBack_RefreshTeam(Buddy[] arrBuddy)
	{
		FlushData_RefreshTeamInfo();
	}

	private void FlushData_RefreshDungeonInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEntrance_RefreshDungeonInfo>()?.Invoke(Model.Rogue);
	}

	private void FlushData_RefreshBossInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEntrance_RefreshBossInfo>()?.Invoke(Model.Boss);
	}

	private void FlushData_RefreshEnemyInfo()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEntrance_RefreshEnemyInfo>()?.Invoke(Model.EnemyList);
	}

	private void FlushData_RefreshTeamInfo()
	{
		if (Model.Rogue != null)
		{
			Buddy[] rogueTeamMember = Singleton<RogueManager>.Get().GetRogueTeamMember(Model.Rogue.Area, Model.Rogue.Difficulty);
			List<CompTeammateData> list = new List<CompTeammateData>();
			if (rogueTeamMember != null)
			{
				for (int i = 0; i < rogueTeamMember.Length; i++)
				{
					list.Add(new CompTeammateData(rogueTeamMember[i], isLeader: false, TeammateState.Common));
				}
			}
			Buddy virtualBuddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(Model.Rogue.RoleCharacterId);
			GameData_RogueEffect data = Singleton<DataHub>.Get().GetData<GameData_RogueEffect>(Model.Rogue.StartEffectId);
			if (data != null)
			{
				GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(data.IntParam[0]);
				if (data2 != null)
				{
					virtualBuddy.Level = data2.level;
				}
			}
			CompTeammateData assist = CompTeammateData.Default;
			if (virtualBuddy != null)
			{
				assist = new CompTeammateData(virtualBuddy, isLeader: false, TeammateState.Common);
			}
			float teamLevel = GLMisc.GetTeamLevel(list.ToArray());
			bool reach = true;
			bool flag = true;
			if ((float)Model.Rogue.SuggestLevel > teamLevel)
			{
				reach = false;
			}
			flag = GLMisc.GetTeamWeakAdapted(list.ToArray(), Model.Rogue);
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEntrance_RefreshTeamInfo>()?.Invoke(list, assist, reach, flag);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEntrance_RefreshTeamInfo>()?.Invoke(null, CompTeammateData.Default, reach: false, adapted: false);
		}
	}
}
