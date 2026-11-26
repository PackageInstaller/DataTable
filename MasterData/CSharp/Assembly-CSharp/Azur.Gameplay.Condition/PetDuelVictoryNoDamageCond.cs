using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelVictoryNoDamageCond : WorldCondBase
{
	private bool m_receiveDamage;

	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelVictoryNoDamage;
	}

	protected override void OnInit(List<int> cond)
	{
		m_receiveDamage = false;
	}

	protected override bool OnCheckCond()
	{
		return !m_receiveDamage;
	}

	protected override void OnClear()
	{
		m_receiveDamage = false;
	}

	private void OnEvent(RecordData winData, RecordData loseData)
	{
		if ((loseData.entityType == EEntityType.BaseTower || loseData.entityType == EEntityType.DefenseTower) && loseData.campType == KiboDuelDefine.SelfCamp)
		{
			m_receiveDamage = true;
			NotifyConditionChange();
		}
	}
}
