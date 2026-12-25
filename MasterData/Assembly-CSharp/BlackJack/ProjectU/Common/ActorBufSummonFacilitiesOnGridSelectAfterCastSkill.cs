using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitiesOnGridSelectAfterCastSkill : ActorBufSummonFacilityOnGridSelect
{
	public ActorBufSummonFacilitiesOnGridSelectAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (_0024bT() == 3)
		{
			int num = _0024AT();
			List<BattleActorFacilitie> list = new List<BattleActorFacilitie>();
			foreach (BattleActorChar item in _0024El()._0024rVC())
			{
				if (item._0024FJC() && item is BattleActorFacilitie battleActorFacilitie && battleActorFacilitie.FacilitieId == num && battleActorFacilitie.Master == _0024al())
				{
					list.Add(battleActorFacilitie);
				}
			}
			foreach (BattleActorFacilitie item2 in list)
			{
				_0024JT(item2);
			}
		}
		base._0024FlC();
	}

	protected void _0024JT(BattleActorFacilitie p1)
	{
		p1._0024KkC();
		p1._0024uAb(p1, p3: true);
	}
}
