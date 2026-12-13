using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompSkill, IBattleActorComp, ICommonActorComp, IBattleActorSkill, ILogicEventListener
{
	private ICommonActorCompSkill _0024AL;

	private ICommonActorCompPassiveSkill _0024bL;

	protected IBattleActorCompBufContainer m_compBufContainer;

	protected IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompAction m_compAction;

	private SkillAnger _0024BL;

	private SkillSwapper _0024cL;

	private SkillHomologyManager _0024CL;

	protected List<ActorSkillBase> m_skills = new List<ActorSkillBase>();

	protected List<ActorSkillBase> m_initSkills = new List<ActorSkillBase>();

	private readonly List<ActorPassiveSkill> _0024dL = new List<ActorPassiveSkill>();

	private readonly List<ActorPassiveSkill> _0024DL = new List<ActorPassiveSkill>();

	protected List<ActorSkillBase> m_useableSkills = new List<ActorSkillBase>();

	protected bool m_isInForceWeakAction;

	protected Dictionary<int, ActorSkillBase> m_id2InnerSkill = new Dictionary<int, ActorSkillBase>();

	protected List<ActorSkillBase> m_extraSkills = new List<ActorSkillBase>();

	protected ActorSkillBase m_tempSkill;

	protected ActorPassiveSkill m_tempPassiveSkill;

	protected bool m_isRemoveSkillIfNoUseCount;

	protected List<ActorSkillBase> m_previewSkills = new List<ActorSkillBase>();

	protected bool m_hasAngerSkill;

	protected bool m_hasSwapSkill;

	protected Dictionary<int, int> m_removeCD4TargetSwapSkillInfo = new Dictionary<int, int>();

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024AL = m_owner._0024TGd();
		_0024bL = m_owner._0024dfC();
		m_compBufContainer = m_owner._0024TsC();
		m_compEventPipe = m_owner._0024QsC();
		m_compAction = ((IBattleActorCharCompOwner)m_owner)._0024OsC();
		m_owner._0024QsC()._0024rFC(this);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		_0024BL = new SkillAnger(battleActorChar);
		_0024cL = new SkillSwapper(battleActorChar, m_owner._0024usC());
		_0024CL = new SkillHomologyManager(battleActorChar, m_owner._0024usC());
		return true;
	}

	protected virtual bool _0024rqC()
	{
		foreach (int item in _0024AL._0024khC())
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(item, m_owner._0024usC());
			if (actorSkillBase != null)
			{
				_0024Vx(actorSkillBase);
			}
			if (_0024yx(item))
			{
				_0024Yx(item);
			}
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_owner._0024TGd()._0024ZoC((int num) =>
		{
			if (!m_skills.Exists((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024XsC() == num))
			{
				ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(num, m_owner._0024usC());
				if (actorSkillBase != null)
				{
					_0024Vx(actorSkillBase);
				}
			}
			if (_0024yx(num))
			{
				_0024zx(num);
				_0024Yx(num);
			}
		});
		m_owner._0024TGd()._0024aOC((int num) =>
		{
			ActorSkillBase actorSkillBase = _0024CX(num);
			if (actorSkillBase != null)
			{
				_0024wx(actorSkillBase);
			}
			if (_0024yx(num))
			{
				_0024zx(num);
			}
		});
		if (!_0024rqC())
		{
			return false;
		}
		m_owner._0024TGd()._0024AOC((int num) =>
		{
			if (!_0024dL.Exists((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024XsC() == num))
			{
				ActorPassiveSkill actorPassiveSkill = ActorSkillFactory._0024XfA(num, m_owner._0024usC());
				_0024AX(actorPassiveSkill);
			}
		});
		m_owner._0024TGd()._0024bOC((int num) =>
		{
			ActorPassiveSkill actorPassiveSkill = _0024dL.Find((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024XsC() == num);
			if (actorPassiveSkill != null)
			{
				_0024bX(actorPassiveSkill);
			}
		});
		if (!_0024ux())
		{
			return false;
		}
		return true;
	}

	private bool _0024ux()
	{
		foreach (int item in _0024AL._0024NhC())
		{
			if (!_0024Ux(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024Ux(int _1)
	{
		ActorPassiveSkill actorPassiveSkill = ActorSkillFactory._0024XfA(_1, m_owner._0024usC());
		_0024AX(actorPassiveSkill);
		return true;
	}

	public IEnumerable<ActorSkillBase> _0024fhC()
	{
		return m_skills;
	}

	public IEnumerable<ActorSkillBase> _0024FhC()
	{
		return m_initSkills;
	}

	public int _0024GhC(int _1)
	{
		List<ActorSkillBase> skills = m_skills;
		Dictionary<int, List<ActorSkillBase>> dictionary = new Dictionary<int, List<ActorSkillBase>>();
		int num = 0;
		foreach (ActorSkillBase item in skills)
		{
			if (ConfigDataLoader.Instance.IsHomologySkillChildId(item._0024XsC()))
			{
				int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(item._0024XsC());
				if (!dictionary.TryGetValue(homologySkillParentIdByChildId, out var value))
				{
					value = new List<ActorSkillBase>();
					dictionary.Add(homologySkillParentIdByChildId, value);
				}
				value.Add(item);
				continue;
			}
			switch (_1)
			{
			case 1:
				if (!item._0024zcA())
				{
					continue;
				}
				break;
			case 2:
				if (item._0024zcA())
				{
					continue;
				}
				break;
			}
			num++;
		}
		foreach (KeyValuePair<int, List<ActorSkillBase>> item2 in dictionary)
		{
			if (_1 == 0)
			{
				num++;
				continue;
			}
			bool flag = false;
			switch (_1)
			{
			case 1:
				flag = false;
				break;
			case 2:
				flag = true;
				break;
			}
			foreach (ActorSkillBase item3 in item2.Value)
			{
				switch (_1)
				{
				case 1:
					if (!item3._0024zcA())
					{
						break;
					}
					flag = true;
					goto end_IL_010e;
				case 2:
					if (!item3._0024zcA())
					{
						break;
					}
					flag = false;
					goto end_IL_010e;
				}
				continue;
				end_IL_010e:
				break;
			}
			if (flag)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024ghC()
	{
		return _0024GhC(1);
	}

	public int _0024hhC()
	{
		return _0024GhC(2);
	}

	public int _0024HhC()
	{
		int num = 0;
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024BSC())
			{
				num++;
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			if (item._0024BSC())
			{
				num++;
			}
		}
		return num;
	}

	public int _0024ihC()
	{
		int num = 0;
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024BSC() && skill._0024wGA() > skill._0024VGA())
			{
				num++;
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			if (item._0024BSC() && item._0024wGA() > item._0024vcA())
			{
				num++;
			}
		}
		return num;
	}

	public virtual ActorSkillBase _0024thC(int _1)
	{
		try
		{
			ActorSkillBase actorSkillBase = _0024CX(_1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
			actorSkillBase = _0024WHC(_1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
			if (m_tempSkill != null && m_tempSkill._0024XsC() == _1)
			{
				return m_tempSkill;
			}
			actorSkillBase = _0024HX(_1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
		}
		catch
		{
			DebugUtility._0024rdb($"Unvalid SkillID {_1} in actor {m_owner._0024rsC()._0024AFC()}");
			return null;
		}
		return null;
	}

	public ActorSkillBase _0024ThC(int _1)
	{
		if (_1 < m_skills.Count)
		{
			return m_skills.get_Item(_1);
		}
		DebugUtility._0024rdb($"Unvalid Skill index {_1} in actor {m_owner._0024rsC()._0024AFC()}");
		return null;
	}

	public virtual ActorSkillBase _0024VhC(int _1)
	{
		if (!m_id2InnerSkill.ContainsKey(_1))
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(_1, m_owner._0024usC());
			m_id2InnerSkill.Add(actorSkillBase._0024XsC(), actorSkillBase);
		}
		return m_id2InnerSkill.get_Item(_1);
	}

	public virtual bool _0024whC(int _1, out int _1, List<int> _1 = null)
	{
		_1 = 0;
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		if (!actorSkillBase._0024CSC(out _1, _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024WhC(int _1, Grid2D _1, Grid2D _1, out int _1, bool _1 = false, bool _1 = false)
	{
		_1 = 0;
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		return actorSkillBase._0024WcA(m_env._0024tEd(_1), m_env._0024tEd(_1), out _1, _1);
	}

	public bool _0024XhC(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		_1 = 0;
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		bool result = _0024vx(actorSkillBase, _1, _1, out _1, _1, _1, _1);
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			result = true;
		}
		return result;
	}

	public int _0024yhC(int _1)
	{
		return _0024BL._0024bY(_1);
	}

	public void _0024YhC(int _1, int _1, bool _1 = false, bool _1 = false)
	{
		_0024BL._0024Zy(_1, _1, _1, _1: false, _1);
	}

	public void _0024zhC(int _1, int _1, bool _1 = false)
	{
		_0024BL._0024aY(_1, _1, _1);
	}

	protected bool _0024vx(ActorSkillBase _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		return _1._0024lSC(m_env._0024tEd(_1), m_env._0024tEd(_1), out _1, _1, _1, _1);
	}

	public bool _0024VHC()
	{
		return m_skills.Exists((ActorSkillBase actorSkillBase) => actorSkillBase._0024zcA());
	}

	public IEnumerable<ActorSkillBase> _0024wHC()
	{
		return m_extraSkills;
	}

	public ActorSkillBase _0024WHC(int _1)
	{
		foreach (ActorSkillBase extraSkill in m_extraSkills)
		{
			if (extraSkill._0024XsC() == _1)
			{
				return extraSkill;
			}
		}
		return null;
	}

	public void _0024xHC(int _1)
	{
		ActorSkillBase actorSkillBase = _0024WHC(_1);
		if (actorSkillBase == null)
		{
			actorSkillBase = ActorSkillFactory._0024xfA(_1, m_owner._0024usC());
			actorSkillBase._0024bCA();
			m_extraSkills.Add(actorSkillBase);
		}
	}

	public bool _0024XHC(ISkill _1)
	{
		return m_extraSkills.Remove(_1 as ActorSkillBase);
	}

	public virtual bool _0024RqC()
	{
		return false;
	}

	public virtual bool _0024sqC()
	{
		return false;
	}

	protected void _0024Vx(ActorSkillBase _1)
	{
		m_skills.Add(_1);
		_0024Wx(_1);
	}

	protected void _0024wx(ActorSkillBase _1)
	{
		m_skills.Remove(_1);
	}

	protected void _0024Wx(ActorSkillBase _1)
	{
		if (_1._0024BSC())
		{
			m_hasAngerSkill = true;
		}
		if (_1._0024aSC())
		{
			m_hasSwapSkill = true;
		}
	}

	public int _0024uhC(int _1)
	{
		return m_skills.FindIndex((ActorSkillBase actorSkillBase) => actorSkillBase._0024XsC() == _1);
	}

	public ActorPassiveSkill _0024UhC(int _1)
	{
		if (_1 >= 0 && _1 < _0024dL.Count)
		{
			return _0024dL.get_Item(_1);
		}
		DebugUtility._0024rdb($"Unvalid m_passiveSkills index {_1} in actor {m_owner._0024rsC()._0024AFC()}");
		return null;
	}

	public int _0024vhC(int _1)
	{
		return _0024dL.FindIndex((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024XsC() == _1);
	}

	public IEnumerable<ActorSkillBase> _0024SqC()
	{
		if (m_useableSkills.Count > 0)
		{
			foreach (ActorSkillBase useableSkill in m_useableSkills)
			{
				yield return useableSkill;
			}
			yield break;
		}
		foreach (ActorSkillBase skill in m_skills)
		{
			yield return skill;
		}
		if (m_tempSkill != null && m_tempSkill._0024wdA() != 0)
		{
			yield return m_tempSkill;
		}
	}

	private void _0024xx(int _1)
	{
		if (!m_skills.Exists((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024XsC() == _1))
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(_1, m_owner._0024usC());
			if (actorSkillBase != null)
			{
				_0024Vx(actorSkillBase);
			}
		}
		if (_0024yx(_1))
		{
			_0024zx(_1);
			_0024Yx(_1);
		}
	}

	private void _0024Xx(int _1)
	{
		ActorSkillBase actorSkillBase = _0024CX(_1);
		if (actorSkillBase != null)
		{
			_0024wx(actorSkillBase);
		}
		if (_0024yx(_1))
		{
			_0024zx(_1);
		}
	}

	private bool _0024yx(int _1)
	{
		return ConfigDataLoader.Instance.IsHomologySkillParentId(_1);
	}

	private void _0024Yx(int _1)
	{
		List<ActorSkillBase> list = _0024CL._0024hY(_1);
		if (list == null)
		{
			return;
		}
		foreach (ActorSkillBase item in list)
		{
			_0024Vx(item);
		}
	}

	private void _0024zx(int _1)
	{
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(_1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count <= 0)
		{
			return;
		}
		foreach (int item in homologySkillChildIdsByParentId)
		{
			ActorSkillBase actorSkillBase = _0024CX(item);
			if (actorSkillBase != null)
			{
				_0024wx(actorSkillBase);
			}
		}
	}

	public IEnumerable<ActorPassiveSkill> _0024THC(bool _1 = true)
	{
		foreach (ActorPassiveSkill item in _0024dL)
		{
			yield return item;
		}
		if (_1 && m_tempPassiveSkill != null)
		{
			yield return m_tempPassiveSkill;
		}
	}

	public IEnumerable<ActorPassiveSkill> _0024uHC()
	{
		foreach (ActorPassiveSkill item in _0024DL)
		{
			yield return item;
		}
	}

	public void _0024UHC(IEnumerable<ActorSkillBase> _1, IEnumerable<ActorPassiveSkill> _1)
	{
		m_initSkills.Clear();
		_0024DL.Clear();
		m_initSkills.AddRange(_1);
		_0024DL.AddRange(_1);
	}

	public ActorPassiveSkill _0024vHC(int _1)
	{
		if (m_tempPassiveSkill != null && m_tempPassiveSkill._0024XsC() == _1)
		{
			return m_tempPassiveSkill;
		}
		return _0024dL.Find((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024XsC() == _1);
	}

	private void _0024Zx(int _1)
	{
		if (!_0024dL.Exists((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024XsC() == _1))
		{
			ActorPassiveSkill actorPassiveSkill = ActorSkillFactory._0024XfA(_1, m_owner._0024usC());
			_0024AX(actorPassiveSkill);
		}
	}

	private void _0024aX(int _1)
	{
		ActorPassiveSkill actorPassiveSkill = _0024dL.Find((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024XsC() == _1);
		if (actorPassiveSkill != null)
		{
			_0024bX(actorPassiveSkill);
		}
	}

	private void _0024AX(ActorPassiveSkill _1)
	{
		_0024dL.Add(_1);
	}

	private void _0024bX(ActorPassiveSkill _1)
	{
		_0024dL.Remove(_1);
	}

	public LogicEventCategory _0024wOC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024WOC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
		{
			_0024BX();
			_0024UHC(m_skills, _0024dL);
		}
		foreach (ActorSkillBase skill in m_skills)
		{
			_0024CL._0024IY(skill, _1);
		}
		foreach (ActorSkillBase skill2 in m_skills)
		{
			_0024BL._0024zy(skill2, _1);
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			_0024BL._0024zy(item, _1);
		}
		foreach (ActorSkillBase skill3 in m_skills)
		{
			_0024cL._0024SY(skill3, _1);
		}
		foreach (ActorPassiveSkill item2 in _0024dL)
		{
			_0024cL._0024SY(item2, _1);
		}
		if (_1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_PostCastSkill)
		{
			return;
		}
		LogicEventPostCastSkill logicEventPostCastSkill = _1 as LogicEventPostCastSkill;
		if (m_tempSkill != null && logicEventPostCastSkill.SkillId == m_tempSkill._0024XsC())
		{
			m_tempSkill._0024WdA();
			if (m_isRemoveSkillIfNoUseCount && m_tempSkill._0024wdA() <= 0)
			{
				_0024GHC(m_tempSkill._0024xsC());
			}
		}
	}

	private void _0024BX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024BSC())
			{
				m_hasAngerSkill = true;
			}
			if (skill._0024aSC())
			{
				m_hasSwapSkill = true;
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			if (item._0024BSC())
			{
				m_hasAngerSkill = true;
			}
			if (item._0024aSC())
			{
				m_hasSwapSkill = true;
			}
		}
	}

	public void _0024yHC()
	{
		if ((!m_hasAngerSkill && !m_hasSwapSkill) || (!_0024BL._0024gY() && !_0024cL._0024PY()))
		{
			return;
		}
		_0024BL._0024cY();
		if (m_hasAngerSkill && _0024BL._0024gY())
		{
			_0024DX();
		}
		_0024BL._0024GY();
		if (!_0024cL._0024uY())
		{
			return;
		}
		foreach (KeyValuePair<ISkill, ISkill> item in _0024cL._0024vY())
		{
			ISkill key = item.Key;
			ISkill value = item.Value;
			DebugUtility._0024qdb("SkillWap srcId={0} swapTo={1}", key._0024XsC(), value._0024XsC());
			if (key._0024WsC())
			{
				int num = _0024uhC(key._0024XsC());
				_0024hX(num, value as ActorSkillBase);
				_0024CL._0024jY(value, (int num2) =>
				{
					foreach (ActorSkillBase skill in m_skills)
					{
						if (skill._0024XsC() == num2)
						{
							return skill;
						}
					}
					return (ActorSkillBase)null;
				}, key);
			}
			if (key._0024xsC())
			{
				_0024dL.set_Item(_0024vhC(key._0024XsC()), value as ActorPassiveSkill);
				_0024bL._0024jOC(key._0024XsC(), value._0024XsC());
			}
			_0024tqC(key, value);
			_0024eX(key._0024XsC(), value._0024XsC());
			_0024EX(key._0024wsC(), key._0024XsC(), value._0024XsC());
		}
		m_removeCD4TargetSwapSkillInfo.Clear();
		m_env._0024Lfd();
	}

	public void _0024IhC(ISkill _1, int _1 = 0)
	{
		if (_1 != 0)
		{
			_0024cL._0024RY(_1, _1, _1: true);
		}
		else
		{
			_0024cL._0024rY(_1);
		}
	}

	public virtual int _0024jhC()
	{
		return 0;
	}

	protected virtual void _0024tqC(ISkill _1, ISkill _1)
	{
		if (_0024cX(_1))
		{
			int num = _1._0024YsC();
			_1._0024zsC(num);
		}
		int value = 0;
		if (m_removeCD4TargetSwapSkillInfo.TryGetValue(_1._0024XsC(), out value))
		{
			_1._0024ZsC(value);
		}
	}

	private bool _0024cX(ISkill _1)
	{
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024ASC());
		if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.IsInheritCoolDown > 0)
		{
			return true;
		}
		foreach (int item in _1._0024bSC())
		{
			configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.IsInheritCoolDown > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024TqC()
	{
		bool flag = ((BattleActorChar)m_owner)._0024bGC(FightLogicFlag.FightLogicFlag_BanReduceCD4ActiveSkillOrdinarily);
		foreach (ActorSkillBase item in _0024fhC())
		{
			item._0024ZsC(1, _1: false, flag);
		}
		if (m_tempSkill != null)
		{
			m_tempSkill._0024ZsC(1, _1: false, flag);
		}
	}

	protected ActorSkillBase _0024CX(int _1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024XsC() == _1)
			{
				return skill;
			}
		}
		return null;
	}

	protected ActorSkillBase _0024dX(int _1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024XsC() == _1)
			{
				return skill;
			}
			if (skill._0024BSC())
			{
				int num = skill._0024cSC();
				if (ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(num).AngerSkillIds.Contains(_1))
				{
					return skill;
				}
			}
			if (skill._0024aSC())
			{
				if (skill._0024ASC() == _1)
				{
					return skill;
				}
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skill._0024ASC());
				if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SwapSkill == _1)
				{
					return skill;
				}
				if (skill._0024bSC().Contains(_1))
				{
					return skill;
				}
			}
		}
		return null;
	}

	private void _0024DX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			int num = skill._0024cSC();
			if (skill._0024BSC() && _0024BL._0024bY(num) != skill._0024VGA())
			{
				_0024cL._0024rY(skill);
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			int num2 = item._0024cSC();
			if (item._0024BSC() && _0024BL._0024bY(num2) != item._0024vcA())
			{
				_0024cL._0024rY(item);
			}
		}
	}

	public void _0024eX(int _1, int _1)
	{
		LogicEventSwapSkill logicEventSwapSkill = new LogicEventSwapSkill(_1, _1);
		m_compEventPipe._0024sFC(logicEventSwapSkill);
	}

	public void _0024EX(SkillTypeEnum _1, int _1, int _1)
	{
		BattleEventActorSwapSkill battleEventActorSwapSkill = new BattleEventActorSwapSkill(m_compBasicCtx._0024AFC(), _1, _1, _1);
		m_env._0024rfd(battleEventActorSwapSkill);
	}

	public void _0024uqC(TurnBackTimeSkillInfoOld _1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			UTuple<int, int, int> item = new UTuple<int, int, int>(_0024uhC(skill._0024XsC()), skill._0024XsC(), skill._0024YsC());
			_1.m_skillsOld.Add(item);
		}
		_0024cL._0024VY(_1);
		_0024BL._0024EY(_1);
	}

	public void _0024UqC(TurnBackTimeSkillInfoOld _1)
	{
		foreach (int skillIdUsed in _1.m_skillsUsed)
		{
			UTuple<int, int, int> uTuple = _1.m_skillsOld.Find((UTuple<int, int, int> uTuple2) => uTuple2.Item2 == skillIdUsed);
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(skillIdUsed, m_owner._0024usC());
			if (actorSkillBase._0024BSC())
			{
				foreach (int skillId in ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(actorSkillBase._0024cSC()).AngerSkillIds)
				{
					uTuple = _1.m_skillsOld.Find((UTuple<int, int, int> uTuple2) => uTuple2.Item2 == skillId);
					if (uTuple != UTuple<int, int, int>.NULL)
					{
						break;
					}
				}
			}
			if (uTuple != UTuple<int, int, int>.NULL)
			{
				int item = uTuple.Item1;
				ActorSkillBase actorSkillBase2 = ActorSkillFactory._0024xfA(uTuple.Item2, m_owner._0024usC());
				actorSkillBase2._0024zsC(uTuple.Item3);
				_0024gX(actorSkillBase2);
				if (actorSkillBase2._0024aSC())
				{
					_0024FX(actorSkillBase2, _1);
				}
				else if (actorSkillBase2._0024BSC())
				{
					_0024fX(actorSkillBase2, _1);
				}
				_0024GX(item, actorSkillBase2);
				if (actorSkillBase2._0024ESC())
				{
					((IBattleActorCharCompOwner)m_owner)._0024OsC()?._0024zQC(actorSkillBase2._0024XsC());
				}
			}
		}
	}

	private void _0024fX(ActorSkillBase _1, TurnBackTimeSkillInfoOld _1)
	{
		int num = _1._0024cSC();
		if (!_1.m_angerSlotId2AngerOld.TryGetValue(num, out var value))
		{
			_0024BL._0024BY(num, 0);
		}
		else
		{
			_0024BL._0024BY(num, value);
		}
	}

	private void _0024FX(ActorSkillBase _1, TurnBackTimeSkillInfoOld _1)
	{
		ConfigDataSkillSwapInfo swapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024ASC());
		UTuple<int, int> uTuple = UTuple<int, int>.NULL;
		if (swapInfo != null)
		{
			uTuple = _1.m_skillsSwapOld.Find((UTuple<int, int> uTuple2) => uTuple2.Item1 == swapInfo.SwapSkill);
		}
		if (uTuple == UTuple<int, int>.NULL)
		{
			foreach (int item in _1._0024bSC())
			{
				swapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
				if (swapInfo != null)
				{
					uTuple = _1.m_skillsSwapOld.Find((UTuple<int, int> uTuple2) => uTuple2.Item1 == swapInfo.SwapSkill);
					if (uTuple != UTuple<int, int>.NULL)
					{
						break;
					}
				}
			}
		}
		if (swapInfo != null && uTuple != UTuple<int, int>.NULL)
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(swapInfo.SwapSkill, m_owner._0024usC());
			actorSkillBase._0024zsC(uTuple.Item2);
			_0024cL._0024nY(actorSkillBase);
		}
	}

	private void _0024gX(ActorSkillBase _1)
	{
		if (_1._0024aSC())
		{
			_0024cL._0024oY(_1._0024XsC());
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024ASC());
			if (configDataSkillSwapInfo == null)
			{
				foreach (int item in _1._0024bSC())
				{
					configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
					if (configDataSkillSwapInfo != null)
					{
						_0024cL._0024oY(configDataSkillSwapInfo.SwapSkill);
					}
				}
				return;
			}
			_0024cL._0024oY(configDataSkillSwapInfo.SwapSkill);
		}
		else
		{
			if (!_1._0024BSC())
			{
				return;
			}
			_0024cL._0024oY(_1._0024XsC());
			foreach (int angerSkillId in ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024cSC()).AngerSkillIds)
			{
				_0024cL._0024oY(angerSkillId);
			}
		}
	}

	private bool _0024GX(int _1, ISkill _1)
	{
		ActorSkillBase actorSkillBase = _0024ThC(_1);
		if (actorSkillBase == null)
		{
			return false;
		}
		_0024cL._0024lY(actorSkillBase);
		_0024cL._0024LY(_1);
		if (_1._0024WsC())
		{
			_0024hX(_1, _1 as ActorSkillBase);
		}
		_0024EX(actorSkillBase._0024wsC(), actorSkillBase._0024XsC(), _1._0024XsC());
		return true;
	}

	public void _0024vqC()
	{
		foreach (ActorBufSkillBatchChange item in ((BattleActorBase)m_owner)._0024RgC(BufFuncType.BufFuncType_SkillBatchChange).Cast<ActorBufSkillBatchChange>())
		{
			item._0024tkC();
		}
	}

	public bool _0024VqC(int _1)
	{
		ConfigDataSkillBatchChangeInfo configDataSkillBatchChangeInfo = ConfigDataLoader.Instance.GetConfigDataSkillBatchChangeInfo(_1);
		if (configDataSkillBatchChangeInfo == null)
		{
			DebugUtility._0024rdb("GetConfigDataSkillBatchChangeInfo error , id ={0}", _1);
			return false;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		list.AddRange(m_skills);
		foreach (ActorSkillBase item in list)
		{
			if (!item._0024WsC() || item._0024ESC())
			{
				continue;
			}
			ActorSkillBase actorSkillBase = null;
			foreach (RelationForSkillBatchChange changeSkillIdAToB in configDataSkillBatchChangeInfo.ChangeSkillIdAToBs)
			{
				if (item._0024XsC() == changeSkillIdAToB.SkillIdFrom)
				{
					actorSkillBase = ActorSkillFactory._0024xfA(changeSkillIdAToB.SkillIdTo, m_owner._0024usC());
					int num = _0024uhC(item._0024XsC());
					_0024hX(num, actorSkillBase);
					break;
				}
			}
			if (actorSkillBase != null)
			{
				_0024gX(item);
				if (item._0024BSC())
				{
					_0024BL._0024FY(item, actorSkillBase);
				}
				_0024cL._0024lY(item);
				_0024cL._0024LY(actorSkillBase);
				_0024tqC(item, actorSkillBase);
				_0024eX(item._0024XsC(), actorSkillBase._0024XsC());
				_0024EX(item._0024wsC(), item._0024XsC(), actorSkillBase._0024XsC());
			}
		}
		return true;
	}

	public void _0024ZhC(int _1)
	{
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase != null)
		{
			_0024cL._0024lY(actorSkillBase);
			_0024AL._0024LhC(_1);
			_0024gX(actorSkillBase);
			_0024eX(_1, 0);
			_0024EX(actorSkillBase._0024wsC(), _1, 0);
		}
	}

	public void _0024aHC(int _1)
	{
		_0024AL._0024KhC(_1);
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase != null)
		{
			_0024cL._0024LY(actorSkillBase);
			_0024eX(0, _1);
			_0024EX(actorSkillBase._0024wsC(), 0, _1);
		}
	}

	public void _0024AHC(int _1)
	{
		ActorPassiveSkill actorPassiveSkill = _0024vHC(_1);
		if (actorPassiveSkill != null)
		{
			_0024cL._0024lY(actorPassiveSkill);
			_0024AL._0024phC(_1);
			_0024eX(actorPassiveSkill._0024XsC(), 0);
			_0024EX(actorPassiveSkill._0024wsC(), actorPassiveSkill._0024XsC(), 0);
		}
	}

	public void _0024bHC(int _1)
	{
		_0024AL._0024ohC(_1);
		ActorPassiveSkill actorPassiveSkill = _0024vHC(_1);
		if (actorPassiveSkill != null)
		{
			_0024cL._0024LY(actorPassiveSkill);
			_0024eX(0, _1);
			_0024EX(actorPassiveSkill._0024wsC(), 0, _1);
		}
	}

	public virtual ActorSkillBase _0024BHC(int _1)
	{
		return null;
	}

	public virtual void _0024cHC(int _1)
	{
	}

	public void _0024CHC(int _1, int _1)
	{
		if (_1 >= 0 && _1 < m_skills.Count)
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024xfA(_1, m_owner._0024usC());
			_0024hX(_1, actorSkillBase);
		}
	}

	public void _0024dHC(int _1, int _1)
	{
		if (_1 >= 0 && _1 < _0024dL.Count)
		{
			ActorPassiveSkill value = ActorSkillFactory._0024XfA(_1, m_owner._0024usC());
			_0024dL.set_Item(_1, value);
		}
	}

	public ActorSkillBase _0024DHC(int _1)
	{
		ActorSkillBase actorSkillBase = _0024thC(_1);
		if (actorSkillBase != null)
		{
			return actorSkillBase;
		}
		return m_previewSkills.Find((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024XsC() == _1);
	}

	public void _0024eHC(List<int> _1, List<int> _1)
	{
		List<int> list = new List<int>(_1);
		List<int> list2 = new List<int>(_1);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int item = list.get_Item(num);
			if (list2.Contains(item))
			{
				list.Remove(item);
				list2.Remove(item);
			}
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (int item2 in list)
		{
			ActorSkillBase actorSkillBase = _0024dX(item2);
			if (actorSkillBase != null && actorSkillBase._0024XsC() != _0024jhC())
			{
				int num2 = actorSkillBase._0024XsC();
				_0024cL._0024lY(actorSkillBase);
				_0024AL._0024BOC(num2);
				_0024gX(actorSkillBase);
				_0024eX(num2, 0);
				_0024EX(actorSkillBase._0024wsC(), num2, 0);
				m_env._0024jDd(battleActorBase, SkillTypeEnum.PositiveSkill, num2, _1: false);
			}
		}
		foreach (int item3 in list2)
		{
			_0024AL._0024cOC(item3);
			ActorSkillBase actorSkillBase2 = _0024thC(item3);
			if (actorSkillBase2 != null && actorSkillBase2._0024XsC() != _0024jhC())
			{
				_0024cL._0024LY(actorSkillBase2);
				_0024eX(0, item3);
				_0024EX(actorSkillBase2._0024wsC(), 0, item3);
				m_env._0024jDd(battleActorBase, SkillTypeEnum.PositiveSkill, item3, _1: true);
			}
		}
	}

	public void _0024EHC(List<int> _1, List<int> _1)
	{
		List<int> list = new List<int>(_1);
		List<int> list2 = new List<int>(_1);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int item = list.get_Item(num);
			if (list2.Contains(item))
			{
				list.Remove(item);
				list2.Remove(item);
			}
		}
		BattleActorBase battleActorBase = (BattleActorBase)m_owner;
		foreach (int item2 in list)
		{
			ActorPassiveSkill actorPassiveSkill = _0024vHC(item2);
			if (actorPassiveSkill != null)
			{
				_0024cL._0024lY(actorPassiveSkill);
				_0024AL._0024COC(item2);
				_0024eX(item2, 0);
				_0024EX(actorPassiveSkill._0024wsC(), item2, 0);
				m_env._0024jDd(battleActorBase, SkillTypeEnum.PassiveSkill, item2, _1: false);
			}
		}
		foreach (int item3 in list2)
		{
			_0024AL._0024dOC(item3);
			ActorPassiveSkill actorPassiveSkill2 = _0024vHC(item3);
			if (actorPassiveSkill2 != null)
			{
				_0024cL._0024LY(actorPassiveSkill2);
				_0024eX(0, item3);
				_0024EX(actorPassiveSkill2._0024wsC(), 0, item3);
				m_env._0024jDd(battleActorBase, SkillTypeEnum.PassiveSkill, item3, _1: true);
			}
		}
	}

	public void _0024fHC(int _1, int _1, bool _1, bool _1, bool _1 = true)
	{
		ISkill skill = null;
		ISkill skill2 = null;
		bool flag = false;
		if (_1)
		{
			if (m_tempPassiveSkill != null)
			{
				skill = m_tempPassiveSkill;
				flag = m_tempPassiveSkill._0024XsC() == _1;
			}
			if (!flag)
			{
				m_tempPassiveSkill = ActorSkillFactory._0024XfA(_1, m_owner._0024usC());
			}
			if (m_tempPassiveSkill != null)
			{
				skill2 = m_tempPassiveSkill;
			}
		}
		else
		{
			if (m_tempSkill != null)
			{
				skill = m_tempSkill;
				flag = m_tempSkill._0024XsC() == _1;
			}
			if (!flag)
			{
				m_tempSkill = ActorSkillFactory._0024xfA(_1, m_owner._0024usC());
			}
			if (m_tempSkill != null)
			{
				m_tempSkill._0024vdA(_1);
				skill2 = m_tempSkill;
				m_isRemoveSkillIfNoUseCount = _1;
			}
		}
		if (_1 || !flag)
		{
			if (skill != null)
			{
				_0024cL._0024lY(skill);
			}
			if (skill2 != null)
			{
				_0024cL._0024LY(skill2);
			}
		}
	}

	public bool _0024FHC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1)
	{
		bool _2;
		return _0024gHC(out _1, out _1, out _1, out _2);
	}

	public bool _0024gHC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1, out bool _1)
	{
		_1 = m_tempSkill;
		_1 = m_tempPassiveSkill;
		_1 = m_isRemoveSkillIfNoUseCount;
		if (_1 == null)
		{
			_1 = 0;
			return false;
		}
		_1 = _1._0024wdA();
		return true;
	}

	public void _0024GHC(bool _1)
	{
		ISkill skill = null;
		if (_1)
		{
			if (m_tempPassiveSkill != null)
			{
				skill = m_tempPassiveSkill;
				m_tempPassiveSkill = null;
			}
		}
		else if (m_tempSkill != null)
		{
			skill = m_tempSkill;
			m_tempSkill = null;
		}
		if (skill != null)
		{
			_0024cL._0024lY(skill);
		}
	}

	public virtual void _0024hHC()
	{
		m_isInForceWeakAction = true;
		m_useableSkills.Clear();
	}

	public void _0024HHC()
	{
		m_isInForceWeakAction = false;
		m_useableSkills.Clear();
	}

	public bool _0024iHC()
	{
		return m_isInForceWeakAction;
	}

	public void _0024IHC()
	{
		_0024JHC();
	}

	public void _0024jHC()
	{
		_0024JHC();
	}

	public void _0024JHC()
	{
		if (!m_isInForceWeakAction && m_compAction._0024zGC(_1: false) && !m_compAction._0024zGC())
		{
			_0024hHC();
		}
	}

	public void _0024kHC(int _1, int _1)
	{
		int value = 0;
		if (m_removeCD4TargetSwapSkillInfo.TryGetValue(_1, out value))
		{
			value += _1;
		}
		else
		{
			m_removeCD4TargetSwapSkillInfo.set_Item(_1, _1);
		}
	}

	protected void _0024hX(int _1, ActorSkillBase _1)
	{
		ActorSkillBase oldSkill = m_skills.get_Item(_1);
		m_skills.set_Item(_1, _1);
		_0024Wx(_1);
		oldSkill._0024ZdA(_1);
		_1 = m_previewSkills.FindIndex((ActorSkillBase actorSkillBase) => actorSkillBase._0024XsC() == oldSkill._0024XsC());
		if (_1 >= 0)
		{
			m_previewSkills.set_Item(_1, oldSkill);
		}
		else
		{
			m_previewSkills.Add(oldSkill);
		}
	}

	protected ActorSkillBase _0024HX(int _1)
	{
		BattleTeamBase battleTeamBase = m_compBasicCtx._0024GFC();
		if (battleTeamBase == null)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = battleTeamBase._0024viA(_1);
		if (actorSkillBase == null)
		{
			return null;
		}
		actorSkillBase._0024QSC((BattleActorBase)m_owner);
		return actorSkillBase;
	}
}
