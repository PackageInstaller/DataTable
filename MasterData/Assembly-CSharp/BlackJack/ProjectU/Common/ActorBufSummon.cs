using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummon(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private class SummonConfig
	{
		public int CharId;

		public int Count;

		public int TeamType;

		public int TeamId;
	}

	private readonly List<BattleActorChar> _0024kj = new List<BattleActorChar>();

	private readonly List<SummonConfig> _0024Kj = new List<SummonConfig>();

	protected bool m_inheritGodDemon;

	protected int InheritProperty
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 8)
			{
				return 0;
			}
			return m_confInfo.FuncParams.get_Item(8);
		}
	}

	public override void _0024wFC(ActorBufBase _1)
	{
		base._0024wFC(_1);
		if (_1 is ActorBufSummon actorBufSummon)
		{
			_0024kj.Clear();
			_0024kj.AddRange(actorBufSummon._0024kj);
		}
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		_0024vS();
	}

	protected override bool _0024MFC()
	{
		if (_0024TS() == 1)
		{
			_0024kj.RemoveAll((BattleActorChar battleActorChar) => battleActorChar._0024QbC() || battleActorChar._0024sEC());
			return _0024kj.Count == 0;
		}
		if (_0024TS() == 2)
		{
			foreach (BattleActorChar item in _0024kj)
			{
				if (item._0024Ci())
				{
					return false;
				}
			}
		}
		return true;
	}

	protected override void _0024LFC()
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			return;
		}
		if (_0024TS() == 2)
		{
			_0024RS();
		}
		else if (_0024TS() == 3)
		{
			_0024RS();
			_0024sS();
		}
		BattleGrid[,] array = _0024El()._0024gYC();
		Grid2D grid2D = _0024FiC();
		int charId = _0024Kj.get_Item(0).CharId;
		ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		List<BattleGrid> destGrids = new List<BattleGrid>();
		int num = _0024VS();
		GridUtility._0024Df(array, grid2D, num, (BattleGrid battleGrid) =>
		{
			if (battleGrid != null && battleGrid._0024jH() == null && battleGrid._0024FH(charInfo.MoveType))
			{
				destGrids.Add(battleGrid);
				return true;
			}
			return false;
		});
		Dictionary<PropertiesId, Fix64>  = null;
		PropertyUtil._0024rf(out , m_owner, InheritProperty);
		IBattleActorEnv battleActorEnv = _0024El();
		bool flag = false;
		try
		{
			battleActorEnv._0024uad(_1: false);
			flag = true;
			m_owner._0024bab();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			BattleActorChar battleActorChar = _0024giC();
			int num2 = 0;
			foreach (BattleGrid item in destGrids)
			{
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				SummonConfig summonConfig = _0024wS(num2);
				if (summonConfig == null)
				{
					DebugUtility._0024Pdb("bufSummon error bufId:{0}, summon config is null", _0024wK());
					break;
				}
				battleActorEnv._0024bAd(summonConfig.CharId, _0024tS(), _0024US(), summonConfig.TeamType, summonConfig.TeamId, item._0024dH().m_x, item._0024dH().m_y, , out var _2, out var _3, battleActorChar, m_inheritGodDemon);
				if (_3 == 0)
				{
					_0024kj.Add(_2 as BattleActorChar);
					m_owner._0024Kab(m_owner, _2, 0, 0, null, _0024uS());
					m_owner._0024nDC(_2 as BattleActorChar);
				}
				else
				{
					DebugUtility._0024Pdb("bufSummon error bufId:{0}", _0024wK());
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				num2++;
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024bab();
			battleActorEnv._0024uad(_1: true);
			flag = false;
			battleActorEnv._0024vad();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024uad(_1: true);
			}
		}
		_0024El()._0024JAd();
		((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
	}

	private void _0024RS()
	{
		for (int i = 0; i < _0024kj.Count; i++)
		{
			if (_0024kj.get_Item(i) != null && (!_0024kj.get_Item(i)._0024QbC() || !_0024kj.get_Item(i)._0024sEC()))
			{
				_0024kj.get_Item(i)._0024SEC();
				_0024kj.get_Item(i)._0024oab(_0024kj.get_Item(i), true);
			}
		}
		_0024kj.Clear();
	}

	private void _0024sS()
	{
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024tNC();
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in battleActorEnv._0024nqC())
		{
			if (_0024SS(item))
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (BattleActorChar item2 in list)
		{
			item2._0024SEC();
			item2._0024oab(item2, true);
		}
	}

	private bool _0024SS(BattleActorChar _1)
	{
		foreach (SummonConfig item in _0024Kj)
		{
			if (_1._0024QeC() == item.CharId && _1._0024kbC() == (BattleTeamType)item.TeamType && _1._0024JbC() == item.TeamId)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual Grid2D _0024FiC()
	{
		return m_owner._0024pbC();
	}

	protected virtual BattleActorChar _0024giC()
	{
		return m_owner;
	}

	protected int _0024tS()
	{
		if (m_confInfo.FuncParams.get_Item(2) != 0)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return m_owner._0024fbC();
	}

	protected int _0024TS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int? _0024uS()
	{
		if (m_confInfo.FuncParams.get_Item(6) > 1)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return null;
	}

	protected int _0024US()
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

	private void _0024vS()
	{
		SummonConfig item = new SummonConfig
		{
			CharId = m_confInfo.FuncParams.get_Item(0),
			Count = m_confInfo.FuncParams.get_Item(1),
			TeamType = ((m_confInfo.FuncParams.get_Item(4) <= 0) ? ((int)m_owner._0024kbC()) : m_confInfo.FuncParams.get_Item(4)),
			TeamId = ((m_confInfo.FuncParams.get_Item(5) <= 0) ? m_owner._0024JbC() : m_confInfo.FuncParams.get_Item(5))
		};
		_0024Kj.Add(item);
		int num = 9;
		if (!_0024hiC())
		{
			_0024GiC(num);
			return;
		}
		for (int i = 9; i < m_confInfo.FuncParams.Count; i += 4)
		{
			item = new SummonConfig
			{
				CharId = m_confInfo.FuncParams.get_Item(i),
				Count = m_confInfo.FuncParams.get_Item(i + 1),
				TeamType = ((m_confInfo.FuncParams.get_Item(i + 2) <= 0) ? ((int)m_owner._0024kbC()) : m_confInfo.FuncParams.get_Item(i + 2)),
				TeamId = ((m_confInfo.FuncParams.get_Item(i + 3) <= 0) ? m_owner._0024JbC() : m_confInfo.FuncParams.get_Item(i + 3))
			};
			_0024Kj.Add(item);
			num += 4;
		}
		_0024GiC(num);
	}

	protected virtual void _0024GiC(int _1)
	{
		if (m_confInfo.FuncParams.Count > _1)
		{
			m_inheritGodDemon = m_confInfo.FuncParams.get_Item(_1) > 0;
		}
	}

	protected virtual bool _0024hiC()
	{
		return true;
	}

	private int _0024VS()
	{
		int num = 0;
		foreach (SummonConfig item in _0024Kj)
		{
			num += item.Count;
		}
		return num;
	}

	private SummonConfig _0024wS(int _1)
	{
		foreach (SummonConfig item in _0024Kj)
		{
			if (item.Count > _1)
			{
				return item;
			}
			_1 -= item.Count;
		}
		return null;
	}
}
