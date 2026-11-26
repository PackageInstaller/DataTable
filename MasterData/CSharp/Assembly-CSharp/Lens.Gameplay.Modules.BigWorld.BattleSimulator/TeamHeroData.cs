using System;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

[Serializable]
public class TeamHeroData : TeamEntityData
{
	public int templateId;

	public int grade;

	public TeamPetData teamPetData;

	public int weaponSkinId;

	public int clothingId;

	public int heroSkinId;
}
