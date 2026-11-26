using System.Collections.Generic;
using Lens.Gameplay.Modules.ScreenGuide;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeItemDungeonInitData : IChallengeItemInitData
{
	public EChallengeStatus status = EChallengeStatus.Running;

	public string Content;

	public int index;

	public List<int> worldMapIdList;

	public int spawnerId;

	public EGuideIconType guideIconType;

	public EChallengeTargetItemType itemType { get; set; }

	public EItemGroup itemGroup { get; set; }
}
