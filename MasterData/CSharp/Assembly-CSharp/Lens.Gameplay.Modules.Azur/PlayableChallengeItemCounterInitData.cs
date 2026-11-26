using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableChallengeItemCounterInitData : IChallengeItemInitData, IClass
{
	public string showMsgKey;

	public int startValue;

	public int targetValue;

	public bool failWhenReachTarget;

	public EChallengeTargetItemType itemType { get; set; } = EChallengeTargetItemType.PlayableCounter;

	public EItemGroup itemGroup { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		itemType = EChallengeTargetItemType.PlayableCounter;
		itemGroup = EItemGroup.Main;
		showMsgKey = null;
		startValue = 0;
		targetValue = 0;
		failWhenReachTarget = false;
	}
}
