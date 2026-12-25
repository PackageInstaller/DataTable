using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class Battle4SixXuanXu : Battle4SinglePlayer
{
	private int _0024Cw;

	private int _0024dw;

	private readonly List<int> _0024Dw = new List<int>();

	public Battle4SixXuanXu(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	public Battle4SixXuanXu(BattleRecordExtraInfo p1, IPropertiesCalculaterPool p2 = null)
		: base(p2)
	{
		if (p1 != null && p1 is BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo)
		{
			_0024Cw = battleRecordSixXuanXuExtraInfo.m_entryId;
			_0024dw = battleRecordSixXuanXuExtraInfo.m_levelId;
			_0024Dw.AddRange(battleRecordSixXuanXuExtraInfo.m_talismanIds);
		}
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4SixXuanXu(this, m_playerTeamInputTimeout, _0024Cw, _0024dw, _0024Dw);
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 2)
		{
			_0024dw = p1.m_battleParams.get_Item(0);
			_0024Cw = p1.m_battleParams.get_Item(2);
			_0024Dw.Clear();
			for (int i = 3; i < p1.m_battleParams.Count; i++)
			{
				int num = p1.m_battleParams.get_Item(i);
				if (num > 0)
				{
					_0024Dw.Add(num);
				}
			}
		}
		if (!base._0024dDd(p1))
		{
			return false;
		}
		_0024dZA();
		return true;
	}

	private void _0024dZA()
	{
		if (m_compRecord._0024YBd().m_extraInfo == null)
		{
			BattleRecordSixXuanXuExtraInfo battleRecordSixXuanXuExtraInfo = new BattleRecordSixXuanXuExtraInfo
			{
				m_entryId = _0024Cw,
				m_levelId = _0024dw
			};
			battleRecordSixXuanXuExtraInfo.m_talismanIds.AddRange(_0024Dw);
			m_compRecord._0024YBd().m_extraInfo = battleRecordSixXuanXuExtraInfo;
		}
	}
}
