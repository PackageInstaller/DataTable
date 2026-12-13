using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonDuplicatedActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorChar> _0024lj = new List<BattleActorChar>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufSummonDuplicatedActor actorBufSummonDuplicatedActor)
		{
			_0024lj.Clear();
			_0024lj.AddRange(actorBufSummonDuplicatedActor._0024lj);
		}
	}

	protected override void _0024lFC()
	{
		if (_0024HiC() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024iiC());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024iiC(), _0024XS());
		}
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		if (_0024yS() == 1)
		{
			_0024lj.RemoveAll((BattleActorChar battleActorChar) => battleActorChar._0024QbC() || battleActorChar._0024sEC());
			if (_0024lj.Count != 0)
			{
				return false;
			}
		}
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			return;
		}
		if (_0024yS() == 2)
		{
			for (int i = 0; i < _0024lj.Count; i++)
			{
				if (_0024lj.get_Item(i) != null && (!_0024lj.get_Item(i)._0024QbC() || !_0024lj.get_Item(i)._0024sEC()))
				{
					_0024lj.get_Item(i)._0024SEC();
					_0024lj.get_Item(i)._0024oab(_0024lj.get_Item(i), true);
				}
			}
			_0024lj.Clear();
		}
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		int num = 0;
		BattleGrid[,] array = _0024El()._0024gYC();
		Grid2D grid2D = _0024IiC();
		if (_0024bt())
		{
			BattleGrid battleGrid = _0024El()._0024nUc(grid2D.X, grid2D.Y);
			if (battleGrid != null)
			{
				BattleActorChar battleActorChar = battleGrid._0024jH();
				if (battleActorChar != null && battleActorChar._0024QbC())
				{
					battleActorChar._0024SEC();
					battleActorChar._0024oab(battleActorChar, false);
				}
			}
		}
		bool flag = false;
		if (_0024El() is BattleBase battleBase)
		{
			BattleTeamBase battleTeamBase = battleBase._0024FzC();
			if (battleTeamBase != null && battleTeamBase._0024JHA() != _0024zS())
			{
				flag = true;
			}
		}
		foreach (BattleActorBase item in _0024nFC())
		{
			if (_0024XS() > 0 && num >= _0024XS())
			{
				break;
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleActorChar targetChar = (BattleActorChar)item;
			BattleGrid summonDestGrid = null;
			GridUtility._0024Df(array, grid2D, 1, (BattleGrid battleGrid2) =>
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
				DebugUtility._0024Odb("ActorBufSummonDuplicatedActor summon fail, battleType:{0}, battleSceneId:{1}, bufId:{2}, ownerActorId:{3}, duplicateTargetActorId:{4}, summonCenter:{5}, reason:no valid grid", _0024El()._0024Qzc(), _0024El()._0024YYC(), _0024wK(), m_owner._0024EbC(), targetChar._0024EbC(), grid2D);
				continue;
			}
			CharInstanceInfo charInstanceInfo = targetChar._0024mI()._0024LFb();
			int num2 = _0024at();
			if (num2 == -1)
			{
				num2 = targetChar.GetHpPercent() * _0024ct() / 10000;
			}
			_0024El()._0024BAd(charInstanceInfo, num2, _0024YS(), _0024zS(), summonDestGrid._0024dH().m_x, summonDestGrid._0024dH().m_y, out var , out var _, m_owner);
			if ( != null)
			{
				BattleActorChar battleActorChar2 =  as BattleActorChar;
				_0024lj.Add(battleActorChar2);
				m_owner._0024Kab(m_owner, );
				m_owner._0024nDC(battleActorChar2);
				int num3 = _0024At();
				if (num3 != 0)
				{
					._0024jcC(num3, 1, -1, BufSrcType.BuffApply, m_owner, null, null, this);
				}
				num++;
				if (flag)
				{
					._0024dbC(0);
				}
				if (_0024Bt())
				{
					battleActorChar2._0024uEC();
					m_owner._0024uEC();
				}
			}
			else
			{
				DebugUtility._0024Odb("ActorBufSummonDuplicatedActor summon fail, battleType:{0}, battleSceneId:{1}, bufId:{2}, ownerActorId:{3}, duplicateTargetActorId:{4}, summonDestGrid:{5}", _0024El()._0024Qzc(), _0024El()._0024YYC(), _0024wK(), m_owner._0024EbC(), targetChar._0024EbC(), summonDestGrid);
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024bab();
		_0024El()._0024JAd();
		((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
	}

	protected virtual int _0024HiC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024iiC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected virtual Grid2D _0024IiC()
	{
		return m_owner._0024pbC();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected int _0024XS()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024yS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024YS()
	{
		if (m_confInfo.FuncParams.get_Item(4) > 0)
		{
			return m_confInfo.FuncParams.get_Item(4);
		}
		return (int)m_owner._0024kbC();
	}

	protected int _0024zS()
	{
		if (m_confInfo.FuncParams.get_Item(5) > 0)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return m_owner._0024JbC();
	}

	protected int _0024ZS()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected int _0024at()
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

	protected int _0024At()
	{
		if (m_confInfo.FuncParams.Count > 8 && m_confInfo.FuncParams.get_Item(8) >= 0)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return 0;
	}

	protected bool _0024bt()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	protected bool _0024Bt()
	{
		if (m_confInfo.FuncParams.Count > 10)
		{
			return m_confInfo.FuncParams.get_Item(10) > 0;
		}
		return false;
	}

	protected int _0024ct()
	{
		if (m_confInfo.FuncParams.Count > 11)
		{
			return m_confInfo.FuncParams.get_Item(11);
		}
		return 0;
	}
}
