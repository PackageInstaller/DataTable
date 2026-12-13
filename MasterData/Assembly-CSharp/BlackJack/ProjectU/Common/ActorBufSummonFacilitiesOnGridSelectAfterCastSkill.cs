using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitiesOnGridSelectAfterCastSkill : ActorBufSummonFacilityOnGridSelect
{
	public ActorBufSummonFacilitiesOnGridSelectAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (_0024Zt() == 3)
		{
			int num = _0024zt();
			List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
			foreach (BattleActorChar item in _0024El()._0024QUC())
			{
				if (item._0024JIC() && item is BattleActorFacilitie battleActorFacilitie && battleActorFacilitie.FacilitieId == num && battleActorFacilitie.Master == _0024al())
				{
					list.Add(battleActorFacilitie);
				}
			}
			foreach (BattleActorFacilitie item2 in list)
			{
				_0024iT(item2);
			}
		}
		base._0024ikC();
	}

	protected void _0024iT(BattleActorFacilitie _1)
	{
		_1._0024OjC();
		_1._0024Pab(_1, true);
	}
}
