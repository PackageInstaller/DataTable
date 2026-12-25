using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummon(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private class SummonConfig
	{
		public int CharId;

		public int Count;

		public int TeamType;

		public int TeamId;
	}

	private readonly List<BattleActorChar> _0024Kj = new List<BattleActorChar>();

	private readonly List<SummonConfig> _0024lj = new List<SummonConfig>();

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

	public override void _0024qlC(ActorBufBase p1)
	{
		base._0024qlC(p1);
		if (p1 is ActorBufSummon actorBufSummon)
		{
			_0024Kj.Clear();
			_0024Kj.AddRange(actorBufSummon._0024Kj);
		}
	}

	protected override void _0024flC()
	{
		base._0024flC();
		_0024VS();
	}

	protected override bool _0024GlC()
	{
		if (_0024uS() == 1)
		{
			_0024Kj.RemoveAll((BattleActorChar p1) => p1._0024iGC() || p1._0024kkC());
			return _0024Kj.Count == 0;
		}
		if (_0024uS() == 2)
		{
			foreach (BattleActorChar item in _0024Kj)
			{
				if (item._0024di())
				{
					return false;
				}
			}
		}
		return true;
	}

	protected override void _0024FlC()
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			return;
		}
		if (_0024uS() == 2)
		{
			_0024sS();
		}
		else if (_0024uS() == 3)
		{
			_0024sS();
			_0024SS();
		}
		BattleGrid[,] p = _0024El()._0024ked();
		Grid2D p2 = _0024ZnC();
		int charId = _0024lj.get_Item(0).CharId;
		ConfigDataCharacterInfo charInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
		List<BattleGrid> destGrids = new List<BattleGrid>();
		int p3 = _0024wS();
		GridUtility._0024ef(p, p2, p3, (BattleGrid battleGrid) =>
		{
			if (battleGrid != null && battleGrid._0024JH() == null && battleGrid._0024gH(charInfo.MoveType))
			{
				destGrids.Add(battleGrid);
				return true;
			}
			return false;
		});
		Dictionary<PropertiesId, Fix64> p4 = null;
		PropertyUtil._0024Rf(out p4, m_owner, InheritProperty);
		IBattleActorEnv battleActorEnv = _0024El();
		bool flag = false;
		try
		{
			battleActorEnv._0024yFd(p1: false);
			flag = true;
			m_owner._0024hAb();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
			BattleActorChar p5 = _0024aNC();
			int num = 0;
			foreach (BattleGrid item in destGrids)
			{
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
				SummonConfig summonConfig = _0024WS(num);
				if (summonConfig == null)
				{
					DebugUtility._0024WDb("bufSummon error bufId:{0}, summon config is null", _0024wK());
					break;
				}
				battleActorEnv._0024fgd(summonConfig.CharId, _0024TS(), _0024vS(), summonConfig.TeamType, summonConfig.TeamId, item._0024DH().m_x, item._0024DH().m_y, p4, out var p6, out var p7, p5, m_inheritGodDemon);
				if (p7 == 0)
				{
					_0024Kj.Add(p6 as BattleActorChar);
					m_owner._0024QAb(m_owner, p6, 0, 0, null, _0024US());
					m_owner._0024EjC(p6 as BattleActorChar);
				}
				else
				{
					DebugUtility._0024WDb("bufSummon error bufId:{0}", _0024wK());
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
				num++;
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024hAb();
			battleActorEnv._0024yFd(p1: true);
			flag = false;
			battleActorEnv._0024zFd();
		}
		finally
		{
			if (flag)
			{
				battleActorEnv._0024yFd(p1: true);
			}
		}
		_0024El()._0024Ngd();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	private void _0024sS()
	{
		for (int i = 0; i < _0024Kj.Count; i++)
		{
			if (_0024Kj.get_Item(i) != null && (!_0024Kj.get_Item(i)._0024iGC() || !_0024Kj.get_Item(i)._0024kkC()))
			{
				_0024Kj.get_Item(i)._0024KkC();
				_0024Kj.get_Item(i)._0024uAb(_0024Kj.get_Item(i), p3: true);
			}
		}
		_0024Kj.Clear();
	}

	private void _0024SS()
	{
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024OtC();
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in battleActorEnv._0024qVC())
		{
			if (_0024tS(item))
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
			item2._0024KkC();
			item2._0024uAb(item2, p3: true);
		}
	}

	private bool _0024tS(BattleActorChar p1)
	{
		foreach (SummonConfig item in _0024lj)
		{
			if (p1._0024IJC() == item.CharId && p1._0024BGC() == (BattleTeamType)item.TeamType && p1._0024bGC() == item.TeamId)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual Grid2D _0024ZnC()
	{
		return m_owner._0024GGC();
	}

	protected virtual BattleActorChar _0024aNC()
	{
		return m_owner;
	}

	protected int _0024TS()
	{
		if (m_confInfo.FuncParams.get_Item(2) != 0)
		{
			return m_confInfo.FuncParams.get_Item(2);
		}
		return m_owner._0024WgC();
	}

	protected int _0024uS()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected int? _0024US()
	{
		if (m_confInfo.FuncParams.get_Item(6) > 1)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return null;
	}

	protected int _0024vS()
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

	private void _0024VS()
	{
		SummonConfig item = new SummonConfig
		{
			CharId = m_confInfo.FuncParams.get_Item(0),
			Count = m_confInfo.FuncParams.get_Item(1),
			TeamType = ((m_confInfo.FuncParams.get_Item(4) <= 0) ? ((int)m_owner._0024BGC()) : m_confInfo.FuncParams.get_Item(4)),
			TeamId = ((m_confInfo.FuncParams.get_Item(5) <= 0) ? m_owner._0024bGC() : m_confInfo.FuncParams.get_Item(5))
		};
		_0024lj.Add(item);
		int num = 9;
		if (!_0024bNC())
		{
			_0024ANC(num);
			return;
		}
		for (int i = 9; i < m_confInfo.FuncParams.Count; i += 4)
		{
			item = new SummonConfig
			{
				CharId = m_confInfo.FuncParams.get_Item(i),
				Count = m_confInfo.FuncParams.get_Item(i + 1),
				TeamType = ((m_confInfo.FuncParams.get_Item(i + 2) <= 0) ? ((int)m_owner._0024BGC()) : m_confInfo.FuncParams.get_Item(i + 2)),
				TeamId = ((m_confInfo.FuncParams.get_Item(i + 3) <= 0) ? m_owner._0024bGC() : m_confInfo.FuncParams.get_Item(i + 3))
			};
			_0024lj.Add(item);
			num += 4;
		}
		_0024ANC(num);
	}

	protected virtual void _0024ANC(int p1)
	{
		if (m_confInfo.FuncParams.Count > p1)
		{
			m_inheritGodDemon = m_confInfo.FuncParams.get_Item(p1) > 0;
		}
	}

	protected virtual bool _0024bNC()
	{
		return true;
	}

	private int _0024wS()
	{
		int num = 0;
		foreach (SummonConfig item in _0024lj)
		{
			num += item.Count;
		}
		return num;
	}

	private SummonConfig _0024WS(int p1)
	{
		foreach (SummonConfig item in _0024lj)
		{
			if (item.Count > p1)
			{
				return item;
			}
			p1 -= item.Count;
		}
		return null;
	}
}
