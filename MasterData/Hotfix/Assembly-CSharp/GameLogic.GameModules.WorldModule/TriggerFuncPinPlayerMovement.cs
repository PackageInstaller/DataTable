using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncPinPlayerMovement : TriggerFunc
{
	private List<uint> _listDcombaterPin = new List<uint>();

	public override void Dispose()
	{
	}

	public override void Update()
	{
		for (int num = _listDcombaterPin.Count - 1; num >= 0; num--)
		{
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(_listDcombaterPin.get_Item(num));
			if (combater == null || combater.BindChar == null || combater.BindChar.ActiveModel == null)
			{
				_listDcombaterPin.RemoveAt(num);
			}
			else
			{
				combater.BindChar.ActiveModel.Hop(_trigger.transform.position, keepDir: false, rayCheck: false, combater.BindChar.ActiveModel.useMonsterBarrier);
			}
		}
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (character == null || character.ActiveModel == null || _trigger == null)
		{
			return false;
		}
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(character.RemoteSerial);
		if (combater == null)
		{
			return false;
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: false);
		character.ActiveModel.Hop(_trigger.transform.position, keepDir: false, rayCheck: false, character.ActiveModel.useMonsterBarrier);
		combater.RequestStop();
		character.ActiveModel.PlayDefault(queued: false, 0.3f);
		if (!_listDcombaterPin.Contains(character.RemoteSerial))
		{
			_listDcombaterPin.Add(character.RemoteSerial);
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(enable: true);
		if (_listDcombaterPin.Contains(character.RemoteSerial))
		{
			_listDcombaterPin.Remove(character.RemoteSerial);
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
