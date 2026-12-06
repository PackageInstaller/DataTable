using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_ActivityDungeonEntrance : UIBase
{
	private static readonly string CHAPTER_BG_PATH = "DungeonBg";

	private static readonly string CHAPTER_DIFF_NORMAL = "NORMAL";

	private static readonly string CHAPTER_DIFF_HARD = "HARD";

	public UITexture uiTexture_bg;

	public UILabel uiLabel_chapterName;

	public UILabel uiLabel_diff;

	public GameObject uiObj_finishReward;

	public UIWidget uiWidget_finishRewardUnreach;

	public UIWidget uiWidget_finishRewardReach;

	public UIWidget uiWidget_finishRewardGot;

	public Animation uiAnim_reward;

	public GameObject uiObj_lock;

	public UICtrl_activityDungeonEntranceList uiCtrl_dungeonList;

	public UILabel uiLabel_prog;

	public DEffect_Toggle deToggle_diff;

	private Ctrl_ActivityCharacter _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacter_Dungeon_RefreshStory>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacter_Dungeon_RequestCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacter_Dungeon_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacter_Dungeon_RefreshDiffLockState>(CallBack_RefreshDiffUnlock);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacter>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestStoryData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacter_Dungeon_RefreshStory>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacter_Dungeon_RequestCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacter_Dungeon_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacter_Dungeon_RefreshDiffLockState>(CallBack_RefreshDiffUnlock);
	}

	public void CB_ShowReward()
	{
		_ctrl.RP_ShowReward();
	}

	public void CB_CheckDetail()
	{
		CommonUI.ShowPageHelp(DataMisc.GetPageHelp(PrefabName));
	}

	public void CB_ToggleNormal()
	{
		_ctrl.RP_SwitchDiff(0, () =>
		{
			deToggle_diff.SwitchTo(0);
		});
	}

	public void CB_ToggleHard()
	{
		_ctrl.RP_SwitchDiff(1, () =>
		{
			deToggle_diff.SwitchTo(1);
		});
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
			uiCtrl_dungeonList.RefreshData(listDrama, chapter.chapterId, isSup: false);
			deToggle_diff.SwitchTo(chapter.diff, null, noSlideAnim: true);
		}
	}

	private void CallBack_RefreshCurrent(GameData_DungeonDramaActivity current, bool latest)
	{
		uiCtrl_dungeonList.FocusOnDungeon(current, latest, isSup: false);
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

	private void CallBack_RefreshDiffUnlock(bool unlock)
	{
		GLMisc.SetActive(uiObj_lock, !unlock);
	}
}
