using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncHideMonsterGroup : TriggerFunc
{
	private string groupCodes => _param.GetString(0);

	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (!groupCodes.IsNullOrEmpty())
		{
			string[] array = groupCodes.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				Singleton<DCombatManager>.Get().HideCharacterByGroupCode(array[i], in_hide: false);
			}
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
		if (!groupCodes.IsNullOrEmpty())
		{
			string[] array = groupCodes.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				Singleton<DCombatManager>.Get().HideCharacterByGroupCode(array[i], in_hide: true);
			}
		}
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
