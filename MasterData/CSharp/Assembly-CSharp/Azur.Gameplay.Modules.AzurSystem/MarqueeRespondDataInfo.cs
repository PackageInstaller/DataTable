using System;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Modules.AzurSystem;

[Serializable]
public class MarqueeRespondDataInfo : AnnouncementDataBase
{
	public int priority;

	public int showPositionScrolling;
}
