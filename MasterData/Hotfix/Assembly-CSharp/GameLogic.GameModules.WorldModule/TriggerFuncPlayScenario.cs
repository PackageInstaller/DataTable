using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncPlayScenario : TriggerFunc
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
			Singleton<ScenarioManager>.Get().PlayScenario(_param.GetString(0));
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
		if (_param.GetString(2) != string.Empty)
		{
			Singleton<ScenarioManager>.Get().PlayScenario(_param.GetString(2));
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
		ControlButton controlButton = (ControlButton)key;
		if (controlButton.ToString() == _param.GetString(1))
		{
			Singleton<ScenarioManager>.Get().PlayScenario(_param.GetString(0));
		}
	}
}
