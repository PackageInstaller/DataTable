using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class BattleEffectLoading : EffectLoadingController
{
	protected override string effectPath => PathConstant.GetBattleCommonPrefabPath("Selected");
}
