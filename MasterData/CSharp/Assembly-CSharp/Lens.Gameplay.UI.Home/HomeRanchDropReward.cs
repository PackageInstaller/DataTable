using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeRanchDropReward : IStoreData<Protocal.Cs.HomeRanchDropReward>
{
	public uint guid;

	public CommonItem item = new CommonItem();

	public ulong petGuid;

	public uint dropId;

	public void Populate(Protocal.Cs.HomeRanchDropReward data)
	{
		guid = data.guid;
		petGuid = data.petGuid;
		dropId = data.dropId;
		item.Populate(data.item);
	}
}
