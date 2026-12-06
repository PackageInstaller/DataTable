using Framework.Helper;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using UnityEngine;

public class Effect_WinAnim : MonoBehaviour
{
	public static readonly string WIN_ANIM = "win_anime";

	public static readonly string WIN_EMOTION_ANIM = "Emotion_win_anime";

	private void Start()
	{
		if (!MonoSingleton<WorldTargetInput>.Valid() || !MonoSingleton<WorldSceneMgr>.Valid())
		{
			return;
		}
		string winAnimMarker = DungeonMainMgr.winAnimMarker;
		WorldMarker worldMarker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[winAnimMarker];
		if (worldMarker != null)
		{
			Character target = Singleton<CharacterManager>.Get().Target;
			if (target != null && target.ActiveModel != null)
			{
				DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
				if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null)
				{
					combater.BindChar.ActiveModel.NeedRectifyHeight = false;
					combater.SetGoodVisualShow(in_show: true);
				}
				worldMarker.Locate(target);
				target.ActiveModel.PlayAnimation(WIN_ANIM);
				target.ActiveModel.PlayAnimation(WIN_EMOTION_ANIM, loop: false, 0f, 0f, AnimationLayer.Emotion);
			}
		}
		if (Singleton<DCombatEffectManager>.Valid())
		{
			Singleton<DCombatEffectManager>.Get().SetCombatSceneToEfficiencyMode(in_efficiency: false);
		}
	}
}
