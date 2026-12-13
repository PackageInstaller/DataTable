using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessReplace : ActionProcess
{
	public class BattleActorSnapshot
	{
		public int m_hp;

		public BattleActorSnapshot()
		{
			m_hp = 0;
		}
	}

	public BattleActorBase m_replaceactor;

	public int? m_fadeInEffectId;

	public BattleActorSnapshot m_actorSnapshot = new BattleActorSnapshot();

	public bool m_isNeedAttachBuffsInClient;

	public bool m_playImmediatelyInSkillPipeline;

	public bool m_skipReplacePerformance;

	public Grid2D m_replaceActorLocation;

	public List<int> m_disabledByNoSensationBufInstanceIdList;

	public ActionProcessReplace(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Replace;
	}
}
