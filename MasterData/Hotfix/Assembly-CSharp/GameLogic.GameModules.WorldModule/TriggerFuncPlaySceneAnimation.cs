using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncPlaySceneAnimation : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		int msgId = _param.GetInt(2);
		if (_param.GetInt(0) == 1 && !_param.GetString(0).IsNullOrEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(2, msgId, _param.GetString(0));
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		int msgId = _param.GetInt(2);
		if (_param.GetInt(1) == 1 && !_param.GetString(1).IsNullOrEmpty())
		{
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(2, msgId, _param.GetString(1));
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
