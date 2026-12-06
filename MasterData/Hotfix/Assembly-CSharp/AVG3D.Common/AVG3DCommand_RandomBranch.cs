using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_RandomBranch : AVG3DCommandBase
{
	public AVG3DCommand_RandomBranch()
	{
		type = CBIEFGFGEBK.RandomBranch;
	}
}
