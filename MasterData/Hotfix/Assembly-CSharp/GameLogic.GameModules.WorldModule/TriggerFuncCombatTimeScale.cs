using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncCombatTimeScale : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		float in_scale = _param.GetFloat(0);
		float in_length = _param.GetFloat(1);
		int in_prior = _param.GetInt(0);
		bool flag = _param.GetInt(1) == 1;
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(character);
			if (validCombater != null)
			{
				MonoSingleton<DCombatFramePlayer>.Get().AddCombaterScale(validCombater, in_scale, in_length, in_prior);
			}
			if (flag)
			{
				MonoSingleton<DCombatFramePlayer>.Get().AddSceneScale(in_scale, in_length, in_prior);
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
