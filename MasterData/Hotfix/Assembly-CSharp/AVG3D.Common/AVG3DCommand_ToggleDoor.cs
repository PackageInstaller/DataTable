using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ToggleDoor : AVG3DCommandWithDelayBase
{
	[DLELPAOKBDO("门ID")]
	public int DoorId;

	[DLELPAOKBDO("是否开启")]
	public bool IsOpen;

	public AVG3DCommand_ToggleDoor()
	{
		type = CBIEFGFGEBK.ToggleDoor;
	}
}
