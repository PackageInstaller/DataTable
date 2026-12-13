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

	protected override void _0024EgC()
	{
		IsBreakWhenOwnerIsDead = !m_confInfo.IgnoreDead;
		base._0024EgC();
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

	public virtual List<BattleActorBase> _0024nFC()
	{
		return EnumerableEmptyRefs.EmptyActorList;
	}

	protected virtual List<Grid2D> _0024NFC()
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024WFC()
	{
		if (!_0024ViC())
		{
			return false;
		}
		int num = 8051;
		m_owner._0024Cab(m_owner, num, m_confInfo.ID);
		_0024xiC();
		_0024igC();
		_0024Ll();
		m_owner._0024OBC()._0024NyA(this);
		m_owner._0024wbC(new LogicEventBufIsTrigger(this));
		if (BattleLogSetting._0024Ceb())
		{
			_0024El()._0024jZC(this._0024mYA(), _1: true);
		}
		_0024LFC();
		_0024JU();
		_0024jU();
		m_owner._0024OBC()._0024oyA(this);
		m_owner._0024dab(num, m_confInfo.ID);
		return true;
	}

	public bool _0024ViC(bool _1 = false)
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
			if (!_0024WiC())
			{
				return false;
			}
		}
		if (m_owner._0024QbC() && IsBreakWhenOwnerIsDead)
		{
			return false;
		}
		int num = 0;
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024SYC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024boC() == m_owner && actionInitiatorActiveSkill._0024BDA())
		{
			num = actionInitiatorActiveSkill._0024AoC();
		}
		if (num > 0)
		{
			ActorSkillBase actorSkillBase = _0024Bl();
			if (actorSkillBase != null && actorSkillBase._0024AoC() == num)
			{
				return false;
			}
		}
		if (!_0024CgC())
		{
			return false;
		}
		_0024oFC();
		if (_1)
		{
			if (!_0024uFC())
			{
				return false;
			}
		}
		else if (!_0024MFC())
		{
			return false;
		}
		return true;
	}

	public bool _0024wiC(params object[] _1)
	{
		if (_1.Length != 0 && !_0024TFC(_1))
		{
			return false;
		}
		return _0024WFC();
	}

	protected virtual bool _0024TFC(params object[] _1)
	{
		return true;
	}

	protected virtual void _0024oFC()
	{
	}

	protected virtual bool _0024MFC()
	{
		return true;
	}

	protected virtual bool _0024uFC()
	{
		return true;
	}

	protected virtual bool _0024WiC()
	{
		return true;
	}

	protected virtual void _0024xiC()
	{
		ActionProcess actionProcess = m_owner._0024kab(m_owner, _0024wK());
		if (actionProcess != null)
		{
			m_triggerAnnounceProcessId = actionProcess.m_id;
		}
	}

	protected abstract void _0024LFC();

	private void _0024jU()
	{
		foreach (ActorBufTriggerable item in _0024Oj)
		{
			item._0024WFC();
		}
	}

	private void _0024JU()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			if (m_confInfo.GroundBufGenerateRule)
			{
				this._0024Pp(m_confInfo.GroundBufID, _0024nFC(), _1: false);
			}
			else
			{
				this._0024pp(m_confInfo.GroundBufID, _0024NFC(), _1: false);
			}
		}
	}

	private int _0024kU()
	{
		return ((IBattleActorCompOwner)m_owner)._0024WNC()._0024iLC();
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024Oj.Clear();
		foreach (int attachChildBuff in Config.AttachChildBuffs)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(attachChildBuff);
			if (configDataActorBufInfo != null)
			{
				if (ActorBufFactory._0024YO(_0024kU(), attachChildBuff, 1, -1, BufSrcType.ParentBuffFunc, _0024bl(), _0024Bl(), null, this) is ActorBufTriggerable actorBufTriggerable)
				{
					actorBufTriggerable._0024mFC(_1);
					_0024Oj.Add(actorBufTriggerable);
				}
				else
				{
					DebugUtility._0024Pdb($"Buf:{_0024wK()} 配置错误。 AttachChildBuffs:{attachChildBuff} {configDataActorBufInfo.FuncType} 作为子类型buf 必须是触发型的buf。");
				}
			}
		}
	}

	public void _0024KU(bool _1)
	{
		m_isForceActive = _1;
	}
}
