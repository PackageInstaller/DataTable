using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonMainQuick : Dungeon
{
	public override void Init(int dungeonId)
	{
		base.Init(dungeonId);
		if (_nowDungeonContext != null)
		{
			_nowDungeonContext.Dispose();
		}
		_nowDungeonContext = new DungeonContext(_data, EnumDungeonType.Main);
	}

	public override void DungeonAgain(Action success, Action fail)
	{
		EnterDungeon(success, fail);
	}

	protected override void EnterProcess(Action success, Action fail)
	{
		base.EnterProcess(success, fail);
		string url = Proto_DungeonDrama_enter.GetUrl(_dungeonId);
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_DungeonDrama_enter proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto._USE_ITEMLIST);
				if (_data != null)
				{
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
		string url = Proto_DungeonDrama_result.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_DungeonDrama_result proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1 && proto.DATA != null)
			{
				SSReport.DungeonEnd(proto.DATA);
				ProtoData_DungeonDramaResult dATA = proto.DATA;
				if (result == 2)
				{
					GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
					if (data != null && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonId))
					{
						Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = data.playerExp;
						Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, data.playerExp);
					}
				}
				int dungeonId = _nowDungeonContext.DungeonId;
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(dATA?.firstUseItems);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(dATA?.firstRewards);
				if (dATA != null && _nowDungeonContext.IsWin)
				{
					int dungeonSweepCount = Singleton<DungeonDataManager>.Get().GetDungeonSweepCount(dungeonId);
					Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonId, result, (int)_nowDungeonContext.GetDungeonRank(), dungeonSweepCount, null);
				}
				_nowDungeonContext.SetDungeonResult(proto.DATA);
				if (success != null)
				{
					success();
				}
			}
			else
			{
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
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
		if (data == null)
		{
			return false;
		}
		bool flag = true;
		string[] array = data.preLevel.Split('|');
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = ((!(array[i] == "")) ? Convert.ToInt32(array[i]) : 0);
			if (num2 > 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(num2))
			{
				num = num2;
				break;
			}
		}
		if (num > 0)
		{
			flag = false;
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				Singleton<DungeonDataManager>.Get().GetDungeonName(num)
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
		else if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonId))
		{
			string[] array2 = data.firstUseItem.Split('|');
			VecInt2[] array3 = new VecInt2[2];
			if (array2 != null)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					string[] array4 = array2[j].Split(';');
					if (array4 != null && array4.Length >= 2 && j < array3.Length)
					{
						array3[j].x = Convert.ToInt32(array4[0]);
						array3[j].y = Convert.ToInt32(array4[1]);
					}
				}
			}
			GameData_Item[] array5 = new GameData_Item[array3.Length];
			int[] array6 = new int[array3.Length];
			int num3 = 0;
			for (int k = 0; k < array3.Length; k++)
			{
				if (array3[k].x > 0 && Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(array3[k].x) < array3[k].y)
				{
					GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(array3[k].x);
					if (data2 != null)
					{
						array5[num3] = data2;
						array6[num3] = array3[k].y;
						flag = false;
						num3++;
					}
				}
			}
			if (!flag)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.NotEnoughItem,
					string.Empty
				});
			}
		}
		return flag;
	}
}
