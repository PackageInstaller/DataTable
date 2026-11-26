namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemCounterInitData : IChallengeItemInitData
{
	public string Content;

	public int MaxNum;

	public int StartNum;

	public EChallengeTargetItemType itemType { get; set; }

	public EItemGroup itemGroup { get; set; }
}
