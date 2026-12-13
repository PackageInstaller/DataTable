using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCoverGroundBuffNonNormal(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	private class CoverGroundBuffInfo
	{
		public readonly BattleActorGroundBuf GroundBuff;

		public readonly List<BattleGrid> Grids = new List<BattleGrid>();

		public CoverGroundBuffInfo(BattleActorGroundBuf _1)
		{
			GroundBuff = _1;
		}

		public void _0024wfA(BattleGrid _1)
		{
			if (_1 != null && !Grids.Contains(_1))
			{
				Grids.Add(_1);
			}
		}
	}

	private readonly List<CoverGroundBuffInfo> _0024tO = new List<CoverGroundBuffInfo>();

	private bool _0024TO;

	public override List<BattleGridInfo4Attack> _0024KoC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024KoC(_1, _1, _1, _1, _1);
		if (_0024TO || list.Count == 0)
		{
			return list;
		}
		_0024ofA(list);
		return list;
	}

	public override List<BattleActorChar> _0024POC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = base._0024POC(_1, _1, _1);
		List<BattleGridInfo4Attack> list2 = _0024KoC(_1, _1: false, _1: false, _1);
		SkillCastTargetFilterType skillCastTargetFilterType = _0024QEA();
		foreach (BattleGridInfo4Attack item in list2)
		{
			BattleGrid battleGrid = item.m_battleGrid;
			if (_0024qEA(battleGrid, skillCastTargetFilterType, out var _2))
			{
				if (_2 == null)
				{
					_2 = battleGrid._0024jH();
				}
				if (!list.Contains(_2))
				{
					list.Add(_2);
				}
			}
		}
		return list;
	}

	protected override void _0024WoC()
	{
		_0024TO = true;
		try
		{
			base._0024WoC();
		}
		finally
		{
			_0024TO = false;
		}
		_0024tO.Clear();
		List<BattleGrid> list = new List<BattleGrid>(m_skillPipeGridList);
		List<BattleGrid> list2 = new List<BattleGrid>(m_skillPipeExtraLogicGridList);
		List<BattleGrid> list3 = new List<BattleGrid>();
		List<BattleGrid> list4 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			_0024LfA(item, list3, _1: true);
		}
		foreach (BattleGrid item2 in list2)
		{
			_0024LfA(item2, list4, _1: true);
		}
		foreach (BattleGrid item3 in list3)
		{
			_0024PfA(item3);
		}
		foreach (BattleGrid item4 in list4)
		{
			_0024qfA(item4);
		}
		_0024QfA(list3, m_skillPipeTargetList);
		_0024QfA(list4, m_skillPipeExtraLogicTargetList);
		_0024kDA();
		_0024KDA();
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024IoC(_1, _1, _1);
		_0024rfA();
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024tO.Clear();
	}

	private void _0024LfA(BattleGrid _1, List<BattleGrid> _1, bool _1)
	{
		BattleActorGroundBuf battleActorGroundBuf = _0024mfA(_1, null);
		if (battleActorGroundBuf == null)
		{
			return;
		}
		ConfigDataGroundBufInfo config = battleActorGroundBuf.Config;
		Queue<BattleGrid> queue = new Queue<BattleGrid>();
		List<BattleGrid> list = new List<BattleGrid>();
		queue.Enqueue(_1);
		list.Add(_1);
		while (queue.Count > 0)
		{
			BattleGrid battleGrid = queue.Dequeue();
			BattleActorGroundBuf battleActorGroundBuf2 = _0024mfA(battleGrid, config);
			if (battleActorGroundBuf2 == null)
			{
				continue;
			}
			_0024pfA(battleGrid, battleActorGroundBuf2, _1, _1);
			foreach (BattleGrid item in m_env._0024JmC()._0024FYC(battleGrid._0024dH(), 1))
			{
				if (item != null && !list.Contains(item))
				{
					list.Add(item);
					queue.Enqueue(item);
				}
			}
		}
	}

	private BattleActorGroundBuf _0024mfA(BattleGrid _1, ConfigDataGroundBufInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorGroundBuf battleActorGroundBuf = _1._0024oH();
		if (battleActorGroundBuf == null || battleActorGroundBuf._0024QbC() || battleActorGroundBuf._0024sEC())
		{
			return null;
		}
		if (_1 != null && !_0024MfA(_1, battleActorGroundBuf.Config))
		{
			return null;
		}
		if (!_0024nfA(battleActorGroundBuf))
		{
			return null;
		}
		if (_0024NfA(battleActorGroundBuf))
		{
			return null;
		}
		return battleActorGroundBuf;
	}

	private bool _0024MfA(ConfigDataGroundBufInfo _1, ConfigDataGroundBufInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1.ID == _1.ID)
		{
			return true;
		}
		if (_1.Categories == null || _1.Categories == null)
		{
			return false;
		}
		foreach (GroundBufCategory category in _1.Categories)
		{
			if (category == GroundBufCategory.GroundBufCategory_None)
			{
				continue;
			}
			foreach (GroundBufCategory category2 in _1.Categories)
			{
				if (category == category2)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024nfA(BattleActorGroundBuf _1)
	{
		int num = _0024UfA();
		if (num == 0)
		{
			return true;
		}
		bool flag = BattleTeamTypeRelationship._0024gyA(m_owner._0024kbC(), _1._0024kbC());
		if (num != 1)
		{
			return !flag;
		}
		return flag;
	}

	private bool _0024NfA(BattleActorGroundBuf _1)
	{
		int num = _0024vfA();
		if (num <= 0)
		{
			return false;
		}
		return _1._0024QBC(num) != null;
	}

	private void _0024ofA(List<BattleGridInfo4Attack> _1)
	{
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>(_1);
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGridInfo4Attack item in list)
		{
			list2.Clear();
			_0024LfA(item.m_battleGrid, list2, _1: false);
			foreach (BattleGrid item2 in list2)
			{
				_0024OfA(_1, item2, item.m_extraLogic);
			}
		}
	}

	private void _0024OfA(List<BattleGridInfo4Attack> _1, BattleGrid _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = _0024PEA(_1, m_conf.CastTargetFilterType);
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i).m_battleGrid == _1)
			{
				BattleGridInfo4Attack value = _1.get_Item(i);
				value.m_attackable |= flag;
				value.m_extraLogic |= _1;
				_1.set_Item(i, value);
				return;
			}
		}
		_1.Add(new BattleGridInfo4Attack
		{
			m_battleGrid = _1,
			m_attackable = flag,
			m_extraLogic = _1
		});
	}

	private void _0024pfA(BattleGrid _1, BattleActorGroundBuf _1, List<BattleGrid> _1, bool _1)
	{
		if (!_1.Contains(_1))
		{
			_1.Add(_1);
		}
		if (!_1)
		{
			return;
		}
		foreach (CoverGroundBuffInfo item in _0024tO)
		{
			if (item.GroundBuff == _1)
			{
				item._0024wfA(_1);
				return;
			}
		}
		CoverGroundBuffInfo coverGroundBuffInfo = new CoverGroundBuffInfo(_1);
		coverGroundBuffInfo._0024wfA(_1);
		_0024tO.Add(coverGroundBuffInfo);
	}

	private void _0024PfA(BattleGrid _1)
	{
		if (_1 != null && !m_skillPipeGridList.Contains(_1))
		{
			m_skillPipeGridList.Add(_1);
		}
	}

	private void _0024qfA(BattleGrid _1)
	{
		if (_1 != null && !m_skillPipeExtraLogicGridList.Contains(_1))
		{
			m_skillPipeExtraLogicGridList.Add(_1);
		}
	}

	private void _0024QfA(List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		_0024woC(_1, list);
		foreach (BattleActorBase item in list)
		{
			if (!_1.Contains(item))
			{
				_1.Add(item);
			}
		}
	}

	private void _0024rfA()
	{
		int num = _0024VfA();
		if (num <= 0 || _0024tO.Count == 0)
		{
			return;
		}
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(num);
		if (configDataGroundBufInfo == null || configDataGroundBufInfo.SizeX != 1 || configDataGroundBufInfo.SizeY != 1)
		{
			DebugUtility._0024Pdb("CoverGroundBuffNonNormal target ground buff must be 1x1, skillId:{0}, groundBuffId:{1}", _0024AoC(), num);
		}
		else
		{
			if (!_0024RfA(num))
			{
				return;
			}
			bool flag = false;
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			foreach (CoverGroundBuffInfo item in _0024tO)
			{
				if (_0024TfA(item, num))
				{
					flag = true;
				}
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			if (flag)
			{
				m_env._0024JmC()._0024JAd();
			}
		}
	}

	private bool _0024RfA(int _1)
	{
		foreach (CoverGroundBuffInfo item in _0024tO)
		{
			if (!_0024sfA(item, _1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024sfA(CoverGroundBuffInfo _1, int _1)
	{
		BattleActorGroundBuf groundBuff = _1.GroundBuff;
		if (groundBuff == null || _1.Grids.Count == 0)
		{
			return false;
		}
		bool flag = !groundBuff._0024QbC() && !groundBuff._0024sEC();
		if (flag)
		{
			if (!_0024nfA(groundBuff) || _0024NfA(groundBuff))
			{
				return false;
			}
		}
		else if (!_0024SfA(_1, _1))
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = m_env._0024JmC();
		foreach (BattleGrid grid in _1.Grids)
		{
			if (grid == null)
			{
				return false;
			}
			BattleActorGroundBuf battleActorGroundBuf = grid._0024oH();
			if (!_0024tfA(battleActorGroundBuf, _1))
			{
				if (flag && battleActorGroundBuf != groundBuff)
				{
					return false;
				}
				if (!flag && battleActorGroundBuf != null && battleActorGroundBuf != groundBuff && !battleActorGroundBuf._0024QbC() && !battleActorGroundBuf._0024sEC())
				{
					return false;
				}
				if (!battleActorEnv._0024dAd(BattleDir.BattleDir_Up, grid._0024dH(), _1, m_owner, null))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024SfA(CoverGroundBuffInfo _1, int _1)
	{
		foreach (BattleGrid grid in _1.Grids)
		{
			if (grid != null && _0024tfA(grid._0024oH(), _1))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024tfA(BattleActorGroundBuf _1, int _1)
	{
		if (_1 != null && !_1._0024QbC() && !_1._0024sEC() && _1.Config.ID == _1 && _1._0024kbC() == m_owner._0024kbC())
		{
			return _1.MasterID == m_owner._0024EbC();
		}
		return false;
	}

	private bool _0024TfA(CoverGroundBuffInfo _1, int _1)
	{
		BattleActorGroundBuf groundBuff = _1.GroundBuff;
		if (groundBuff == null)
		{
			return false;
		}
		bool result = false;
		if (!groundBuff._0024QbC() && !groundBuff._0024sEC())
		{
			groundBuff._0024SEC();
			groundBuff._0024oab(groundBuff, false);
			result = true;
		}
		foreach (BattleGrid grid in _1.Grids)
		{
			if (grid != null && !_0024tfA(grid._0024oH(), _1) && _0024ufA(grid, _1))
			{
				result = true;
			}
		}
		return result;
	}

	private bool _0024ufA(BattleGrid _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		bool flag = m_env._0024JmC()._0024CAd(_1, (int)m_owner._0024kbC(), m_owner._0024JbC(), _1._0024dH().m_x, _1._0024dH().m_y, 0, out var _2, out var _3, m_owner);
		if (flag)
		{
			if (_2 is BattleActorGroundBuf battleActorGroundBuf)
			{
				battleActorGroundBuf._0024FcA(m_owner._0024EbC());
			}
			m_owner._0024Kab(m_owner, _2, 0, 0, m_owner._0024pbC());
		}
		else
		{
			DebugUtility._0024Pdb("CoverGroundBuffNonNormal summon ground buff failed, skillId:{0}, groundBuffId:{1}, grid:{2}, errCode:{3}", _0024AoC(), _1, _1._0024dH(), _3);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		return flag;
	}

	private int _0024UfA()
	{
		return m_conf.FuncParams.get_Item(0);
	}

	private int _0024vfA()
	{
		return m_conf.FuncParams.get_Item(1);
	}

	private int _0024VfA()
	{
		return m_conf.FuncParams.get_Item(2);
	}
}
