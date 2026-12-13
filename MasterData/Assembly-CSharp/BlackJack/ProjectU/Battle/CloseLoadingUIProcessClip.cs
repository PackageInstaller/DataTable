using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class CloseLoadingUIProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		LoadingUITask.StopLoadingUITask(OnCloseEnd);
	}

	private void OnCloseEnd()
	{
		if (Singleton<BattleManager>.Instance.GetState(EBattleStateType.MainBattleScene) is MainBattleState mainBattleState)
		{
			mainBattleState.TryShowConditionView(End);
		}
	}
}
