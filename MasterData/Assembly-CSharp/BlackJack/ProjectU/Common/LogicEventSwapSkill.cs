using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventSwapSkill : LogicEvent
{
	[CompilerGenerated]
	private int _0024qK;

	[CompilerGenerated]
	private int _0024QK;

	public int SrcSkillId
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

	public int SwapSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024QK;
		}
		[CompilerGenerated]
		private set
		{
			_0024QK = value;
		}
	}

	public LogicEventSwapSkill(int p1, int p2)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_Skill;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_SwapSkill;
		SrcSkillId = p1;
		SwapSkillId = p2;
	}
}
