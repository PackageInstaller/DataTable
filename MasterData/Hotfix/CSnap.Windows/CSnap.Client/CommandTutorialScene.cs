using CSnap.Gameplay;
using Main.Client;
using Model;

namespace CSnap.Client;

public class CommandTutorialScene : CommandBase
{
	private int _modeLobbyId;

	public override CommandType GetCommandType()
	{
		return CommandType.CommandTutorialScene;
	}

	public CommandTutorialScene Init(int id)
	{
		_modeLobbyId = id;
		int currentState = MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
		if ((currentState == 6 || currentState == 5 || currentState == 7) && DSConnectionBlackBoard.GameMapId == 10081002)
		{
			DoFinish();
		}
		return this;
	}

	public override void DoFinish()
	{
		Signals.Get<EnterOfflineModeSignal>().RemoveListener(OnEnterOfflineModeSignal);
		base.DoFinish();
	}

	public override void OnStart()
	{
		EnterTutorialScene();
	}

	private void EnterTutorialScene()
	{
		Signals.Get<EnterOfflineModeSignal>().AddListener(OnEnterOfflineModeSignal);
		ModelFacade4Lobby.GetModel<ModelRoom>().Req_EnterOfflineMode(_modeLobbyId);
	}

	private void OnEnterOfflineModeSignal(int modeId)
	{
		if (modeId == _modeLobbyId)
		{
			Signals.Get<EnterOfflineModeSignal>().RemoveListener(OnEnterOfflineModeSignal);
			DoFinish();
		}
	}

	public override void OnRecycle()
	{
		base.OnRecycle();
		_modeLobbyId = 0;
	}
}
