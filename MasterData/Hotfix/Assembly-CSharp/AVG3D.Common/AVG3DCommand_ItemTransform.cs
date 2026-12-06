using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_ItemTransform : AVG3DCommandWithDelayBase
{
	public string itemId;

	public float posX;

	public float posY;

	public float posZ;

	public int angleX;

	public int angleY;

	public int angleZ;

	public float scale = 1f;

	public AVG3DCommand_ItemTransform()
	{
		type = CBIEFGFGEBK.ItemTransform;
	}
}
