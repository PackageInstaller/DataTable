using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufIgnoreFacility : ActorBufBase
{
	public ActorBufIgnoreFacility(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public bool _0024Wp(BattleActorFacilitie p1)
	{
		if (!_0024WlC())
		{
			return false;
		}
		int num = _0024Xp();
		if (num != 0 && num != p1.FacilitieId)
		{
			return false;
		}
		int num2 = _0024xp();
		if (num2 != 0)
		{
			BattleTeamType p2 = m_owner._0024BGC();
			BattleTeamType p3 = p1._0024BGC();
			bool flag = BattleTeamTypeRelationship._0024BYA(p2, p3);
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
