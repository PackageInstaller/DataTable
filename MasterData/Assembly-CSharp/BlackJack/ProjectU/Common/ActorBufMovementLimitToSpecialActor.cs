using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMovementLimitToSpecialActor : ActorBufBase, IActorBufMovementLimit
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected BattleActorChar m_cachedTarget;

	public ActorBufMovementLimitToSpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		if (m_srcBuf != null && m_srcBuf is IActorBufWithSpecialTarget actorBufWithSpecialTarget)
		{
			m_cachedTarget = actorBufWithSpecialTarget._0024jlC();
		}
		base._0024IkC(_1);
	}

	public override void _0024CKC(BattleActorChar _1)
	{
		_0024mP(_1: true);
	}

	public override void _0024LkC()
	{
		base._0024LkC();
		_0024mP(_1: false);
	}

	protected override void _0024HkC()
	{
		if (_0024lP())
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActorCharacterAndFacilitie(this, _0024JP(), 0);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024JP(), 0);
		}
		_0024MP();
	}

	public bool _0024YLC(BattleGrid _1)
	{
		if (_0024KP())
		{
			return true;
		}
		if (!_0024zkC())
		{
			return true;
		}
		BattleActorChar battleActorChar = _0024LP();
		if (battleActorChar == null)
		{
			return true;
		}
		Grid2D grid2D = m_owner._0024tFC()._0024DH();
		Grid2D grid2D2 = battleActorChar._0024lFC();
		int x;
		int x2;
		if (grid2D.X >= grid2D2.X)
		{
			x = grid2D.X;
			x2 = grid2D2.X;
		}
		else
		{
			x2 = grid2D.X;
			x = grid2D2.X;
		}
		int y;
		int y2;
		if (grid2D.Y >= grid2D2.Y)
		{
			y = grid2D.Y;
			y2 = grid2D2.Y;
		}
		else
		{
			y2 = grid2D.Y;
			y = grid2D2.Y;
		}
		Grid2D grid2D3 = _1._0024DH();
		if (grid2D3.X >= x2 && grid2D3.X <= x && grid2D3.Y >= y2)
		{
			return grid2D3.Y <= y;
		}
		return false;
	}

	protected int _0024JP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected bool _0024kP()
	{
		if (m_confInfo.FuncParams.Count >= 2)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return true;
	}

	protected bool _0024KP()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	protected bool _0024lP()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3) > 0;
		}
		return false;
	}

	protected BattleActorChar _0024LP()
	{
		if (m_cachedTarget != null)
		{
			return m_cachedTarget;
		}
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
		List<BattleActorBase> list = m_bufEffectTargetsCollector._0024vlC();
		if (list.Count > 0)
		{
			m_cachedTarget = list.First() as BattleActorChar;
		}
		return m_cachedTarget;
	}

	private void _0024mP(bool _1)
	{
		BattleActorChar battleActorChar = _0024LP();
		if (battleActorChar != null && _0024kP())
		{
			m_owner._0024tab(m_owner, battleActorChar, _1, this);
		}
		if (_1)
		{
			return;
		}
		m_owner.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
		{
			bool flag = false;
			if (battleActorBase == m_owner)
			{
				flag = true;
			}
			else if (_0024LP() == battleActorBase)
			{
				flag = true;
			}
			if (flag)
			{
				_0024mP(_1: false);
				m_owner._0024fGC(this);
			}
		};
		if (battleActorChar == null)
		{
			return;
		}
		battleActorChar.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
		{
			bool flag = false;
			if (battleActorBase == m_owner)
			{
				flag = true;
			}
			else if (_0024LP() == battleActorBase)
			{
				flag = true;
			}
			if (flag)
			{
				_0024mP(_1: false);
				m_owner._0024fGC(this);
			}
		};
	}

	private void _0024MP()
	{
		m_owner.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			bool flag = false;
			if (battleActorBase == m_owner)
			{
				flag = true;
			}
			else if (_0024LP() == battleActorBase)
			{
				flag = true;
			}
			if (flag)
			{
				_0024mP(_1: false);
				m_owner._0024fGC(this);
			}
		};
		BattleActorChar battleActorChar = _0024LP();
		if (battleActorChar == null)
		{
			return;
		}
		battleActorChar.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			bool flag = false;
			if (battleActorBase == m_owner)
			{
				flag = true;
			}
			else if (_0024LP() == battleActorBase)
			{
				flag = true;
			}
			if (flag)
			{
				_0024mP(_1: false);
				m_owner._0024fGC(this);
			}
		};
	}

	private void _0024nP(BattleActorBase _1)
	{
		bool flag = false;
		if (_1 == m_owner)
		{
			flag = true;
		}
		else if (_0024LP() == _1)
		{
			flag = true;
		}
		if (flag)
		{
			_0024mP(_1: false);
			m_owner._0024fGC(this);
		}
	}
}
