using System;
using CustomGamePlay;
using Main.Client;

namespace CSnap.Client;

public class GameStateMgr : MonoSingleton<GameStateMgr>
{
	private GameStateControl _gameStateControl = new GameStateControl();

	public void SetGameState<T>() where T : GameState
	{
		if (_gameStateControl.NewEstate != 7)
		{
			_gameStateControl.SetGameState<T>();
		}
	}

	public void SetGameState(string assemblyName, string className)
	{
		_gameStateControl.SetGameState(assemblyName, className);
	}

	public void SetGameState<T>(GameStateAdditional additionals) where T : GameState
	{
		_gameStateControl.SetGameState<T>(additionals);
	}

	public int GetCurrentState()
	{
		return _gameStateControl.EState;
	}

	public void AddGameStateChangeEvent(Action<int, int> callBack)
	{
		GameStateControl gameStateControl = _gameStateControl;
		gameStateControl.GameStateChangeEvent = (Action<int, int>)Delegate.Combine(gameStateControl.GameStateChangeEvent, callBack);
	}

	public void RemoveGameStateChangeEvent(Action<int, int> callBack)
	{
		GameStateControl gameStateControl = _gameStateControl;
		gameStateControl.GameStateChangeEvent = (Action<int, int>)Delegate.Remove(gameStateControl.GameStateChangeEvent, callBack);
	}

	protected override void Init()
	{
		_gameStateControl.Init(this);
	}

	protected override void Dispose()
	{
		_gameStateControl.Clear();
		_gameStateControl = null;
	}
}
