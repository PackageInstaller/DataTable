using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class PetDuelOccupiedEnemyCond : WorldCondBase
{
	protected override ECondType OnGetCondType()
	{
		return ECondType.PetDuelOccupiedEnemy;
	}

	protected override void OnInit(List<int> cond)
	{
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoDuelAreaOccupied, OnEvent);
	}

	protected override bool OnCheckCond()
	{
		return true;
	}

	protected override void OnClear()
	{
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoDuelAreaOccupied, OnEvent);
	}

	private void OnEvent(EBattleEvents type, VarList args)
	{
		if (args.GetInt(0) == (int)KiboDuelDefine.SelfCamp && args.GetInt(1) == (int)KiboDuelDefine.EnemyCamp)
		{
			NotifyConditionChange();
		}
	}
}
