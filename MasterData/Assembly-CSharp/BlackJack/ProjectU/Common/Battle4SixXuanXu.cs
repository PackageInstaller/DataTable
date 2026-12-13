using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class Battle4SixXuanXu : Battle4SinglePlayer
{
	private int _0024mV;

	private int _0024MV;

	private readonly List<int> _0024nV = new List<int>();

	public Battle4SixXuanXu(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4SixXuanXu(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo)
		{
			_0024mV = battleRecordSixXuanXuExtraInfo.m_entryId;
			_0024MV = battleRecordSixXuanXuExtraInfo.m_levelId;
			_0024nV.AddRange(battleRecordSixXuanXuExtraInfo.m_talismanIds);
		}
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4SixXuanXu(this, m_playerTeamInputTimeout, _0024mV, _0024MV, _0024nV);
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 2)
		{
			_0024MV = _1.m_battleParams.get_Item(0);
			_0024mV = _1.m_battleParams.get_Item(2);
			_0024nV.Clear();
			for (int i = 3; i < _1.m_battleParams.Count; i++)
			{
				int num = _1.m_battleParams.get_Item(i);
				if (num > 0)
				{
					_0024nV.Add(num);
				}
			}
		}
		if (!base._0024bCd(_1))
		{
			return false;
		}
		_0024YYA();
		return true;
	}

	private void _0024YYA()
	{
		if (m_compRecord._0024XAd().m_extraInfo == null)
		{
			BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo = new BattleRecordSixXuanXuExtraInfo
			{
				m_entryId = _0024mV,
				m_levelId = _0024MV
			};
			battleRecordSixXuanXuExtraInfo.m_talismanIds.AddRange(_0024nV);
			m_compRecord._0024XAd().m_extraInfo = battleRecordSixXuanXuExtraInfo;
		}
	}
}
