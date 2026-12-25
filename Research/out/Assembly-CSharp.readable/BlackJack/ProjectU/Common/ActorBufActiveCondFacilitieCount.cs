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

	public ActorBufActiveCondFacilitieCount(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		int condParam = p1.CondParam1;
		ConfigDataFacilitieInfo configDataFacilitieInfo = ConfigDataLoader.Instance.GetConfigDataFacilitieInfo(condParam);
		m_cfgCharId = configDataFacilitieInfo.CharacterID;
		m_cfgRelationship = p1.CondParam2;
		m_operator = p1.CondParam3;
		m_condCount = p1.CondParam4;
		m_facilitieState = p1.CondParam5;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		int p2 = _0024DlC(p1);
		return PropertyCompare._0024mf(m_operator, p2, m_condCount);
	}

	public virtual int _0024DlC(ActorBufBase p1)
	{
		int num = 0;
		foreach (BattleActorChar item in p1._0024El()._0024rVC())
		{
			if (item == null || !item._0024FJC() || item._0024IJC() != m_cfgCharId)
			{
				continue;
			}
			if (m_cfgRelationship == 0)
			{
				if (!BattleTeamTypeRelationship._0024bYA(p1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 1)
			{
				if (BattleTeamTypeRelationship._0024bYA(p1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 2 && item.Master != p1._0024al())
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
