using System;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_MoodBubble : AVG3DCommandWithDelayBase
{
	public string moodBubbleName;

	public string characterName;

	public uint gunId;

	public ELMLEICCMEL bubblePosition;

	public bool isLoop;

	public float destroyDelaySeconds;

	public float offsetX;

	public float offsetY;

	public float offsetZ;

	public AVG3DCommand_MoodBubble()
	{
		type = CBIEFGFGEBK.MoodBubble;
	}
}
