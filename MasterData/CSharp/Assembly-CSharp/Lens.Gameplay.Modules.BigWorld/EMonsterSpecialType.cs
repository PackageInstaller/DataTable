using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public enum EMonsterSpecialType
{
	[InspectorName("普通奇波")]
	Normal,
	[InspectorName("异色奇波")]
	Color,
	[InspectorName("闪光奇波")]
	Flash,
	[InspectorName("闪光异色奇波")]
	FlashAndColor,
	[InspectorName("星彩奇波")]
	Colorful,
	[InspectorName("闪光星彩奇波")]
	FlashAndColorful
}
