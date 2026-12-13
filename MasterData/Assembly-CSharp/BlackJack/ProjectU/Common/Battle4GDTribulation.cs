namespace BlackJack.ProjectU.Common;

public class Battle4GDTribulation : Battle4SinglePlayer
{
	private int _0024FV;

	private int _0024gV;

	private int _0024GV;

	public Battle4GDTribulation(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4GDTribulation(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordGDTribulationExtraInfo battleRecordGDTribulationExtraInfo)
		{
			_0024FV = battleRecordGDTribulationExtraInfo.m_entryId;
			_0024gV = battleRecordGDTribulationExtraInfo.m_levelId;
			_0024GV = battleRecordGDTribulationExtraInfo.m_leaderCharId;
		}
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 2)
		{
			_0024FV = _1.m_battleParams.get_Item(0);
			_0024gV = _1.m_battleParams.get_Item(1);
			_0024GV = _1.m_battleParams.get_Item(2);
		}
		if (!base._0024bCd(_1))
		{
			return false;
		}
		_0024UYA();
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		if (_0024GV > 0)
		{
			return new BattleCompFormationSetupGDTribulation(this, m_playerTeamInitFormations, m_formationConfirmTimeout, _0024gV, _0024GV);
		}
		return base._0024Xcd();
	}

	private void _0024UYA()
	{
		if (_0024GV > 0 && m_compRecord._0024XAd().m_extraInfo == null)
		{
			BattleRecordGDTribulationExtraInfo extraInfo = new BattleRecordGDTribulationExtraInfo
			{
				m_entryId = _0024FV,
				m_levelId = _0024gV,
				m_leaderCharId = _0024GV
			};
			m_compRecord._0024XAd().m_extraInfo = extraInfo;
		}
	}
}
