namespace Lens.Gameplay.UI;

public class MapSpecialPetNode : MapNode
{
	public MapSpecialPetNode()
	{
	}

	public MapSpecialPetNode(int type)
		: base(type)
	{
		base.type = type;
	}
}
