using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public interface IGameplayTagContainerOperate
{
	bool AddTag(GameplayTag tag);

	bool RemoveTag(GameplayTag tag);

	bool OperateHasTag(GameplayTag tag);

	bool GetAllTags(ref List<GameplayTag> tags);

	void ClearAllTags();
}
