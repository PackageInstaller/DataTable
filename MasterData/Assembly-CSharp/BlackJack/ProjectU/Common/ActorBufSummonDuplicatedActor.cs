using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonDuplicatedActor(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private readonly List<BattleActorChar> _0024Lj = new List<BattleActorChar>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufSummonDuplicatedActor actorBufSummonDuplicatedActor)
		{
			_0024Lj.Clear();
			_0024Lj.AddRange(actorBufSummonDuplicatedActor._0024Lj);
		}
	}

	protected override void _0024flC()
	{
		if (_0024BNC() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024cNC());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024cNC(), _0024yS());
		}
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024YS() == 1)
		{
			_0024Lj.RemoveAll((BattleActorChar p1) => p1._0024iGC() || p1._0024kkC());
			if (_0024Lj.Count != 0)
			{
				return false;
			}
		}
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			return;
		}
		if (_0024YS() == 2)
		{
			for (int i = 0; i < _0024Lj.Count; i++)
			{
				if (_0024Lj.get_Item(i) != null && (!_0024Lj.get_Item(i)._0024iGC() || !_0024Lj.get_Item(i)._0024kkC()))
				{
					_0024Lj.get_Item(i)._0024KkC();
					_0024Lj.get_Item(i)._0024uAb(_0024Lj.get_Item(i), p3: true);
				}
			}
			_0024Lj.Clear();
		}
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		int num = 0;
		BattleGrid[,] p = _0024El()._0024ked();
		Grid2D grid2D = _0024CNC();
		if (_0024Bt())
		{
			BattleGrid battleGrid = _0024El()._0024eaC(grid2D.X, grid2D.Y);
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null && battleActorChar._0024iGC())
				{
					battleActorChar._0024KkC();
					battleActorChar._0024uAb(battleActorChar, p3: false);
				}
			}
		}
		bool flag = false;
		if (_0024El() is BattleBase battleBase)
		{
			BattleTeamBase battleTeamBase = battleBase._0024JEd();
			if (battleTeamBase != null && battleTeamBase._0024vHA() != _0024ZS())
			{
				flag = true;
			}
		}
		foreach (BattleActorBase item in _0024hlC())
		{
			if (_0024yS() > 0 && num >= _0024yS())
			{
				break;
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleActorChar targetChar = (BattleActorChar)item;
			BattleGrid summonDestGrid = null;
			GridUtility._0024ef(p, grid2D, 1, (BattleGrid battleGrid2) =>
			{
				if (targetChar._0024WI(battleGrid2))
				{
					return false;
				}
				if (targetChar._0024NI(battleGrid2))
				{
					summonDestGrid = battleGrid2;
					return true;
				}
				return false;
			});
			if (summonDestGrid == null)
			{
				DebugUtility._0024VDb("ActorBufSummonDuplicatedActor summon fail, battleType:{0}, battleSceneId:{1}, bufId:{2}, ownerActorId:{3}, duplicateTargetActorId:{4}, summonCenter:{5}, reason:no valid grid", _0024El()._0024HEC(), _0024El()._0024CEd(), _0024wK(), m_owner._0024wgC(), targetChar._0024wgC(), grid2D);
				continue;
			}
			CharInstanceInfo p2 = targetChar._0024mI()._0024tgb();
			int num2 = _0024At();
			if (num2 == -1)
			{
				num2 = targetChar.GetHpPercent() * _0024Ct() / 10000;
			}
			_0024El()._0024Fgd(p2, num2, _0024zS(), _0024ZS(), summonDestGrid._0024DH().m_x, summonDestGrid._0024DH().m_y, out var p3, out var _, m_owner);
			if (p3 != null)
			{
				BattleActorChar battleActorChar2 = p3 as BattleActorChar;
				_0024Lj.Add(battleActorChar2);
				m_owner._0024QAb(m_owner, p3);
				m_owner._0024EjC(battleActorChar2);
				int num3 = _0024bt();
				if (num3 != 0)
				{
					p3._0024AHC(num3, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				num++;
				if (flag)
				{
					p3._0024UgC(0);
				}
				if (_0024ct())
				{
					battleActorChar2._0024mkC();
					m_owner._0024mkC();
				}
			}
			else
			{
				DebugUtility._0024VDb("ActorBufSummonDuplicatedActor summon fail, battleType:{0}, battleSceneId:{1}, bufId:{2}, ownerActorId:{3}, duplicateTargetActorId:{4}, summonDestGrid:{5}", _0024El()._0024HEC(), _0024El()._0024CEd(), _0024wK(), m_owner._0024wgC(), targetChar._0024wgC(), summonDestGrid);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024hAb();
		_0024El()._0024Ngd();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	protected virtual int _0024BNC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024cNC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual Grid2D _0024CNC()
	{
		return m_owner._0024GGC();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected int _0024yS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024YS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024zS()
	{
		if (m_confInfo.FuncParams.get_Item(4) > 0)
		{
			return m_confInfo.FuncParams.get_Item(4);
		}
		return (int)m_owner._0024BGC();
	}

	protected int _0024ZS()
	{
		if (m_confInfo.FuncParams.get_Item(5) > 0)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return m_owner._0024bGC();
	}

	protected int _0024at()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected int _0024At()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			if (m_confInfo.FuncParams.get_Item(7) == 0)
			{
				return m_owner.GetHpPercent();
			}
			if (m_confInfo.FuncParams.get_Item(7) > 0)
			{
				return m_confInfo.FuncParams.get_Item(7);
			}
		}
		return 10000;
	}

	protected int _0024bt()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) >= 0)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	protected bool _0024Bt()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	protected bool _0024ct()
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			return m_confInfo.FuncParams.get_Item(10) > 0;
		}
		return false;
	}

	protected int _0024Ct()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11);
		}
		return 0;
	}
}
