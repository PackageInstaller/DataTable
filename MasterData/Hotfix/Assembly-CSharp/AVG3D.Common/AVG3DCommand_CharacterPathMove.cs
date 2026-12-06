using System;
using System.Collections.Generic;

namespace AVG3D.Common;

[Serializable]
public class AVG3DCommand_CharacterPathMove : AVG3DCommandBase
{
	public string characterName = "";

	public uint gunId;

	public string trackName = "";

	public List<AVG3DCharacterPathMovePoint> points = new List<AVG3DCharacterPathMovePoint>();

	public float duration = 1f;

	public bool keepMovingToNextPage;

	public AVG3DCommand_CharacterPathMove()
	{
		type = CBIEFGFGEBK.CharacterPathMove;
	}
}
