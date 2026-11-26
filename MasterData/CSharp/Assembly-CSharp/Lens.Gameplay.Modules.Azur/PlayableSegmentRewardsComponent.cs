using System.Collections.Generic;
using Azur.Gameplay.UI;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableSegmentRewardsComponent : PlayableUnitUIComponent
{
	protected override EPlayableUIModule UIModule => EPlayableUIModule.SegmentRewards;

	public override bool removeWhenPlayableNodeDispose => true;

	public override void OnPlayableStop()
	{
		RestoreMainCityState();
		base.OnPlayableStop();
	}

	protected override void OnDispose()
	{
		RestoreMainCityState();
		base.OnDispose();
	}

	public void InitSegmentRewards(int maxCount, List<int> chestCounts, ESegmentRewardsMode mode)
	{
		PlayableSegmentRewardsUIOptions playableSegmentRewardsUIOptions = ClassManager.Get<PlayableSegmentRewardsUIOptions>();
		playableSegmentRewardsUIOptions.command = PlayableSegmentRewardsCommand.Init;
		playableSegmentRewardsUIOptions.mode = mode;
		playableSegmentRewardsUIOptions.maxCount = maxCount;
		playableSegmentRewardsUIOptions.chestCounts = chestCounts;
		UpdateModuleData(playableSegmentRewardsUIOptions);
		ModifyMainCityState();
	}

	public void RefreshCount(int count)
	{
		PlayableSegmentRewardsUIOptions playableSegmentRewardsUIOptions = ClassManager.Get<PlayableSegmentRewardsUIOptions>();
		playableSegmentRewardsUIOptions.command = PlayableSegmentRewardsCommand.RefreshCount;
		playableSegmentRewardsUIOptions.currentCount = count;
		UpdateModuleData(playableSegmentRewardsUIOptions);
	}

	public void SetVisible(bool visible)
	{
		GetUIModule<ModuleMainPlayableSegmentRewards>()?.SetVisible(visible);
	}
}
