using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillPipeLineBegin : ActionProcess
{
	public List<int> m_passiveMoveProcessIdList = new List<int>();

	public ActionProcessSkillPipeLineBegin(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SkillPipelineBegin;
	}
}
