using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerable(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufBase(_1, _1, _1, _1), IActorBufTriggerable
{
	[CompilerGenerated]
	private bool _0024oj;

	private readonly List<ActorBufTriggerable> _0024Oj = new List<ActorBufTriggerable>();

	protected int m_triggerAnnounceProcessId;

	protected virtual bool IsBreakWhenOwnerIsDead
	{
		[CompilerGenerated]
		get
		{
			return _0024oj;
		}
		[CompilerGenerated]
		set
		{
			_0024oj = value;
		}
	}

	protected override void _0024bKC()
	{
		IsBreakWhenOwnerIsDead = !m_confInfo.IgnoreDead;
		base._0024bKC();
		if (!IsBreakWhenOwnerIsDead)
		{
			return;
		}
		foreach (ActorBufActiveCondBase activeCond in m_activeConds)
		{
			if (activeCond is ActorBufActiveCondDeadState)
			{
				IsBreakWhenOwnerIsDead = false;
				break;
			}
		}
	}

	public virtual List<BattleActorBase> _0024JkC()
	{
		return EnumerableEmptyRefs.EmptyActorList;
	}

	protected virtual List<Grid2D> _0024kkC()
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024tkC()
	{
		if (!_0024sMC())
		{
			return false;
		}
		int num = 8051;
		m_owner._0024eab(m_owner, num, m_confInfo.ID);
		_0024TMC();
		_0024EKC();
		_0024Ll();
		m_owner._0024kgC()._0024pyA(this);
		m_owner._0024sFC(new LogicEventBufIsTrigger(this));
		if (BattleLogSetting._0024eeb())
		{
			_0024El()._0024led(this._0024nYA(), _1: true);
		}
		_0024ikC();
		_0024jU();
		_0024IU();
		m_owner._0024kgC()._0024PyA(this);
		m_owner._0024Eab(num, m_confInfo.ID);
		return true;
	}

	public bool _0024sMC(bool _1 = false)
	{
		if (!m_isForceActive)
		{
			if (m_triggerNextTurn && m_hasExtraLifeTime)
			{
				return false;
			}
			if (_0024Kl())
			{
				return false;
			}
			if (_0024Ol())
			{
				return false;
			}
			if (_0024pl())
			{
				return false;
			}
			if (_0024Pl())
			{
				return false;
			}
			if (!_0024tMC())
			{
				return false;
			}
		}
		if (m_owner._0024MFC() && IsBreakWhenOwnerIsDead)
		{
			return false;
		}
		int num = 0;
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Udd().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024ysC() == m_owner && actionInitiatorActiveSkill._0024zdA())
		{
			num = actionInitiatorActiveSkill._0024XsC();
		}
		if (num > 0)
		{
			ActorSkillBase actorSkillBase = _0024Bl();
			if (actorSkillBase != null && actorSkillBase._0024XsC() == num)
			{
				return false;
			}
		}
		if (!_0024zkC())
		{
			return false;
		}
		_0024KkC();
		if (_1)
		{
			if (!_0024QkC())
			{
				return false;
			}
		}
		else if (!_0024jkC())
		{
			return false;
		}
		return true;
	}

	public bool _0024SMC(params object[] _1)
	{
		if (_1.Length != 0 && !_0024qkC(_1))
		{
			return false;
		}
		return _0024tkC();
	}

	protected virtual bool _0024qkC(params object[] _1)
	{
		return true;
	}

	protected virtual void _0024KkC()
	{
	}

	protected virtual bool _0024jkC()
	{
		return true;
	}

	protected virtual bool _0024QkC()
	{
		return true;
	}

	protected virtual bool _0024tMC()
	{
		return true;
	}

	protected virtual void _0024TMC()
	{
		ActionProcess actionProcess = m_owner._0024Lab(m_owner, _0024wK());
		if (actionProcess != null)
		{
			m_triggerAnnounceProcessId = actionProcess.m_id;
		}
	}

	protected abstract void _0024ikC();

	private void _0024IU()
	{
		foreach (ActorBufTriggerable item in _0024Oj)
		{
			item._0024tkC();
		}
	}

	private void _0024jU()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			if (m_confInfo.GroundBufGenerateRule)
			{
				this._0024Pp(m_confInfo.GroundBufID, _0024JkC(), _1: false);
			}
			else
			{
				this._0024pp(m_confInfo.GroundBufID, _0024kkC(), _1: false);
			}
		}
	}

	private int _0024JU()
	{
		return ((IBattleActorCompOwner)m_owner)._0024TsC()._0024EqC();
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024Oj.Clear();
		foreach (int attachChildBuff in Config.AttachChildBuffs)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(attachChildBuff);
			if (configDataActorBufInfo != null)
			{
				if (ActorBufFactory._0024YO(_0024JU(), attachChildBuff, 1, -1, BufSrcType.ParentBuffFunc, _0024bl(), _0024Bl(), null, this) is ActorBufTriggerable actorBufTriggerable)
				{
					actorBufTriggerable._0024IkC(_1);
					_0024Oj.Add(actorBufTriggerable);
				}
				else
				{
					DebugUtility._0024rdb($"Buf:{_0024wK()} 配置错误。 AttachChildBuffs:{attachChildBuff} {configDataActorBufInfo.FuncType} 作为子类型buf 必须是触发型的buf。");
				}
			}
		}
	}

	public void _0024kU(bool _1)
	{
		m_isForceActive = _1;
	}
}
