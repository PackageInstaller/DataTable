using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Setting;

namespace Lens.Gameplay.UI;

public class KeyboardOptionTipParams : UIOptions
{
	public List<SettingType> from;

	public List<SettingType> to;

	public Action onConfirmClose;

	public Action onCancelClose;
}
