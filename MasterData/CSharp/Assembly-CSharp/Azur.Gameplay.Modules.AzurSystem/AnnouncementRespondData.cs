using System;
using System.Collections.Generic;

namespace Azur.Gameplay.Modules.AzurSystem;

[Serializable]
public class AnnouncementRespondData
{
	public List<AnnouncementRespondDataInfo> infos;

	public AnnouncementRespondDataInfo gateway;

	public List<MarqueeRespondDataInfo> scrolling;
}
