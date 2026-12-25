namespace BlackJack.ProjectU.Common;

public class Battle4GDTribulation : Battle4SinglePlayer
{
	private int _0024sV;

	private int _0024SV;

	private int _0024tV;

	public Battle4GDTribulation(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	public Battle4GDTribulation(BattleRecordExtraInfo p1, IPropertiesCalculaterPool p2 = null)
		: base(p2)
	{
		if (p1 != null && p1 is BattleRecordGDTribulationExtraInfo battleRecordGDTribulationExtraInfo)
		{
			_0024sV = battleRecordGDTribulationExtraInfo.m_entryId;
			_0024SV = battleRecordGDTribulationExtraInfo.m_levelId;
			_0024tV = battleRecordGDTribulationExtraInfo.m_leaderCharId;
		}
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 2)
		{
			_0024sV = p1.m_battleParams.get_Item(0);
			_0024SV = p1.m_battleParams.get_Item(1);
			_0024tV = p1.m_battleParams.get_Item(2);
		}
		if (!base._0024dDd(p1))
		{
			return false;
		}
		_0024PzA();
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		if (_0024tV > 0)
		{
			return new BattleCompFormationSetupGDTribulation(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024SV, _0024tV);
		}
		return base._0024Zdd();
	}

	private void _0024PzA()
	{
		if (_0024tV > 0 && m_compRecord._0024YBd().m_extraInfo == null)
		{
			BattleRecordGDTribulationExtraInfo extraInfo = new BattleRecordGDTribulationExtraInfo
			{
				m_entryId = _0024sV,
				m_levelId = _0024SV,
				m_leaderCharId = _0024tV
			};
			m_compRecord._0024YBd().m_extraInfo = extraInfo;
		}
	}
}
