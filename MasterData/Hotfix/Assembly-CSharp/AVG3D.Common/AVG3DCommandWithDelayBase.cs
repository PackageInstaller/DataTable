using System;

namespace AVG3D.Common;

[Serializable]
public abstract class AVG3DCommandWithDelayBase : AVG3DCommandBase
{
	[DLELPAOKBDO("延迟时间")]
	public float delay;
}
