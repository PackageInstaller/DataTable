namespace BlackJack.ProjectU.Common;

public class Battle4GDTribulation : Battle4SinglePlayer
{
	private int _0024dV;

	private int _0024DV;

	private int _0024eV;

	public Battle4GDTribulation(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4GDTribulation(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordGDTribulationExtraInfo battleRecordGDTribulationExtraInfo)
		{
			_0024dV = battleRecordGDTribulationExtraInfo.m_entryId;
			_0024DV = battleRecordGDTribulationExtraInfo.m_levelId;
			_0024eV = battleRecordGDTribulationExtraInfo.m_leaderCharId;
		}
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 2)
		{
			_0024dV = _1.m_battleParams.get_Item(0);
			_0024DV = _1.m_battleParams.get_Item(1);
			_0024eV = _1.m_battleParams.get_Item(2);
		}
		if (!base._0024zXC(_1))
		{
			return false;
		}
		_0024TYA();
		return true;
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		if (_0024eV > 0)
		{
			return new BattleCompFormationSetupGDTribulation(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024DV, _0024eV);
		}
		return base._0024VXC();
	}

	private void _0024TYA()
	{
		if (_0024eV > 0 && m_compRecord._0024VwC().m_extraInfo == null)
		{
			BattleRecordGDTribulationExtraInfo extraInfo = new BattleRecordGDTribulationExtraInfo
			{
				m_entryId = _0024dV,
				m_levelId = _0024DV,
				m_leaderCharId = _0024eV
			};
			m_compRecord._0024VwC().m_extraInfo = extraInfo;
		}
	}
}
