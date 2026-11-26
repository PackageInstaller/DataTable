using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelVictoryNoKiboDieCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelVictoryNoKiboDie;
	}

	protected override void OnInit(List<int> cond)
	{
	}

	protected override bool OnCheckCond()
	{
		return true;
	}

	protected override void OnClear()
	{
	}

	private void OnEvent(RecordData winData, RecordData loseData)
	{
		if (loseData.campType == KiboDuelDefine.SelfCamp && (loseData.entityType == EEntityType.KiBo || loseData.entityType == EEntityType.KiBoMonster))
		{
			NotifyConditionChange();
		}
	}
}
