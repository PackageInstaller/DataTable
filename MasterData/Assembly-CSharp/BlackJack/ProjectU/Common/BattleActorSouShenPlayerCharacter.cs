using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorSouShenPlayerCharacter : BattleActorSouShenCharacterBase
{
	protected ICommonActorCompTopLevelPropsFix m_compTopLevelPropsFix;

	protected CommonActorCompCharacterCostFix m_compCharacterCostFix;

	public BattleActorSouShenPlayerCharacter(ConfigDataCharacterInfo _1)
		: base(_1)
	{
	}

	protected override void _0024DEC()
	{
		base._0024DEC();
		ConfigDataCharacterTopLvFixInfo configDataCharacterTopLvFixInfo = ConfigDataLoader.Instance.GetConfigDataCharacterTopLvFixInfo(_0024QFC());
		if (configDataCharacterTopLvFixInfo != null && configDataCharacterTopLvFixInfo.FixPropertyGroupId > 0)
		{
			m_compTopLevelPropsFix = new CommonActorTopLevelPropsFix(this, configDataCharacterTopLvFixInfo.FixPropertyGroupId);
			m_compList.Add(m_compTopLevelPropsFix);
		}
		m_compCharacterCostFix = new CommonActorCompCharacterCostFix(this);
		m_compList.Add(m_compCharacterCostFix);
	}

	protected override void _0024muC()
	{
		if (m_instanceCardInfo != null)
		{
			_0024thA();
			int num = m_instanceCardInfo._0024vLA();
			_0024FHA(num);
		}
	}

	protected override bool _0024MuC()
	{
		if (m_instanceCardInfo._0024vLA() >= ConfigDataSouShenCardGameRuleInfo.Instance.FirstTurnActionCost)
		{
			return true;
		}
		return base._0024MuC();
	}

	public void _0024FHA(int _1)
	{
		m_compCharacterCostFix._0024ov(_1);
		_0024rfC();
	}
}
