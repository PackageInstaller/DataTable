using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public struct AreaCheckCb(Action<IAreaUint, bool> inCall, Action<IAreaUint, bool> outCall, Action<List<IAreaUint>> allEntityCall)
{
	public Action<IAreaUint, bool> inCall = inCall;

	public Action<IAreaUint, bool> outCall = outCall;

	public Action<List<IAreaUint>> allEntityCall = allEntityCall;
}
