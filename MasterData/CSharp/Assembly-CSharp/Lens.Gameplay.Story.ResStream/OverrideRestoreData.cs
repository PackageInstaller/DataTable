using System;

namespace Lens.Gameplay.Story.ResStream;

[Serializable]
public struct OverrideRestoreData
{
	public EnabledStateRecord[] enabledStates;

	public ChildStateRecord[] childStates;

	public RemovedComponentRecord[] removedComponents;

	public AddedComponentRecord[] addedComponents;

	public AddedFollowTargetRecord[] addedFollowTargets;

	public AddedStoryActorFollowTargetRecord[] addedStoryActorFollowTargets;

	public AddedFollowTargetListRecord[] addedFollowTargetLists;

	public bool IsEmpty
	{
		get
		{
			if (enabledStates == null && childStates == null && removedComponents == null && addedComponents == null && addedFollowTargets == null && addedStoryActorFollowTargets == null)
			{
				return addedFollowTargetLists == null;
			}
			return false;
		}
	}

	public void Clear()
	{
		enabledStates = null;
		childStates = null;
		removedComponents = null;
		addedComponents = null;
		addedFollowTargets = null;
		addedStoryActorFollowTargets = null;
		addedFollowTargetLists = null;
	}
}
