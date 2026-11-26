using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class FlymsgOptions : UIModuleOptions
{
	public int uuid;

	public string name;

	public object data;

	public Action<string> closeModule;
}
