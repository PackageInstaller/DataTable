using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class BlueprintsOpenUIArgs : BaseEventArgs
{
	public string uiName;

	public string paramString;

	public Action callback;

	public override void OnReset()
	{
		uiName = string.Empty;
		paramString = string.Empty;
		callback = null;
		base.OnReset();
	}
}
