using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventPostCastSkill : LogicEvent
{
	[CompilerGenerated]
	private int _0024HK;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024HK;
		}
		[CompilerGenerated]
		private set
		{
			_0024HK = value;
		}
	}

	public LogicEventPostCastSkill(int p1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_PostCastSkill;
		SkillId = p1;
	}
}
