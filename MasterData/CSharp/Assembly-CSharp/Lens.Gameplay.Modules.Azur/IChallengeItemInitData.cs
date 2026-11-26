namespace Lens.Gameplay.Modules.Azur;

public interface IChallengeItemInitData
{
	EChallengeTargetItemType itemType { get; set; }

	EItemGroup itemGroup { get; set; }
}
