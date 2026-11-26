using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeRanchPetDropTime : IStoreData<Protocal.Cs.HomeRanchPetDropTime>
{
	public uint dropId;

	public uint time;

	public void Populate(Protocal.Cs.HomeRanchPetDropTime data)
	{
		dropId = data.dropId;
		time = data.time;
	}
}
