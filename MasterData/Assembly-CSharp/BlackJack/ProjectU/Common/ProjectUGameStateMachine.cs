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

	private E_GAMESTATE _0024myA;

	private E_GAMESTATE _0024MyA;

	protected override void Init()
	{
		Debug.Log("[ProjectUGameStateMachine] Init!");
		base.Init();
	}

	public void _0024Npb(E_GAMESTATE p1)
	{
		if (_0024myA != p1)
		{
			_0024MyA = _0024myA;
			_0024myA = p1;
			Singleton<EventManager>.Instance._0024cOb(EventID.GameState_Change, _0024myA, _0024MyA);
			Debug.Log($"[ProjectUGameStateMachine] Change State From {_0024MyA} To {_0024myA}");
		}
	}

	public E_GAMESTATE _0024opb()
	{
		return _0024myA;
	}

	public E_GAMESTATE _0024Opb()
	{
		return _0024MyA;
	}
}
