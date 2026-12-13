using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondFacilitieCount : ActorBufActiveCondBase
{
	protected readonly int m_operator;

	protected readonly int m_condCount;

	protected readonly int m_cfgCharId;

	protected readonly int m_cfgRelationship;

	protected readonly int m_facilitieState;

	public ActorBufActiveCondFacilitieCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		int condParam = _1.CondParam1;
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(condParam);
		m_cfgCharId = configDataFacilitieInfo.CharacterID;
		m_cfgRelationship = _1.CondParam2;
		m_operator = _1.CondParam3;
		m_condCount = _1.CondParam4;
		m_facilitieState = _1.CondParam5;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		int num = _0024JFC(_1);
		return PropertyCompare._0024Lf(m_operator, num, m_condCount);
	}

	public virtual int _0024JFC(ActorBufBase _1)
	{
		int num = 0;
		foreach (BattleActorChar item in _1._0024El()._0024oqC())
		{
			if (item == null || !item._0024oeC() || item._0024QeC() != m_cfgCharId)
			{
				continue;
			}
			if (m_cfgRelationship == 0)
			{
				if (!BattleTeamTypeRelationship._0024FyA(_1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 1)
			{
				if (BattleTeamTypeRelationship._0024FyA(_1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 2 && item.Master != _1._0024al())
			{
				continue;
			}
			if (m_facilitieState == 0 || (item is BattleActorFacilitie { CurrentState: not null } battleActorFacilitie && battleActorFacilitie.CurrentState.Config.ID == m_facilitieState))
			{
				num++;
			}
		}
		return num;
	}
}
