using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonPause : UIBase
{
	private static readonly int MAX_GOALS_NUM = 3;

	public static readonly int REST_TIME_MAX = 5940;

	public UILayoutTable uiLayout_panel;

	[Header("主线关卡")]
	public GameObject uiObj_drama;

	public UILabel uiLabel_chapterName;

	public UILabel uiLabel_dungeonNum;

	[Header("通用关卡")]
	public GameObject uiObj_general;

	public UILabel uiLabel_playName;

	public UILabel uiLabel_dungeonName;

	[Header("倒计时")]
	public UILabel uiLabel_timer;

	[Header("关卡条件")]
	public UILabel uiLabel_dungeonCondition;

	[Header("关卡目标")]
	public GameObject uiObj_goal;

	public GameObject uiObj_none;

	public Transform trans_goalNode;

	public UILayoutTable layoutTable_goal;

	[Header("关卡环境")]
	public GameObject uiObj_env;

	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable uiLayout_env;

	private DungeonContext _context;

	private GameData_Dungeon _dungeonData;

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	private bool _paused;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Dungeon_UpdateTime>(CallBack_UpdateTime);
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			if (MonoSingleton<DCombatFramePlayer>.Get().Paused)
			{
				_paused = true;
			}
			else
			{
				_paused = false;
				MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: false);
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			_context = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		refresh();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Dungeon_UpdateTime>(CallBack_UpdateTime);
		for (int i = 0; i < _listEnv.Count; i++)
		{
			UnityEngine.Object.Destroy(_listEnv.get_Item(i).gameObject);
		}
		_listEnv.Clear();
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		EnableCombat();
	}

	public void refresh()
	{
		_dungeonData = _context?.DungeonGameData;
		if (_dungeonData != null)
		{
			SetDungeonInfo();
			RefreshGoal();
			SetDungeonEnv();
			SetDungeonConditon();
			uiLayout_panel.Reposition();
		}
	}

	public void SetDungeonInfo()
	{
		if (_context == null || _dungeonData == null)
		{
			return;
		}
		if (_context.DungeonType == EnumDungeonType.Main || _dungeonData.subType == 22)
		{
			string text = string.Empty;
			string empty = string.Empty;
			bool flag = false;
			GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonData.ID);
			if (data != null)
			{
				GameData_DungeonChapter data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(data.chapterId);
				if (data2 != null)
				{
					text = data2.num;
					empty = data2.name;
					flag = true;
				}
			}
			else
			{
				GameData_DungeonDramaActivity data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(_dungeonData.ID);
				if (data3 != null)
				{
					GameData_DungeonChapterActivity data4 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(data3.chapterId);
					if (data4 != null)
					{
						text = data4.num;
						empty = data4.name;
						flag = true;
					}
				}
			}
			GLMisc.TryParseDungeonName(_dungeonData, out var num, out var text2);
			if (flag)
			{
				GLMisc.SetActive(uiObj_drama, in_enable: true);
				GLMisc.SetActive(uiObj_general, in_enable: false);
				GLMisc.SetText(uiLabel_chapterName, text + "：" + empty);
				GLMisc.SetText(uiLabel_dungeonNum, num);
			}
			else
			{
				GLMisc.SetActive(uiObj_drama, in_enable: false);
				GLMisc.SetActive(uiObj_general, in_enable: true);
				GLMisc.SetText(uiLabel_playName, GLMisc.GetDungeonTypeTitle((EnumLevelSubType)_dungeonData.subType));
				GLMisc.SetText(uiLabel_dungeonName, text2);
			}
		}
		else if (_context.DungeonType == EnumDungeonType.Abyss)
		{
			GLMisc.SetActive(uiObj_drama, in_enable: false);
			GLMisc.SetActive(uiObj_general, in_enable: true);
			GameData_AbyssStage abyssStageData = Singleton<AbyssManager>.Get().AbyssStageData;
			if (abyssStageData != null)
			{
				GLMisc.SetText(uiLabel_playName, GLMisc.StringText("UI_AbyssMapText" + abyssStageData.ChapterId));
				GLMisc.SetText(uiLabel_dungeonName, GLMisc.StringText("UI_AbyssAreaText" + abyssStageData.Area));
			}
		}
		else if (_context.DungeonType == EnumDungeonType.BountyEvent)
		{
			GLMisc.SetActive(uiObj_drama, in_enable: false);
			GLMisc.SetActive(uiObj_general, in_enable: true);
			Ctrl_BountyEvent controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>();
			if (controller.CurrentBountyEvent != null)
			{
				GameData_WantedDungeon data5 = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(controller.CurrentBountyEvent.wantedId);
				if (data5 != null)
				{
					GLMisc.SetText(uiLabel_dungeonName, GLMisc.StringText(data5.Name));
				}
			}
			GLMisc.SetText(uiLabel_playName, GLMisc.GetDungeonTypeTitle((EnumLevelSubType)_dungeonData.subType));
		}
		else
		{
			GLMisc.SetActive(uiObj_drama, in_enable: false);
			GLMisc.SetActive(uiObj_general, in_enable: true);
			GLMisc.SetText(uiLabel_playName, GLMisc.GetDungeonTypeTitle((EnumLevelSubType)_dungeonData.subType));
			GLMisc.TryParseDungeonName(_dungeonData, out var _, out var text3);
			GLMisc.SetText(uiLabel_dungeonName, text3);
		}
	}

	public void SetDungeonEnv()
	{
		List<int> list = new List<int>();
		if (_context.DungeonType == EnumDungeonType.BountyEvent)
		{
			ProtoData_BountyEvent currentBountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>().CurrentBountyEvent;
			if (currentBountyEvent != null)
			{
				int[] traits = currentBountyEvent.traits;
				for (int i = 0; i < traits.Length; i++)
				{
					GameData_WantedTraits data = Singleton<DataHub>.Get().GetData<GameData_WantedTraits>(traits[i]);
					if (data != null)
					{
						string[] array = data.StartBuffGroup.Split('|');
						for (int j = 0; j < array.Length; j++)
						{
							int.TryParse(array[j], out var result);
							list.Add(result);
						}
					}
				}
			}
		}
		else if (_dungeonData != null)
		{
			string[] array2 = _dungeonData.startBuffGroupPlayer.Split('|');
			string[] array3 = _dungeonData.startBuffGroupMonster.Split('|');
			for (int k = 0; k < array2.Length; k++)
			{
				if (!string.IsNullOrEmpty(array2[k]))
				{
					int.TryParse(array2[k], out var result2);
					list.Add(result2);
				}
			}
			for (int l = 0; l < array3.Length; l++)
			{
				if (!string.IsNullOrEmpty(array3[l]))
				{
					int.TryParse(array3[l], out var result3);
					list.Add(result3);
				}
			}
		}
		if (list.Count > 0)
		{
			GLMisc.SetActive(uiObj_env, in_enable: true);
			if (_listEnv.Count < list.Count)
			{
				for (int m = 0; m < list.Count; m++)
				{
					GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(m));
					if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
					{
						if (m < _listEnv.Count)
						{
							UINode_envDesc uINode_envDesc = _listEnv.get_Item(m);
							uINode_envDesc.RefreshData(data2.icon, data2.groupEffect);
							GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
						}
						else
						{
							UINode_envDesc uINode_envDesc2 = UnityEngine.Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
							uINode_envDesc2.RefreshData(data2.icon, data2.groupEffect);
							GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
							_listEnv.Add(uINode_envDesc2);
						}
					}
				}
			}
			else
			{
				for (int n = 0; n < _listEnv.Count; n++)
				{
					UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(n);
					if (n < list.Count)
					{
						GameData_BuffGroupEx data3 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(n));
						if (data3 != null && !string.IsNullOrEmpty(data3.groupEffect))
						{
							uINode_envDesc3.RefreshData(data3.icon, data3.groupEffect);
							GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: true);
						}
						else
						{
							GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
						}
					}
					else
					{
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
					}
				}
			}
			uiLayout_env.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_env, in_enable: false);
		}
	}

	public void SetDungeonConditon()
	{
		BattleTarget target = Singleton<DungeonDataManager>.Get().Target;
		if (target != null && target.data != null)
		{
			int extraParam = target.data.ExtraParam1;
			string extraStr = target.data.ExtraStr;
			string context = target.data.Context;
			switch (target.type)
			{
			case ExtraTarget.KillEnemy:
				if (extraParam != 0)
				{
					GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, _context.KillEnemy.ToString(), extraParam.ToString()));
				}
				else
				{
					GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, _context.KillEnemy.ToString()));
				}
				break;
			case ExtraTarget.SpentTime:
				if (extraParam != 0)
				{
					GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, Mathf.CeilToInt(_context.DungeonPassTime).ToString(), extraParam.ToString()));
				}
				else
				{
					GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, Mathf.CeilToInt(_context.DungeonPassTime).ToString()));
				}
				break;
			case ExtraTarget.CountDown:
				GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, Mathf.Max(0, Mathf.CeilToInt(extraParam - _context.DungeonPassTime)).ToString()));
				break;
			case ExtraTarget.CommonCounter:
				if (extraParam != 0)
				{
					GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, target.counter.ToString(), extraParam.ToString()));
				}
				else
				{
					GLMisc.SetText(uiLabel_dungeonCondition, context + ":" + GLMisc.StringText(extraStr, target.counter.ToString()));
				}
				break;
			case ExtraTarget.None:
				GLMisc.SetText(uiLabel_dungeonCondition, context);
				break;
			}
		}
		else
		{
			GLMisc.SetText(uiLabel_dungeonCondition, Localization.Get("UI_SortType_None"));
		}
	}

	public void CallBack_UpdateTime(float restTime)
	{
		int num = (int)Mathf.Ceil(restTime);
		if (num > REST_TIME_MAX || num < 0)
		{
			GLMisc.SetText(uiLabel_timer, "--:--");
			return;
		}
		if (num <= 30)
		{
			uiLabel_timer.color = CommonColor.C_FF5863;
		}
		else
		{
			uiLabel_timer.color = CommonColor.C_FFFFFF;
		}
		GLMisc.SetText(uiLabel_timer, (num / 60).ToString("00") + ":" + (num - num / 60 * 60).ToString("00"));
	}

	private void EnableCombat()
	{
		if (MonoSingleton<DCombatFramePlayer>.Valid() && !_paused)
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
		}
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: true);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public void CB_Retry()
	{
		if (_dungeonData != null && _dungeonData.subType == 14)
		{
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			bool flag = Singleton<RogueManager>.Get().CheckRogueTeamMemberAllDead();
			if (challengeBase != null && ((challengeBase.state != 6) | flag))
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueCantRetryBattle"));
				return;
			}
		}
		MonoSingleton<DungeonSwitchMgr>.Get().LevelAgain();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
	}

	public void CB_OnButtonClick_quit()
	{
		if (_dungeonData != null && _dungeonData.subType == 14)
		{
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			if (challengeBase != null && challengeBase.difficulty == 0)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueTeachLock7"));
				return;
			}
			if (challengeBase != null && challengeBase.state != 6)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
				MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
				return;
			}
			CommonUI.ShowCommonTips(GLMisc.StringText("UI_RogueText11"), null, () =>
			{
				Singleton<RogueManager>.Get().Proto_Rogue_battleFinish(0, 0, 0L, 0L, 0L, 1000L, 1000L, 1000L, (ProtoData_Rogue_challengeStart__base _challengeBase) =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
					MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
				});
			});
		}
		else
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
		}
	}

	public void CB_OnButtonClick_back()
	{
		PlayClickSound();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
	}

	public void CB_OnButtonClick_Setting()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Set });
		Singleton<SignalManager>.Get().Find<Signal_Set_SwitchToGamingMode>()?.Invoke();
	}

	private void PlayClickSound()
	{
		if (GetComponent<UISoundEffect>() != null)
		{
			GetComponent<UISoundEffect>().PlaySE();
		}
	}

	private void RefreshGoal()
	{
		if (_dungeonData != null)
		{
			if (_dungeonData.subType == 16)
			{
				Ctrl_BountyEvent controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>();
				if (controller.CurrentBountyEvent != null)
				{
					GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(controller.CurrentBountyEvent.wantedId);
					if (data != null && data.TalkId == 0)
					{
						GLMisc.SetActive(uiObj_goal, in_enable: true);
						GLMisc.SetActive(uiObj_none, in_enable: false);
						GLMisc.HideAllChild(layoutTable_goal.transform);
						int level = Singleton<PlayerManager>.Get().Master.Level;
						GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data.OutputType, level);
						if (wantedDifficultyReward == null)
						{
							return;
						}
						List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(DataMisc.GetWantedDifficultyStarReward(wantedDifficultyReward, controller.CurrentBountyEvent.grade));
						for (int i = 0; i < list.Count; i++)
						{
							UINode_DungeonPauseStar component = GLMisc.GetChildWithClone(layoutTable_goal.transform, i.ToString(), trans_goalNode).GetComponent<UINode_DungeonPauseStar>();
							if (component != null)
							{
								component.RefreshWantedGoal(i, list.get_Item(i).x);
								component.RefreshState(isReach: false);
							}
						}
						layoutTable_goal.Reposition();
						return;
					}
				}
				GLMisc.SetActive(uiObj_goal, in_enable: false);
				GLMisc.SetActive(uiObj_none, in_enable: true);
				return;
			}
			GameData_DungeonGeneral data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(_dungeonData.ID);
			if (data2 != null && data2.type != 10 && data2.type != 11)
			{
				GLMisc.SetActive(uiObj_goal, in_enable: true);
				GLMisc.SetActive(uiObj_none, in_enable: false);
				GLMisc.HideAllChild(layoutTable_goal.transform);
				List<int> list2 = data2.starCondition.ParseIntFromStr_noCache();
				for (int j = 0; j < list2.Count; j++)
				{
					GameData_DungeonStar data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(list2.get_Item(j));
					if (data3 != null)
					{
						UINode_DungeonPauseStar component2 = GLMisc.GetChildWithClone(layoutTable_goal.transform, j.ToString(), trans_goalNode).GetComponent<UINode_DungeonPauseStar>();
						if (component2 != null)
						{
							component2.RefreshGoal(data3);
							component2.RefreshState(isReach: false);
						}
					}
				}
				layoutTable_goal.Reposition();
			}
			else
			{
				GLMisc.SetActive(uiObj_goal, in_enable: false);
				GLMisc.SetActive(uiObj_none, in_enable: true);
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_goal, in_enable: false);
			GLMisc.SetActive(uiObj_none, in_enable: true);
		}
	}
}
