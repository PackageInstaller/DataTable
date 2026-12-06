using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_PageHold : AVG3DCommandBase
{
	[DLELPAOKBDO("Page停留时间")]
	public float holdDuration;

	public AVG3DCommand_PageHold()
	{
		type = CBIEFGFGEBK.PageHold;
	}
}
