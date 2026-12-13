using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAura : ActorBufBase, IBattleMapChangeObserver
{
	private class GuardFormTargetsCollector(ActorBufAura _1, int _1, int _1, int _1) : ActorBufEffectTargetsCollectorBySelf(_1, _1, _1, _1)
	{
		private readonly List<BattleActorBase> _0024iH = new List<BattleActorBase>();

		private readonly List<Grid2D> _0024IH = new List<Grid2D>();

		public override void _0024vFC()
		{
			_0024iH.Clear();
			_0024IH.Clear();
			BattleActorChar battleActorChar = m_buf._0024al();
			foreach (ActorBufCooperateDefend item in battleActorChar._0024WBC<ActorBufCooperateDefend>(BufFuncType.BufFuncType_CooperateDefend))
			{
				if (!item._0024CgC() || item._0024zm() <= 0)
				{
					continue;
				}
				_0024OK(battleActorChar._0024WbC());
				foreach (BattleGrid item2 in item._0024ym())
				{
					_0024OK(item2);
				}
			}
			_0024zo(_0024iH);
		}

		private void _0024OK(BattleGrid _1)
		{
			if (_1 != null && !_0024IH.Contains(_1._0024dH()))
			{
				_0024IH.Add(_1._0024dH());
				BattleActorChar battleActorChar = _0024bhC(_1);
				if (battleActorChar != null && !_0024iH.Contains(battleActorChar))
				{
					_0024iH.Add(battleActorChar);
				}
			}
		}

		public override List<Grid2D> _0024dgC()
		{
			return _0024IH;
		}
	}

	private ActorBufEffectTargetsCollectorBySelf _0024hH;

	private List<BattleActorBase> _0024HH = new List<BattleActorBase>();

	public ActorBufAura(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		if (_0024JK())
		{
			_0024hH = new GuardFormTargetsCollector(this, _0024jK(), _0024kK(), _0024KK());
		}
		else
		{
			_0024hH = new ActorBufEffectTargetsCollectorBySelf(this, _0024jK(), _0024kK(), _0024KK(), _1: false, _0024mK());
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		if (!_0024LK() && !_0024JK())
		{
			_0024hH._0024CO();
		}
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		_0024El()._0024sad(this);
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		_0024El()._0024Sad(this);
	}

	public override bool _0024CgC()
	{
		if (!base._0024CgC())
		{
			return false;
		}
		if (!_0024MK() && (m_owner._0024QbC() || m_owner._0024sEC()))
		{
			return false;
		}
		return true;
	}

	public void _0024HaC(int _1)
	{
		if (m_owner._0024QbC())
		{
			_0024El()._0024Sad(this);
		}
		else if (!_0024LK() && !_0024JK())
		{
			_0024hH._0024CO();
		}
	}

	public void _0024iK()
	{
		_0024hH._0024vFC();
	}

	public List<BattleActorBase> _0024IK()
	{
		_0024hH._0024yGC();
		return _0024hH._0024YGC();
	}

	private int _0024jK()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private bool _0024JK()
	{
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(_0024jK());
		if (configDataBufRangeToForm != null)
		{
			return configDataBufRangeToForm.FormType == SkillFormType.SkillFormType_GuardForm;
		}
		return false;
	}

	private int _0024kK()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024KK()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public int _0024lK()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private bool _0024LK()
	{
		if (m_confInfo.FuncParams.Count >= 5)
		{
			return m_confInfo.FuncParams.get_Item(4) != 0;
		}
		return false;
	}

	private bool _0024mK()
	{
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5) > 0;
		}
		return false;
	}

	private bool _0024MK()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}

	public void _0024nK(List<BattleActorBase> _1)
	{
		if (_1 != null && !_0024oK(_1))
		{
			_0024HH.Clear();
			_0024HH.AddRange(_1);
		}
	}

	public List<BattleActorBase> _0024NK()
	{
		return _0024HH;
	}

	private bool _0024oK(List<BattleActorBase> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.Count != _0024HH.Count)
		{
			return false;
		}
		foreach (BattleActorBase item in _1)
		{
			if (!_0024HH.Contains(item))
			{
				return false;
			}
		}
		return true;
	}
}
