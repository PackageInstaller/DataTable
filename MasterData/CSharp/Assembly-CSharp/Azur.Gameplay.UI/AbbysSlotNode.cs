namespace Azur.Gameplay.UI;

public class AbbysSlotNode
{
	private int nodeName;

	public AbbysTeamNode parent;

	public int NodeName => nodeName;

	public AbbysHeroSlotNode HeroSlot { get; set; }

	public AbbysPetSlotNode PetSlot { get; set; }

	public AbbysSlotNode(ulong heroGuid, ulong petGuid, int _nodeName, AbbysTeamNode _parent)
	{
		parent = _parent;
		nodeName = _nodeName;
		HeroSlot = new AbbysHeroSlotNode(this)
		{
			Guid = heroGuid
		};
		PetSlot = new AbbysPetSlotNode(this)
		{
			Guid = petGuid
		};
	}
}
