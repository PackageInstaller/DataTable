using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.Model;

namespace GameLogic.Controller;

public class Ctrl_CharacterSign : UIController<CharacterSignModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RequestData()
	{
		Model.InitData();
		FlushData_RefreshSignReward();
		FlushData_RefreshStageReward();
		FlushData_RefreshStageState();
	}

	public void Proto_RequestSign(int day)
	{
		Singleton<SignRewardManager>.Get().Proto_RequestCharacterSign(day);
	}

	public void Proto_RequestStageReward(int day)
	{
		Singleton<SignRewardManager>.Get().Proto_RequestCharacterSignStage(day);
	}

	private void FlushData_RefreshSignReward()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_CharacterSign_RefreshSignReward>()?.Invoke();
	}

	private void FlushData_RefreshStageReward()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_CharacterSign_RefreshStageReward>()?.Invoke(Model.StageRewards);
	}

	private void FlushData_RefreshStageState()
	{
		int extraSignCount = Singleton<SignRewardManager>.Get().ExtraSignCount;
		List<int> extraSignStageReward = Singleton<SignRewardManager>.Get().ExtraSignStageReward;
		Singleton<SignalManager>.Get().Find<Signal_Flush_CharacterSign_RefreshStageState>()?.Invoke(extraSignCount, extraSignStageReward);
	}
}
