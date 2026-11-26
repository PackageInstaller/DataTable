using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleUpgrateBaseParams : UIOptions
{
	public string txtTitle;

	public string txtSubTitle;

	public string txtDescirbe;

	public Action onClose;

	public ModuleUpgrateBaseParams(string txtTitle = null, string txtSubTitle = null, string describe = null, Action onClose = null)
	{
		this.txtTitle = txtTitle;
		this.txtSubTitle = txtSubTitle;
		txtDescirbe = describe;
		this.onClose = onClose;
	}

	public override void OnReset()
	{
		txtTitle = null;
		txtSubTitle = null;
		txtDescirbe = null;
		onClose = null;
	}
}
