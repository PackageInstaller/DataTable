using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePetSkinOptions : UIOptions
{
	public ulong petGuid;

	public int skinId;

	public Action onClose;
}
