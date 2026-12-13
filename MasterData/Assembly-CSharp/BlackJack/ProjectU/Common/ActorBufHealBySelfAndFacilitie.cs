using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealBySelfAndFacilitie : ActorBufHealBySelf
{
	private int _0024Si = 1;

	private readonly int _0024ti;

	public ActorBufHealBySelfAndFacilitie(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		int num = m_confInfo.FuncParams.get_Item(11);
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(num);
		_0024ti = configDataFacilitieInfo.CharacterID;
	}

	protected override void _0024ikC()
	{
		int num = _0024Ip();
		if (num != 0)
		{
			_0024Si = num;
			base._0024ikC();
		}
	}

	protected override int _0024fLC()
	{
		return m_confInfo.FuncParams.get_Item(5) * _0024Si;
	}

	protected override int _0024FLC()
	{
		return m_confInfo.FuncParams.get_Item(6) * _0024Si;
	}

	protected override int _0024gLC()
	{
		return m_confInfo.FuncParams.get_Item(7) * _0024Si;
	}

	protected override int _0024GLC()
	{
		return m_confInfo.FuncParams.get_Item(8) * _0024Si;
	}

	protected override int _0024hLC()
	{
		return m_confInfo.FuncParams.get_Item(9) * _0024Si;
	}

	protected override int _0024HLC()
	{
		return m_confInfo.FuncParams.get_Item(10) * _0024Si;
	}

	protected override int _0024iLC()
	{
		return 0;
	}

	private int _0024Ip()
	{
		int num = m_confInfo.FuncParams.get_Item(12);
		int num2 = m_confInfo.FuncParams.get_Item(13);
		int num3 = 0;
		foreach (BattleActorChar item in _0024El()._0024QUC())
		{
			if (item == null || !item._0024JIC() || item._0024MIC() != _0024ti)
			{
				continue;
			}
			switch (num2)
			{
			case 0:
				if (!BattleTeamTypeRelationship._0024hyA(m_owner, item))
				{
					continue;
				}
				break;
			case 1:
				if (BattleTeamTypeRelationship._0024hyA(m_owner, item))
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
