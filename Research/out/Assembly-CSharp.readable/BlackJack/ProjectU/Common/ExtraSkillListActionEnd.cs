using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ExtraSkillListActionEnd
{
	public List<int> ExtraSkillIds = new List<int>();

	public int MovePointResetParam;

	public ActorBufBase SrcBuf;
}
