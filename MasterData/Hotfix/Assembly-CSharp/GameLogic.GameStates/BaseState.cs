using Framework.Helper;
using Framework.State;
using GameLogic.GameModules.OnlineModule;
using UnityEngine;

namespace GameLogic.GameStates;

public class BaseState : IState
{
	public string Name()
	{
		return GetType().Name;
	}

	public void OnEnter()
	{
		MonoSingleton<VGMain>.Get().Run();
		Singleton<StateManager>.Get().PushState<LoginState>();
	}

	public void Update()
	{
		GameTimer.Update(Time.unscaledDeltaTime);
		SmoothUpdator.Update();
		Singleton<GameOnlineManager>.Get().UpdateSockets();
	}

	public void OnExit()
	{
	}

	public void OnOverlap()
	{
	}

	public void OnResume()
	{
	}
}
