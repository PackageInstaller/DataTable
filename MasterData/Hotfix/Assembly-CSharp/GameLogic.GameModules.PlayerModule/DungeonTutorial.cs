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

public class DungeonTutorial : Dungeon
{
	private static readonly string _PREFIX_LEVEL_SCENARIO = "Level";

	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Tutorial);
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
					string scenarioName = _PREFIX_LEVEL_SCENARIO + _dungeonId;
					_scenarioName = scenarioName;
					_isPlaying = false;
					MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
					MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.TutorialDungeon);
					success?.Invoke();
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
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(dATA?.useItemList);
				if (dATA != null && _nowDungeonContext.IsWin)
				{
					int dungeonSweepCount = Singleton<DungeonDataManager>.Get().GetDungeonSweepCount(dungeonId);
					Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonId, result, (int)_nowDungeonContext.GetDungeonRank(), dungeonSweepCount, dATA.newStarList);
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
		bool result = true;
		if (data.preDungeon != "" && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.preDungeon))
		{
			result = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			string value = data.preDungeon.Split('|')[0];
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(Convert.ToInt32(value))
			});
		}
		return result;
	}
}
