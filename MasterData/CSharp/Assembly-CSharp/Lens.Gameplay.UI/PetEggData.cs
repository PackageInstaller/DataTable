using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PetEggData : IStoreData<PetEggbaseInfo>
{
	public uint guid;

	public uint type;

	public uint weight;

	public uint odor;

	public uint configId;

	public PetEggHatchState hatchState;

	public bool lockState;

	public uint hatchBuildGuid;

	public List<uint> affixList = new List<uint>();

	public uint cardId;

	public void Populate(PetEggbaseInfo data)
	{
		guid = data.guid;
		type = data.type;
		weight = data.weight;
		odor = data.odor;
		hatchState = (PetEggHatchState)data.hatchState;
		configId = data.configid;
		lockState = data.lockState;
		hatchBuildGuid = data.hatchBuildGuid;
		affixList.Clear();
		if (data.eggAffixs != null)
		{
			affixList.AddRange(data.eggAffixs);
		}
		cardId = data.catchCardId;
	}

	public PetEggData(uint Guid)
	{
		guid = Guid;
	}

	public PetEggData()
	{
	}
}
