using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Battle;

public class PreCutSceneLoader : CutSceneLoader
{
	protected override void OnStartUnload(object[] _1)
	{
		Singleton<BattleSceneEffectManager>.Instance.RemoveAllEffect();
		base.OnStartUnload(_1);
	}
}
