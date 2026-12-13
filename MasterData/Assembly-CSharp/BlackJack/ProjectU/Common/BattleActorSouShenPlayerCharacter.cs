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

	protected override void _0024iaC()
	{
		base._0024iaC();
		ConfigDataCharacterTopLvFixInfo configDataCharacterTopLvFixInfo = ConfigDataLoader.Instance.GetConfigDataCharacterTopLvFixInfo(_0024UbC());
		if (configDataCharacterTopLvFixInfo != null && configDataCharacterTopLvFixInfo.FixPropertyGroupId > 0)
		{
			m_compTopLevelPropsFix = new CommonActorTopLevelPropsFix(this, configDataCharacterTopLvFixInfo.FixPropertyGroupId);
			m_compList.Add(m_compTopLevelPropsFix);
		}
		m_compCharacterCostFix = new CommonActorCompCharacterCostFix(this);
		m_compList.Add(m_compCharacterCostFix);
	}

	protected override void _0024OPC()
	{
		if (m_instanceCardInfo != null)
		{
			_0024whA();
			int num = m_instanceCardInfo._0024QLA();
			_0024IHA(num);
		}
	}

	protected override bool _0024pPC()
	{
		if (m_instanceCardInfo._0024QLA() >= ConfigDataSouShenCardGameRuleInfo.Instance.FirstTurnActionCost)
		{
			return true;
		}
		return base._0024pPC();
	}

	public void _0024IHA(int _1)
	{
		m_compCharacterCostFix._0024Ov(_1);
		_0024vAC();
	}
}
