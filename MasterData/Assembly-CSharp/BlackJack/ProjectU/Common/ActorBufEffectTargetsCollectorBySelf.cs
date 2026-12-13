using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelf : ActorBufEffectTargetsCollector
{
	private readonly List<BattleActorBase> _0024Di = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024ei = new List<Grid2D>();

	private readonly int _0024Ei;

	private bool _0024fi;

	private List<BattleGrid> _0024Fi;

	private bool _0024gi;

	private readonly bool _0024Gi;

	private readonly bool _0024hi;

	public ActorBufEffectTargetsCollectorBySelf(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0, bool _1 = false, bool _1 = false, bool _1 = false)
		: base(_1, _1, _1)
	{
		_0024Ei = _1;
		_0024gi = _1;
		_0024Gi = _1;
		_0024hi = _1;
	}

	public override void _0024vFC()
	{
		if (_0024fi)
		{
			_0024cO();
			return;
		}
		BattleGrid battleGrid = _0024BhC();
		_0024Di.Clear();
		_0024ei.Clear();
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (_0024gi)
		{
			list = m_buf._0024El()._0024gAd();
		}
		SkillFormType? skillFormType = _0024ZGC();
		if (skillFormType.HasValue)
		{
			if (skillFormType.Value == SkillFormType.SkillFormType_All)
			{
				foreach (BattleActorChar item in _0024AhC())
				{
					_0024BO(item);
					_0024ei.Add(item._0024pbC());
				}
				if (list.Count > 0)
				{
					foreach (BattleActorBase item2 in list)
					{
						_0024BO(item2);
						_0024ei.Add(item2._0024pbC());
					}
				}
			}
			else
			{
				if (_0024Gi)
				{
					m_buf._0024al()._0024LI();
				}
				ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024qNC()._0024EPC(battleGrid, skillFormType.Value, _0024ahC());
				foreach (BattleGrid grid in listUsePool)
				{
					if (grid == null)
					{
						continue;
					}
					BattleActorBase battleActorBase = _0024bhC(grid);
					_0024BO(battleActorBase);
					if (list.Count > 0)
					{
						battleActorBase = list.FirstOrDefault((BattleActorBase battleActorBase2) => Grid2D._0024ZEb(battleActorBase2._0024pbC(), grid._0024dH()));
						_0024BO(battleActorBase);
					}
					if (_0024hi)
					{
						battleActorBase = grid._0024NH();
						_0024BO(battleActorBase);
					}
					_0024ei.Add(grid._0024dH());
				}
				listUsePool._0024Hf();
			}
		}
		_0024zo(_0024Di);
	}

	protected virtual SkillFormType? _0024ZGC()
	{
		return ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024Ei)?.FormType;
	}

	protected virtual BattleDir _0024ahC()
	{
		return m_buf._0024al()._0024PbC();
	}

	private void _0024BO(BattleActorBase _1)
	{
		if (_1 != null && !_0024Di.Contains(_1))
		{
			_0024Di.Add(_1);
		}
	}

	private void _0024cO()
	{
		BattleGrid battleGrid = _0024BhC();
		_0024Di.Clear();
		_0024ei.Clear();
		SkillFormType? skillFormType = _0024ZGC();
		if (!skillFormType.HasValue)
		{
			return;
		}
		if (_0024Fi == null)
		{
			_0024Fi = new List<BattleGrid>();
			if (_0024Gi)
			{
				m_buf._0024al()._0024LI();
			}
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024qNC()._0024EPC(battleGrid, skillFormType.Value, m_buf._0024al()._0024PbC());
			foreach (BattleGrid item in listUsePool)
			{
				if (item != null)
				{
					_0024Fi.Add(item);
				}
			}
			listUsePool._0024Hf();
		}
		foreach (BattleGrid item2 in _0024Fi)
		{
			BattleActorChar battleActorChar = _0024bhC(item2);
			_0024BO(battleActorChar);
			if (_0024hi)
			{
				battleActorChar = item2._0024NH();
				_0024BO(battleActorChar);
			}
			_0024ei.Add(item2._0024dH());
		}
		_0024zo(_0024Di);
	}

	public void _0024CO()
	{
		_0024fi = false;
		SkillFormType? skillFormType = _0024ZGC();
		if (!skillFormType.HasValue || skillFormType.Value == SkillFormType.SkillFormType_All || !m_buf._0024al()._0024oeC())
		{
			return;
		}
		_0024fi = true;
		_0024Fi = null;
		if (m_buf._0024al() is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie.EventOnChangePos += () =>
			{
				_0024Fi = null;
			};
		}
	}

	protected void _0024dO()
	{
		_0024Fi = null;
	}

	protected virtual IEnumerable<BattleActorChar> _0024AhC()
	{
		IBattleActorEnv battleActorEnv = m_buf._0024El();
		if (_0024hi)
		{
			return battleActorEnv._0024oqC();
		}
		return battleActorEnv._0024NqC();
	}

	protected virtual BattleActorChar _0024bhC(BattleGrid _1)
	{
		return _1._0024jH();
	}

	public override List<Grid2D> _0024dgC()
	{
		return _0024ei;
	}

	protected virtual BattleGrid _0024BhC()
	{
		return m_buf._0024al()._0024WbC();
	}
}
