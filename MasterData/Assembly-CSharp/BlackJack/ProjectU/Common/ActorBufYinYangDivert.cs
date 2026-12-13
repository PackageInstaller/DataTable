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

	protected override void _0024HkC()
	{
		base._0024HkC();
		m_owner.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (battleActorBase == m_owner)
			{
				_0024pU();
			}
		};
	}

	protected override void _0024KkC()
	{
		_0024rj.Clear();
		_0024Rj.Clear();
		_0024sj = null;
		_0024Sj = null;
		int num = _0024qU();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num);
		if (configDataBufRangeToForm == null)
		{
			return;
		}
		if (configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_All)
		{
			foreach (BattleActorChar item in _0024LU())
			{
				_0024mU(item);
			}
			return;
		}
		BattleGrid battleGrid = _0024al()._0024SFC();
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)_0024al())._0024nsC()._0024buC(battleGrid, configDataBufRangeToForm.FormType, _0024al()._0024LFC());
		foreach (BattleGrid item2 in listUsePool)
		{
			if (item2 != null)
			{
				_0024mU(item2._0024JH());
			}
		}
		listUsePool._0024if();
	}

	protected override bool _0024jkC()
	{
		if (_0024rj.Count > 0)
		{
			return _0024Rj.Count > 0;
		}
		return false;
	}

	protected override void _0024TMC()
	{
		m_owner._0024Cab();
		base._0024TMC();
		BattleActorChar battleActorChar = _0024MU();
		BattleActorChar battleActorChar2 = _0024nU();
		if (battleActorChar == null || battleActorChar2 == null)
		{
			battleActorChar2._0024Cab();
			return;
		}
		float num = _0024vU();
		battleActorChar._0024BAb(battleActorChar._0024AFC(), battleActorChar2._0024AFC(), _0024uU(), num);
		battleActorChar2._0024BAb(battleActorChar2._0024AFC(), battleActorChar._0024AFC(), _0024UU(), num);
		battleActorChar2._0024Cab();
	}

	protected override void _0024ikC()
	{
		BattleActorChar battleActorChar = _0024MU();
		BattleActorChar battleActorChar2 = _0024nU();
		if (battleActorChar == null || battleActorChar2 == null)
		{
			return;
		}
		_0024oU();
		battleActorChar2._0024rGC(battleActorChar, _0024sU(), _0024SU());
		battleActorChar._0024rGC(battleActorChar2, _0024tU(), _0024TU());
		BattleActorChar battleActorChar3 = _0024al();
		ActorBufTriggerHelper._0024Xu(battleActorChar, _0024QU(), 1, -1, BufSrcType.BuffApply, battleActorChar3, null, this);
		BattleActorChar battleActorChar4 = battleActorChar3;
		ActorBufTriggerHelper._0024Xu(battleActorChar2, _0024rU(), 1, -1, BufSrcType.BuffApply, battleActorChar4, null, this);
		AddBufRecord item = new AddBufRecord
		{
			m_actor = battleActorChar,
			m_bufId = _0024QU(),
			m_bufSrcActor = battleActorChar3
		};
		_0024tj.Add(item);
		AddBufRecord item2 = new AddBufRecord
		{
			m_actor = battleActorChar2,
			m_bufId = _0024rU(),
			m_bufSrcActor = battleActorChar4
		};
		_0024tj.Add(item2);
		battleActorChar.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == battleActorBase))
			{
				_0024oU();
			}
		};
		battleActorChar2.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == battleActorBase))
			{
				_0024oU();
			}
		};
	}

	public BattleActorChar _0024jlC()
	{
		if (_0024RU())
		{
			return _0024MU();
		}
		return null;
	}

	private IEnumerable<BattleActorChar> _0024LU()
	{
		return _0024El()._0024qUC();
	}

	private void _0024mU(BattleActorChar _1)
	{
		BattleActorChar battleActorChar = _0024al();
		if (_1 == null || _1 == battleActorChar)
		{
			return;
		}
		if (BattleTeamTypeRelationship._0024hyA(battleActorChar, _1))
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

	private BattleActorChar _0024MU()
	{
		if (_0024sj != null)
		{
			return _0024sj;
		}
		_0024sj = _0024NU(_0024rj);
		return _0024sj;
	}

	private BattleActorChar _0024nU()
	{
		if (_0024Sj != null)
		{
			return _0024Sj;
		}
		_0024Sj = _0024NU(_0024Rj);
		return _0024Sj;
	}

	private BattleActorChar _0024NU(List<BattleActorChar> _1)
	{
		if (_1.Count == 0)
		{
			return null;
		}
		if (_1.Count == 1)
		{
			return _1.First();
		}
		Grid2D basePos = _0024al()._0024lFC();
		_1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024afb(basePos, battleActorChar._0024lFC());
			int num2 = Grid2D._0024afb(basePos, battleActorChar2._0024lFC());
			return (num == num2) ? (battleActorChar._0024AFC() - battleActorChar2._0024AFC()) : (num - num2);
		});
		return _1.First();
	}

	private void _0024oU()
	{
		foreach (AddBufRecord item in _0024tj)
		{
			ActorBufBase actorBufBase = item.m_actor._0024MgC(item.m_bufId, item.m_bufSrcActor);
			if (actorBufBase != null)
			{
				item.m_actor._0024fGC(actorBufBase);
			}
			item.m_actor.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
			{
				if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == battleActorBase))
				{
					_0024oU();
				}
			};
		}
		_0024tj.Clear();
	}

	private void _0024OU(BattleActorBase _1)
	{
		if (_1 == m_owner)
		{
			_0024pU();
		}
	}

	private void _0024pU()
	{
		_0024oU();
		if (!m_owner._0024MFC())
		{
			return;
		}
		m_owner.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
		{
			if (battleActorBase == m_owner)
			{
				_0024pU();
			}
		};
	}

	private void _0024PU(BattleActorBase _1)
	{
		if (_0024tj.Exists((AddBufRecord addBufRecord) => addBufRecord.m_actor == _1))
		{
			_0024oU();
		}
	}

	private int _0024qU()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024QU()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024rU()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private bool _0024RU()
	{
		return m_confInfo.FuncParams.get_Item(3) > 0;
	}

	private IEnumerable<BufCategory> _0024sU()
	{
		int num = m_confInfo.FuncParams.get_Item(4);
		return ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num).Categories;
	}

	private int _0024SU()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private IEnumerable<BufCategory> _0024tU()
	{
		int num = m_confInfo.FuncParams.get_Item(6);
		return ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(num).Categories;
	}

	private int _0024TU()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	private int _0024uU()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	private int _0024UU()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	private float _0024vU()
	{
		return (float)m_confInfo.FuncParams.get_Item(10) / 10f;
	}
}
