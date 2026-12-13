using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonDuplicatedActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorChar> _0024lj = new List<BattleActorChar>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public override void _0024SkC(ActorBufBase _1)
	{
		base._0024SkC(_1);
		if (_1 is ActorBufSummonDuplicatedActor actorBufSummonDuplicatedActor)
		{
			_0024lj.Clear();
			_0024lj.AddRange(actorBufSummonDuplicatedActor._0024lj);
		}
	}

	protected override void _0024HkC()
	{
		if (_0024eMC() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024EMC());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024EMC(), _0024xS());
		}
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (_0024XS() == 1)
		{
			_0024lj.RemoveAll((BattleActorChar battleActorChar) => battleActorChar._0024MFC() || battleActorChar._0024ojC());
			if (_0024lj.Count != 0)
			{
				return false;
			}
		}
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			return;
		}
		if (_0024XS() == 2)
		{
			for (int i = 0; i < _0024lj.Count; i++)
			{
				if (_0024lj.get_Item(i) != null && (!_0024lj.get_Item(i)._0024MFC() || !_0024lj.get_Item(i)._0024ojC()))
				{
					_0024lj.get_Item(i)._0024OjC();
					_0024lj.get_Item(i)._0024Pab(_0024lj.get_Item(i), true);
				}
			}
			_0024lj.Clear();
		}
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		int num = 0;
		BattleGrid[,] array = _0024El()._0024idd();
		Grid2D grid2D = _0024fMC();
		if (_0024At())
		{
			BattleGrid battleGrid = _0024El()._0024jzc(grid2D.X, grid2D.Y);
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar = battleGrid._0024JH();
				if (battleActorChar != null && battleActorChar._0024MFC())
				{
					battleActorChar._0024OjC();
					battleActorChar._0024Pab(battleActorChar, false);
				}
			}
		}
		bool flag = false;
		if (_0024El() is BattleBase battleBase)
		{
			BattleTeamBase battleTeamBase = battleBase._0024HDd();
			if (battleTeamBase != null && battleTeamBase._0024GHA() != _0024YS())
			{
				flag = true;
			}
		}
		foreach (BattleActorBase item in _0024JkC())
		{
			if (_0024xS() > 0 && num >= _0024xS())
			{
				break;
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleActorChar targetChar = (BattleActorChar)item;
			BattleGrid summonDestGrid = null;
			GridUtility._0024ef(array, grid2D, 1, (BattleGrid battleGrid2) =>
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
				DebugUtility._0024qdb("ActorBufSummonDuplicatedActor summon fail, battleType:{0}, battleSceneId:{1}, bufId:{2}, ownerActorId:{3}, duplicateTargetActorId:{4}, summonCenter:{5}, reason:no valid grid", _0024El()._0024MDC(), _0024El()._0024ADd(), _0024wK(), m_owner._0024AFC(), targetChar._0024AFC(), grid2D);
				continue;
			}
			CharInstanceInfo charInstanceInfo = targetChar._0024mI()._0024nFb();
			int num2 = _0024ZS();
			if (num2 == -1)
			{
				num2 = targetChar.GetHpPercent() * _0024Bt() / 10000;
			}
			_0024El()._0024Dfd(charInstanceInfo, num2, _0024yS(), _0024YS(), summonDestGrid._0024DH().m_x, summonDestGrid._0024DH().m_y, out var , out var _, m_owner);
			if ( != null)
			{
				BattleActorChar battleActorChar2 =  as BattleActorChar;
				_0024lj.Add(battleActorChar2);
				m_owner._0024mab(m_owner, );
				m_owner._0024IiC(battleActorChar2);
				int num3 = _0024at();
				if (num3 != 0)
				{
					._0024EGC(num3, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				num++;
				if (flag)
				{
					._0024zfC(0);
				}
				if (_0024bt())
				{
					battleActorChar2._0024qjC();
					m_owner._0024qjC();
				}
			}
			else
			{
				DebugUtility._0024qdb("ActorBufSummonDuplicatedActor summon fail, battleType:{0}, battleSceneId:{1}, bufId:{2}, ownerActorId:{3}, duplicateTargetActorId:{4}, summonDestGrid:{5}", _0024El()._0024MDC(), _0024El()._0024ADd(), _0024wK(), m_owner._0024AFC(), targetChar._0024AFC(), summonDestGrid);
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024Cab();
		_0024El()._0024Lfd();
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
	}

	protected virtual int _0024eMC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024EMC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual Grid2D _0024fMC()
	{
		return m_owner._0024lFC();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected int _0024xS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024XS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024yS()
	{
		if (m_confInfo.FuncParams.get_Item(4) > 0)
		{
			return m_confInfo.FuncParams.get_Item(4);
		}
		return (int)m_owner._0024gFC();
	}

	protected int _0024YS()
	{
		if (m_confInfo.FuncParams.get_Item(5) > 0)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return m_owner._0024FFC();
	}

	protected int _0024zS()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected int _0024ZS()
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

	protected int _0024at()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) >= 0)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	protected bool _0024At()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	protected bool _0024bt()
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			return m_confInfo.FuncParams.get_Item(10) > 0;
		}
		return false;
	}

	protected int _0024Bt()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11);
		}
		return 0;
	}
}
