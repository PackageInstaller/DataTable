using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAura : ActorBufBase, IBattleMapChangeObserver
{
	private class GuardFormTargetsCollector(ActorBufAura p1, int p2, int p3, int p4) : ActorBufEffectTargetsCollectorBySelf(p1, p2, p3, p4)
	{
		private readonly List<BattleActorBase> _0024IH = new List<BattleActorBase>();

		private readonly List<Grid2D> _0024jH = new List<Grid2D>();

		public override void _0024plC()
		{
			_0024IH.Clear();
			_0024jH.Clear();
			BattleActorChar battleActorChar = m_buf._0024al();
			foreach (ActorBufCooperateDefend item in battleActorChar._0024ohC<ActorBufCooperateDefend>(BufFuncType.BufFuncType_CooperateDefend))
			{
				if (!item._0024WlC() || item._0024zm() <= 0)
				{
					continue;
				}
				_0024OK(battleActorChar._0024oGC());
				foreach (BattleGrid item2 in item._0024ym())
				{
					_0024OK(item2);
				}
			}
			_0024zo(_0024IH);
		}

		private void _0024OK(BattleGrid p1)
		{
			if (p1 != null && !_0024jH.Contains(p1._0024DH()))
			{
				_0024jH.Add(p1._0024DH());
				BattleActorChar battleActorChar = _0024vmC(p1);
				if (battleActorChar != null && !_0024IH.Contains(battleActorChar))
				{
					_0024IH.Add(battleActorChar);
				}
			}
		}

		public override List<Grid2D> _0024xlC()
		{
			return _0024jH;
		}
	}

	private ActorBufEffectTargetsCollectorBySelf _0024HH;

	private List<BattleActorBase> _0024iH = new List<BattleActorBase>();

	public ActorBufAura(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		if (_0024JK())
		{
			_0024HH = new GuardFormTargetsCollector(this, _0024jK(), _0024kK(), _0024KK());
		}
		else
		{
			_0024HH = new ActorBufEffectTargetsCollectorBySelf(this, _0024jK(), _0024kK(), _0024KK(), p5: false, _0024mK());
		}
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (!_0024LK() && !_0024JK())
		{
			_0024HH._0024CO();
		}
	}

	protected override void _0024flC()
	{
		base._0024flC();
		_0024El()._0024wFd(this);
	}

	public override void _0024jlC()
	{
		base._0024jlC();
		_0024El()._0024WFd(this);
	}

	public override bool _0024WlC()
	{
		if (!base._0024WlC())
		{
			return false;
		}
		if (!_0024MK() && (m_owner._0024iGC() || m_owner._0024kkC()))
		{
			return false;
		}
		return true;
	}

	public void _0024YfC(int p1)
	{
		if (m_owner._0024iGC())
		{
			_0024El()._0024WFd(this);
		}
		else if (!_0024LK() && !_0024JK())
		{
			_0024HH._0024CO();
		}
	}

	public void _0024iK()
	{
		_0024HH._0024plC();
	}

	public List<BattleActorBase> _0024IK()
	{
		_0024HH._0024smC();
		return _0024HH._0024SmC();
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

	public void _0024nK(List<BattleActorBase> p1)
	{
		if (p1 != null && !_0024oK(p1))
		{
			_0024iH.Clear();
			_0024iH.AddRange(p1);
		}
	}

	public List<BattleActorBase> _0024NK()
	{
		return _0024iH;
	}

	private bool _0024oK(List<BattleActorBase> p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.Count != _0024iH.Count)
		{
			return false;
		}
		foreach (BattleActorBase item in p1)
		{
			if (!_0024iH.Contains(item))
			{
				return false;
			}
		}
		return true;
	}
}
