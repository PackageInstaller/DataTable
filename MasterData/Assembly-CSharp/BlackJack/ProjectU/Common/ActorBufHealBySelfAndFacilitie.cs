using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySelfAndFacilitie : ActorBufHealBySelf
{
	private int _0024ti = 1;

	private readonly int _0024Ti;

	public ActorBufHealBySelfAndFacilitie(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		int p5 = m_confInfo.FuncParams.get_Item(11);
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(p5);
		_0024Ti = configDataFacilitieInfo.CharacterID;
	}

	protected override void _0024FlC()
	{
		int num = _0024Ip();
		if (num != 0)
		{
			_0024ti = num;
			base._0024FlC();
		}
	}

	protected override int _0024CMC()
	{
		return m_confInfo.FuncParams.get_Item(5) * _0024ti;
	}

	protected override int _0024dMC()
	{
		return m_confInfo.FuncParams.get_Item(6) * _0024ti;
	}

	protected override int _0024DMC()
	{
		return m_confInfo.FuncParams.get_Item(7) * _0024ti;
	}

	protected override int _0024eMC()
	{
		return m_confInfo.FuncParams.get_Item(8) * _0024ti;
	}

	protected override int _0024EMC()
	{
		return m_confInfo.FuncParams.get_Item(9) * _0024ti;
	}

	protected override int _0024fMC()
	{
		return m_confInfo.FuncParams.get_Item(10) * _0024ti;
	}

	protected override int _0024FMC()
	{
		return 0;
	}

	private int _0024Ip()
	{
		int num = m_confInfo.FuncParams.get_Item(12);
		int num2 = m_confInfo.FuncParams.get_Item(13);
		int num3 = 0;
		foreach (BattleActorChar item in _0024El()._0024rVC())
		{
			if (item == null || !item._0024FJC() || item._0024IJC() != _0024Ti)
			{
				continue;
			}
			switch (num2)
			{
			case 0:
				if (!BattleTeamTypeRelationship._0024bYA(m_owner, item))
				{
					continue;
				}
				break;
			case 1:
				if (BattleTeamTypeRelationship._0024bYA(m_owner, item))
				{
					continue;
				}
				break;
			}
			num3++;
		}
		if (num3 <= num)
		{
			return num3;
		}
		return num;
	}
}
