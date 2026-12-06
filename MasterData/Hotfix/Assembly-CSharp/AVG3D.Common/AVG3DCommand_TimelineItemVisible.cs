using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_TimelineItemVisible : AVG3DCommandBase
{
	public enum NMAPDBDJHGH
	{
		[EIIEDFOBHKE("立即生效")]
		ApplyImmediately,
		[EIIEDFOBHKE("设置")]
		Set,
		[EIIEDFOBHKE("设置且立即生效")]
		SetAndApplyImmediately
	}

	public NMAPDBDJHGH applyMode;

	public List<string> showItemNames = new List<string>();

	public List<string> hideItemNames = new List<string>();

	public AVG3DCommand_TimelineItemVisible()
	{
		type = CBIEFGFGEBK.TimelineItemVisible;
	}
}
