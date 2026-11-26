using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Filter;

public class GameplayTagFilterTargetCreateData : BaseFilterTargetCreateData
{
	public GameplayTag gameplayTag { get; set; }

	protected override BaseFilterTargetLogic CreateLogicInternal()
	{
		GameplaytagFilterTargetLogic gameplaytagFilterTargetLogic = ClassManager.Get<GameplaytagFilterTargetLogic>();
		gameplaytagFilterTargetLogic.gameplayTag = gameplayTag;
		return gameplaytagFilterTargetLogic;
	}
}
