using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufYinYangDivert(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1), IActorBufWithSpecialTarget
{
	private class AddBufRecord
	{
		public BattleActorChar m_actor;

		public int m_bufId;

		public BattleActorChar m_bufSrcActor;
	}

	private readonly List<BattleActorChar> _0024rj = new List<BattleActorChar>();

	private readonly List<BattleActorChar> _0024Rj = new List<BattleActorChar>();

	private BattleActorChar _0024sj;

	private BattleActorChar _0024Sj;

	private readonly List<AddBufRecord> _0024tj = new List<AddBufRecord>();

	protected override void _0024lFC()
	{
		base._0024lFC();
		m_owner.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (battleActorBase == m_owner)
			{
				_0024PU();
			}
		};
	}

	protected override void _0024oFC()
	{
		_0024rj.Clear();
		_0024Rj.Clear();
		_0024sj = null;
		_0024Sj = null;
		int num = _0024QU();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _0024mU())
			{
				_0024MU(item);
			}
			return;
		}
		BattleGrid battleGrid = _0024al()._0024WbC();
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)_0024al())._0024qNC()._0024EPC(battleGrid, configDataBufRangeToForm.FormType, _0024al()._0024PbC());
		foreach (BattleGrid item2 in listUsePool)
		{
			if (item2 != null)
			{
				_0024MU(item2._0024jH());
			}
		}
		listUsePool._0024Hf();
	}

	protected override bool _0024MFC()
	{
		if (_0024rj.Count > 0)
		{
			return _0024Rj.Count > 0;
		}
		return false;
	}

	protected override void _0024xiC()
	{
		m_owner._0024bab();
		base._0024xiC();
		BattleActorChar battleActorChar = _0024nU();
		BattleActorChar battleActorChar2 = _0024NU();
		if (battleActorChar == null || battleActorChar2 == null)
		{
			battleActorChar2._0024bab();
			return;
		}
		float num = _0024VU();
		battleActorChar._0024aAb(battleActorChar._0024EbC(), battleActorChar2._0024EbC(), _0024UU(), num);
		battleActorChar2._0024aAb(battleActorChar2._0024EbC(), battleActorChar._0024EbC(), _0024vU(), num);
		battleActorChar2._0024bab();
	}

	protected override void _0024LFC()
	{
		BattleActorChar battleActorChar = _0024nU();
		BattleActorChar battleActorChar2 = _0024NU();
		if (battleActorChar == null || battleActorChar2 == null)
		{
			return;
		}
		_0024OU();
		battleActorChar2._0024VcC(battleActorChar, _0024SU(), _0024tU());
		battleActorChar._0024VcC(battleActorChar2, _0024TU(), _0024uU());
		BattleActorChar battleActorChar3 = _0024al();
		ActorBufTriggerHelper._0024yu(battleActorChar, _0024rU(), 1, -1, BufSrcType.BuffApply, battleActorChar3, null, this);
		BattleActorChar battleActorChar4 = battleActorChar3;
		ActorBufTriggerHelper._0024yu(battleActorChar2, _0024RU(), 1, -1, BufSrcType.BuffApply, battleActorChar4, null, this);
		AddBufRecord item = new AddBufRecord
		{
			m_actor = battleActorChar,
			m_bufId = _0024rU(),
			m_bufSrcActor = battleActorChar3
		};
		_0024tj.Add(item);
		AddBufRecord item2 = new AddBufRecord
		{
			m_actor = battleActorChar2,
			m_bufId = _0024RU(),
			m_bufSrcActor = battleActorChar4
		};
		_0024tj.Add(item2);
		battleActorChar.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == battleActorBase))
			{
				_0024OU();
			}
		};
		battleActorChar2.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == battleActorBase))
			{
				_0024OU();
			}
		};
	}

	public BattleActorChar _0024MGC()
	{
		if (_0024sU())
		{
			return _0024nU();
		}
		return null;
	}

	private IEnumerable<BattleActorChar> _0024mU()
	{
		return _0024El()._0024NqC();
	}

	private void _0024MU(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _0024al();
		if (_1 == null || _1 == battleActorChar)
		{
			return;
		}
		if (BattleTeamTypeRelationship._0024FyA(battleActorChar, _1))
		{
			if (!_0024rj.Contains(_1))
			{
				_0024rj.Add(_1);
			}
		}
		else if (!_0024Rj.Contains(_1))
		{
			_0024Rj.Add(_1);
		}
	}

	private BattleActorChar _0024nU()
	{
		if (_0024sj != null)
		{
			return _0024sj;
		}
		_0024sj = _0024oU(_0024rj);
		return _0024sj;
	}

	private BattleActorChar _0024NU()
	{
		if (_0024Sj != null)
		{
			return _0024Sj;
		}
		_0024Sj = _0024oU(_0024Rj);
		return _0024Sj;
	}

	private BattleActorChar _0024oU(List<BattleActorChar> _1)
	{
		if (_1.Count == 0)
		{
			return null;
		}
		if (_1.Count == 1)
		{
			return _1.First();
		}
		Grid2D basePos = _0024al()._0024pbC();
		_1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024YEb(basePos, battleActorChar._0024pbC());
			int num2 = Grid2D._0024YEb(basePos, battleActorChar2._0024pbC());
			return (num == num2) ? (battleActorChar._0024EbC() - battleActorChar2._0024EbC()) : (num - num2);
		});
		return _1.First();
	}

	private void _0024OU()
	{
		foreach (AddBufRecord item in _0024tj)
		{
			ActorBufBase actorBufBase = item.m_actor._0024rBC(item.m_bufId, item.m_bufSrcActor);
			if (actorBufBase != null)
			{
				item.m_actor._0024JcC(actorBufBase);
			}
			item.m_actor.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
			{
				if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == battleActorBase))
				{
					_0024OU();
				}
			};
		}
		_0024tj.Clear();
	}

	private void _0024pU(BattleActorBase _1)
	{
		if (_1 == m_owner)
		{
			_0024PU();
		}
	}

	private void _0024PU()
	{
		_0024OU();
		if (!m_owner._0024QbC())
		{
			return;
		}
		m_owner.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
		{
			if (battleActorBase == m_owner)
			{
				_0024PU();
			}
		};
	}

	private void _0024qU(BattleActorBase _1)
	{
		if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == _1))
		{
			_0024OU();
		}
	}

	private int _0024QU()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024rU()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024RU()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private bool _0024sU()
	{
		return m_confInfo.FuncParams.get_Item(3) > 0;
	}

	private IEnumerable<BufCategory> _0024SU()
	{
		int num = m_confInfo.FuncParams.get_Item(4);
		return ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num).Categories;
	}

	private int _0024tU()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private IEnumerable<BufCategory> _0024TU()
	{
		int num = m_confInfo.FuncParams.get_Item(6);
		return ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num).Categories;
	}

	private int _0024uU()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	private int _0024UU()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	private int _0024vU()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	private float _0024VU()
	{
		return (float)m_confInfo.FuncParams.get_Item(10) / 10f;
	}
}
