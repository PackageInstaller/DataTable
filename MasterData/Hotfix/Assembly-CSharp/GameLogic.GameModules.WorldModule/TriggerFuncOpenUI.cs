using Framework.Helper;
using Framework.Signal;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncOpenUI : TriggerFunc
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
			OpenUI(_param.GetString(0));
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
		string text = _param.GetString(1);
		if (!(text == "Void"))
		{
			ControlButton controlButton = (ControlButton)key;
			if (!(text == controlButton.ToString()))
			{
				return;
			}
		}
		OpenUI(_param.GetString(0));
	}

	private void OpenUI(string name)
	{
		if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(name) && !(name == Name_UI.UI_DungeonEntrance))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { name });
		}
	}
}
