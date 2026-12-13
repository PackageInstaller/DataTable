using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitiesOnGridSelectAfterCastSkill : ActorBufSummonFacilityOnGridSelect
{
	public ActorBufSummonFacilitiesOnGridSelectAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (_0024aT() == 3)
		{
			int num = _0024Zt();
			List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
			foreach (BattleActorChar item in _0024El()._0024oqC())
			{
				if (item._0024oeC() && item is BattleActorFacilitie battleActorFacilitie && battleActorFacilitie.FacilitieId == num && battleActorFacilitie.Master == _0024al())
				{
					list.Add(battleActorFacilitie);
				}
			}
			foreach (BattleActorFacilitie item2 in list)
			{
				_0024IT(item2);
			}
		}
		base._0024LFC();
	}

	protected void _0024IT(BattleActorFacilitie _1)
	{
		_1._0024SEC();
		_1._0024oab(_1, true);
	}
}
