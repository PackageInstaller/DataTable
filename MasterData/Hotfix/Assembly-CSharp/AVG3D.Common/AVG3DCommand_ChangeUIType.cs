using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ChangeUIType : AVG3DCommandBase
{
	public IIHAPHKNLBJ uiType;

	public AVG3DCommand_ChangeUIType()
	{
		type = CBIEFGFGEBK.ChangeUIType;
	}
}
