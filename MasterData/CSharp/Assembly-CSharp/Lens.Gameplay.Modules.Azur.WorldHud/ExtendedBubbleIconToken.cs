using Azur.Gameplay.World.WorldInteract;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class ExtendedBubbleIconToken : BubbleIconToken
{
	public WorldEntity entity { get; set; }

	public int type { get; set; }

	public WorldInteractObject interact { get; set; }

	public int m_Guid { get; set; }
}
