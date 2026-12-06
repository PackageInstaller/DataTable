using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_Selection : AVG3DCommandBase
{
	[Serializable]
	public class AVG3DSelectionData
	{
		public int optionIndex;

		public uint avgContentId;

		public string avgContentText;

		public AVG3DSelectionData()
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

	public enum DGEEGGHFGMI
	{
		SideOption = 1,
		KeyChoice,
		CafeTalk
	}

	public List<AVG3DSelectionData> selections = new List<AVG3DSelectionData>();

	public DGEEGGHFGMI selectionType = DGEEGGHFGMI.SideOption;

	public string keyChoiceQuestionTextId;

	public string lastTimelineName;

	public bool lastTimelineLoop;

	public string lastTimelineModelName;

	public AVG3DCommand_Selection()
	{
		type = CBIEFGFGEBK.Selection;
	}
}
