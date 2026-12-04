using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class MatchPrepareSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, ILeaveStateSystem
{
	public void EnterState()
	{
		if (_gameStateComp.CurrentRound <= 1 && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleEnterGameNotifyPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleEnterGameNotifyPanelController");
		}
	}

	public void LeaveState()
	{
		if (_gameStateComp.CurrentRound <= 1 && MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleEnterGameNotifyPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("BattleEnterGameNotifyPanelController");
		}
	}
}
