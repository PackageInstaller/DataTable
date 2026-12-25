using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCoverGroundBuffNonNormal(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	private class CoverGroundBuffInfo
	{
		public readonly BattleActorGroundBuf GroundBuff;

		public readonly List<BattleGrid> Grids = new List<BattleGrid>();

		public CoverGroundBuffInfo(BattleActorGroundBuf p1)
		{
			GroundBuff = p1;
		}

		public void _0024zfA(BattleGrid p1)
		{
			if (p1 != null && !Grids.Contains(p1))
			{
				Grids.Add(p1);
			}
		}
	}

	private readonly List<CoverGroundBuffInfo> _0024vO = new List<CoverGroundBuffInfo>();

	private bool _0024VO;

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024gTC(p1, p2, p3, p4, p5);
		if (_0024VO || list.Count == 0)
		{
			return list;
		}
		_0024rfA(list);
		return list;
	}

	public override List<BattleActorChar> _0024muC(BattleGrid p1, BattleGrid p2, BattleGrid p3 = null)
	{
		List<BattleActorChar> list = base._0024muC(p1, p2, p3);
		List<BattleGridInfo4Attack> list2 = _0024gTC(p2, p2: false, p3: false, p3);
		SkillCastTargetFilterType p4 = _0024TEA();
		foreach (BattleGridInfo4Attack item in list2)
		{
			BattleGrid battleGrid = item.m_battleGrid;
			if (_0024tEA(battleGrid, p4, out var p5))
			{
				if (p5 == null)
				{
					p5 = battleGrid._0024JH();
				}
				if (!list.Contains(p5))
				{
					list.Add(p5);
				}
			}
		}
		return list;
	}

	protected override void _0024tTC()
	{
		_0024VO = true;
		try
		{
			base._0024tTC();
		}
		finally
		{
			_0024VO = false;
		}
		_0024vO.Clear();
		List<BattleGrid> list = new List<BattleGrid>(m_skillPipeGridList);
		List<BattleGrid> list2 = new List<BattleGrid>(m_skillPipeExtraLogicGridList);
		List<BattleGrid> list3 = new List<BattleGrid>();
		List<BattleGrid> list4 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			_0024OfA(item, list3, p3: true);
		}
		foreach (BattleGrid item2 in list2)
		{
			_0024OfA(item2, list4, p3: true);
		}
		foreach (BattleGrid item3 in list3)
		{
			_0024SfA(item3);
		}
		foreach (BattleGrid item4 in list4)
		{
			_0024tfA(item4);
		}
		_0024TfA(list3, m_skillPipeTargetList);
		_0024TfA(list4, m_skillPipeExtraLogicTargetList);
		_0024MDA();
		_0024nDA();
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		base._0024eTC(p1, p2, p3);
		_0024ufA();
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024vO.Clear();
	}

	private void _0024OfA(BattleGrid p1, List<BattleGrid> p2, bool p3)
	{
		BattleActorGroundBuf battleActorGroundBuf = _0024pfA(p1, null);
		if (battleActorGroundBuf == null)
		{
			return;
		}
		ConfigDataGroundBufInfo config = battleActorGroundBuf.Config;
		Queue<BattleGrid> queue = new Queue<BattleGrid>();
		List<BattleGrid> list = new List<BattleGrid>();
		queue.Enqueue(p1);
		list.Add(p1);
		while (queue.Count > 0)
		{
			BattleGrid battleGrid = queue.Dequeue();
			BattleActorGroundBuf battleActorGroundBuf2 = _0024pfA(battleGrid, config);
			if (battleActorGroundBuf2 == null)
			{
				continue;
			}
			_0024sfA(battleGrid, battleActorGroundBuf2, p2, p3);
			foreach (BattleGrid item in m_env._0024ERC()._0024Jed(battleGrid._0024DH(), 1))
			{
				if (item != null && !list.Contains(item))
				{
					list.Add(item);
					queue.Enqueue(item);
				}
			}
		}
	}

	private BattleActorGroundBuf _0024pfA(BattleGrid p1, ConfigDataGroundBufInfo p2)
	{
		if (p1 == null)
		{
			return null;
		}
		BattleActorGroundBuf battleActorGroundBuf = p1._0024OH();
		if (battleActorGroundBuf == null || battleActorGroundBuf._0024iGC() || battleActorGroundBuf._0024kkC())
		{
			return null;
		}
		if (p2 != null && !_0024PfA(p2, battleActorGroundBuf.Config))
		{
			return null;
		}
		if (!_0024qfA(battleActorGroundBuf))
		{
			return null;
		}
		if (_0024QfA(battleActorGroundBuf))
		{
			return null;
		}
		return battleActorGroundBuf;
	}

	private bool _0024PfA(ConfigDataGroundBufInfo p1, ConfigDataGroundBufInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1.ID == p2.ID)
		{
			return true;
		}
		if (p1.Categories == null || p2.Categories == null)
		{
			return false;
		}
		foreach (GroundBufCategory category in p1.Categories)
		{
			if (category == GroundBufCategory.GroundBufCategory_None)
			{
				continue;
			}
			foreach (GroundBufCategory category2 in p2.Categories)
			{
				if (category == category2)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024qfA(BattleActorGroundBuf p1)
	{
		int num = _0024XfA();
		if (num == 0)
		{
			return true;
		}
		bool flag = BattleTeamTypeRelationship._0024BYA(m_owner._0024BGC(), p1._0024BGC());
		if (num != 1)
		{
			return !flag;
		}
		return flag;
	}

	private bool _0024QfA(BattleActorGroundBuf p1)
	{
		int num = _0024yfA();
		if (num <= 0)
		{
			return false;
		}
		return p1._0024ihC(num) != null;
	}

	private void _0024rfA(List<BattleGridInfo4Attack> p1)
	{
		List<BattleGridInfo4Attack> list = new List<BattleGridInfo4Attack>(p1);
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGridInfo4Attack item in list)
		{
			list2.Clear();
			_0024OfA(item.m_battleGrid, list2, p3: false);
			foreach (BattleGrid item2 in list2)
			{
				_0024RfA(p1, item2, item.m_extraLogic);
			}
		}
	}

	private void _0024RfA(List<BattleGridInfo4Attack> p1, BattleGrid p2, bool p3)
	{
		if (p2 == null)
		{
			return;
		}
		bool flag = _0024SEA(p2, m_conf.CastTargetFilterType);
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i).m_battleGrid == p2)
			{
				BattleGridInfo4Attack value = p1.get_Item(i);
				value.m_attackable |= flag;
				value.m_extraLogic |= p3;
				p1.set_Item(i, value);
				return;
			}
		}
		p1.Add(new BattleGridInfo4Attack
		{
			m_battleGrid = p2,
			m_attackable = flag,
			m_extraLogic = p3
		});
	}

	private void _0024sfA(BattleGrid p1, BattleActorGroundBuf p2, List<BattleGrid> p3, bool p4)
	{
		if (!p3.Contains(p1))
		{
			p3.Add(p1);
		}
		if (!p4)
		{
			return;
		}
		foreach (CoverGroundBuffInfo item in _0024vO)
		{
			if (item.GroundBuff == p2)
			{
				item._0024zfA(p1);
				return;
			}
		}
		CoverGroundBuffInfo coverGroundBuffInfo = new CoverGroundBuffInfo(p2);
		coverGroundBuffInfo._0024zfA(p1);
		_0024vO.Add(coverGroundBuffInfo);
	}

	private void _0024SfA(BattleGrid p1)
	{
		if (p1 != null && !m_skillPipeGridList.Contains(p1))
		{
			m_skillPipeGridList.Add(p1);
		}
	}

	private void _0024tfA(BattleGrid p1)
	{
		if (p1 != null && !m_skillPipeExtraLogicGridList.Contains(p1))
		{
			m_skillPipeExtraLogicGridList.Add(p1);
		}
	}

	private void _0024TfA(List<BattleGrid> p1, List<BattleActorBase> p2)
	{
		List<BattleActorBase> list = new List<BattleActorBase>();
		_0024STC(p1, list);
		foreach (BattleActorBase item in list)
		{
			if (!p2.Contains(item))
			{
				p2.Add(item);
			}
		}
	}

	private void _0024ufA()
	{
		int num = _0024YfA();
		if (num <= 0 || _0024vO.Count == 0)
		{
			return;
		}
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(num);
		if (configDataGroundBufInfo == null || configDataGroundBufInfo.SizeX != 1 || configDataGroundBufInfo.SizeY != 1)
		{
			DebugUtility._0024WDb("CoverGroundBuffNonNormal target ground buff must be 1x1, skillId:{0}, groundBuffId:{1}", _0024wtC(), num);
		}
		else
		{
			if (!_0024UfA(num))
			{
				return;
			}
			bool flag = false;
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
			foreach (CoverGroundBuffInfo item in _0024vO)
			{
				if (_0024WfA(item, num))
				{
					flag = true;
				}
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			if (flag)
			{
				m_env._0024ERC()._0024Ngd();
			}
		}
	}

	private bool _0024UfA(int p1)
	{
		foreach (CoverGroundBuffInfo item in _0024vO)
		{
			if (!_0024vfA(item, p1))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024vfA(CoverGroundBuffInfo p1, int p2)
	{
		BattleActorGroundBuf groundBuff = p1.GroundBuff;
		if (groundBuff == null || p1.Grids.Count == 0)
		{
			return false;
		}
		bool flag = !groundBuff._0024iGC() && !groundBuff._0024kkC();
		if (flag)
		{
			if (!_0024qfA(groundBuff) || _0024QfA(groundBuff))
			{
				return false;
			}
		}
		else if (!_0024VfA(p1, p2))
		{
			return false;
		}
		IBattleActorEnv battleActorEnv = m_env._0024ERC();
		foreach (BattleGrid grid in p1.Grids)
		{
			if (grid == null)
			{
				return false;
			}
			BattleActorGroundBuf battleActorGroundBuf = grid._0024OH();
			if (!_0024wfA(battleActorGroundBuf, p2))
			{
				if (flag && battleActorGroundBuf != groundBuff)
				{
					return false;
				}
				if (!flag && battleActorGroundBuf != null && battleActorGroundBuf != groundBuff && !battleActorGroundBuf._0024iGC() && !battleActorGroundBuf._0024kkC())
				{
					return false;
				}
				if (!battleActorEnv._0024hgd(BattleDir.BattleDir_Up, grid._0024DH(), p2, m_owner, null))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool _0024VfA(CoverGroundBuffInfo p1, int p2)
	{
		foreach (BattleGrid grid in p1.Grids)
		{
			if (grid != null && _0024wfA(grid._0024OH(), p2))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024wfA(BattleActorGroundBuf p1, int p2)
	{
		if (p1 != null && !p1._0024iGC() && !p1._0024kkC() && p1.Config.ID == p2 && p1._0024BGC() == m_owner._0024BGC())
		{
			return p1.MasterID == m_owner._0024wgC();
		}
		return false;
	}

	private bool _0024WfA(CoverGroundBuffInfo p1, int p2)
	{
		BattleActorGroundBuf groundBuff = p1.GroundBuff;
		if (groundBuff == null)
		{
			return false;
		}
		bool result = false;
		if (!groundBuff._0024iGC() && !groundBuff._0024kkC())
		{
			groundBuff._0024KkC();
			groundBuff._0024uAb(groundBuff, p3: false);
			result = true;
		}
		foreach (BattleGrid grid in p1.Grids)
		{
			if (grid != null && !_0024wfA(grid._0024OH(), p2) && _0024xfA(grid, p2))
			{
				result = true;
			}
		}
		return result;
	}

	private bool _0024xfA(BattleGrid p1, int p2)
	{
		if (p1 == null)
		{
			return false;
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		bool flag = m_env._0024ERC()._0024Ggd(p2, (int)m_owner._0024BGC(), m_owner._0024bGC(), p1._0024DH().m_x, p1._0024DH().m_y, 0, out var p3, out var p4, m_owner);
		if (flag)
		{
			if (p3 is BattleActorGroundBuf battleActorGroundBuf)
			{
				battleActorGroundBuf._0024icA(m_owner._0024wgC());
			}
			m_owner._0024QAb(m_owner, p3, 0, 0, m_owner._0024GGC());
		}
		else
		{
			DebugUtility._0024WDb("CoverGroundBuffNonNormal summon ground buff failed, skillId:{0}, groundBuffId:{1}, grid:{2}, errCode:{3}", _0024wtC(), p2, p1._0024DH(), p4);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		return flag;
	}

	private int _0024XfA()
	{
		return m_conf.FuncParams.get_Item(0);
	}

	private int _0024yfA()
	{
		return m_conf.FuncParams.get_Item(1);
	}

	private int _0024YfA()
	{
		return m_conf.FuncParams.get_Item(2);
	}
}
