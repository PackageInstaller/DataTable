using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;
using GameLogic.UI;

namespace GameLogic.Controller;

public class Ctrl_DailySign : UIController<DailySignModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		FlushData_RefreshMonthlyReward();
		FlushData_RefreshDailySign();
	}

	private void FlushData_RefreshMonthlyReward()
	{
		int monthlyCardRestDay = Singleton<SignRewardManager>.Get().MonthlyCardRestDay;
		bool monthlyCardActive = Singleton<SignRewardManager>.Get().MonthlyCardActive;
		Singleton<SignalManager>.Get().Find<Signal_Flush_DailySign_RefreshMonthlyReward>()?.Invoke(Model.MonthlyRewards, monthlyCardRestDay, monthlyCardActive);
	}

	private void FlushData_RefreshDailySign()
	{
		RefreshDailySign();
	}

	private void RefreshDailySign()
	{
		int signCount = Singleton<SignRewardManager>.Get().SignCount;
		List<RewardGet> signStage = Model.GetSignStage(signCount, out var listSign);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DailySign_RefreshDailySignReward>()?.Invoke(listSign, signStage, signCount);
	}
}
