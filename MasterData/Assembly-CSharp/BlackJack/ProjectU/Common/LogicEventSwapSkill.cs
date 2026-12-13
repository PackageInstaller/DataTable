using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventSwapSkill : LogicEvent
{
	[CompilerGenerated]
	private int _0024PK;

	[CompilerGenerated]
	private int _0024qK;

	public int SrcSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024PK;
		}
		[CompilerGenerated]
		private set
		{
			_0024PK = value;
		}
	}

	public int SwapSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024qK;
		}
		[CompilerGenerated]
		private set
		{
			_0024qK = value;
		}
	}

	public LogicEventSwapSkill(int _1, int _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_SwapSkill;
		SrcSkillId = _1;
		SwapSkillId = _1;
	}
}
