using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_UserInputSelection : AVG3DCommand_Selection
{
	[Serializable]
	public class AVG3DUserInputData
	{
		public LPGAHMCPHOO inputType;

		public KNAJMAEBAFN uiStyle;

		public int nodeOffsetX;

		public int nodeOffsetY;

		public string modelName;

		public string modelNodeName;

		public float slideDirection;

		public float longPressDuration;

		public AVG3DUserInputData()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public List<AVG3DUserInputData> userInputDataList = new List<AVG3DUserInputData>();

	public bool needRecordSelection;

	public bool waitTimelineLoop;

	public AVG3DCommand_UserInputSelection()
	{
		type = CBIEFGFGEBK.UserInputSelection;
	}
}
