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

	private E_GAMESTATE _0024OXA;

	private E_GAMESTATE _0024pXA;

	protected override void Init()
	{
		Debug.Log("[ProjectUGameStateMachine] Init!");
		base.Init();
	}

	public void _0024gOb(E_GAMESTATE _1)
	{
		if (_0024OXA != _1)
		{
			_0024pXA = _0024OXA;
			_0024OXA = _1;
			Singleton<EventManager>.Instance._0024wNb(EventID.GameState_Change, _0024OXA, _0024pXA);
			Debug.Log($"[ProjectUGameStateMachine] Change State From {_0024pXA} To {_0024OXA}");
		}
	}

	public E_GAMESTATE _0024GOb()
	{
		return _0024OXA;
	}

	public E_GAMESTATE _0024hOb()
	{
		return _0024pXA;
	}
}
