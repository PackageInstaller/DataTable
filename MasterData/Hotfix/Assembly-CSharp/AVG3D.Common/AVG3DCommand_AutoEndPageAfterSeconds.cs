using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_AutoEndPageAfterSeconds : AVG3DCommandBase
{
	[DLELPAOKBDO("等待秒数")]
	public float waitSeconds = 3f;

	public AVG3DCommand_AutoEndPageAfterSeconds()
	{
		type = CBIEFGFGEBK.AutoEndPageAfterSeconds;
	}
}
