using System;

namespace CSnap.Client;

[Flags]
public enum eInteractDisplayType
{
	NONE = 0,
	SHOW = 1,
	DISPLAY_COUNT = 2,
	ADAPT_AREA = 4,
	KEEPINBOUND = 8
}
