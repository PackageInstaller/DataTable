using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_CircuitActivity : UIController<CircuitActivityModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RequestData()
	{
		Model.InitData();
		FlushData_RefreshEndTime();
		FlushData_RefreshCircuitChapter();
		FlushData_RefreshCircuitReward();
	}

	private void FlushData_RefreshEndTime()
	{
		if (Model.ActivityData != null)
		{
			DateTime endDate = Misc.Timestamp2DateTime(Model.ActivityData.EndTimestamp);
			Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitActivity_RefreshEndTime>()?.Invoke(endDate);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitActivity_RefreshEndTime>()?.Invoke(new DateTime(0L));
		}
	}

	private void FlushData_RefreshCircuitChapter()
	{
		List<int> list = new List<int>();
		List<GameData_Circuit> list2 = new List<GameData_Circuit>();
		for (int i = 0; i < Model.CircuitDataList.Count; i++)
		{
			GameData_Circuit gameData_Circuit = Model.CircuitDataList.get_Item(i);
			if (gameData_Circuit.Type != 1)
			{
				list2.Add(gameData_Circuit);
				if (CheckCircuitChapterIsLock(gameData_Circuit))
				{
					list.Add(1);
				}
				else
				{
					list.Add(0);
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitActivity_RefreshChapter>()?.Invoke(list2, list);
	}

	private void FlushData_RefreshCircuitReward()
	{
		bool hasReward = Singleton<RedManager>.Get().CheckCircuitChapterRewardCanGet();
		Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitActivity_RefreshRotateReward>()?.Invoke(hasReward);
	}

	public void RP_EnterCircuitChapter(GameData_Circuit circuit)
	{
		if (circuit == null)
		{
			return;
		}
		if (CheckCircuitChapterIsLock(circuit))
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(circuit.OpenCondition);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).x == 1)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_CircuitActivityText2", list.get_Item(i).y.ToString()));
					break;
				}
			}
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CircuitEntrance });
			List<GameData_CircuitDungeon> circuitDungeons = DataMisc.GetCircuitDungeons(circuit.ID);
			Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitEntrance_RefreshPanel>()?.Invoke(circuitDungeons);
		}
	}

	public void RP_EnterCircuitDungeon(GameData_CircuitDungeon dungeon)
	{
		if (dungeon != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CircuitDungeon });
			Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitDungeon_RefreshPanel>()?.Invoke(dungeon);
		}
	}

	public void RP_OpenCircuitReward()
	{
		if (Model.CircuitDataList != null && Model.CircuitDataList.Count != 0)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CircuitReward });
			Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitReward_RefreshPanel>()?.Invoke(Model.CircuitDataList);
			FlushData_RefreshEndTime();
		}
	}

	public void RP_GetChapterReward(int chapterId)
	{
		if (CheckActivityOpen())
		{
			Singleton<ActivityManager>.Get().proto_ActivityCircuit_ChapterReawrd(new List<int> { chapterId }, () =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitReward_RefreshPanel>()?.Invoke(Model.CircuitDataList);
				FlushData_RefreshCircuitReward();
			});
		}
	}

	public void RP_OneKeyGetChapterReward()
	{
		if (Model.CircuitDataList == null || !CheckActivityOpen())
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < Model.CircuitDataList.Count; i++)
		{
			GameData_Circuit gameData_Circuit = Model.CircuitDataList.get_Item(i);
			bool flag = Singleton<ActivityManager>.Get().CheckCircuitChapterRewardGot(gameData_Circuit.ID);
			bool flag2 = ((gameData_Circuit.Type == 0) ? Singleton<ActivityManager>.Get().CheckCircuitChapterFinish(gameData_Circuit.ID) : Singleton<ActivityManager>.Get().CheckCircuitChapterAllFinish(gameData_Circuit.ActivityId));
			if (!flag & flag2)
			{
				list.Add(gameData_Circuit.ID);
			}
		}
		if (list.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_RotateActivtyRewardText4"));
			return;
		}
		Singleton<ActivityManager>.Get().proto_ActivityCircuit_ChapterReawrd(list, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitReward_RefreshPanel>()?.Invoke(Model.CircuitDataList);
			FlushData_RefreshCircuitChapter();
			FlushData_RefreshCircuitReward();
		});
	}

	public void RP_LinkSuccess(GameData_CircuitDungeon circuitDungeon, Dictionary<int, List<UINode_CircuitCell>> dictSuccessCellList)
	{
		if (circuitDungeon == null || !CheckActivityOpen())
		{
			return;
		}
		if (Singleton<ActivityManager>.Get().CheckCircuitDungeonRewardGot(circuitDungeon.ID))
		{
			CommonUI.ShowConfirmTips(GLMisc.StringText("UI_CircuitActivityText3"), null, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_CircuitDungeon });
			});
			return;
		}
		if (circuitDungeon.StepCondition > 0)
		{
			int num = 0;
			foreach (KeyValuePair<int, List<UINode_CircuitCell>> dictSuccessCell in dictSuccessCellList)
			{
				num += dictSuccessCell.Value.Count - 1;
			}
			if (num > circuitDungeon.StepCondition)
			{
				CommonUI.ShowConfirmTips(GLMisc.StringText("UI_CircuitActivityText4"), null);
				return;
			}
		}
		int chapterId = circuitDungeon.ChapterId;
		int dungeonId = circuitDungeon.ID;
		Singleton<ActivityManager>.Get().proto_ActivityCircuit_DungeonReawrd(dungeonId, () =>
		{
			List<GameData_CircuitDungeon> circuitDungeons = DataMisc.GetCircuitDungeons(chapterId);
			for (int i = 0; i < circuitDungeons.Count; i++)
			{
				if (circuitDungeons.get_Item(i).ID == dungeonId)
				{
					if (i == circuitDungeons.Count - 1)
					{
						CommonUI.ShowCommonTips(GLMisc.StringText("UI_CircuitActivityText5", (i + 1).ToString(), circuitDungeons.Count.ToString()), null, () =>
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_CircuitDungeon });
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_CircuitEntrance });
						});
					}
					else
					{
						GameData_CircuitDungeon nextData = circuitDungeons.get_Item(i + 1);
						CommonUI.ShowCommonTips(GLMisc.StringText("UI_CircuitActivityText6", (i + 1).ToString(), circuitDungeons.Count.ToString(), (circuitDungeons.Count - i - 1).ToString()), null, () =>
						{
							Singleton<SignalManager>.Get().Find<Signal_Flush_CircuitDungeon_RefreshPanel>()?.Invoke(nextData);
						}, () =>
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_CircuitDungeon });
						});
					}
				}
			}
			FlushData_RefreshCircuitChapter();
			FlushData_RefreshCircuitReward();
		});
	}

	private bool CheckActivityOpen()
	{
		if (Model.ActivityData == null)
		{
			return false;
		}
		Model.ActivityData.RefreshStatus();
		if (!Model.ActivityData.IsOpen)
		{
			CommonUI.ShowConfirmTips(GLMisc.StringText("UI_Activity_End"), null, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
			});
			return false;
		}
		return true;
	}

	private bool CheckCircuitChapterIsLock(GameData_Circuit circuit)
	{
		if (circuit != null)
		{
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(circuit.OpenCondition);
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).x == 1 && !Singleton<ActivityManager>.Get().CheckCircuitChapterFinish(list.get_Item(i).y))
				{
					return true;
				}
			}
		}
		return false;
	}
}
