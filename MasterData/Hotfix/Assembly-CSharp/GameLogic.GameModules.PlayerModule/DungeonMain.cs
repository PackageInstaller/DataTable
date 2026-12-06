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

public class DungeonMain : Dungeon
{
	private static readonly string _PREFIX_LEVEL_SCENARIO = "Level";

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
					if (_data.IsEclipseDungeon)
					{
						MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.Eclipse);
						MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
					}
					else if (_data.subType == 3)
					{
						if (Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_data.ID) != null)
						{
							MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.MainDungeon);
						}
						else
						{
							GameData_DungeonDramaActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(_data.ID);
							if (data != null)
							{
								CommonActivityData mainActivity = Singleton<ActivityCharacterManager>.Get().GetMainActivity(data.activityId);
								if (mainActivity != null)
								{
									if (mainActivity.csvData.subType == 1002)
									{
										MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.ActivityDungeonSup);
									}
									else if (mainActivity.csvData.subType == 1001)
									{
										MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.ActivityDungeon);
									}
								}
							}
						}
						string scenarioName = _PREFIX_LEVEL_SCENARIO + _dungeonId;
						_scenarioName = scenarioName;
						_isPlaying = false;
						MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
					}
					else if (_data.subType == 1 || _data.subType == 2)
					{
						MonoSingleton<WorldSceneMgr>.Get().LoadWorld(_data.worldId);
						if (Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_data.ID) != null)
						{
							MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.MainDungeon);
						}
						else
						{
							GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(_data.ID);
							if (data2 != null)
							{
								CommonActivityData mainActivity2 = Singleton<ActivityCharacterManager>.Get().GetMainActivity(data2.activityId);
								if (mainActivity2 != null)
								{
									if (mainActivity2.csvData.subType == 1002)
									{
										MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.ActivityDungeonSup);
									}
									else if (mainActivity2.csvData.subType == 1001)
									{
										MonoSingleton<UIMgr>.Get().SetEnterBefore(BeforeWorldDungeon.ActivityDungeon);
									}
								}
							}
						}
					}
					else if (_data.subType == 8)
					{
						MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.2f, () =>
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Loading });
							Singleton<SignalManager>.Get().Find<Signal_UI__AutoLoadingProg>()?.Invoke(() =>
							{
								UI_Loading uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Loading>(Name_UI.UI_Loading);
								if (uI != null)
								{
									uI.HideUIContent();
								}
								UI_DungeonEntrancePop uI2 = MonoSingleton<UIMgr>.Get().GetUI<UI_DungeonEntrancePop>(Name_UI.UI_DungeonEntrancePop);
								if (uI2 != null)
								{
									uI2.HideUIContent();
								}
								MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonLeisureGame });
								Singleton<SignalManager>.Get().Find<Signal_Flush_LeisureGame_Klotski_InitData>()?.Invoke(_dungeonId);
							});
							MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.2f, null);
						});
					}
					else if (_data.subType == 9)
					{
						Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_CommonEndDungeon>()?.Invoke(skipLoading: true, null, isWin: true);
					}
					GameData_DungeonDrama data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_data.ID);
					if (data3 != null)
					{
						MonoSingleton<WorldSceneMgr>.Get().beforeDramaChapter = data3.chapterId;
					}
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
				if (result == 2 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonId))
				{
					GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
					if (data != null)
					{
						Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = data.playerExp;
						Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, data.playerExp);
					}
					else
					{
						GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(_dungeonId);
						if (data2 != null)
						{
							Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = data2.playerExp;
							Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, data2.playerExp);
							Singleton<ActivityCharacterManager>.Get().Proto_ActivityTickets(new List<int> { data2.activityId }, null, null);
						}
					}
				}
				int dungeonId = _nowDungeonContext.DungeonId;
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(dATA?.firstUseItems);
				if (dATA != null && _nowDungeonContext.IsWin)
				{
					int dungeonSweepCount = Singleton<DungeonDataManager>.Get().GetDungeonSweepCount(dungeonId);
					Singleton<DungeonDataManager>.Get().UpdateDungeonHistory(dungeonId, result, (int)_nowDungeonContext.GetDungeonRank(), dungeonSweepCount, null);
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
				if (success != null)
				{
					success();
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
		if (_data.IsEclipseDungeon)
		{
			return true;
		}
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
		if (data != null)
		{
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
					int itemNumber = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(array3[k].x);
					if (array3[k].x > 0 && itemNumber < array3[k].y)
					{
						GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(array3[k].x);
						if (data2 != null)
						{
							array5[num3] = data2;
							array6[num3] = array3[k].y - itemNumber;
							flag = false;
							num3++;
						}
					}
				}
				if (!flag)
				{
					Singleton<DungeonDataManager>.Get().ShowEnterCostNotEnoughNotify(array5[0].ID, array6[0]);
				}
			}
			return flag;
		}
		GameData_DungeonDramaActivity data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(_dungeonId);
		if (data3 != null)
		{
			bool flag2 = true;
			string[] array7 = data3.preLevel.Split('|');
			int num4 = 0;
			for (int l = 0; l < array7.Length; l++)
			{
				int num5 = ((!(array7[l] == "")) ? Convert.ToInt32(array7[l]) : 0);
				if (num5 > 0 && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(num5))
				{
					num4 = num5;
					break;
				}
			}
			if (num4 > 0)
			{
				flag2 = false;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.LevelPre,
					Singleton<DungeonDataManager>.Get().GetDungeonName(num4)
				});
			}
			else if (Singleton<PlayerManager>.Get().Master.Level < data3.playerLevel)
			{
				flag2 = false;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
				{
					Name_FloatText.LvLow,
					data3.playerLevel.ToString()
				});
			}
			else if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeonId))
			{
				string[] array8 = data3.firstUseItem.Split('|');
				VecInt2[] array9 = new VecInt2[2];
				if (array8 != null)
				{
					for (int m = 0; m < array8.Length; m++)
					{
						string[] array10 = array8[m].Split(';');
						if (array10 != null && array10.Length >= 2 && m < array9.Length)
						{
							array9[m].x = Convert.ToInt32(array10[0]);
							array9[m].y = Convert.ToInt32(array10[1]);
						}
					}
				}
				GameData_Item[] array11 = new GameData_Item[array9.Length];
				int[] array12 = new int[array9.Length];
				int num6 = 0;
				for (int n = 0; n < array9.Length; n++)
				{
					int itemNumber2 = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(array9[n].x);
					if (array9[n].x > 0 && itemNumber2 < array9[n].y)
					{
						GameData_Item data4 = Singleton<DataHub>.Get().GetData<GameData_Item>(array9[n].x);
						if (data4 != null)
						{
							array11[num6] = data4;
							array12[num6] = array9[n].y - itemNumber2;
							flag2 = false;
							num6++;
						}
					}
				}
				if (!flag2)
				{
					Singleton<DungeonDataManager>.Get().ShowEnterCostNotEnoughNotify(array11[0].ID, array12[0]);
				}
				else
				{
					int firstUsePoint = data3.firstUsePoint;
					flag2 = Singleton<ActivityCharacterManager>.Get().GetActTicket(data3.activityId).Item2 >= firstUsePoint;
					if (!flag2)
					{
						CommonUI.ShowFloatText(Localization.Get("UI_Activity_PointNotEnough"));
					}
				}
			}
			return flag2;
		}
		return false;
	}
}
