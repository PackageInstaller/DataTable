using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonDaily : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Daily);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		string url = Proto_DungeonGeneral_enter.GetUrl(_dungeonId);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_DungeonGeneral_enter proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto._USE_ITEMLIST);
				if (_data != null)
				{
					MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
					success?.Invoke();
					BeforeWorldDungeon beforeDungeon = ((_nowDungeonContext.DungeonGameData.subType == 7) ? BeforeWorldDungeon.BossDungeon : BeforeWorldDungeon.DailyDungeon);
					MonoSingleton<UIMgr>.Get().SetEnterBefore(beforeDungeon);
					GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonId);
					if (data != null)
					{
						MonoSingleton<WorldSceneMgr>.Get().beforeDailyType = (DailyDungeonType)data.type;
					}
				}
				else
				{
					fail?.Invoke();
				}
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		int result = (_nowDungeonContext.IsWin ? 2 : 0);
		string url = Proto_DungeonGeneral_result.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_DungeonGeneral_result proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				SSReport.DungeonEnd(proto.DATA);
				int dungeonId = _nowDungeonContext.DungeonId;
				ProtoData_DungeonGeneralResult dATA = proto.DATA;
				if (_nowDungeonContext.DungeonGameData.subType == 7)
				{
					MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.BossDungeon);
				}
				else
				{
					MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.DailyDungeon);
				}
				GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonId);
				if (data != null)
				{
					MonoSingleton<WorldSceneMgr>.Get().beforeDailyType = (DailyDungeonType)data.type;
					if (GLMisc.IsDailyBossDifficulty(data.type) && result == 2)
					{
						Singleton<DungeonDataManager>.Get().ProtoPhrase_DailyBossLimit(proto.DATA.dailyLimit);
					}
				}
				if (result == 2 && data != null)
				{
					Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = data.playerExp;
					Singleton<PlayerManager>.Get().Master.CurrentBuddyExpGain = data.exp;
					Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, data.playerExp);
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(dATA?.useItemList);
				if (dATA != null && _nowDungeonContext.IsWin)
				{
					int dungeonSweepCount = Singleton<DungeonDataManager>.Get().GetDungeonSweepCount(dungeonId);
					Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonId, result, (int)_nowDungeonContext.GetDungeonRank(), dungeonSweepCount, dATA.newStarList);
					Singleton<DungeonDataManager>.Get().UpdateDungeonHistory();
				}
				Singleton<SignalManager>.Get().Find<Signal_Dungeon__Result>()?.Invoke(result == 2, dungeonId, _nowDungeonContext.MasterBeHit, (int)_nowDungeonContext.GetDungeonRank());
				_nowDungeonContext.SetDungeonResult(proto.DATA);
				if (success != null)
				{
					success();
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
		}, result, _nowDungeonContext.DungeonId, _nowDungeonContext);
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonId);
		if (data == null)
		{
			return false;
		}
		bool flag = true;
		if (data.preDungeon != "" && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.preDungeon))
		{
			flag = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			string value = data.preDungeon.Split('|')[0];
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(Convert.ToInt32(value))
			});
		}
		else if (Singleton<PlayerManager>.Get().Master.Level < data.playerLevel)
		{
			flag = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LvLow,
				data.playerLevel.ToString()
			});
		}
		else
		{
			string[] array = data.succUseItems.Split('|');
			VecInt2[] array2 = new VecInt2[2];
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					string[] array3 = array[i].Split(';');
					if (array3 != null && array3.Length >= 2 && i < array2.Length)
					{
						array2[i].x = Convert.ToInt32(array3[0]);
						array2[i].y = Convert.ToInt32(array3[1]);
					}
				}
			}
			GameData_Item[] array4 = new GameData_Item[array2.Length];
			int[] array5 = new int[array2.Length];
			int num = 0;
			for (int j = 0; j < array2.Length; j++)
			{
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(array2[j].x);
				if (array2[j].x > 0 && itemNumber < array2[j].y)
				{
					GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(array2[j].x);
					if (data2 != null)
					{
						flag = false;
						array4[num] = data2;
						array5[num] = array2[j].y - itemNumber;
						num++;
					}
				}
			}
			if (!flag)
			{
				Singleton<DungeonDataManager>.Get().ShowEnterCostNotEnoughNotify(array4[0].ID, array5[0]);
			}
		}
		if (GLMisc.IsDailyBossDifficulty(data.type))
		{
			int dailyBossLimit = Singleton<DungeonDataManager>.Get().DailyBossLimit;
			int num2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_DUNGEON_DAILY_LIMIT_I);
			if (dailyBossLimit >= num2)
			{
				flag = false;
				CommonUI.ShowFloatText(GLMisc.StringText("UI_DailyBossDifficultText1"));
			}
		}
		return flag;
	}
}
