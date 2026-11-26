using System;

namespace Lens.Gameplay.UI;

[Flags]
public enum ShortcutGuidePcUIPanel
{
	None = 0,
	DialogWindow = 1,
	PageMainMenu = 2,
	ControlMount = 4,
	PagePhoto = 8,
	PageFaceIn = 0x10,
	PagePetBox = 0x20,
	PageHero = 0x40,
	PageMultiSettlement = 0x80,
	PageQuickItemBar = 0x100,
	PageShopUI = 0x200,
	PageGetPet = 0x400
}
