using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ThrowItem : AVG3DCommandWithDelayBase
{
	public string itemId = "";

	public float initialVelocityX;

	public float initialVelocityY = 2.5f;

	public float initialVelocityZ = -10f;

	public float gravity = 4f;

	public float resistanceXZ;

	public float rotationX;

	public float rotationY;

	public float rotationZ;

	public float duration = 1.45f;

	public AVG3DCommand_ThrowItem()
	{
		type = CBIEFGFGEBK.ThrowItem;
	}
}
