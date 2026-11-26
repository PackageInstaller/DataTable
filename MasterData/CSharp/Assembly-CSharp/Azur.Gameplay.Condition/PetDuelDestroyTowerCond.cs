using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelDestroyTowerCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelDestroyTower;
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
		if (loseData.campType == KiboDuelDefine.EnemyCamp && loseData.entityType == EEntityType.DefenseTower)
		{
			NotifyConditionChange();
		}
	}
}
