using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufTriggerable(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufBase(p1, p2, p3, p4), IActorBufTriggerable
{
	[CompilerGenerated]
	private bool _0024Oj;

	private readonly List<ActorBufTriggerable> _0024pj = new List<ActorBufTriggerable>();

	protected int m_triggerAnnounceProcessId;

	protected virtual bool IsBreakWhenOwnerIsDead
	{
		[CompilerGenerated]
		get
		{
			return _0024Oj;
		}
		[CompilerGenerated]
		set
		{
			_0024Oj = value;
		}
	}

	protected override void _0024YlC()
	{
		IsBreakWhenOwnerIsDead = !m_confInfo.IgnoreDead;
		base._0024YlC();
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

	public virtual List<BattleActorBase> _0024hlC()
	{
		return EnumerableEmptyRefs.EmptyActorList;
	}

	protected virtual List<Grid2D> _0024HlC()
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024QlC()
	{
		if (!_0024QNC())
		{
			return false;
		}
		int num = 8051;
		m_owner._0024IAb(m_owner, num, m_confInfo.ID);
		_0024sNC();
		_0024cLC();
		_0024Ll();
		m_owner._0024ghC()._0024jYA(this);
		m_owner._0024NGC(new LogicEventBufIsTrigger(this));
		if (BattleLogSetting._0024JEb())
		{
			_0024El()._0024nfd(this._0024izA(), p2: true);
		}
		_0024FlC();
		_0024KU();
		_0024kU();
		m_owner._0024ghC()._0024JYA(this);
		m_owner._0024jAb(num, m_confInfo.ID);
		return true;
	}

	public bool _0024QNC(bool p1 = false)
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
			if (!_0024RNC())
			{
				return false;
			}
		}
		if (m_owner._0024iGC() && IsBreakWhenOwnerIsDead)
		{
			return false;
		}
		int num = 0;
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Wed().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024WtC() == m_owner && actionInitiatorActiveSkill._0024eDA())
		{
			num = actionInitiatorActiveSkill._0024wtC();
		}
		if (num > 0)
		{
			ActorSkillBase actorSkillBase = _0024Bl();
			if (actorSkillBase != null && actorSkillBase._0024wtC() == num)
			{
				return false;
			}
		}
		if (!_0024WlC())
		{
			return false;
		}
		_0024ilC();
		if (p1)
		{
			if (!_0024olC())
			{
				return false;
			}
		}
		else if (!_0024GlC())
		{
			return false;
		}
		return true;
	}

	public bool _0024rNC(params object[] p1)
	{
		if (p1.Length != 0 && !_0024NlC(p1))
		{
			return false;
		}
		return _0024QlC();
	}

	protected virtual bool _0024NlC(params object[] p1)
	{
		return true;
	}

	protected virtual void _0024ilC()
	{
	}

	protected virtual bool _0024GlC()
	{
		return true;
	}

	protected virtual bool _0024olC()
	{
		return true;
	}

	protected virtual bool _0024RNC()
	{
		return true;
	}

	protected virtual void _0024sNC()
	{
		ActionProcess actionProcess = m_owner._0024qAb(m_owner, _0024wK());
		if (actionProcess != null)
		{
			m_triggerAnnounceProcessId = actionProcess.m_id;
		}
	}

	protected abstract void _0024FlC();

	private void _0024kU()
	{
		foreach (ActorBufTriggerable item in _0024pj)
		{
			item._0024QlC();
		}
	}

	private void _0024KU()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			if (m_confInfo.GroundBufGenerateRule)
			{
				this._0024Pp(m_confInfo.GroundBufID, _0024hlC(), p4: false);
			}
			else
			{
				this._0024pp(m_confInfo.GroundBufID, _0024HlC(), p4: false);
			}
		}
	}

	private int _0024lU()
	{
		return ((IBattleActorCompOwner)m_owner)._0024stC()._0024drC();
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024pj.Clear();
		foreach (int attachChildBuff in Config.AttachChildBuffs)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(attachChildBuff);
			if (configDataActorBufInfo != null)
			{
				if (ActorBufFactory._0024YO(_0024lU(), attachChildBuff, 1, -1, BufSrcType.ParentBuffFunc, _0024bl(), _0024Bl(), null, this) is ActorBufTriggerable actorBufTriggerable)
				{
					actorBufTriggerable._0024glC(p1);
					_0024pj.Add(actorBufTriggerable);
				}
				else
				{
					DebugUtility._0024WDb($"Buf:{_0024wK()} 配置错误。 AttachChildBuffs:{attachChildBuff} {configDataActorBufInfo.FuncType} 作为子类型buf 必须是触发型的buf。");
				}
			}
		}
	}

	public void _0024LU(bool p1)
	{
		m_isForceActive = p1;
	}
}
