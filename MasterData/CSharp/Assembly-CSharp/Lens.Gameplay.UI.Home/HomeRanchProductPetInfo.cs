using System.Collections.Generic;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeRanchProductPetInfo : IStoreData<Protocal.Cs.HomeRanchProductPetInfo>
{
	public uint slot;

	public ulong petGuid;

	public List<HomeRanchPetDropTime> dropTimes = new List<HomeRanchPetDropTime>();

	public void Populate(Protocal.Cs.HomeRanchProductPetInfo data)
	{
		slot = data.slot;
		petGuid = data.petGuid;
		DataUtil.PopulateStoreDataList(dropTimes, data.dropTimes);
	}
}
