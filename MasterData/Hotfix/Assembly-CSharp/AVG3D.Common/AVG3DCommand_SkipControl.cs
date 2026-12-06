using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_SkipControl : AVG3DCommandBase
{
	public string skipToIdWhenSkipped;

	public AVG3DCommand_SkipControl()
	{
		type = CBIEFGFGEBK.SkipControl;
	}
}
