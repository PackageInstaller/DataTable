using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_PureRandomBranch : AVG3DCommandBase
{
	public AVG3DCommand_PureRandomBranch()
	{
		type = CBIEFGFGEBK.PureRandomBranch;
	}
}
