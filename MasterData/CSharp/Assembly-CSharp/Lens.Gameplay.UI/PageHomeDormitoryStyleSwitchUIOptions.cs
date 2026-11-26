using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class PageHomeDormitoryStyleSwitchUIOptions : UIOptions
{
	public uint buildGuid;

	public ulong heroGuid;

	public int heroId;

	public Action confirmCallback;

	public override void OnReset()
	{
		base.OnReset();
		buildGuid = 0u;
		heroGuid = 0uL;
		heroId = 0;
		confirmCallback = null;
	}
}
