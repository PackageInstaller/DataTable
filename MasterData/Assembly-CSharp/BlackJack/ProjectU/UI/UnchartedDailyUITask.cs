using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public abstract class UnchartedDailyUITask : UITask
{
	protected ItemGetApproachData m_approachData;

	protected abstract SecretsCopyType secretsType { get; }

	protected abstract UnchartedDailyUIController dailyUICtrl { get; }

	public UnchartedDailyUITask(string p1)
		: base(p1)
	{
	}

	protected sealed override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected sealed override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected virtual void AnalyseParam(UIIntentCustom p1)
	{
		m_approachData = p1.GetClassParam<ItemGetApproachData>("approachData");
	}

	protected sealed override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		OnBindCtrl();
		RegisterListener();
	}

	protected sealed override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnregisterListener();
		OnClearCtrl();
	}

	protected virtual void RegisterListener()
	{
		if (dailyUICtrl != null)
		{
			dailyUICtrl.actionOnStartBtnClicked = OnStartBtnClicked;
			dailyUICtrl.actionOnSweepBtnClicked = OnSweepBtnClicked;
			dailyUICtrl.actionOnReturnBtnClicked = OnReturnBtnClicked;
			dailyUICtrl.actionOnExplainBtnClicked = OnExplainBtnClicked;
			dailyUICtrl.actionOnTeamButtonClick = OnTeamBtnClicked;
			dailyUICtrl.actionOnStartOrSweepError = OnStartOrSweepError;
			dailyUICtrl.actionOnQuickButtonClick = OnQuickBtnClick;
		}
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
	}

	protected virtual void UnregisterListener()
	{
		if (dailyUICtrl != null)
		{
			dailyUICtrl.actionOnStartBtnClicked = null;
			dailyUICtrl.actionOnSweepBtnClicked = null;
			dailyUICtrl.actionOnReturnBtnClicked = null;
			dailyUICtrl.actionOnExplainBtnClicked = null;
			dailyUICtrl.actionOnTeamButtonClick = null;
			dailyUICtrl.actionOnStartOrSweepError = null;
			dailyUICtrl.actionOnQuickButtonClick = null;
		}
		Singleton<EventManager>.Instance._0024zob<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
	}

	private void OnUnchartedSweepComplete(int p1)
	{
		if (p1 == (int)secretsType && dailyUICtrl != null)
		{
			dailyUICtrl.RefreshResourceGroup();
			dailyUICtrl.RefreshTipState();
		}
	}

	private void OnStartBtnClicked(UnchartedDailyGroupItemInfo p1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, p1.battleSceneId))
		{
			UnchartedUIUtility.SendStartSecretsDailyCopyNetTask(p1.secretsType, p1.id);
		}
	}

	protected virtual void OnSweepBtnClicked(UnchartedDailyGroupItemInfo p1)
	{
		UnchartedUIUtility.SendSweepSecretsDailyCopyNetTask(p1.secretsType, p1.id, m_approachData);
	}

	private void OnReturnBtnClicked()
	{
		if (dailyUICtrl != null)
		{
			dailyUICtrl.PlayClose(PauseAndReturnToPreUITask);
		}
		else
		{
			PauseAndReturnToPreUITask();
		}
	}

	private void OnExplainBtnClicked()
	{
		FunctionDescUITask.StartTask(UnchartedUIUtility.AdaptGameFunctionType(secretsType));
	}

	private void OnTeamBtnClicked()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			Pause();
			TeamSelectUITask.StartTask(m_currIntent, GetCurGroupInfo(), CommonUITask.Instance.HideFadeOutLoadingFadeIn);
		});
	}

	private void OnQuickBtnClick()
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	protected virtual void OnStartOrSweepError(int p1)
	{
		CommonUtility.ShowErroCodesStringInfoAndSpecial(p1);
	}

	private void PauseAndReturnToPreUITask()
	{
		Pause();
		ReturnPrevUITask();
	}

	protected static void SetApproachData(UIIntentCustom p1, ItemGetApproachData p2)
	{
		p1.SetParam("approachData", p2);
	}

	protected abstract UnchartedGroupInfo GetCurGroupInfo();

	protected abstract void OnBindCtrl();

	protected abstract void OnClearCtrl();
}
