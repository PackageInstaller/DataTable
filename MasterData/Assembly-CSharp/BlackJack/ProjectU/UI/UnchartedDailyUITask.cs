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

	public UnchartedDailyUITask(string _1)
		: base(_1)
	{
	}

	protected sealed override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected sealed override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseParam(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected virtual void AnalyseParam(UIIntentCustom _1)
	{
		m_approachData = _1.GetClassParam<ItemGetApproachData>("approachData");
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
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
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
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.UnchartedSweepComplete, OnUnchartedSweepComplete);
	}

	private void OnUnchartedSweepComplete(int _1)
	{
		if (_1 == (int)secretsType && dailyUICtrl != null)
		{
			dailyUICtrl.RefreshResourceGroup();
			dailyUICtrl.RefreshTipState();
		}
	}

	private void OnStartBtnClicked(UnchartedDailyGroupItemInfo _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1.battleSceneId))
		{
			UnchartedUIUtility.SendStartSecretsDailyCopyNetTask(_1.secretsType, _1.id);
		}
	}

	protected virtual void OnSweepBtnClicked(UnchartedDailyGroupItemInfo _1)
	{
		UnchartedUIUtility.SendSweepSecretsDailyCopyNetTask(_1.secretsType, _1.id, m_approachData);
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

	protected virtual void OnStartOrSweepError(int _1)
	{
		CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
	}

	private void PauseAndReturnToPreUITask()
	{
		Pause();
		ReturnPrevUITask();
	}

	protected static void SetApproachData(UIIntentCustom _1, ItemGetApproachData _1)
	{
		_1.SetParam("approachData", _1);
	}

	protected abstract UnchartedGroupInfo GetCurGroupInfo();

	protected abstract void OnBindCtrl();

	protected abstract void OnClearCtrl();
}
