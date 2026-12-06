using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CharacterTransform : AVG3DCommandWithDelayBase
{
	public string characterName;

	public float posX;

	public float posY;

	public float posZ;

	public int angleY;

	public float scale = 1f;

	public AVG3DCommand_CharacterTransform()
	{
		type = CBIEFGFGEBK.CharacterTransform;
	}
}
