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

		public void _0024ufA(BattleGrid _1)
		{
			if (_1 != null && !Grids.Contains(_1))
			{
				Grids.Add(_1);
			}
		}
	}

	private readonly List<CoverGroundBuffInfo> _0024NO = new List<CoverGroundBuffInfo>();

	private bool _0024oO;

	public override List<BattleGridInfo4Attack> _0024HSC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024HSC(_1, _1, _1, _1, _1);
		if (_0024oO || list.Count == 0)
		{
			return list;
		}
		_0024mfA(list);
		return list;
	}

	public override List<BattleActorChar> _0024mtC(BattleGrid _1, BattleGrid _1, BattleGrid _1 = null)
	{
		List<BattleActorChar> list = base._0024mtC(_1, _1, _1);
		List<BattleGridInfo4Attack> list2 = _0024HSC(_1, _1: false, _1: false, _1);
		SkillCastTargetFilterType skillCastTargetFilterType = _0024OEA();
		foreach (BattleGridInfo4Attack item in list2)
		{
			BattleGrid battleGrid = item.m_battleGrid;
			if (_0024oEA(battleGrid, skillCastTargetFilterType, out var _2))
			{
				if (_2 == null)
				{
					_2 = battleGrid._0024JH();
				}
				if (!list.Contains(_2))
				{
					list.Add(_2);
				}
			}
		}
		return list;
	}

	protected override void _0024tSC()
	{
		_0024oO = true;
		try
		{
			base._0024tSC();
		}
		finally
		{
			_0024oO = false;
		}
		_0024NO.Clear();
		List<BattleGrid> list = new List<BattleGrid>(m_skillPipeGridList);
		List<BattleGrid> list2 = new List<BattleGrid>(m_skillPipeExtraLogicGridList);
		List<BattleGrid> list3 = new List<BattleGrid>();
		List<BattleGrid> list4 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			_0024JfA(item, list3, _1: true);
		}
		foreach (BattleGrid item2 in list2)
		{
			_0024JfA(item2, list4, _1: true);
		}
		foreach (BattleGrid item3 in list3)
		{
			_0024NfA(item3);
		}
		foreach (BattleGrid item4 in list4)
		{
			_0024ofA(item4);
		}
		_0024OfA(list3, m_skillPipeTargetList);
		_0024OfA(list4, m_skillPipeExtraLogicTargetList);
		_0024iDA();
		_0024IDA();
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		base._0024FSC(_1, _1, _1);
		_0024pfA();
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		_0024NO.Clear();
	}

	private void _0024JfA(BattleGrid _1, List<BattleGrid> _1, bool _1)
	{
		BattleActorGroundBuf battleActorGroundBuf = _0024kfA(_1, null);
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
			BattleActorGroundBuf battleActorGroundBuf2 = _0024kfA(battleGrid, config);
			if (battleActorGroundBuf2 == null)
			{
				continue;
			}
			_0024nfA(battleGrid, battleActorGroundBuf2, _1, _1);
			foreach (BattleGrid item in m_env._0024gQC()._0024Hdd(battleGrid._0024DH(), 1))
			{
				if (item != null && !list.Contains(item))
				{
					list.Add(item);
					queue.Enqueue(item);
				}
			}
		}
	}

	private BattleActorGroundBuf _0024kfA(BattleGrid _1, ConfigDataGroundBufInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		BattleActorGroundBuf battleActorGroundBuf = _1._0024OH();
		if (battleActorGroundBuf == null || battleActorGroundBuf._0024MFC() || battleActorGroundBuf._0024ojC())
		{
			return null;
		}
		if (_1 != null && !_0024KfA(_1, battleActorGroundBuf.Config))
		{
			return null;
		}
		if (!_0024lfA(battleActorGroundBuf))
		{
			return null;
		}
		if (_0024LfA(battleActorGroundBuf))
		{
			return null;
		}
		return battleActorGroundBuf;
	}

	private bool _0024KfA(ConfigDataGroundBufInfo _1, ConfigDataGroundBufInfo _1)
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

	private bool _0024lfA(BattleActorGroundBuf _1)
	{
		int num = _0024SfA();
		if (num == 0)
		{
			return true;
		}
		bool flag = BattleTeamTypeRelationship._0024HyA(m_owner._0024gFC(), _1._0024gFC());
		if (num != 1)
		{
			return !flag;
		}
		return flag;
	}

	private bool _0024LfA(BattleActorGroundBuf _1)
	{
		int num = _0024tfA();
		if (num <= 0)
		{
			return false;
		}
		return _1._0024mgC(num) != null;
	}

	private void _0024mfA(List<BattleGridInfo4Attack> _1)
	{
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>(_1);
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGridInfo4Attack item in list)
		{
			list2.Clear();
			_0024JfA(item.m_battleGrid, list2, _1: false);
			foreach (BattleGrid item2 in list2)
			{
				_0024MfA(_1, item2, item.m_extraLogic);
			}
		}
	}

	private void _0024MfA(List<BattleGridInfo4Attack> _1, BattleGrid _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = _0024NEA(_1, m_conf.CastTargetFilterType);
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

	private void _0024nfA(BattleGrid _1, BattleActorGroundBuf _1, List<BattleGrid> _1, bool _1)
	{
		if (!_1.Contains(_1))
		{
			_1.Add(_1);
		}
		if (!_1)
		{
			return;
		}
		foreach (CoverGroundBuffInfo item in _0024NO)
		{
			if (item.GroundBuff == _1)
			{
				item._0024ufA(_1);
				return;
			}
		}
		CoverGroundBuffInfo coverGroundBuffInfo = new CoverGroundBuffInfo(_1);
		coverGroundBuffInfo._0024ufA(_1);
		_0024NO.Add(coverGroundBuffInfo);
	}

	private void _0024NfA(BattleGrid _1)
	{
		if (_1 != null && !m_skillPipeGridList.Contains(_1))
		{
			m_skillPipeGridList.Add(_1);
		}
	}

	private void _0024ofA(BattleGrid _1)
	{
		if (_1 != null && !m_skillPipeExtraLogicGridList.Contains(_1))
		{
			m_skillPipeExtraLogicGridList.Add(_1);
		}
	}

	private void _0024OfA(List<BattleGrid> _1, List<BattleActorBase> _1)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		_0024GDA(_1, list);
		foreach (BattleActorBase item in list)
		{
			if (!_1.Contains(item))
			{
				_1.Add(item);
			}
		}
	}

	private void _0024pfA()
	{
		int num = _0024TfA();
		if (num <= 0 || _0024NO.Count == 0)
		{
			return;
		}
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(num);
		if (configDataGroundBufInfo == null || configDataGroundBufInfo.SizeX != 1 || configDataGroundBufInfo.SizeY != 1)
		{
			DebugUtility._0024rdb("CoverGroundBuffNonNormal target ground buff must be 1x1, skillId:{0}, groundBuffId:{1}", _0024XsC(), num);
		}
		else
		{
			if (!_0024PfA(num))
			{
				return;
			}
			bool flag = false;
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			foreach (CoverGroundBuffInfo item in _0024NO)
			{
				if (_0024RfA(item, num))
				{
					flag = true;
				}
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			if (flag)
			{
				m_env._0024gQC()._0024Lfd();
			}
		}
	}

	private bool _0024PfA(int _1)
	{
		foreach (CoverGroundBuffInfo item in _0024NO)
		{
			if (!_0024qfA(item, _1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024qfA(CoverGroundBuffInfo _1, int _1)
	{
		BattleActorGroundBuf groundBuff = _1.GroundBuff;
		if (groundBuff == null || _1.Grids.Count == 0)
		{
			return false;
		}
		bool flag = !groundBuff._0024MFC() && !groundBuff._0024ojC();
		if (flag)
		{
			if (!_0024lfA(groundBuff) || _0024LfA(groundBuff))
			{
				return false;
			}
		}
		else if (!_0024QfA(_1, _1))
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = m_env._0024gQC();
		foreach (BattleGrid grid in _1.Grids)
		{
			if (grid == null)
			{
				return false;
			}
			BattleActorGroundBuf battleActorGroundBuf = grid._0024OH();
			if (!_0024rfA(battleActorGroundBuf, _1))
			{
				if (flag && battleActorGroundBuf != groundBuff)
				{
					return false;
				}
				if (!flag && battleActorGroundBuf != null && battleActorGroundBuf != groundBuff && !battleActorGroundBuf._0024MFC() && !battleActorGroundBuf._0024ojC())
				{
					return false;
				}
				if (!battleActorEnv._0024ffd(BattleDir.BattleDir_Up, grid._0024DH(), _1, m_owner, null))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024QfA(CoverGroundBuffInfo _1, int _1)
	{
		foreach (BattleGrid grid in _1.Grids)
		{
			if (grid != null && _0024rfA(grid._0024OH(), _1))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024rfA(BattleActorGroundBuf _1, int _1)
	{
		if (_1 != null && !_1._0024MFC() && !_1._0024ojC() && _1.Config.ID == _1 && _1._0024gFC() == m_owner._0024gFC())
		{
			return _1.MasterID == m_owner._0024AFC();
		}
		return false;
	}

	private bool _0024RfA(CoverGroundBuffInfo _1, int _1)
	{
		BattleActorGroundBuf groundBuff = _1.GroundBuff;
		if (groundBuff == null)
		{
			return false;
		}
		bool result = false;
		if (!groundBuff._0024MFC() && !groundBuff._0024ojC())
		{
			groundBuff._0024OjC();
			groundBuff._0024Pab(groundBuff, false);
			result = true;
		}
		foreach (BattleGrid grid in _1.Grids)
		{
			if (grid != null && !_0024rfA(grid._0024OH(), _1) && _0024sfA(grid, _1))
			{
				result = true;
			}
		}
		return result;
	}

	private bool _0024sfA(BattleGrid _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		bool flag = m_env._0024gQC()._0024Efd(_1, (int)m_owner._0024gFC(), m_owner._0024FFC(), _1._0024DH().m_x, _1._0024DH().m_y, 0, out var _2, out var _3, m_owner);
		if (flag)
		{
			if (_2 is BattleActorGroundBuf battleActorGroundBuf)
			{
				battleActorGroundBuf._0024dcA(m_owner._0024AFC());
			}
			m_owner._0024mab(m_owner, _2, 0, 0, m_owner._0024lFC());
		}
		else
		{
			DebugUtility._0024rdb("CoverGroundBuffNonNormal summon ground buff failed, skillId:{0}, groundBuffId:{1}, grid:{2}, errCode:{3}", _0024XsC(), _1, _1._0024DH(), _3);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		return flag;
	}

	private int _0024SfA()
	{
		return m_conf.FuncParams.get_Item(0);
	}

	private int _0024tfA()
	{
		return m_conf.FuncParams.get_Item(1);
	}

	private int _0024TfA()
	{
		return m_conf.FuncParams.get_Item(2);
	}
}
