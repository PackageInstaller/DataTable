using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class LogicEventHomologySyncBrotherSkillCd : LogicEvent
{
	[CompilerGenerated]
	private int _0024oK;

	[CompilerGenerated]
	private int _0024OK;

	[CompilerGenerated]
	private bool _0024pK;

	public int SkillId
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

	public int Cd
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

	public bool IsImmuneRemoveCdOnActionExec
	{
		[CompilerGenerated]
		get
		{
			return _0024pK;
		}
		[CompilerGenerated]
		private set
		{
			_0024pK = value;
		}
	}

	public LogicEventHomologySyncBrotherSkillCd(int p1, int p2, bool p3)
	{
		m_eventCategory = LogicEventCategory.LogicEventCategory_SkillAndBattle;
		m_eventId = LogicEventIDDefine.LogicEventIDDefine_HomologySyncBrotherSkillCd;
		SkillId = p1;
		Cd = p2;
		IsImmuneRemoveCdOnActionExec = p3;
	}
}
