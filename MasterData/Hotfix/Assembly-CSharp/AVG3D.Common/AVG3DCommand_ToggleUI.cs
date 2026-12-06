using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ToggleUI : AVG3DCommandBase
{
	[DLELPAOKBDO("UI元素")]
	public EIEIEILNICM UIElementType;

	[DLELPAOKBDO("是否显示")]
	public bool isVisible;

	public AVG3DCommand_ToggleUI()
	{
		type = CBIEFGFGEBK.ToggleUI;
	}
}
