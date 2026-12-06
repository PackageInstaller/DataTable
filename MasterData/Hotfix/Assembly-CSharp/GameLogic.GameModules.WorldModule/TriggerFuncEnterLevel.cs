using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncEnterLevel : TriggerFunc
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
			WarpLevelTo(_param.GetInt(1));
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
		WarpLevelTo(_param.GetInt(1));
	}

	private void WarpLevelTo(int levelId)
	{
	}
}
