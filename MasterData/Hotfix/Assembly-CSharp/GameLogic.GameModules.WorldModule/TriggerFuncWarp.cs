using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncWarp : TriggerFunc
{
	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyRelease>(Callback_InputKeyPress);
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (_param.GetInt(0) != 0)
		{
			WarpTo(_param.GetInt(1), _param.GetString(1));
		}
		else
		{
			Singleton<SignalManager>.Get().Subscribe<Signal_Input__KeyRelease>(Callback_InputKeyPress);
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		if (_param.GetInt(0) == 0)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyRelease>(Callback_InputKeyPress);
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}

	private void Callback_InputKeyPress(int index, int key)
	{
		string text = _param.GetString(0);
		if (!(text == "Void"))
		{
			ControlButton controlButton = (ControlButton)key;
			if (!(text == controlButton.ToString()))
			{
				return;
			}
		}
		WarpTo(_param.GetInt(1), _param.GetString(1));
	}

	private void WarpTo(int worldID, string toMarker)
	{
		MonoSingleton<WorldSceneMgr>.Get().LoadWorld(worldID, toMarker);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__KeyRelease>(Callback_InputKeyPress);
	}
}
