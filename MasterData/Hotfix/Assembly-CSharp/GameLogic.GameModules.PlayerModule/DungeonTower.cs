using System;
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

public class DungeonTower : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Tower);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.TowerDungeon);
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
		success?.Invoke();
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		int result = (_nowDungeonContext.IsWin ? 2 : 0);
		if (result != 2)
		{
			fail?.Invoke();
			return;
		}
		string url = Proto_Tower__dungeonSettle.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Tower__dungeonSettle proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null && proto.DATA.success == 1)
			{
				SSReport.DungeonEnd(proto.DATA);
				int dungeonId = _nowDungeonContext.DungeonId;
				ProtoData_Tower__dungeonSettle dATA = proto.DATA;
				MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.TowerDungeon);
				if (dATA != null && _nowDungeonContext.IsWin)
				{
					int dungeonSweepCount = Singleton<DungeonDataManager>.Get().GetDungeonSweepCount(dungeonId);
					Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonId, result, (int)_nowDungeonContext.GetDungeonRank(), dungeonSweepCount, null);
					TowerModel model = Singleton<DataModelManager>.Get().GetModel<TowerModel>();
					GameData_TowerFloor data = Singleton<DataHub>.Get().GetData<GameData_TowerFloor>(dungeonId);
					if (data != null)
					{
						model.UpdateTowerProgress((TowerTrainType)data.Tower);
					}
				}
				int exp = Singleton<PlayerManager>.Get().Master.Exp;
				int num = proto.DATA.playerExp - exp;
				if (num > 0)
				{
					Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = num;
					Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(exp, num);
				}
				_nowDungeonContext.SetDungeonResult(proto.DATA);
				if (success != null)
				{
					success();
				}
			}
			else
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			}
		}, _nowDungeonContext.DungeonId);
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		GameData_TowerFloor data = Singleton<DataHub>.Get().GetData<GameData_TowerFloor>(_dungeonId);
		if (data == null)
		{
			return false;
		}
		bool result = true;
		if (data.PreDungeon != 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(data.PreDungeon))
		{
			result = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(data.PreDungeon)
			});
		}
		else if (Singleton<PlayerManager>.Get().Master.Level < data.PlayerLevel)
		{
			result = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LvLow,
				data.PlayerLevel.ToString()
			});
		}
		return result;
	}
}
