using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class AnnouncementContentItemData : UIOptions
{
	public TextAnchor alignment;

	public float announcementSpaceSize;

	public bool announcementBg;

	public string announcementFont;

	public string announcementFontColor;

	public string announcementUrl;

	public bool nativeSize;

	public string announcementText;

	public Action textShowDoneCb;

	public int newsId;
}
