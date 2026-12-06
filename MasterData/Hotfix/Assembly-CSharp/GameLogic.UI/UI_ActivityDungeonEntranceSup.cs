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
using UnityEngine;

namespace GameLogic.UI;

public class UI_ActivityDungeonEntranceSup : UIBase
{
	private static readonly string CHAPTER_BG_PATH = "DungeonBg";

	private static readonly string CHAPTER_DIFF_NORMAL = "NORMAL";

	private static readonly string CHAPTER_DIFF_HARD = "HARD";

	public UITexture uiTexture_bg;

	public UILabel uiLabel_chapterName;

	public UILabel uiLabel_diff;

	public UILabel uiLabel_prog;

	public GameObject uiObj_finishReward;

	public UIWidget uiWidget_finishRewardUnreach;

	public UIWidget uiWidget_finishRewardReach;

	public UIWidget uiWidget_finishRewardGot;

	public Animation uiAnim_reward;

	public GameObject uiObj_goto;

	public GameObject uiObj_lock;

	public UILabel uiLabel_lock;

	public UILabel uiLabel_goto;

	public Transform trans_red;

	public UIInst_TRStamia uiInst_trStamia;

	public UICtrl_activityDungeonEntranceList uiCtrl_dungeonList;

	private Ctrl_ActivityCharacterSup _ctrl;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshStory>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RequestCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshDiffLockState>(CallBack_RefreshGoto);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DungeonNormalOtherRed>(CallBack_RefreshOtherRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterSup>();
		uiInst_trStamia.Init();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestStoryData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshStory>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RequestCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Dungeon_RefreshDiffLockState>(CallBack_RefreshGoto);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DungeonNormalOtherRed>(CallBack_RefreshOtherRed);
		uiInst_trStamia.Term();
	}

	public void CB_ShowReward()
	{
		_ctrl.RP_ShowReward();
	}

	public void CB_CheckDetail()
	{
		CommonUI.ShowPageHelp(DataMisc.GetPageHelp(PrefabName));
	}

	public void CB_Goto()
	{
		_ctrl.RP_SwitchPreOrNext();
	}

	private void CallBack_RefreshData(GameData_DungeonChapterActivity chapter, List<GameData_DungeonDramaActivity> listDrama)
	{
		if (chapter != null)
		{
			uiTexture_bg.mainTexture = GLMisc.LoadUITexture(chapter.pic, CHAPTER_BG_PATH);
			uiLabel_chapterName.text = chapter.name;
			if (chapter.diff == 0)
			{
				uiLabel_diff.text = CHAPTER_DIFF_NORMAL;
				uiLabel_diff.color = GLMisc.Color(133, 215, 229, 200);
			}
			else
			{
				uiLabel_diff.text = CHAPTER_DIFF_HARD;
				uiLabel_diff.color = GLMisc.Color(255, 0, 0, 200);
			}
			uiCtrl_dungeonList.RefreshData(listDrama, chapter.chapterId, isSup: true);
		}
	}

	private void CallBack_RefreshCurrent(GameData_DungeonDramaActivity current, bool latest)
	{
		uiCtrl_dungeonList.FocusOnDungeon(current, latest, isSup: true);
	}

	private void CallBack_RefreshReward(int current, int max, int state)
	{
		uiLabel_prog.text = current + "/" + max;
		GLMisc.SetActive(uiObj_finishReward, enabled);
		uiWidget_finishRewardUnreach.alpha = ((state == 0) ? 1 : 0);
		uiWidget_finishRewardReach.alpha = ((state == 1) ? 1 : 0);
		uiWidget_finishRewardGot.alpha = ((state == 2) ? 1 : 0);
		if (state == 1)
		{
			uiAnim_reward.Play();
		}
		else
		{
			uiAnim_reward.Stop();
		}
	}

	private void CallBack_RefreshGoto(GameData_DungeonChapterActivity other)
	{
		GameData_DungeonChapterActivityEx gameData_DungeonChapterActivityEx = null;
		if (other != null)
		{
			gameData_DungeonChapterActivityEx = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivityEx>(other.ID);
		}
		if (gameData_DungeonChapterActivityEx != null)
		{
			GLMisc.SetActive(uiObj_goto, in_enable: true);
			uiLabel_goto.text = other.name;
			int num = 0;
			if (!string.IsNullOrEmpty(other.preDungeon))
			{
				List<int> list = new List<int>();
				string[] array = other.preDungeon.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(array[i]))
					{
						int.TryParse(array[i], out var result);
						if (result != 0)
						{
							list.Add(result);
						}
					}
				}
				if (list.Count > 0)
				{
					for (int j = 0; j < list.Count; j++)
					{
						if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(list.get_Item(j)))
						{
							num = list.get_Item(j);
							break;
						}
					}
				}
			}
			double totalSeconds = Misc.TimeStringDataTime(gameData_DungeonChapterActivityEx.startDate).Subtract(Misc.GetServerTime_dt()).TotalSeconds;
			if (totalSeconds > 0.0)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(totalSeconds);
				GLMisc.SetActive(uiObj_lock, in_enable: true);
				uiLabel_lock.text = string.Format(Localization.Get("UI_DaiBi_DungeonOpenD"), Mathf.CeilToInt((float)timeSpan.TotalDays));
				uiLabel_lock.color = CommonColor.C_EB0000;
			}
			else if (num > 0)
			{
				if (Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(num) != null)
				{
					GLMisc.SetActive(uiObj_lock, in_enable: true);
					uiLabel_lock.color = CommonColor.C_EB0000;
					uiLabel_lock.text = Localization.Get("CS_AutoExportText76");
				}
				else
				{
					GLMisc.SetActive(uiObj_lock, in_enable: false);
					uiLabel_lock.text = "---";
					uiLabel_lock.color = CommonColor.C_FFFFFF;
				}
			}
			else
			{
				GLMisc.SetActive(uiObj_lock, in_enable: false);
				uiLabel_lock.text = "---";
				uiLabel_lock.color = CommonColor.C_FFFFFF;
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_goto, in_enable: false);
		}
	}

	private void CallBack_RefreshOtherRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityDungeonSupRewardRed();
		GLMisc.SetRedPoint(trans_red, active);
	}
}
