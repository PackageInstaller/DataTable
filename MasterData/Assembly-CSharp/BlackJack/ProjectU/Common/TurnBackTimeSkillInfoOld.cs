using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TurnBackTimeSkillInfoOld
{
	public List<int> m_skillsUsed = new List<int>();

	public List<UTuple<int, int, int>> m_skillsOld = new List<UTuple<int, int, int>>();

	public List<UTuple<int, int>> m_skillsSwapOld = new List<UTuple<int, int>>();

	public Dictionary<int, int> m_angerSlotId2AngerOld = new Dictionary<int, int>();
}
