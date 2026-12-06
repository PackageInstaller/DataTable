using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ExternalOptions : AVG3DCommandBase
{
	public List<AVG3DCommand_Selection.AVG3DSelectionData> selections = new List<AVG3DCommand_Selection.AVG3DSelectionData>();

	public AVG3DCommand_ExternalOptions()
	{
		type = CBIEFGFGEBK.ExternalOptions;
	}
}
