using Framework.Helper;
using Framework.Signal;
using Framework.State;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.GameStates;

public class InGameState : IState
{
	public string Name()
	{
		return GetType().Name;
	}

	public void OnEnter()
	{
		Singleton<PlayerManager>.Get().Master.StartStaminiaLoopCheck(0f);
		Singleton<SignalManager>.Get().Find<Signal_Task__CheckAutoComplete>()?.Invoke();
		if (Singleton<PlayerManager>.Get().Master != null)
		{
			_ = Singleton<PlayerManager>.Get().Master.UserID;
		}
	}

	public void Update()
	{
		Singleton<TaskManager>.Get().UpdateMe();
		Singleton<TutorialManager>.Get().UpdateMe();
		Singleton<SystemOpenManager>.Get().UpdateMe();
	}

	public void OnExit()
	{
		Singleton<TaskManager>.Get().ClearWaitCompleteList();
	}

	public void OnOverlap()
	{
	}

	public void OnResume()
	{
	}
}
