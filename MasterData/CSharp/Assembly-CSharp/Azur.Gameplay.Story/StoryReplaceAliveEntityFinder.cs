using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Story;

[Serializable]
public abstract class StoryReplaceAliveEntityFinder
{
	private static readonly List<EEntityHideSource> s_HideReasons = new List<EEntityHideSource>();

	public abstract EntityHandle GetReplaceTargetEntity();

	protected static bool IsTargetVisible(EntityHandle target)
	{
		if (target == null || !target.IsValid())
		{
			return false;
		}
		AzurWorld.visbleMgr.GetEntityHideReasons(target, s_HideReasons);
		foreach (EEntityHideSource s_HideReason in s_HideReasons)
		{
			if (s_HideReason != EEntityHideSource.PlayStory)
			{
				return false;
			}
		}
		return true;
	}
}
