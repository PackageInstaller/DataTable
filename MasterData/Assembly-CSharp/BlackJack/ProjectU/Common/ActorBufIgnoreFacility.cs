using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufIgnoreFacility : ActorBufBase
{
	public ActorBufIgnoreFacility(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public bool _0024Wp(BattleActorFacilitie _1)
	{
		if (!_0024zkC())
		{
			return false;
		}
		int num = _0024Xp();
		if (num != 0 && num != _1.FacilitieId)
		{
			return false;
		}
		int num2 = _0024xp();
		if (num2 != 0)
		{
			BattleTeamType battleTeamType = m_owner._0024gFC();
			BattleTeamType battleTeamType2 = _1._0024gFC();
			bool flag = BattleTeamTypeRelationship._0024HyA(battleTeamType, battleTeamType2);
			if (num2 == 1 && !flag)
			{
				return false;
			}
			if ((num2 == 2) & flag)
			{
				return false;
			}
		}
		return true;
	}

	private int _0024xp()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Xp()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
