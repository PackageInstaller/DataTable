using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenPlayerCharacter : BattleActorSouShenCharacterBase
{
	protected ICommonActorCompTopLevelPropsFix m_compTopLevelPropsFix;

	protected CommonActorCompCharacterCostFix m_compCharacterCostFix;

	public BattleActorSouShenPlayerCharacter(ConfigDataCharacterInfo p1)
		: base(p1)
	{
	}

	protected override void _0024zfC()
	{
		base._0024zfC();
		ConfigDataCharacterTopLvFixInfo configDataCharacterTopLvFixInfo = ConfigDataLoader.Instance.GetConfigDataCharacterTopLvFixInfo(_0024mGC());
		if (configDataCharacterTopLvFixInfo != null && configDataCharacterTopLvFixInfo.FixPropertyGroupId > 0)
		{
			m_compTopLevelPropsFix = new CommonActorTopLevelPropsFix(this, configDataCharacterTopLvFixInfo.FixPropertyGroupId);
			m_compList.Add(m_compTopLevelPropsFix);
		}
		m_compCharacterCostFix = new CommonActorCompCharacterCostFix(this);
		m_compList.Add(m_compCharacterCostFix);
	}

	protected override void _0024MvC()
	{
		if (m_instanceCardInfo != null)
		{
			_0024HHA();
			int p = m_instanceCardInfo._0024lmA();
			_0024uHA(p);
		}
	}

	protected override bool _0024nvC()
	{
		if (m_instanceCardInfo._0024lmA() >= ConfigDataSouShenCardGameRuleInfo.Instance.FirstTurnActionCost)
		{
			return true;
		}
		return base._0024nvC();
	}

	public void _0024uHA(int p1)
	{
		m_compCharacterCostFix._0024Pv(p1);
		_0024MgC();
	}
}
