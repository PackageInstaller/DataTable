using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivideMapAura(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufOnCharacterMove
{
	protected Grid2D m_fixedDir = Grid2D.Null;

	protected readonly List<BattleGrid> m_leftZone = new List<BattleGrid>();

	protected readonly List<BattleGrid> m_middleZone = new List<BattleGrid>();

	protected readonly List<BattleGrid> m_rightZone = new List<BattleGrid>();

	protected readonly Dictionary<BattleActorBase, int> m_actorBufInfos = new Dictionary<BattleActorBase, int>();

	protected readonly List<int> m_passiveMoveActorIds = new List<int>();

	protected bool m_isInit;

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024So(_1: true);
		_0024to();
		_0024El()._0024yad(this);
		m_owner.EventOnActorRetreat += delegate
		{
			_0024El()._0024Yad(this);
			_0024uo();
		};
		if (m_owner._0024oeC() && m_owner is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie.EventOnChangePos += () =>
			{
				_0024So(_1: false);
				_0024to();
			};
		}
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		_0024El()._0024Yad(this);
		_0024uo();
	}

	public void _0024TGC(BattleActorBase _1, BattleGrid _1)
	{
		if (!m_isInit || !_0024Qo(_1))
		{
			return;
		}
		_0024no(_1, _1, out var _, out var _3);
		if (_3 == _0024Oo())
		{
			int num = _0024po();
			if (num > 0)
			{
				ActorBufTriggerHelper._0024yu(_1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
		if (_0024El()._0024SYC().ActionInitiator != _1)
		{
			_0024Lo(_1, _1);
		}
	}

	private void _0024Lo(BattleActorBase _1, BattleGrid _1)
	{
		int item = _1._0024EbC();
		if (m_passiveMoveActorIds.Contains(item))
		{
			return;
		}
		BattleGrid battleGrid = _0024El()._0024Xad(_1);
		if (battleGrid != _1)
		{
			m_passiveMoveActorIds.Add(item);
			int num = 0;
			if ((m_leftZone.Contains(battleGrid) || m_middleZone.Contains(battleGrid)) && m_rightZone.Contains(_1))
			{
				num = _0024Ro();
			}
			else if ((m_rightZone.Contains(battleGrid) || m_middleZone.Contains(battleGrid)) && m_leftZone.Contains(_1))
			{
				num = _0024so();
			}
			if (num > 0)
			{
				ActorBufTriggerHelper._0024yu(_1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
	}

	protected void _0024mo(BattleActorBase _1, int _1, int _1)
	{
		if (_1 > 0)
		{
			_0024Mo(_1, _1, m_owner);
		}
		if (_1 > 0)
		{
			ActorBufTriggerHelper._0024yu(_1, _1, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
		m_actorBufInfos.set_Item(_1, _1);
	}

	protected void _0024Mo(BattleActorBase _1, int _1, BattleActorBase _1)
	{
		ActorBufBase actorBufBase = _1._0024rBC(_1, m_owner);
		if (actorBufBase != null)
		{
			_1._0024JcC(actorBufBase);
			return;
		}
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(_1);
		if (configDataActorBufInfo == null || configDataActorBufInfo.FuncType != BufFuncType.BufFuncType_Batch)
		{
			return;
		}
		foreach (int funcParam in configDataActorBufInfo.FuncParams)
		{
			ActorBufBase actorBufBase2 = _1._0024rBC(funcParam, m_owner);
			if (actorBufBase2 != null)
			{
				_1._0024JcC(actorBufBase2);
			}
		}
	}

	public void _0024uGC(BattleActorBase _1, bool _1)
	{
		if (!_0024Qo(_1))
		{
			return;
		}
		int num = 0;
		if (_1)
		{
			MovePassThroughInfo movePassThroughInfo = _0024El()._0024tYC();
			if (movePassThroughInfo.m_actorId != _1._0024EbC())
			{
				return;
			}
			num = _0024Vo(movePassThroughInfo.m_path);
		}
		else
		{
			if (_0024El()._0024SYC().ActionInitiator != _1)
			{
				return;
			}
			BattleGrid battleGrid = _0024El()._0024Xad(_1);
			BattleGrid battleGrid2 = _1._0024WbC();
			num = _0024wo(battleGrid, battleGrid2);
		}
		if (num > 0)
		{
			ActorBufTriggerHelper._0024yu(_1, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
		}
	}

	public void _0024UGC(BattleActorBase _1)
	{
		if (m_isInit && _0024Qo(_1))
		{
			_0024no(_1, _1._0024WbC(), out var _, out var _);
		}
	}

	public void _0024vGC()
	{
		m_passiveMoveActorIds.Clear();
	}

	private void _0024no(BattleActorBase _1, BattleGrid _1, out int _1, out int _1)
	{
		m_actorBufInfos.TryGetValue(_1, out _1);
		_1 = _0024To(_1);
		if (_1 != _1)
		{
			_0024mo(_1, _1, _1);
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

	protected bool _0024Qo(BattleActorBase _1)
	{
		return _0024ro() switch
		{
			1 => BattleTeamTypeRelationship._0024FyA(m_owner, _1), 
			2 => !BattleTeamTypeRelationship._0024FyA(m_owner, _1), 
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

	protected void _0024So(bool _1)
	{
		if (_1)
		{
			_0024VGC();
		}
		if (Grid2D._0024ZEb(m_fixedDir, Grid2D.Null))
		{
			return;
		}
		m_leftZone.Clear();
		m_middleZone.Clear();
		m_rightZone.Clear();
		Grid2D grid2D = m_owner._0024pbC();
		foreach (BattleGrid item in _0024El()._0024NUc())
		{
			if (m_fixedDir.X == 0)
			{
				if (item._0024YZc() == grid2D.X)
				{
					m_middleZone.Add(item);
				}
				else if (m_fixedDir.Y > 0)
				{
					if (item._0024YZc() < grid2D.X)
					{
						m_leftZone.Add(item);
					}
					else
					{
						m_rightZone.Add(item);
					}
				}
				else if (item._0024YZc() < grid2D.X)
				{
					m_rightZone.Add(item);
				}
				else
				{
					m_leftZone.Add(item);
				}
			}
			else if (item._0024zZc() == grid2D.Y)
			{
				m_middleZone.Add(item);
			}
			else if (m_fixedDir.X > 0)
			{
				if (item._0024zZc() > grid2D.Y)
				{
					m_leftZone.Add(item);
				}
				else
				{
					m_rightZone.Add(item);
				}
			}
			else if (item._0024zZc() > grid2D.Y)
			{
				m_rightZone.Add(item);
			}
			else
			{
				m_leftZone.Add(item);
			}
		}
	}

	protected virtual void _0024VGC()
	{
		ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
		if (activeSkill != null)
		{
			Grid2D? grid2D = activeSkill._0024PeA();
			if (grid2D.HasValue)
			{
				m_fixedDir = grid2D.Value;
			}
		}
	}

	protected void _0024to()
	{
		BattleTeamBase battleTeamBase = m_owner._0024KbC();
		if (battleTeamBase != null && !battleTeamBase._0024dIA())
		{
			return;
		}
		foreach (BattleActorChar item in _0024El()._0024oqC().ToList())
		{
			if (!_0024Qo(item))
			{
				continue;
			}
			BattleGrid battleGrid = item._0024WbC();
			int num = _0024To(battleGrid);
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
				ActorBufTriggerHelper._0024yu(item, num, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
				m_actorBufInfos.Add(item, num);
			}
		}
		m_isInit = true;
	}

	private int _0024To(BattleGrid _1)
	{
		int result = 0;
		if (m_leftZone.Contains(_1))
		{
			result = _0024No();
		}
		else if (m_rightZone.Contains(_1))
		{
			result = _0024oo();
		}
		else if (m_middleZone.Contains(_1))
		{
			result = _0024Oo();
		}
		return result;
	}

	protected void _0024uo()
	{
		foreach (KeyValuePair<BattleActorBase, int> actorBufInfo in m_actorBufInfos)
		{
			if (actorBufInfo.Key is BattleActorChar battleActorChar && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				_0024Mo(battleActorChar, actorBufInfo.Value, m_owner);
			}
		}
		m_actorBufInfos.Clear();
	}

	protected void _0024Uo(BattleActorBase _1)
	{
		_0024El()._0024Yad(this);
		_0024uo();
	}

	public void _0024vo(BattleActorBase _1)
	{
		m_actorBufInfos.Remove(_1);
	}

	protected int _0024Vo(List<BattleGrid> _1)
	{
		if (_1.Count <= 1)
		{
			return 0;
		}
		BattleGrid battleGrid = _1.get_Item(0);
		BattleGrid battleGrid2 = _1.get_Item(_1.Count - 1);
		return _0024wo(battleGrid, battleGrid2);
	}

	protected int _0024wo(BattleGrid _1, BattleGrid _1)
	{
		if (_1 == _1)
		{
			return 0;
		}
		int result = 0;
		if ((m_leftZone.Contains(_1) || m_middleZone.Contains(_1)) && m_rightZone.Contains(_1))
		{
			result = _0024Po();
		}
		else if ((m_rightZone.Contains(_1) || m_middleZone.Contains(_1)) && m_leftZone.Contains(_1))
		{
			result = _0024qo();
		}
		return result;
	}

	protected void _0024Wo()
	{
		_0024So(_1: false);
		_0024to();
	}
}
