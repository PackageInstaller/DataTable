using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;

namespace CSnap.Client;

public class ClientPVERoundPrepareSpawnSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, IExecuteSystem, ILeaveStateSystem
{
	private bool _isWaitOpenTimeLine;

	public void EnterState()
	{
		if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleWarmUpTimePanelController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleWarmUpTimePanelController");
		}
		InitAppearingTimeLine();
		GetWorld().GetService<IMessageSystem>("MessageService").AddListenerCB(5504u, InitAppearingTimeLine);
	}

	public void LeaveState()
	{
		GetWorld().GetService<IMessageSystem>("MessageService").RemoveListenerCB(5504u, InitAppearingTimeLine);
	}

	private void InitAppearingTimeLine()
	{
		_isWaitOpenTimeLine = false;
		if (GameConfigManager.GetCurSingleGameConfigData(GetWorld()).AppearingTimeLineId > 0)
		{
			if (IsReadyToPlay())
			{
				PlayTimeLine();
			}
			else
			{
				_isWaitOpenTimeLine = true;
			}
		}
	}

	public void Execute()
	{
		if (_isWaitOpenTimeLine && IsReadyToPlay())
		{
			_isWaitOpenTimeLine = false;
			PlayTimeLine();
		}
	}

	private bool IsReadyToPlay()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6 && CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsAllPanelOpen)
		{
			return GetWorld().GetSingletonEntity().HasTag(1);
		}
		return false;
	}

	private void PlayTimeLine()
	{
		int appearingTimeLineId = GameConfigManager.GetCurSingleGameConfigData(GetWorld()).AppearingTimeLineId;
		if (appearingTimeLineId > 0)
		{
			GetWorld().GetService<TimeLineService>("TimeLineService").CreateTimeLine(GetWorld(), appearingTimeLineId);
		}
	}
}
