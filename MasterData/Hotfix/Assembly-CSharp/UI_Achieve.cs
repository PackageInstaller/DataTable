using System;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_Achieve : UIBase
{
	[Header("养成")]
	public UILabel label_growUpLeft;

	public UILabel label_growUpRight;

	public Transform trans_growUp;

	[Header("经历")]
	public UILabel label_experienceLeft;

	public UILabel label_experienceRight;

	public Transform trans_experience;

	[Header("战斗")]
	public UILabel label_battleLeft;

	public UILabel label_battleRight;

	public Transform trans_battle;

	[Header("特殊")]
	public UILabel label_specialLeft;

	public UILabel label_specialRight;

	public Transform trans_special;

	[Header("统计")]
	public UILabel label_total;

	public UILabel label_gold;

	public UILabel label_silver;

	public UILabel label_copper;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Achieve_RefreshProgresss>(InitAllProgress);
		Singleton<TaskManager>.Get().RefreshTaskDataOfType(EnumTaskType.Achieve, InitAllProgress);
		InitAllProgress();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Achieve_RefreshProgresss>(InitAllProgress);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Achieve", PrefabName);
	}

	private void InitAllProgress()
	{
		SetGrowUpProgress();
		SetBattleProgress();
		SetExperienceProgress();
		SetSpecialProgress();
		SetTotalInfo();
	}

	public void SetGrowUpProgress()
	{
		AchieveManager achieveManager = Singleton<AchieveManager>.Get();
		GLMisc.SetText(label_growUpLeft, achieveManager.GetAchieveCompletedCount(AchieveType.GrowUp).ToString());
		GLMisc.SetText(label_growUpRight, "/" + achieveManager.GetAchieveCount(AchieveType.GrowUp));
		bool active = Singleton<RedManager>.Get().CheckAchieveRewardCanGet(AchieveType.GrowUp);
		GLMisc.SetRedPoint(trans_growUp, active);
	}

	public void SetBattleProgress()
	{
		AchieveManager achieveManager = Singleton<AchieveManager>.Get();
		GLMisc.SetText(label_battleLeft, achieveManager.GetAchieveCompletedCount(AchieveType.Battle).ToString());
		GLMisc.SetText(label_battleRight, "/" + achieveManager.GetAchieveCount(AchieveType.Battle));
		bool active = Singleton<RedManager>.Get().CheckAchieveRewardCanGet(AchieveType.Battle);
		GLMisc.SetRedPoint(trans_battle, active);
	}

	public void SetExperienceProgress()
	{
		AchieveManager achieveManager = Singleton<AchieveManager>.Get();
		GLMisc.SetText(label_experienceLeft, achieveManager.GetAchieveCompletedCount(AchieveType.Experience).ToString());
		GLMisc.SetText(label_experienceRight, "/" + achieveManager.GetAchieveCount(AchieveType.Experience));
		bool active = Singleton<RedManager>.Get().CheckAchieveRewardCanGet(AchieveType.Experience);
		GLMisc.SetRedPoint(trans_experience, active);
	}

	public void SetSpecialProgress()
	{
		AchieveManager achieveManager = Singleton<AchieveManager>.Get();
		GLMisc.SetText(label_specialLeft, achieveManager.GetAchieveCompletedCount(AchieveType.Special).ToString());
		GLMisc.SetText(label_specialRight, "/" + achieveManager.GetAchieveCount(AchieveType.Special));
		bool active = Singleton<RedManager>.Get().CheckAchieveRewardCanGet(AchieveType.Special);
		GLMisc.SetRedPoint(trans_special, active);
	}

	public void SetTotalInfo()
	{
		AchieveManager achieveManager = Singleton<AchieveManager>.Get();
		int achievementCompleteCount = achieveManager.GetAchievementCompleteCount(AchieveQuality.Copper);
		int achievementCompleteCount2 = achieveManager.GetAchievementCompleteCount(AchieveQuality.Sliver);
		int achievementCompleteCount3 = achieveManager.GetAchievementCompleteCount(AchieveQuality.Gold);
		GLMisc.SetText(label_copper, achievementCompleteCount.ToString());
		GLMisc.SetText(label_silver, achievementCompleteCount2.ToString());
		GLMisc.SetText(label_gold, achievementCompleteCount3.ToString());
		GLMisc.SetText(label_total, (achievementCompleteCount + achievementCompleteCount2 + achievementCompleteCount3).ToString());
	}

	public void CB_ClickGrowUpBtn()
	{
		Singleton<AchieveManager>.Get().OpenAchieveListPanel(AchieveType.GrowUp);
	}

	public void CB_ClickBattleBtn()
	{
		Singleton<AchieveManager>.Get().OpenAchieveListPanel(AchieveType.Battle);
	}

	public void CB_ClickExperienceBtn()
	{
		Singleton<AchieveManager>.Get().OpenAchieveListPanel(AchieveType.Experience);
	}

	public void CB_ClickSpecialBtn()
	{
		Singleton<AchieveManager>.Get().OpenAchieveListPanel(AchieveType.Special);
	}

	private int GetProgressValue(float progress)
	{
		int num = (int)Math.Floor(progress * 100f);
		if (num == 0 && progress > 0f)
		{
			num = 1;
		}
		return num;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
