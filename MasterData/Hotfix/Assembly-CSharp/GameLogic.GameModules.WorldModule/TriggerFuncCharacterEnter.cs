using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncCharacterEnter : TriggerFunc
{
	private int _counter;

	private bool _send;

	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		int num = _param.GetInt(0);
		int num2 = _param.GetInt(1);
		if (character != null && character.Data != null && character.Data.ID == num && !_send)
		{
			_counter++;
			if (_counter >= num2)
			{
				Singleton<SignalManager>.Get().Find<Signal_DungeonDesignGraph__trigger>()?.Invoke();
			}
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
