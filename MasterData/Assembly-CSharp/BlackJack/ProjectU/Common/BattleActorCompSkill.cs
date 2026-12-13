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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024AL = m_owner._0024Rcd();
		_0024bL = m_owner._0024hAC();
		m_compBufContainer = m_owner._0024WNC();
		m_compEventPipe = m_owner._0024TNC();
		m_compAction = ((IBattleActorCharCompOwner)m_owner)._0024RNC();
		m_owner._0024TNC()._0024vbC(this);
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		_0024BL = new SkillAnger(battleActorChar);
		_0024cL = new SkillSwapper(battleActorChar, m_owner._0024xNC());
		_0024CL = new SkillHomologyManager(battleActorChar, m_owner._0024xNC());
		return true;
	}

	protected virtual bool _0024ULC()
	{
		foreach (int item in _0024AL._0024OCC())
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(item, m_owner._0024xNC());
			if (actorSkillBase != null)
			{
				_0024wx(actorSkillBase);
			}
			if (_0024Yx(item))
			{
				_0024zx(item);
			}
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_owner._0024Rcd()._0024dkC((int num) =>
		{
			if (!m_skills.Exists((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024AoC() == num))
			{
				ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(num, m_owner._0024xNC());
				if (actorSkillBase != null)
				{
					_0024wx(actorSkillBase);
				}
			}
			if (_0024Yx(num))
			{
				_0024Zx(num);
				_0024zx(num);
			}
		});
		m_owner._0024Rcd()._0024DkC((int num) =>
		{
			ActorSkillBase actorSkillBase = _0024dX(num);
			if (actorSkillBase != null)
			{
				_0024Wx(actorSkillBase);
			}
			if (_0024Yx(num))
			{
				_0024Zx(num);
			}
		});
		if (!_0024ULC())
		{
			return false;
		}
		m_owner._0024Rcd()._0024ekC((int num) =>
		{
			if (!_0024dL.Exists((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024AoC() == num))
			{
				ActorPassiveSkill actorPassiveSkill = ActorSkillFactory._0024ZfA(num, m_owner._0024xNC());
				_0024bX(actorPassiveSkill);
			}
		});
		m_owner._0024Rcd()._0024EkC((int num) =>
		{
			ActorPassiveSkill actorPassiveSkill = _0024dL.Find((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024AoC() == num);
			if (actorPassiveSkill != null)
			{
				_0024BX(actorPassiveSkill);
			}
		});
		if (!_0024Ux())
		{
			return false;
		}
		return true;
	}

	private bool _0024Ux()
	{
		foreach (int item in _0024AL._0024sCC())
		{
			if (!_0024vx(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024vx(int _1)
	{
		ActorPassiveSkill actorPassiveSkill = ActorSkillFactory._0024ZfA(_1, m_owner._0024xNC());
		_0024bX(actorPassiveSkill);
		return true;
	}

	public IEnumerable<ActorSkillBase> _0024JCC()
	{
		return m_skills;
	}

	public IEnumerable<ActorSkillBase> _0024kCC()
	{
		return m_initSkills;
	}

	public int _0024lCC(int _1)
	{
		List<ActorSkillBase> skills = m_skills;
		Dictionary<int, List<ActorSkillBase>> dictionary = new Dictionary<int, List<ActorSkillBase>>();
		int num = 0;
		foreach (ActorSkillBase item in skills)
		{
			if (ConfigDataLoader.Instance.IsHomologySkillChildId(item._0024AoC()))
			{
				int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(item._0024AoC());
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
				if (!item._0024BCA())
				{
					continue;
				}
				break;
			case 2:
				if (item._0024BCA())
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
					if (!item3._0024BCA())
					{
						break;
					}
					flag = true;
					goto end_IL_010e;
				case 2:
					if (!item3._0024BCA())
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

	public int _0024KCC()
	{
		return _0024lCC(1);
	}

	public int _0024LCC()
	{
		return _0024lCC(2);
	}

	public int _0024mCC()
	{
		int num = 0;
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024EoC())
			{
				num++;
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			if (item._0024EoC())
			{
				num++;
			}
		}
		return num;
	}

	public int _0024MCC()
	{
		int num = 0;
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024EoC() && skill._0024zGA() > skill._0024YGA())
			{
				num++;
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			if (item._0024EoC() && item._0024zGA() > item._0024XcA())
			{
				num++;
			}
		}
		return num;
	}

	public virtual ActorSkillBase _0024XCC(int _1)
	{
		try
		{
			ActorSkillBase actorSkillBase = _0024dX(_1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
			actorSkillBase = _0024bDC(_1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
			if (m_tempSkill != null && m_tempSkill._0024AoC() == _1)
			{
				return m_tempSkill;
			}
			actorSkillBase = _0024iX(_1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
		}
		catch
		{
			DebugUtility._0024Pdb($"Unvalid SkillID {_1} in actor {m_owner._0024uNC()._0024EbC()}");
			return null;
		}
		return null;
	}

	public ActorSkillBase _0024yCC(int _1)
	{
		if (_1 < m_skills.Count)
		{
			return m_skills.get_Item(_1);
		}
		DebugUtility._0024Pdb($"Unvalid Skill index {_1} in actor {m_owner._0024uNC()._0024EbC()}");
		return null;
	}

	public virtual ActorSkillBase _0024adC(int _1)
	{
		if (!m_id2InnerSkill.ContainsKey(_1))
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC());
			m_id2InnerSkill.Add(actorSkillBase._0024AoC(), actorSkillBase);
		}
		return m_id2InnerSkill.get_Item(_1);
	}

	public virtual bool _0024AdC(int _1, out int _1, List<int> _1 = null)
	{
		_1 = 0;
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		if (!actorSkillBase._0024FoC(out _1, _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024bdC(int _1, Grid2D _1, Grid2D _1, out int _1, bool _1 = false, bool _1 = false)
	{
		_1 = 0;
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		return actorSkillBase._0024zcA(m_env._0024rad(_1), m_env._0024rad(_1), out _1, _1);
	}

	public bool _0024cdC(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		_1 = 0;
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		bool result = _0024Vx(actorSkillBase, _1, _1, out _1, _1, _1, _1);
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			result = true;
		}
		return result;
	}

	public int _0024CdC(int _1)
	{
		return _0024BL._0024CY(_1);
	}

	public void _0024ddC(int _1, int _1, bool _1 = false, bool _1 = false)
	{
		_0024BL._0024bY(_1, _1, _1, _1: false, _1);
	}

	public void _0024DdC(int _1, int _1, bool _1 = false)
	{
		_0024BL._0024BY(_1, _1, _1);
	}

	protected bool _0024Vx(ActorSkillBase _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1 = null, bool _1 = false, List<int> _1 = null)
	{
		return _1._0024ooC(m_env._0024rad(_1), m_env._0024rad(_1), out _1, _1, _1, _1);
	}

	public bool _0024aDC()
	{
		return m_skills.Exists((ActorSkillBase actorSkillBase) => actorSkillBase._0024BCA());
	}

	public IEnumerable<ActorSkillBase> _0024ADC()
	{
		return m_extraSkills;
	}

	public ActorSkillBase _0024bDC(int _1)
	{
		foreach (ActorSkillBase extraSkill in m_extraSkills)
		{
			if (extraSkill._0024AoC() == _1)
			{
				return extraSkill;
			}
		}
		return null;
	}

	public void _0024BDC(int _1)
	{
		ActorSkillBase actorSkillBase = _0024bDC(_1);
		if (actorSkillBase == null)
		{
			actorSkillBase = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC());
			actorSkillBase._0024DCA();
			m_extraSkills.Add(actorSkillBase);
		}
	}

	public bool _0024cDC(ISkill _1)
	{
		return m_extraSkills.Remove(_1 as ActorSkillBase);
	}

	public virtual bool _0024vLC()
	{
		return false;
	}

	public virtual bool _0024VLC()
	{
		return false;
	}

	protected void _0024wx(ActorSkillBase _1)
	{
		m_skills.Add(_1);
		_0024xx(_1);
	}

	protected void _0024Wx(ActorSkillBase _1)
	{
		m_skills.Remove(_1);
	}

	protected void _0024xx(ActorSkillBase _1)
	{
		if (_1._0024EoC())
		{
			m_hasAngerSkill = true;
		}
		if (_1._0024doC())
		{
			m_hasSwapSkill = true;
		}
	}

	public int _0024YCC(int _1)
	{
		return m_skills.FindIndex((ActorSkillBase actorSkillBase) => actorSkillBase._0024AoC() == _1);
	}

	public ActorPassiveSkill _0024zCC(int _1)
	{
		if (_1 >= 0 && _1 < _0024dL.Count)
		{
			return _0024dL.get_Item(_1);
		}
		DebugUtility._0024Pdb($"Unvalid m_passiveSkills index {_1} in actor {m_owner._0024uNC()._0024EbC()}");
		return null;
	}

	public int _0024ZCC(int _1)
	{
		return _0024dL.FindIndex((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024AoC() == _1);
	}

	public IEnumerable<ActorSkillBase> _0024wLC()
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
		if (m_tempSkill != null && m_tempSkill._0024YdA() != 0)
		{
			yield return m_tempSkill;
		}
	}

	private void _0024Xx(int _1)
	{
		if (!m_skills.Exists((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024AoC() == _1))
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC());
			if (actorSkillBase != null)
			{
				_0024wx(actorSkillBase);
			}
		}
		if (_0024Yx(_1))
		{
			_0024Zx(_1);
			_0024zx(_1);
		}
	}

	private void _0024yx(int _1)
	{
		ActorSkillBase actorSkillBase = _0024dX(_1);
		if (actorSkillBase != null)
		{
			_0024Wx(actorSkillBase);
		}
		if (_0024Yx(_1))
		{
			_0024Zx(_1);
		}
	}

	private bool _0024Yx(int _1)
	{
		return ConfigDataLoader.Instance.IsHomologySkillParentId(_1);
	}

	private void _0024zx(int _1)
	{
		List<ActorSkillBase> list = _0024CL._0024IY(_1);
		if (list == null)
		{
			return;
		}
		foreach (ActorSkillBase item in list)
		{
			_0024wx(item);
		}
	}

	private void _0024Zx(int _1)
	{
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(_1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count <= 0)
		{
			return;
		}
		foreach (int item in homologySkillChildIdsByParentId)
		{
			ActorSkillBase actorSkillBase = _0024dX(item);
			if (actorSkillBase != null)
			{
				_0024Wx(actorSkillBase);
			}
		}
	}

	public IEnumerable<ActorPassiveSkill> _0024ydC(bool _1 = true)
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

	public IEnumerable<ActorPassiveSkill> _0024YdC()
	{
		foreach (ActorPassiveSkill item in _0024DL)
		{
			yield return item;
		}
	}

	public void _0024zdC(IEnumerable<ActorSkillBase> _1, IEnumerable<ActorPassiveSkill> _1)
	{
		m_initSkills.Clear();
		_0024DL.Clear();
		m_initSkills.AddRange(_1);
		_0024DL.AddRange(_1);
	}

	public ActorPassiveSkill _0024ZdC(int _1)
	{
		if (m_tempPassiveSkill != null && m_tempPassiveSkill._0024AoC() == _1)
		{
			return m_tempPassiveSkill;
		}
		return _0024dL.Find((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024AoC() == _1);
	}

	private void _0024aX(int _1)
	{
		if (!_0024dL.Exists((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024AoC() == _1))
		{
			ActorPassiveSkill actorPassiveSkill = ActorSkillFactory._0024ZfA(_1, m_owner._0024xNC());
			_0024bX(actorPassiveSkill);
		}
	}

	private void _0024AX(int _1)
	{
		ActorPassiveSkill actorPassiveSkill = _0024dL.Find((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024AoC() == _1);
		if (actorPassiveSkill != null)
		{
			_0024BX(actorPassiveSkill);
		}
	}

	private void _0024bX(ActorPassiveSkill _1)
	{
		_0024dL.Add(_1);
	}

	private void _0024BX(ActorPassiveSkill _1)
	{
		_0024dL.Remove(_1);
	}

	public LogicEventCategory _0024ZkC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024aKC(LogicEvent _1)
	{
		if (_1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
		{
			_0024cX();
			_0024zdC(m_skills, _0024dL);
		}
		foreach (ActorSkillBase skill in m_skills)
		{
			_0024CL._0024kY(skill, _1);
		}
		foreach (ActorSkillBase skill2 in m_skills)
		{
			_0024BL._0024AY(skill2, _1);
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			_0024BL._0024AY(item, _1);
		}
		foreach (ActorSkillBase skill3 in m_skills)
		{
			_0024cL._0024uY(skill3, _1);
		}
		foreach (ActorPassiveSkill item2 in _0024dL)
		{
			_0024cL._0024uY(item2, _1);
		}
		if (_1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_PostCastSkill)
		{
			return;
		}
		LogicEventPostCastSkill logicEventPostCastSkill = _1 as LogicEventPostCastSkill;
		if (m_tempSkill != null && logicEventPostCastSkill.SkillId == m_tempSkill._0024AoC())
		{
			m_tempSkill._0024zdA();
			if (m_isRemoveSkillIfNoUseCount && m_tempSkill._0024YdA() <= 0)
			{
				_0024ldC(m_tempSkill._0024aoC());
			}
		}
	}

	private void _0024cX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024EoC())
			{
				m_hasAngerSkill = true;
			}
			if (skill._0024doC())
			{
				m_hasSwapSkill = true;
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			if (item._0024EoC())
			{
				m_hasAngerSkill = true;
			}
			if (item._0024doC())
			{
				m_hasSwapSkill = true;
			}
		}
	}

	public void _0024CDC()
	{
		if ((!m_hasAngerSkill && !m_hasSwapSkill) || (!_0024BL._0024HY() && !_0024cL._0024rY()))
		{
			return;
		}
		_0024BL._0024DY();
		if (m_hasAngerSkill && _0024BL._0024HY())
		{
			_0024eX();
		}
		_0024BL._0024iY();
		if (!_0024cL._0024VY())
		{
			return;
		}
		foreach (KeyValuePair<ISkill, ISkill> item in _0024cL._0024WY())
		{
			ISkill key = item.Key;
			ISkill value = item.Value;
			DebugUtility._0024Odb("SkillWap srcId={0} swapTo={1}", key._0024AoC(), value._0024AoC());
			if (key._0024ZNC())
			{
				int num = _0024YCC(key._0024AoC());
				_0024HX(num, value as ActorSkillBase);
				_0024CL._0024KY(value, (int num2) =>
				{
					foreach (ActorSkillBase skill in m_skills)
					{
						if (skill._0024AoC() == num2)
						{
							return skill;
						}
					}
					return (ActorSkillBase)null;
				}, key);
			}
			if (key._0024aoC())
			{
				_0024dL.set_Item(_0024ZCC(key._0024AoC()), value as ActorPassiveSkill);
				_0024bL._0024MkC(key._0024AoC(), value._0024AoC());
			}
			_0024WLC(key, value);
			_0024EX(key._0024AoC(), value._0024AoC());
			_0024fX(key._0024zNC(), key._0024AoC(), value._0024AoC());
		}
		m_removeCD4TargetSwapSkillInfo.Clear();
		m_env._0024JAd();
	}

	public void _0024nCC(ISkill _1, int _1 = 0)
	{
		if (_1 != 0)
		{
			_0024cL._0024tY(_1, _1, _1: true);
		}
		else
		{
			_0024cL._0024SY(_1);
		}
	}

	public virtual int _0024NCC()
	{
		return 0;
	}

	protected virtual void _0024WLC(ISkill _1, ISkill _1)
	{
		if (_0024CX(_1))
		{
			int num = _1._0024BoC();
			_1._0024coC(num);
		}
		int value = 0;
		if (m_removeCD4TargetSwapSkillInfo.TryGetValue(_1._0024AoC(), out value))
		{
			_1._0024CoC(value);
		}
	}

	private bool _0024CX(ISkill _1)
	{
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024DoC());
		if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.IsInheritCoolDown > 0)
		{
			return true;
		}
		foreach (int item in _1._0024eoC())
		{
			configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.IsInheritCoolDown > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024xLC()
	{
		bool flag = ((BattleActorChar)m_owner)._0024FcC(FightLogicFlag.FightLogicFlag_BanReduceCD4ActiveSkillOrdinarily);
		foreach (ActorSkillBase item in _0024JCC())
		{
			item._0024CoC(1, _1: false, flag);
		}
		if (m_tempSkill != null)
		{
			m_tempSkill._0024CoC(1, _1: false, flag);
		}
	}

	protected ActorSkillBase _0024dX(int _1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024AoC() == _1)
			{
				return skill;
			}
		}
		return null;
	}

	protected ActorSkillBase _0024DX(int _1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024AoC() == _1)
			{
				return skill;
			}
			if (skill._0024EoC())
			{
				int num = skill._0024foC();
				if (ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(num).AngerSkillIds.Contains(_1))
				{
					return skill;
				}
			}
			if (skill._0024doC())
			{
				if (skill._0024DoC() == _1)
				{
					return skill;
				}
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skill._0024DoC());
				if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SwapSkill == _1)
				{
					return skill;
				}
				if (skill._0024eoC().Contains(_1))
				{
					return skill;
				}
			}
		}
		return null;
	}

	private void _0024eX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			int num = skill._0024foC();
			if (skill._0024EoC() && _0024BL._0024CY(num) != skill._0024YGA())
			{
				_0024cL._0024SY(skill);
			}
		}
		foreach (ActorPassiveSkill item in _0024dL)
		{
			int num2 = item._0024foC();
			if (item._0024EoC() && _0024BL._0024CY(num2) != item._0024XcA())
			{
				_0024cL._0024SY(item);
			}
		}
	}

	public void _0024EX(int _1, int _1)
	{
		LogicEventSwapSkill logicEventSwapSkill = new LogicEventSwapSkill(_1, _1);
		m_compEventPipe._0024wbC(logicEventSwapSkill);
	}

	public void _0024fX(SkillTypeEnum _1, int _1, int _1)
	{
		BattleEventActorSwapSkill battleEventActorSwapSkill = new BattleEventActorSwapSkill(m_compBasicCtx._0024EbC(), _1, _1, _1);
		m_env._0024pAd(battleEventActorSwapSkill);
	}

	public void _0024XLC(TurnBackTimeSkillInfoOld _1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			UTuple<int, int, int> item = new UTuple<int, int, int>(_0024YCC(skill._0024AoC()), skill._0024AoC(), skill._0024BoC());
			_1.m_skillsOld.Add(item);
		}
		_0024cL._0024xY(_1);
		_0024BL._0024gY(_1);
	}

	public void _0024yLC(TurnBackTimeSkillInfoOld _1)
	{
		foreach (int skillIdUsed in _1.m_skillsUsed)
		{
			UTuple<int, int, int> uTuple = _1.m_skillsOld.Find((UTuple<int, int, int> uTuple2) => uTuple2.Item2 == skillIdUsed);
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(skillIdUsed, m_owner._0024xNC());
			if (actorSkillBase._0024EoC())
			{
				foreach (int skillId in ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(actorSkillBase._0024foC()).AngerSkillIds)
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
				ActorSkillBase actorSkillBase2 = ActorSkillFactory._0024zfA(uTuple.Item2, m_owner._0024xNC());
				actorSkillBase2._0024coC(uTuple.Item3);
				_0024GX(actorSkillBase2);
				if (actorSkillBase2._0024doC())
				{
					_0024gX(actorSkillBase2, _1);
				}
				else if (actorSkillBase2._0024EoC())
				{
					_0024FX(actorSkillBase2, _1);
				}
				_0024hX(item, actorSkillBase2);
				if (actorSkillBase2._0024HoC())
				{
					((IBattleActorCharCompOwner)m_owner)._0024RNC()?._0024CMC(actorSkillBase2._0024AoC());
				}
			}
		}
	}

	private void _0024FX(ActorSkillBase _1, TurnBackTimeSkillInfoOld _1)
	{
		int num = _1._0024foC();
		if (!_1.m_angerSlotId2AngerOld.TryGetValue(num, out var value))
		{
			_0024BL._0024dY(num, 0);
		}
		else
		{
			_0024BL._0024dY(num, value);
		}
	}

	private void _0024gX(ActorSkillBase _1, TurnBackTimeSkillInfoOld _1)
	{
		ConfigDataSkillSwapInfo swapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024DoC());
		UTuple<int, int> uTuple = UTuple<int, int>.NULL;
		if (swapInfo != null)
		{
			uTuple = _1.m_skillsSwapOld.Find((UTuple<int, int> uTuple2) => uTuple2.Item1 == swapInfo.SwapSkill);
		}
		if (uTuple == UTuple<int, int>.NULL)
		{
			foreach (int item in _1._0024eoC())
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
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(swapInfo.SwapSkill, m_owner._0024xNC());
			actorSkillBase._0024coC(uTuple.Item2);
			_0024cL._0024OY(actorSkillBase);
		}
	}

	private void _0024GX(ActorSkillBase _1)
	{
		if (_1._0024doC())
		{
			_0024cL._0024PY(_1._0024AoC());
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024DoC());
			if (configDataSkillSwapInfo == null)
			{
				foreach (int item in _1._0024eoC())
				{
					configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
					if (configDataSkillSwapInfo != null)
					{
						_0024cL._0024PY(configDataSkillSwapInfo.SwapSkill);
					}
				}
				return;
			}
			_0024cL._0024PY(configDataSkillSwapInfo.SwapSkill);
		}
		else
		{
			if (!_1._0024EoC())
			{
				return;
			}
			_0024cL._0024PY(_1._0024AoC());
			foreach (int angerSkillId in ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(_1._0024foC()).AngerSkillIds)
			{
				_0024cL._0024PY(angerSkillId);
			}
		}
	}

	private bool _0024hX(int _1, ISkill _1)
	{
		ActorSkillBase actorSkillBase = _0024yCC(_1);
		if (actorSkillBase == null)
		{
			return false;
		}
		_0024cL._0024MY(actorSkillBase);
		_0024cL._0024nY(_1);
		if (_1._0024ZNC())
		{
			_0024HX(_1, _1 as ActorSkillBase);
		}
		_0024fX(actorSkillBase._0024zNC(), actorSkillBase._0024AoC(), _1._0024AoC());
		return true;
	}

	public void _0024YLC()
	{
		foreach (ActorBufSkillBatchChange item in ((BattleActorBase)m_owner)._0024wBC(BufFuncType.BufFuncType_SkillBatchChange).Cast<ActorBufSkillBatchChange>())
		{
			item._0024WFC();
		}
	}

	public bool _0024zLC(int _1)
	{
		ConfigDataSkillBatchChangeInfo configDataSkillBatchChangeInfo = ConfigDataLoader.Instance.GetConfigDataSkillBatchChangeInfo(_1);
		if (configDataSkillBatchChangeInfo == null)
		{
			DebugUtility._0024Pdb("GetConfigDataSkillBatchChangeInfo error , id ={0}", _1);
			return false;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		list.AddRange(m_skills);
		foreach (ActorSkillBase item in list)
		{
			if (!item._0024ZNC() || item._0024HoC())
			{
				continue;
			}
			ActorSkillBase actorSkillBase = null;
			foreach (RelationForSkillBatchChange changeSkillIdAToB in configDataSkillBatchChangeInfo.ChangeSkillIdAToBs)
			{
				if (item._0024AoC() == changeSkillIdAToB.SkillIdFrom)
				{
					actorSkillBase = ActorSkillFactory._0024zfA(changeSkillIdAToB.SkillIdTo, m_owner._0024xNC());
					int num = _0024YCC(item._0024AoC());
					_0024HX(num, actorSkillBase);
					break;
				}
			}
			if (actorSkillBase != null)
			{
				_0024GX(item);
				if (item._0024EoC())
				{
					_0024BL._0024hY(item, actorSkillBase);
				}
				_0024cL._0024MY(item);
				_0024cL._0024nY(actorSkillBase);
				_0024WLC(item, actorSkillBase);
				_0024EX(item._0024AoC(), actorSkillBase._0024AoC());
				_0024fX(item._0024zNC(), item._0024AoC(), actorSkillBase._0024AoC());
			}
		}
		return true;
	}

	public void _0024edC(int _1)
	{
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase != null)
		{
			_0024cL._0024MY(actorSkillBase);
			_0024AL._0024qCC(_1);
			_0024GX(actorSkillBase);
			_0024EX(_1, 0);
			_0024fX(actorSkillBase._0024zNC(), _1, 0);
		}
	}

	public void _0024EdC(int _1)
	{
		_0024AL._0024pCC(_1);
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase != null)
		{
			_0024cL._0024nY(actorSkillBase);
			_0024EX(0, _1);
			_0024fX(actorSkillBase._0024zNC(), 0, _1);
		}
	}

	public void _0024fdC(int _1)
	{
		ActorPassiveSkill actorPassiveSkill = _0024ZdC(_1);
		if (actorPassiveSkill != null)
		{
			_0024cL._0024MY(actorPassiveSkill);
			_0024AL._0024TCC(_1);
			_0024EX(actorPassiveSkill._0024AoC(), 0);
			_0024fX(actorPassiveSkill._0024zNC(), actorPassiveSkill._0024AoC(), 0);
		}
	}

	public void _0024FdC(int _1)
	{
		_0024AL._0024SCC(_1);
		ActorPassiveSkill actorPassiveSkill = _0024ZdC(_1);
		if (actorPassiveSkill != null)
		{
			_0024cL._0024nY(actorPassiveSkill);
			_0024EX(0, _1);
			_0024fX(actorPassiveSkill._0024zNC(), 0, _1);
		}
	}

	public virtual ActorSkillBase _0024gdC(int _1)
	{
		return null;
	}

	public virtual void _0024GdC(int _1)
	{
	}

	public void _0024hdC(int _1, int _1)
	{
		if (_1 >= 0 && _1 < m_skills.Count)
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC());
			_0024HX(_1, actorSkillBase);
		}
	}

	public void _0024HdC(int _1, int _1)
	{
		if (_1 >= 0 && _1 < _0024dL.Count)
		{
			ActorPassiveSkill value = ActorSkillFactory._0024ZfA(_1, m_owner._0024xNC());
			_0024dL.set_Item(_1, value);
		}
	}

	public ActorSkillBase _0024idC(int _1)
	{
		ActorSkillBase actorSkillBase = _0024XCC(_1);
		if (actorSkillBase != null)
		{
			return actorSkillBase;
		}
		return m_previewSkills.Find((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024AoC() == _1);
	}

	public void _0024IdC(List<int> _1, List<int> _1)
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
			ActorSkillBase actorSkillBase = _0024DX(item2);
			if (actorSkillBase != null && actorSkillBase._0024AoC() != _0024NCC())
			{
				int num2 = actorSkillBase._0024AoC();
				_0024cL._0024MY(actorSkillBase);
				_0024AL._0024fkC(num2);
				_0024GX(actorSkillBase);
				_0024EX(num2, 0);
				_0024fX(actorSkillBase._0024zNC(), num2, 0);
				m_env._0024hzC(battleActorBase, SkillTypeEnum.PositiveSkill, num2, _1: false);
			}
		}
		foreach (int item3 in list2)
		{
			_0024AL._0024FkC(item3);
			ActorSkillBase actorSkillBase2 = _0024XCC(item3);
			if (actorSkillBase2 != null && actorSkillBase2._0024AoC() != _0024NCC())
			{
				_0024cL._0024nY(actorSkillBase2);
				_0024EX(0, item3);
				_0024fX(actorSkillBase2._0024zNC(), 0, item3);
				m_env._0024hzC(battleActorBase, SkillTypeEnum.PositiveSkill, item3, _1: true);
			}
		}
	}

	public void _0024jdC(List<int> _1, List<int> _1)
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
			ActorPassiveSkill actorPassiveSkill = _0024ZdC(item2);
			if (actorPassiveSkill != null)
			{
				_0024cL._0024MY(actorPassiveSkill);
				_0024AL._0024gkC(item2);
				_0024EX(item2, 0);
				_0024fX(actorPassiveSkill._0024zNC(), item2, 0);
				m_env._0024hzC(battleActorBase, SkillTypeEnum.PassiveSkill, item2, _1: false);
			}
		}
		foreach (int item3 in list2)
		{
			_0024AL._0024GkC(item3);
			ActorPassiveSkill actorPassiveSkill2 = _0024ZdC(item3);
			if (actorPassiveSkill2 != null)
			{
				_0024cL._0024nY(actorPassiveSkill2);
				_0024EX(0, item3);
				_0024fX(actorPassiveSkill2._0024zNC(), 0, item3);
				m_env._0024hzC(battleActorBase, SkillTypeEnum.PassiveSkill, item3, _1: true);
			}
		}
	}

	public void _0024JdC(int _1, int _1, bool _1, bool _1, bool _1 = true)
	{
		ISkill skill = null;
		ISkill skill2 = null;
		bool flag = false;
		if (_1)
		{
			if (m_tempPassiveSkill != null)
			{
				skill = m_tempPassiveSkill;
				flag = m_tempPassiveSkill._0024AoC() == _1;
			}
			if (!flag)
			{
				m_tempPassiveSkill = ActorSkillFactory._0024ZfA(_1, m_owner._0024xNC());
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
				flag = m_tempSkill._0024AoC() == _1;
			}
			if (!flag)
			{
				m_tempSkill = ActorSkillFactory._0024zfA(_1, m_owner._0024xNC());
			}
			if (m_tempSkill != null)
			{
				m_tempSkill._0024XdA(_1);
				skill2 = m_tempSkill;
				m_isRemoveSkillIfNoUseCount = _1;
			}
		}
		if (_1 || !flag)
		{
			if (skill != null)
			{
				_0024cL._0024MY(skill);
			}
			if (skill2 != null)
			{
				_0024cL._0024nY(skill2);
			}
		}
	}

	public bool _0024kdC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1)
	{
		bool _2;
		return _0024KdC(out _1, out _1, out _1, out _2);
	}

	public bool _0024KdC(out ActorSkillBase _1, out int _1, out ActorPassiveSkill _1, out bool _1)
	{
		_1 = m_tempSkill;
		_1 = m_tempPassiveSkill;
		_1 = m_isRemoveSkillIfNoUseCount;
		if (_1 == null)
		{
			_1 = 0;
			return false;
		}
		_1 = _1._0024YdA();
		return true;
	}

	public void _0024ldC(bool _1)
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
			_0024cL._0024MY(skill);
		}
	}

	public virtual void _0024LdC()
	{
		m_isInForceWeakAction = true;
		m_useableSkills.Clear();
	}

	public void _0024mdC()
	{
		m_isInForceWeakAction = false;
		m_useableSkills.Clear();
	}

	public bool _0024MdC()
	{
		return m_isInForceWeakAction;
	}

	public void _0024ndC()
	{
		_0024odC();
	}

	public void _0024NdC()
	{
		_0024odC();
	}

	public void _0024odC()
	{
		if (!m_isInForceWeakAction && m_compAction._0024DCC(_1: false) && !m_compAction._0024DCC())
		{
			_0024LdC();
		}
	}

	public void _0024OdC(int _1, int _1)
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

	protected void _0024HX(int _1, ActorSkillBase _1)
	{
		ActorSkillBase oldSkill = m_skills.get_Item(_1);
		m_skills.set_Item(_1, _1);
		_0024xx(_1);
		oldSkill._0024cDA(_1);
		_1 = m_previewSkills.FindIndex((ActorSkillBase actorSkillBase) => actorSkillBase._0024AoC() == oldSkill._0024AoC());
		if (_1 >= 0)
		{
			m_previewSkills.set_Item(_1, oldSkill);
		}
		else
		{
			m_previewSkills.Add(oldSkill);
		}
	}

	protected ActorSkillBase _0024iX(int _1)
	{
		BattleTeamBase battleTeamBase = m_compBasicCtx._0024KbC();
		if (battleTeamBase == null)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = battleTeamBase._0024YiA(_1);
		if (actorSkillBase == null)
		{
			return null;
		}
		actorSkillBase._0024ToC((BattleActorBase)m_owner);
		return actorSkillBase;
	}
}
