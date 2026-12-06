using Framework.Helper;
using Framework.State;

namespace GameLogic.GameStates;

public class LoginState : IState
{
	public string Name()
	{
		return GetType().Name;
	}

	public void OnEnter()
	{
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(0);
	}

	public void Update()
	{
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
