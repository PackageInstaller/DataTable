namespace Azur.Gameplay.UI;

public class TeamSlotData
{
	public uint index;

	public ulong heroGuid;

	public ulong petGuid;

	public void Populate(uint index, ulong heroGuid, ulong petGuid)
	{
		this.index = index;
		this.heroGuid = heroGuid;
		this.petGuid = petGuid;
	}
}
