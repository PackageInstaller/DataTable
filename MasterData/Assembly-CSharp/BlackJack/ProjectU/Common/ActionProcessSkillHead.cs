using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillHead : ActionProcess
{
	public int m_skillId;

	public Grid2D m_destLocation;

	public Grid2D m_destLocation2;

	public int m_destActorId;

	public bool m_isTriggerCooperateDefend;

	public int m_cooperateDefenderId;

	public int m_cooperateDefendBufId;

	public bool m_isTriggerCooperateAttack;

	public bool m_isTriggerAttackFast;

	public bool m_isTriggerDoubleHit;

	public bool m_isTriggerFightBack;

	public bool m_isTriggerChasingStrike;

	public bool m_isTriggerChasingStrikeFast;

	public List<int> m_passiveMoveProcessIdList = new List<int>();

	public List<int> m_targetActorIdsPositiveMove = new List<int>();

	public bool m_isInnerSkill;

	public bool m_isBreak;

	public ActionProcessSkillHead(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SkillHead;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, skill id:{m_skillId}";
	}
}
