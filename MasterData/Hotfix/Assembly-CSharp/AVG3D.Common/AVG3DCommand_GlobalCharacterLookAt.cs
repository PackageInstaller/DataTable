using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_GlobalCharacterLookAt : AVG3DCommandBase
{
	public KNBFPKMPLLC lookAtType;

	public uint lookAtGlobalSpeed;

	public AVG3DCommand_GlobalCharacterLookAt()
	{
		type = CBIEFGFGEBK.GlobalCharacterLookAt;
	}
}
