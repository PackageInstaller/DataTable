using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_DungeonEntrance : UIBase
{
	private static readonly string CHAPTER_BG_PATH = "DungeonBg";

	private static readonly string CHAPTER_DIFF_NORMAL = "NORMAL";

	private static readonly string CHAPTER_DIFF_HARD = "HARD";

	public UIInst_TRStamia uiInst_stamia;

	public UITexture uiTexture_bg;

	public UILabel uiLabel_chapterNum;

	public UILabel uiLabel_chapterName;

	public UILabel uiLabel_diff;

	public GameObject uiObj_finishReward;

	public UIWidget uiWidget_finishRewardUnreach;

	public UIWidget uiWidget_finishRewardReach;

	public UIWidget uiWidget_finishRewardGot;

	public Animation uiAnim_reward;

	public GameObject uiObj_holdUpTips;

	public UICtrl_dungeonEntranceList uiCtrl_dungeonList;

	public UILabel uiLabel_prog;

	public GameObject uiObj_eclipseBtn;

	private Ctrl_DungeonEntrance _ctrl;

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
		uiInst_stamia.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_RequestData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_RequestCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_MainLine_RefreshHoldUp>(CallBack_RefreshHoldUp);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonEntrance>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void DiscardSlide()
	{
		base.DiscardSlide();
	}

	public override void Term()
	{
		base.Term();
		uiInst_stamia.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_RequestData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_RequestCurrent>(CallBack_RefreshCurrent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_RefreshReward>(CallBack_RefreshReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_MainLine_RefreshHoldUp>(CallBack_RefreshHoldUp);
	}

	public void CB_ShowReward()
	{
		_ctrl.RP_ShowReward();
	}

	public void CB_HoldUpTask()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_HoldUpTaskList });
	}

	public void CB_CheckDetail()
	{
		CommonUI.ShowPageHelp(DataMisc.GetPageHelp(PrefabName));
	}

	public void CB_OpenEclipse()
	{
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EclipseEntrance>();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EclipseEntrance });
	}

	private void CallBack_RefreshData(GameData_DungeonChapter chapter, List<GameData_DungeonDrama> listDrama)
	{
		if (chapter != null)
		{
			uiTexture_bg.mainTexture = GLMisc.LoadUITexture(chapter.pic + "_" + chapter.diff, CHAPTER_BG_PATH);
			uiLabel_chapterNum.text = chapter.num;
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
			GLMisc.SetActive(uiObj_eclipseBtn, chapter.chapterId != 1);
			uiCtrl_dungeonList.RefreshData(listDrama, chapter.chapterId);
		}
	}

	private void CallBack_RefreshHoldUp()
	{
		uiCtrl_dungeonList.RefreshHoldUp();
		RefreshHoldUpTips();
	}

	private void CallBack_RefreshCurrent(GameData_DungeonDrama current, bool latest)
	{
		uiCtrl_dungeonList.FocusOnDungeon(current, latest);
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

	private void RefreshHoldUpTips()
	{
		if (Singleton<HoldUpManager>.Get().HoldUpTaskList != null && Singleton<HoldUpManager>.Get().HoldUpTaskList.Count > 0)
		{
			GLMisc.SetActive(uiObj_holdUpTips, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_holdUpTips, in_enable: false);
		}
	}
}
