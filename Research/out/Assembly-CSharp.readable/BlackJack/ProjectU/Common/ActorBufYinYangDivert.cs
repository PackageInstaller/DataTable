using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufYinYangDivert(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4), IActorBufWithSpecialTarget
{
	private class AddBufRecord
	{
		public BattleActorChar m_actor;

		public int m_bufId;

		public BattleActorChar m_bufSrcActor;
	}

	private readonly List<BattleActorChar> _0024Rj = new List<BattleActorChar>();

	private readonly List<BattleActorChar> _0024sj = new List<BattleActorChar>();

	private BattleActorChar _0024Sj;

	private BattleActorChar _0024tj;

	private readonly List<AddBufRecord> _0024Tj = new List<AddBufRecord>();

	protected override void _0024flC()
	{
		base._0024flC();
		m_owner.EventOnActorRetreat += (BattleActorBase p1) =>
		{
			if (p1 == m_owner)
			{
				_0024QU();
			}
		};
	}

	protected override void _0024ilC()
	{
		_0024Rj.Clear();
		_0024sj.Clear();
		_0024Sj = null;
		_0024tj = null;
		int p = _0024RU();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _0024nU())
			{
				_0024NU(item);
			}
			return;
		}
		BattleGrid p2 = _0024al()._0024oGC();
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)_0024al())._0024LtC()._0024BvC(p2, configDataBufRangeToForm.FormType, _0024al()._0024hGC());
		foreach (BattleGrid item2 in listUsePool)
		{
			if (item2 != null)
			{
				_0024NU(item2._0024JH());
			}
		}
		listUsePool._0024if();
	}

	protected override bool _0024GlC()
	{
		if (_0024Rj.Count > 0)
		{
			return _0024sj.Count > 0;
		}
		return false;
	}

	protected override void _0024sNC()
	{
		m_owner._0024hAb();
		base._0024sNC();
		BattleActorChar battleActorChar = _0024oU();
		BattleActorChar battleActorChar2 = _0024OU();
		if (battleActorChar == null || battleActorChar2 == null)
		{
			battleActorChar2._0024hAb();
			return;
		}
		float p = _0024WU();
		battleActorChar._0024gbb(battleActorChar._0024wgC(), battleActorChar2._0024wgC(), _0024VU(), p);
		battleActorChar2._0024gbb(battleActorChar2._0024wgC(), battleActorChar._0024wgC(), _0024wU(), p);
		battleActorChar2._0024hAb();
	}

	protected override void _0024FlC()
	{
		BattleActorChar battleActorChar = _0024oU();
		BattleActorChar battleActorChar2 = _0024OU();
		if (battleActorChar == null || battleActorChar2 == null)
		{
			return;
		}
		_0024PU();
		battleActorChar2._0024nHC(battleActorChar, _0024TU(), _0024uU());
		battleActorChar._0024nHC(battleActorChar2, _0024UU(), _0024vU());
		BattleActorChar battleActorChar3 = _0024al();
		ActorBufTriggerHelper._0024zu(battleActorChar, _0024sU(), 1, -1, BufSrcType.BuffApply, battleActorChar3, null, this);
		BattleActorChar battleActorChar4 = battleActorChar3;
		ActorBufTriggerHelper._0024zu(battleActorChar2, _0024SU(), 1, -1, BufSrcType.BuffApply, battleActorChar4, null, this);
		AddBufRecord item = new AddBufRecord
		{
			m_actor = battleActorChar,
			m_bufId = _0024sU(),
			m_bufSrcActor = battleActorChar3
		};
		_0024Tj.Add(item);
		AddBufRecord item2 = new AddBufRecord
		{
			m_actor = battleActorChar2,
			m_bufId = _0024SU(),
			m_bufSrcActor = battleActorChar4
		};
		_0024Tj.Add(item2);
		battleActorChar.EventOnActorRetreat += (BattleActorBase p1) =>
		{
			if (_0024Tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == p1))
			{
				_0024PU();
			}
		};
		battleActorChar2.EventOnActorRetreat += (BattleActorBase p1) =>
		{
			if (_0024Tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == p1))
			{
				_0024PU();
			}
		};
	}

	public BattleActorChar _0024GmC()
	{
		if (_0024tU())
		{
			return _0024oU();
		}
		return null;
	}

	private IEnumerable<BattleActorChar> _0024nU()
	{
		return _0024El()._0024QVC();
	}

	private void _0024NU(BattleActorChar p1)
	{
		BattleActorChar battleActorChar = _0024al();
		if (p1 == null || p1 == battleActorChar)
		{
			return;
		}
		if (BattleTeamTypeRelationship._0024bYA(battleActorChar, p1))
		{
			if (!_0024Rj.Contains(p1))
			{
				_0024Rj.Add(p1);
			}
		}
		else if (!_0024sj.Contains(p1))
		{
			_0024sj.Add(p1);
		}
	}

	private BattleActorChar _0024oU()
	{
		if (_0024Sj != null)
		{
			return _0024Sj;
		}
		_0024Sj = _0024pU(_0024Rj);
		return _0024Sj;
	}

	private BattleActorChar _0024OU()
	{
		if (_0024tj != null)
		{
			return _0024tj;
		}
		_0024tj = _0024pU(_0024sj);
		return _0024tj;
	}

	private BattleActorChar _0024pU(List<BattleActorChar> p1)
	{
		if (p1.Count == 0)
		{
			return null;
		}
		if (p1.Count == 1)
		{
			return p1.First();
		}
		Grid2D basePos = _0024al()._0024GGC();
		p1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024gFb(basePos, battleActorChar._0024GGC());
			int num2 = Grid2D._0024gFb(basePos, battleActorChar2._0024GGC());
			return (num == num2) ? (battleActorChar._0024wgC() - battleActorChar2._0024wgC()) : (num - num2);
		});
		return p1.First();
	}

	private void _0024PU()
	{
		foreach (AddBufRecord item in _0024Tj)
		{
			ActorBufBase actorBufBase = item.m_actor._0024IhC(item.m_bufId, item.m_bufSrcActor);
			if (actorBufBase != null)
			{
				item.m_actor._0024bHC(actorBufBase);
			}
			item.m_actor.EventOnActorRetreat -= (BattleActorBase p1) =>
			{
				if (_0024Tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == p1))
				{
					_0024PU();
				}
			};
		}
		_0024Tj.Clear();
	}

	private void _0024qU(BattleActorBase p1)
	{
		if (p1 == m_owner)
		{
			_0024QU();
		}
	}

	private void _0024QU()
	{
		_0024PU();
		if (!m_owner._0024iGC())
		{
			return;
		}
		m_owner.EventOnActorRetreat -= (BattleActorBase p1) =>
		{
			if (p1 == m_owner)
			{
				_0024QU();
			}
		};
	}

	private void _0024rU(BattleActorBase p1)
	{
		if (_0024Tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == p1))
		{
			_0024PU();
		}
	}

	private int _0024RU()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024sU()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024SU()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private bool _0024tU()
	{
		return m_confInfo.FuncParams.get_Item(3) > 0;
	}

	private IEnumerable<BufCategory> _0024TU()
	{
		int p = m_confInfo.FuncParams.get_Item(4);
		return ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(p).Categories;
	}

	private int _0024uU()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private IEnumerable<BufCategory> _0024UU()
	{
		int p = m_confInfo.FuncParams.get_Item(6);
		return ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(p).Categories;
	}

	private int _0024vU()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	private int _0024VU()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	private int _0024wU()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	private float _0024WU()
	{
		return (float)m_confInfo.FuncParams.get_Item(10) / 10f;
	}
}
