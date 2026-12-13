using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class Battle4SixXuanXu : Battle4SinglePlayer
{
	private int _0024jV;

	private int _0024JV;

	private readonly List<int> _0024kV = new List<int>();

	public Battle4SixXuanXu(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4SixXuanXu(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo)
		{
			_0024jV = battleRecordSixXuanXuExtraInfo.m_entryId;
			_0024JV = battleRecordSixXuanXuExtraInfo.m_levelId;
			_0024kV.AddRange(battleRecordSixXuanXuExtraInfo.m_talismanIds);
		}
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4SixXuanXu(this, m_playerTeamInputTimeout, _0024jV, _0024JV, _0024kV);
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 2)
		{
			_0024JV = _1.m_battleParams.get_Item(0);
			_0024jV = _1.m_battleParams.get_Item(2);
			_0024kV.Clear();
			for (int i = 3; i < _1.m_battleParams.Count; i++)
			{
				int num = _1.m_battleParams.get_Item(i);
				if (num > 0)
				{
					_0024kV.Add(num);
				}
			}
		}
		if (!base._0024zXC(_1))
		{
			return false;
		}
		_0024xYA();
		return true;
	}

	private void _0024xYA()
	{
		if (m_compRecord._0024VwC().m_extraInfo == null)
		{
			BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo = new BattleRecordSixXuanXuExtraInfo
			{
				m_entryId = _0024jV,
				m_levelId = _0024JV
			};
			battleRecordSixXuanXuExtraInfo.m_talismanIds.AddRange(_0024kV);
			m_compRecord._0024VwC().m_extraInfo = battleRecordSixXuanXuExtraInfo;
		}
	}
}
