using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPostCastSkill : LogicEvent
{
	[CompilerGenerated]
	private int _0024hK;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024hK;
		}
		[CompilerGenerated]
		private set
		{
			_0024hK = value;
		}
	}

	public LogicEventPostCastSkill(int _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PostCastSkill;
		SkillId = _1;
	}
}
