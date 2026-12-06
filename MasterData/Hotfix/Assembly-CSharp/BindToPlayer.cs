using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using UnityEngine;

public class BindToPlayer : MonoBehaviour
{
	private void Update()
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (target != null && target.ActiveModel != null && target.ActiveModel.appearance != null && transform.parent != target.ActiveModel.appearance)
		{
			Misc.SetParent(transform, target.ActiveModel.appearance, keepLayer: true);
		}
	}
}
