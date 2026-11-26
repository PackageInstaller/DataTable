namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemHpInitData : IChallengeItemInitData
{
	public ChallengeItemHp.EHpShowMode showMode;

	public string Content;

	public int maxHp;

	public int startHp;

	public EChallengeTargetItemType itemType { get; set; }

	public EItemGroup itemGroup { get; set; }
}
