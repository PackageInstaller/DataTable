using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public interface ITagState
{
	GlobalTagContainer tagContainer { get; }

	TagStateData stateData { get; }

	bool TryActive();

	bool InternalActive();

	void Deactive(EStateEndType endType = EStateEndType.Completed);

	void AddOwnedTags();

	void RemoveOwnedTags();

	bool CheckWaitTags();

	bool CheckDependenceTags();

	bool ContainsOwned(GameplayTag tag);

	bool ContainsDependence(GameplayTag tag);

	bool ContainsBlocked(GameplayTag tag);

	bool ContainsWait(GameplayTag tag);

	bool ContainsCanBeCanceled(GameplayTag tag);
}
