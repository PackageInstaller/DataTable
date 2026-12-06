using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonBountyEvent : Dungeon
{
	public ProtoData_BountyEvent _nowBountyEvent;

	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		Ctrl_BountyEvent controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>();
		_nowBountyEvent = controller.CurrentBountyEvent;
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.BountyEvent);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.BountyEventDungeon);
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
		success?.Invoke();
	}

	public override void EndDungeon(Action success, Action fail)
	{
		base.EndDungeon(success, fail);
		if ((_nowDungeonContext.IsWin ? 2 : 0) != 2)
		{
			fail?.Invoke();
			return;
		}
		if (_nowBountyEvent == null)
		{
			fail?.Invoke();
			return;
		}
		int num = 0;
		int dungeonPassTime = _nowDungeonContext.DungeonPassTime;
		GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(_nowBountyEvent.wantedId);
		if (data != null)
		{
			GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data.OutputType, Singleton<PlayerManager>.Get().Master.Level);
			if (wantedDifficultyReward != null)
			{
				List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(DataMisc.GetWantedDifficultyStarReward(wantedDifficultyReward, 0));
				for (int i = 0; i < list.Count; i++)
				{
					if (dungeonPassTime <= list.get_Item(i).x)
					{
						num = i;
					}
				}
			}
		}
		string url = Proto_BountyEvent_DungeonResult.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_BountyEvent_DungeonResult proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				SSReport.DungeonEnd(proto.DATA);
				MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.BountyEventDungeon);
				Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, 0);
				_nowDungeonContext.SetDungeonResult(proto.DATA);
				if (success != null)
				{
					success();
				}
				BountyEventModel model = Singleton<DataModelManager>.Get().GetModel<BountyEventModel>();
				if (model != null)
				{
					model.UpdateBountyEventTimes(_nowBountyEvent, proto.DATA.postCount_1, proto.DATA.postCount_2);
					Singleton<SignalManager>.Get()?.Find<RedUpdate_BountyEvent_TimesRed>()?.Invoke();
				}
			}
			else
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Dungeon_DungeonMsgEnd>()?.Invoke();
			}
		}, _nowBountyEvent.pos, num);
	}

	protected override bool CheckEnter()
	{
		if (_data == null)
		{
			return false;
		}
		if (_nowBountyEvent == null)
		{
			return false;
		}
		GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(_nowBountyEvent.wantedId);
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
		else
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(data.CostItems);
			for (int i = 0; i < list.Count; i++)
			{
				int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(list.get_Item(i).x);
				if (list.get_Item(i).x > 0 && itemNumber < list.get_Item(i).y)
				{
					result = false;
					int itemNum = list.get_Item(i).y - itemNumber;
					Singleton<DungeonDataManager>.Get().ShowEnterCostNotEnoughNotify(list.get_Item(i).x, itemNum);
					break;
				}
			}
		}
		return result;
	}
}
