using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PagePetReleaseLockedParam : UIOptions
{
	public string title;

	public string contentMain;

	public string contentSub;

	public Action onConfirm;
}
