using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ContinuousPlaySelection : AVG3DCommand_Selection
{
	public AVG3DCommand_ContinuousPlaySelection()
	{
		type = CBIEFGFGEBK.ContinuousPlaySelection;
	}
}
