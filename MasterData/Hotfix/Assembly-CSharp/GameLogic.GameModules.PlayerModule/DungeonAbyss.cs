using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonAbyss : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Abyss);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		GameData_AbyssStage abyssStage = DataMisc.GetAbyssStage(_data.ID);
		if (abyssStage == null)
		{
			return;
		}
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(_data.ID);
		int[] array = new int[team.Standings.Length];
		for (int i = 0; i < team.Standings.Length; i++)
		{
			if (team.Standings[i] != null)
			{
				array[i] = team.Standings[i].ID;
			}
			else
			{
				array[i] = 0;
			}
		}
		Singleton<AbyssManager>.Get().protoData_Abyss_dungeonEnter(abyssStage.ID, array, (ProtoData_NewAbyss_EnterResult data) =>
		{
			MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.AbyssDungeon);
			MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
			success?.Invoke();
		});
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		if ((_nowDungeonContext.IsWin ? 2 : 0) != 2)
		{
			fail?.Invoke();
			return;
		}
		List<int> list = new List<int>();
		long totalHp = 0L;
		DCombatTeam combatTeamByID = Singleton<DCombatManager>.Get().GetCombatTeamByID(Singleton<PlayerManager>.Get().Master.UserID);
		if (combatTeamByID != null && combatTeamByID.Members != null)
		{
			for (int i = 0; i < combatTeamByID.Members.Count; i++)
			{
				Member member = combatTeamByID.Members.get_Item(i);
				if (member != null && member.bindChar != null)
				{
					if (member.combater != null)
					{
						totalHp += member.combater.Hp;
					}
					list.Add(member.bindChar.Data.ID);
				}
			}
		}
		GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
		if (abyssStageData == null)
		{
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
			return;
		}
		if ((float)Singleton<AbyssManager>.Get().GetCurrentSeasonEndTime().TotalSeconds <= 0f)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
			Singleton<AbyssManager>.Get().QuitAbyss();
			return;
		}
		int score = 0;
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (dungeonContext != null)
			{
				score = dungeonContext.GetAbyssScore();
			}
		}
		Singleton<AbyssManager>.Get().protoData_Abyss_dungeonEnd(abyssStageData.ID, score, list, _nowDungeonContext, () =>
		{
			if (MonoSingleton<DungeonSwitchMgr>.Valid())
			{
				DungeonContext dungeonContext2 = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
				if (dungeonContext2 != null && Singleton<AbyssManager>.Get().AbyssSeasonData != null)
				{
					SSReport.AbyssDungeonEnd(Singleton<AbyssManager>.Get().AbyssSeasonData.ID, score, totalHp > 0, dungeonContext2.GetAbyssScoreData());
				}
			}
		});
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		bool flag = false;
		int in_csvId = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STREETFIGHT_TICKET);
		if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(in_csvId) > 0)
		{
			flag = true;
		}
		return flag | (Singleton<AbyssManager>.Get().Times > 0);
	}
}
