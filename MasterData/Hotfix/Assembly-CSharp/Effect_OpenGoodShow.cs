using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

public class Effect_OpenGoodShow : MonoBehaviour
{
	private void OnEnable()
	{
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Singleton<CharacterManager>.Get().Target);
		if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null)
		{
			combater.SetGoodVisualShow(in_show: true);
		}
	}

	private void OnDisable()
	{
		DCombater combater = Singleton<DCombatManager>.Get().GetCombater(Singleton<CharacterManager>.Get().Target);
		if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null)
		{
			combater.SetGoodVisualShow(in_show: false);
		}
	}
}
