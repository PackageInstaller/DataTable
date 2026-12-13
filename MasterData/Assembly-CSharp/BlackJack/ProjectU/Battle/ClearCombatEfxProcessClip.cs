using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class ClearCombatEfxProcessClip : ProcessClip
{
	protected override void OnStartClip()
	{
		Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(MapType.E_BATTLE);
		End();
	}
}
