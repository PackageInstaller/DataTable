using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class SocialRouletteArgs : BaseModuleEventArgs
{
	public int type;

	public uint index;

	public uint id;

	public override void OnReset()
	{
		type = 0;
		index = 0u;
		id = 0u;
	}
}
