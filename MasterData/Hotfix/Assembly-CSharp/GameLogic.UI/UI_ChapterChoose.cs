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

public class UI_ChapterChoose : UIBase
{
	private static readonly string DIFF_STATE = "Diff";

	[Header("章节列表")]
	public UICtrl_chapterChooseList uiCtrl_chapterList;

	[Header("章节编号")]
	public UILabel uiLabel_chapterNum;

	[Header("章节名称")]
	public UILabel uiLabel_chapterName;

	[Header("箭头")]
	public GameObject uiObj_left;

	public GameObject uiObj_right;

	[Header("难度模式")]
	public DEffect_Toggle de_diff;

	[Header("小红点")]
	public Transform uiTrans_red;

	[Header("HoldUp")]
	public GameObject uiObj_holdUpTips;

	private Ctrl_ChapterChoose _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chapter_UpdateChapterList>(CallBack_RefreshChapterList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chapter_UpdateChapterInfo>(CallBack_RefreshChapterInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chapter_UpdateChapterDiff>(CallBack_RefreshChapterDiff);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chapter_FocusCurrent>(CallBack_FocusCurrent);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Chapter_HoldUpShow>(CallBack_ShowHoldUpTips);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ChapterChoose>();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_AutoExportText286", PrefabName);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chapter_UpdateChapterList>(CallBack_RefreshChapterList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chapter_UpdateChapterInfo>(CallBack_RefreshChapterInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chapter_UpdateChapterDiff>(CallBack_RefreshChapterDiff);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chapter_FocusCurrent>(CallBack_FocusCurrent);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Chapter_HoldUpShow>(CallBack_ShowHoldUpTips);
	}

	public void CB_NormalMode()
	{
		_ctrl.RP_ChooseDiff(0);
		de_diff.SwitchTo(0);
	}

	public void CB_HardMode()
	{
		_ctrl.RP_ChooseDiff(1);
		de_diff.SwitchTo(1);
	}

	public void CB_MovePre()
	{
		uiCtrl_chapterList.MovePre();
	}

	public void CB_MoveNext()
	{
		uiCtrl_chapterList.MoveNext();
	}

	public void CB_HoldUpTask()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_HoldUpTaskList });
	}

	private void CallBack_RefreshChapterList(List<CompChapter> listChapter)
	{
		uiCtrl_chapterList.RefreshData(this, listChapter);
	}

	private void CallBack_RefreshChapterInfo(GameData_DungeonChapter data, int current, int max)
	{
		if (data != null)
		{
			uiLabel_chapterNum.text = data.num;
			uiLabel_chapterName.text = data.name;
		}
		GLMisc.SetActive(uiObj_left, current > 0);
		GLMisc.SetActive(uiObj_right, current < max - 1);
		if (data != null)
		{
			bool active = Singleton<RedManager>.Get().CheckDungeonRewardRed(data.ID);
			GLMisc.SetRedPoint(uiTrans_red, active);
		}
		else
		{
			GLMisc.SetRedPoint(uiTrans_red, active: false);
		}
	}

	private void CallBack_RefreshChapterDiff(int diff)
	{
		SetAnimState(DIFF_STATE, diff);
		de_diff.SwitchTo((diff == 1) ? 1 : 0, null, noSlideAnim: true);
	}

	private void CallBack_FocusCurrent(GameData_DungeonChapter data)
	{
		if (data != null)
		{
			uiCtrl_chapterList.FocusOnCurrent(data);
		}
	}

	private void CallBack_ShowHoldUpTips(bool isShowTips)
	{
		GLMisc.SetActive(uiObj_holdUpTips, isShowTips);
	}
}
