using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.UI;

public class AbbysTeamSlotData : IStoreData<AbyssHeroUnit>
{
	public uint index;

	public ulong heroGuid;

	public ulong petGuid;

	public void Populate(AbyssHeroUnit data)
	{
		index = data.index;
		heroGuid = data.hero.heroGuid;
		petGuid = data.hero.petGuid;
	}
}
