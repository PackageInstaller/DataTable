using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelf : ActorBufEffectTargetsCollector
{
	private readonly List<BattleActorBase> _0024ei = new List<BattleActorBase>();

	private readonly List<Grid2D> _0024Ei = new List<Grid2D>();

	private readonly int _0024fi;

	private bool _0024Fi;

	private List<BattleGrid> _0024gi;

	private bool _0024Gi;

	private readonly bool _0024hi;

	private readonly bool _0024Hi;

	public ActorBufEffectTargetsCollectorBySelf(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0, bool p5 = false, bool p6 = false, bool p7 = false)
		: base(p1, p3, p4)
	{
		_0024fi = p2;
		_0024Gi = p5;
		_0024hi = p6;
		_0024Hi = p7;
	}

	public override void _0024plC()
	{
		if (_0024Fi)
		{
			_0024cO();
			return;
		}
		BattleGrid p = _0024VmC();
		_0024ei.Clear();
		_0024Ei.Clear();
		List<BattleActorBase> list = EnumerableEmptyRefs.EmptyActorList;
		if (_0024Gi)
		{
			list = m_buf._0024El()._0024kgd();
		}
		SkillFormType? skillFormType = _0024TmC();
		if (skillFormType.HasValue)
		{
			if (skillFormType.Value == SkillFormType.SkillFormType_All)
			{
				foreach (BattleActorChar item in _0024UmC())
				{
					_0024BO(item);
					_0024Ei.Add(item._0024GGC());
				}
				if (list.Count > 0)
				{
					foreach (BattleActorBase item2 in list)
					{
						_0024BO(item2);
						_0024Ei.Add(item2._0024GGC());
					}
				}
			}
			else
			{
				if (_0024hi)
				{
					m_buf._0024al()._0024LI();
				}
				ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024LtC()._0024BvC(p, skillFormType.Value, _0024umC());
				foreach (BattleGrid grid in listUsePool)
				{
					if (grid == null)
					{
						continue;
					}
					BattleActorBase p2 = _0024vmC(grid);
					_0024BO(p2);
					if (list.Count > 0)
					{
						p2 = list.FirstOrDefault((BattleActorBase battleActorBase) => Grid2D._0024hFb(battleActorBase._0024GGC(), grid._0024DH()));
						_0024BO(p2);
					}
					if (_0024Hi)
					{
						p2 = grid._0024oH();
						_0024BO(p2);
					}
					_0024Ei.Add(grid._0024DH());
				}
				listUsePool._0024if();
			}
		}
		_0024zo(_0024ei);
	}

	protected virtual SkillFormType? _0024TmC()
	{
		return ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024fi)?.FormType;
	}

	protected virtual BattleDir _0024umC()
	{
		return m_buf._0024al()._0024hGC();
	}

	private void _0024BO(BattleActorBase p1)
	{
		if (p1 != null && !_0024ei.Contains(p1))
		{
			_0024ei.Add(p1);
		}
	}

	private void _0024cO()
	{
		BattleGrid p = _0024VmC();
		_0024ei.Clear();
		_0024Ei.Clear();
		SkillFormType? skillFormType = _0024TmC();
		if (!skillFormType.HasValue)
		{
			return;
		}
		if (_0024gi == null)
		{
			_0024gi = new List<BattleGrid>();
			if (_0024hi)
			{
				m_buf._0024al()._0024LI();
			}
			ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_buf._0024al())._0024LtC()._0024BvC(p, skillFormType.Value, m_buf._0024al()._0024hGC());
			foreach (BattleGrid item in listUsePool)
			{
				if (item != null)
				{
					_0024gi.Add(item);
				}
			}
			listUsePool._0024if();
		}
		foreach (BattleGrid item2 in _0024gi)
		{
			BattleActorChar p2 = _0024vmC(item2);
			_0024BO(p2);
			if (_0024Hi)
			{
				p2 = item2._0024oH();
				_0024BO(p2);
			}
			_0024Ei.Add(item2._0024DH());
		}
		_0024zo(_0024ei);
	}

	public void _0024CO()
	{
		_0024Fi = false;
		SkillFormType? skillFormType = _0024TmC();
		if (!skillFormType.HasValue || skillFormType.Value == SkillFormType.SkillFormType_All || !m_buf._0024al()._0024FJC())
		{
			return;
		}
		_0024Fi = true;
		_0024gi = null;
		if (m_buf._0024al() is BattleActorFacilitie battleActorFacilitie)
		{
			battleActorFacilitie.EventOnChangePos += () =>
			{
				_0024gi = null;
			};
		}
	}

	protected void _0024dO()
	{
		_0024gi = null;
	}

	protected virtual IEnumerable<BattleActorChar> _0024UmC()
	{
		IBattleActorEnv battleActorEnv = m_buf._0024El();
		if (_0024Hi)
		{
			return battleActorEnv._0024rVC();
		}
		return battleActorEnv._0024QVC();
	}

	protected virtual BattleActorChar _0024vmC(BattleGrid p1)
	{
		return p1._0024JH();
	}

	public override List<Grid2D> _0024xlC()
	{
		return _0024Ei;
	}

	protected virtual BattleGrid _0024VmC()
	{
		return m_buf._0024al()._0024oGC();
	}
}
