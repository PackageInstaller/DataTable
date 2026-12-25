using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class PreCutSceneLoader : CutSceneLoader
{
	protected override void OnStartUnload(object[] p1)
	{
		Singleton<BattleSceneEffectManager>.Instance.RemoveAllEffect();
		base.OnStartUnload(p1);
	}
}
