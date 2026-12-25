using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivideMapAura(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufOnCharacterMove
{
	protected Grid2D m_fixedDir = Grid2D.Null;

	protected readonly List<BattleGrid> m_leftZone = new List<BattleGrid>();

	protected readonly List<BattleGrid> m_middleZone = new List<BattleGrid>();

	protected readonly List<BattleGrid> m_rightZone = new List<BattleGrid>();

	protected readonly Dictionary<BattleActorBase, int> m_actorBufInfos = new Dictionary<BattleActorBase, int>();

	protected readonly List<int> m_passiveMoveActorIds = new List<int>();

	protected bool m_isInit;

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024So(p1: true);
		_0024to();
		_0024El()._0024cgd(this);
		m_owner.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			_0024El()._0024Cgd(this);
			_0024uo();
		};
		if (m_owner._0024FJC() && m_owner is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie.EventOnChangePos += () =>
			{
				_0024So(p1: false);
				_0024to();
			};
		}
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		_0024El()._0024Cgd(this);
		_0024uo();
	}

	public void _0024NmC(BattleActorBase p1, BattleGrid p2)
	{
		if (!m_isInit || !_0024Qo(p1))
		{
			return;
		}
		_0024no(p1, p2, out var _, out var p4);
		if (p4 == _0024Oo())
		{
			int num = _0024po();
			if (num > 0)
			{
				ActorBufTriggerHelper._0024zu(p1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		if (_0024El()._0024Wed().ActionInitiator != p1)
		{
			_0024Lo(p1, p2);
		}
	}

	private void _0024Lo(BattleActorBase p1, BattleGrid p2)
	{
		int item = p1._0024wgC();
		if (m_passiveMoveActorIds.Contains(item))
		{
			return;
		}
		BattleGrid battleGrid = _0024El()._0024Bgd(p1);
		if (battleGrid != p2)
		{
			m_passiveMoveActorIds.Add(item);
			int num = 0;
			if ((m_leftZone.Contains(battleGrid) || m_middleZone.Contains(battleGrid)) && m_rightZone.Contains(p2))
			{
				num = _0024Ro();
			}
			else if ((m_rightZone.Contains(battleGrid) || m_middleZone.Contains(battleGrid)) && m_leftZone.Contains(p2))
			{
				num = _0024so();
			}
			if (num > 0)
			{
				ActorBufTriggerHelper._0024zu(p1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
	}

	protected void _0024mo(BattleActorBase p1, int p2, int p3)
	{
		if (p2 > 0)
		{
			_0024Mo(p1, p2, m_owner);
		}
		if (p3 > 0)
		{
			ActorBufTriggerHelper._0024zu(p1, p3, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		m_actorBufInfos.set_Item(p1, p3);
	}

	protected void _0024Mo(BattleActorBase p1, int p2, BattleActorBase p3)
	{
		ActorBufBase actorBufBase = p1._0024IhC(p2, m_owner);
		if (actorBufBase != null)
		{
			p1._0024bHC(actorBufBase);
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p2);
		if (configDataActorBufInfo == null || configDataActorBufInfo.FuncType != BufFuncType.BufFuncType_Batch)
		{
			return;
		}
		foreach (int funcParam in configDataActorBufInfo.FuncParams)
		{
			ActorBufBase actorBufBase2 = p1._0024IhC(funcParam, m_owner);
			if (actorBufBase2 != null)
			{
				p1._0024bHC(actorBufBase2);
			}
		}
	}

	public void _0024omC(BattleActorBase p1, bool p2)
	{
		if (!_0024Qo(p1))
		{
			return;
		}
		int num = 0;
		if (p2)
		{
			MovePassThroughInfo movePassThroughInfo = _0024El()._0024xed();
			if (movePassThroughInfo.m_actorId != p1._0024wgC())
			{
				return;
			}
			num = _0024Vo(movePassThroughInfo.m_path);
		}
		else
		{
			if (_0024El()._0024Wed().ActionInitiator != p1)
			{
				return;
			}
			BattleGrid p3 = _0024El()._0024Bgd(p1);
			BattleGrid p4 = p1._0024oGC();
			num = _0024wo(p3, p4);
		}
		if (num > 0)
		{
			ActorBufTriggerHelper._0024zu(p1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
	}

	public void _0024OmC(BattleActorBase p1)
	{
		if (m_isInit && _0024Qo(p1))
		{
			_0024no(p1, p1._0024oGC(), out var _, out var _);
		}
	}

	public void _0024pmC()
	{
		m_passiveMoveActorIds.Clear();
	}

	private void _0024no(BattleActorBase p1, BattleGrid p2, out int p3, out int p4)
	{
		m_actorBufInfos.TryGetValue(p1, out p3);
		p4 = _0024To(p2);
		if (p4 != p3)
		{
			_0024mo(p1, p3, p4);
		}
	}

	protected int _0024No()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024oo()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Oo()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024po()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024Po()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024qo()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected bool _0024Qo(BattleActorBase p1)
	{
		return _0024ro() switch
		{
			1 => BattleTeamTypeRelationship._0024bYA(m_owner, p1), 
			2 => !BattleTeamTypeRelationship._0024bYA(m_owner, p1), 
			_ => true, 
		};
	}

	protected int _0024ro()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return 3;
	}

	protected int _0024Ro()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return -1;
	}

	protected int _0024so()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return -1;
	}

	protected void _0024So(bool p1)
	{
		if (p1)
		{
			_0024PmC();
		}
		if (Grid2D._0024hFb(m_fixedDir, Grid2D.Null))
		{
			return;
		}
		m_leftZone.Clear();
		m_middleZone.Clear();
		m_rightZone.Clear();
		Grid2D grid2D = m_owner._0024GGC();
		foreach (BattleGrid item in _0024El()._0024EaC())
		{
			if (m_fixedDir.X == 0)
			{
				if (item._0024PfC() == grid2D.X)
				{
					m_middleZone.Add(item);
				}
				else if (m_fixedDir.Y > 0)
				{
					if (item._0024PfC() < grid2D.X)
					{
						m_leftZone.Add(item);
					}
					else
					{
						m_rightZone.Add(item);
					}
				}
				else if (item._0024PfC() < grid2D.X)
				{
					m_rightZone.Add(item);
				}
				else
				{
					m_leftZone.Add(item);
				}
			}
			else if (item._0024qfC() == grid2D.Y)
			{
				m_middleZone.Add(item);
			}
			else if (m_fixedDir.X > 0)
			{
				if (item._0024qfC() > grid2D.Y)
				{
					m_leftZone.Add(item);
				}
				else
				{
					m_rightZone.Add(item);
				}
			}
			else if (item._0024qfC() > grid2D.Y)
			{
				m_rightZone.Add(item);
			}
			else
			{
				m_leftZone.Add(item);
			}
		}
	}

	protected virtual void _0024PmC()
	{
		ActorSkillBase activeSkill = _0024El()._0024Wed().ActiveSkill;
		if (activeSkill != null)
		{
			Grid2D? grid2D = activeSkill._0024seA();
			if (grid2D.HasValue)
			{
				m_fixedDir = grid2D.Value;
			}
		}
	}

	protected void _0024to()
	{
		BattleTeamBase battleTeamBase = m_owner._0024cGC();
		if (battleTeamBase != null && !battleTeamBase._0024OIA())
		{
			return;
		}
		foreach (BattleActorChar item in _0024El()._0024rVC().ToList())
		{
			if (!_0024Qo(item))
			{
				continue;
			}
			BattleGrid p = item._0024oGC();
			int num = _0024To(p);
			if (num <= 0)
			{
				continue;
			}
			if (m_actorBufInfos.TryGetValue(item, out var value))
			{
				if (value != num)
				{
					_0024mo(item, value, num);
				}
			}
			else
			{
				ActorBufTriggerHelper._0024zu(item, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
				m_actorBufInfos.Add(item, num);
			}
		}
		m_isInit = true;
	}

	private int _0024To(BattleGrid p1)
	{
		int result = 0;
		if (m_leftZone.Contains(p1))
		{
			result = _0024No();
		}
		else if (m_rightZone.Contains(p1))
		{
			result = _0024oo();
		}
		else if (m_middleZone.Contains(p1))
		{
			result = _0024Oo();
		}
		return result;
	}

	protected void _0024uo()
	{
		foreach (KeyValuePair<BattleActorBase, int> actorBufInfo in m_actorBufInfos)
		{
			if (actorBufInfo.Key is BattleActorChar battleActorChar && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				_0024Mo(battleActorChar, actorBufInfo.Value, m_owner);
			}
		}
		m_actorBufInfos.Clear();
	}

	protected void _0024Uo(BattleActorBase p1)
	{
		_0024El()._0024Cgd(this);
		_0024uo();
	}

	public void _0024vo(BattleActorBase p1)
	{
		m_actorBufInfos.Remove(p1);
	}

	protected int _0024Vo(List<BattleGrid> p1)
	{
		if (p1.Count <= 1)
		{
			return 0;
		}
		BattleGrid p2 = p1.get_Item(0);
		BattleGrid p3 = p1.get_Item(p1.Count - 1);
		return _0024wo(p2, p3);
	}

	protected int _0024wo(BattleGrid p1, BattleGrid p2)
	{
		if (p1 == p2)
		{
			return 0;
		}
		int result = 0;
		if ((m_leftZone.Contains(p1) || m_middleZone.Contains(p1)) && m_rightZone.Contains(p2))
		{
			result = _0024Po();
		}
		else if ((m_rightZone.Contains(p1) || m_middleZone.Contains(p1)) && m_leftZone.Contains(p2))
		{
			result = _0024qo();
		}
		return result;
	}

	protected void _0024Wo()
	{
		_0024So(p1: false);
		_0024to();
	}
}
