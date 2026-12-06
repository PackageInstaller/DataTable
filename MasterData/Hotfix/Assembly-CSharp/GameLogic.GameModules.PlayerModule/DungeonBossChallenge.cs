using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonBossChallenge : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.BossChallenge);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		if (_data != null)
		{
			MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
			success?.Invoke();
			MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.BossChallenge);
		}
		else
		{
			fail?.Invoke();
		}
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		int result = (_nowDungeonContext.IsWin ? 2 : 0);
		int score = 0;
		List<int> list = new List<int>();
		if (_nowDungeonContext != null && _nowDungeonContext.DungeonGameData != null && _nowDungeonContext.DungeonGameData.subType == 21)
		{
			score = _nowDungeonContext.GetActivityCharacterScoreData().TotalScore;
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(_nowDungeonContext.DungeonGameData.ID);
			if (team != null)
			{
				for (int i = 0; i < team.Standings.Length; i++)
				{
					if (team.Standings[i] != null)
					{
						list.Add(team.Standings[i].ID);
					}
				}
			}
		}
		if (_nowDungeonContext.IsWin)
		{
			string url = Proto_CharacterActivity_Boss_End.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_CharacterActivity_Boss_End proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1 && proto.DATA != null)
				{
					SSReport.DungeonEnd(proto.DATA);
					SSReport.ActivityBossScore(score);
					MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.BossChallenge);
					int dungeonId = _nowDungeonContext.DungeonId;
					if (_nowDungeonContext.IsWin)
					{
						int dungeonSweepCount = Singleton<DungeonDataManager>.Get().GetDungeonSweepCount(dungeonId);
						Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonId, result, (int)_nowDungeonContext.GetDungeonRank(), dungeonSweepCount, null);
						Singleton<DungeonDataManager>.Get().UpdateDungeonHistory();
					}
					GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(_dungeonId);
					if (data != null)
					{
						GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(data.activityId).Item1;
						if (item != null)
						{
							Singleton<PlayerManager>.Get().Master.PackageSubSystem.ItemForceUse(item, 1);
						}
						if (proto.DATA != null && proto.DATA.Length != 0)
						{
							ProtoData_CharacterActivity_Boss_Result protoData_CharacterActivity_Boss_Result = null;
							List<ProtoData_Item> list2 = new List<ProtoData_Item>();
							for (int j = 0; j < proto.DATA.Length; j++)
							{
								protoData_CharacterActivity_Boss_Result = proto.DATA[j];
								if (protoData_CharacterActivity_Boss_Result != null)
								{
									if (protoData_CharacterActivity_Boss_Result.reward.first != null)
									{
										list2.AddRange(protoData_CharacterActivity_Boss_Result.reward.first);
									}
									if (protoData_CharacterActivity_Boss_Result.reward.items != null)
									{
										list2.AddRange(protoData_CharacterActivity_Boss_Result.reward.items);
									}
									if (data != null)
									{
										Singleton<ActivityCharacterManager>.Get().UpdateActTicket(data.activityId, protoData_CharacterActivity_Boss_Result.activityPoint);
									}
								}
							}
							_nowDungeonContext.SetDungeonResult(protoData_CharacterActivity_Boss_Result);
						}
						else
						{
							Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
						}
						if (success != null)
						{
							success();
						}
					}
				}
				else
				{
					MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
					if (fail != null)
					{
						fail();
					}
					Debug.LogError("Response error: " + errorOrText);
				}
			}, score, _nowDungeonContext.DungeonId, list, 1);
		}
		else
		{
			MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.BossChallenge);
			Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			if (success != null)
			{
				success();
			}
		}
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(_dungeonId);
		if (data == null)
		{
			return false;
		}
		bool flag = true;
		if (data.preDungeon > 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.preDungeon))
		{
			flag = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			int preDungeon = data.preDungeon;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(Convert.ToInt32(preDungeon))
			});
		}
		else
		{
			GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(data.activityId).Item1;
			int num = 0;
			if (item != null)
			{
				num = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(item.ID);
			}
			flag = num >= 1;
			if (!flag)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Activity_NewYear_ticketNotEnough"));
				return false;
			}
		}
		return flag;
	}
}
