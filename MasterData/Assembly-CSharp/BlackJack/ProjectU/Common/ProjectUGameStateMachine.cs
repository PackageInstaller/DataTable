namespace BlackJack.ProjectU.Common;

public class ProjectUGameStateMachine : Singleton<ProjectUGameStateMachine>
{
	public enum E_GAMESTATE
	{
		E_NONE,
		E_ENTRY,
		E_LOGIN,
		E_WORLDMAP,
		E_CAMP,
		E_BATTLE,
		E_LOADING
	}

	private E_GAMESTATE _0024XVA;

	private E_GAMESTATE _0024yVA;

	protected override void Init()
	{
		Debug.Log("[ProjectUGameStateMachine] Init!");
		base.Init();
	}

	public void _0024COb(E_GAMESTATE _1)
	{
		if (_0024XVA != _1)
		{
			_0024yVA = _0024XVA;
			_0024XVA = _1;
			Singleton<EventManager>.Instance._0024SNb(EventID.GameState_Change, _0024XVA, _0024yVA);
			Debug.Log($"[ProjectUGameStateMachine] Change State From {_0024yVA} To {_0024XVA}");
		}
	}

	public E_GAMESTATE _0024dOb()
	{
		return _0024XVA;
	}

	public E_GAMESTATE _0024DOb()
	{
		return _0024yVA;
	}
}
