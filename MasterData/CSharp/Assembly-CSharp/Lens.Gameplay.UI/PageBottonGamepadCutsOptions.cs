using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageBottonGamepadCutsOptions : UIOptions
{
	public bool isNoListenControlChange;

	public bool initNoShow;

	public Dictionary<string, List<ModuleBottomGamepadCutParam>> paramDic = new Dictionary<string, List<ModuleBottomGamepadCutParam>>(StringComparer.OrdinalIgnoreCase);
}
