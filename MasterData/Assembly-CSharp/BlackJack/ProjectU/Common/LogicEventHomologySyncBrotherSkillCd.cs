using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventHomologySyncBrotherSkillCd : LogicEvent
{
	[CompilerGenerated]
	private int _0024NK;

	[CompilerGenerated]
	private int _0024oK;

	[CompilerGenerated]
	private bool _0024OK;

	public int SkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024NK;
		}
		[CompilerGenerated]
		private set
		{
			_0024NK = value;
		}
	}

	public int Cd
	{
		[CompilerGenerated]
		get
		{
			return _0024oK;
		}
		[CompilerGenerated]
		private set
		{
			_0024oK = value;
		}
	}

	public bool IsImmuneRemoveCdOnActionExec
	{
		[CompilerGenerated]
		get
		{
			return _0024OK;
		}
		[CompilerGenerated]
		private set
		{
			_0024OK = value;
		}
	}

	public LogicEventHomologySyncBrotherSkillCd(int _1, int _1, bool _1)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_HomologySyncBrotherSkillCd;
		SkillId = _1;
		Cd = _1;
		IsImmuneRemoveCdOnActionExec = _1;
	}
}
