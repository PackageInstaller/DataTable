using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSkill(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompSkill, IBattleActorComp, ICommonActorComp, IBattleActorSkill, ILogicEventListener
{
	private ICommonActorCompSkill _0024bL;

	private ICommonActorCompPassiveSkill _0024BL;

	protected IBattleActorCompBufContainer m_compBufContainer;

	protected IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompAction m_compAction;

	private SkillAnger _0024cL;

	private SkillSwapper _0024CL;

	private SkillHomologyManager _0024dL;

	protected List<ActorSkillBase> m_skills = new List<ActorSkillBase>();

	protected List<ActorSkillBase> m_initSkills = new List<ActorSkillBase>();

	private readonly List<ActorPassiveSkill> _0024DL = new List<ActorPassiveSkill>();

	private readonly List<ActorPassiveSkill> _0024eL = new List<ActorPassiveSkill>();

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

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024bL = m_owner._0024VHd();
		_0024BL = m_owner._0024YFC();
		m_compBufContainer = m_owner._0024stC();
		m_compEventPipe = m_owner._0024ptC();
		m_compAction = ((IBattleActorCharCompOwner)m_owner)._0024ntC();
		m_owner._0024ptC()._0024MGC(this);
		BattleActorChar p = m_owner as BattleActorChar;
		_0024cL = new SkillAnger(p);
		_0024CL = new SkillSwapper(p, m_owner._0024StC());
		_0024dL = new SkillHomologyManager(p, m_owner._0024StC());
		return true;
	}

	protected virtual bool _0024PrC()
	{
		foreach (int item in _0024bL._0024giC())
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(item, m_owner._0024StC());
			if (actorSkillBase != null)
			{
				_0024yx(actorSkillBase);
			}
			if (_0024AX(item))
			{
				_0024bX(item);
			}
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_owner._0024VHd()._0024ypC((int p1) =>
		{
			if (!m_skills.Exists((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024wtC() == p1))
			{
				ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(p1, m_owner._0024StC());
				if (actorSkillBase != null)
				{
					_0024yx(actorSkillBase);
				}
			}
			if (_0024AX(p1))
			{
				_0024BX(p1);
				_0024bX(p1);
			}
		});
		m_owner._0024VHd()._0024YpC((int p1) =>
		{
			ActorSkillBase actorSkillBase = _0024fX(p1);
			if (actorSkillBase != null)
			{
				_0024Yx(actorSkillBase);
			}
			if (_0024AX(p1))
			{
				_0024BX(p1);
			}
		});
		if (!_0024PrC())
		{
			return false;
		}
		m_owner._0024VHd()._0024zpC((int p1) =>
		{
			if (!_0024DL.Exists((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024wtC() == p1))
			{
				ActorPassiveSkill p2 = ActorSkillFactory._0024dFA(p1, m_owner._0024StC());
				_0024dX(p2);
			}
		});
		m_owner._0024VHd()._0024ZpC((int p1) =>
		{
			ActorPassiveSkill actorPassiveSkill = _0024DL.Find((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024wtC() == p1);
			if (actorPassiveSkill != null)
			{
				_0024DX(actorPassiveSkill);
			}
		});
		if (!_0024Wx())
		{
			return false;
		}
		return true;
	}

	private bool _0024Wx()
	{
		foreach (int item in _0024bL._0024JiC())
		{
			if (!_0024xx(item))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024xx(int p1)
	{
		ActorPassiveSkill p2 = ActorSkillFactory._0024dFA(p1, m_owner._0024StC());
		_0024dX(p2);
		return true;
	}

	public IEnumerable<ActorSkillBase> _0024biC()
	{
		return m_skills;
	}

	public IEnumerable<ActorSkillBase> _0024BiC()
	{
		return m_initSkills;
	}

	public int _0024CiC(int p1)
	{
		List<ActorSkillBase> skills = m_skills;
		Dictionary<int, List<ActorSkillBase>> dictionary = new Dictionary<int, List<ActorSkillBase>>();
		int num = 0;
		foreach (ActorSkillBase item in skills)
		{
			if (ConfigDataLoader.Instance.IsHomologySkillChildId(item._0024wtC()))
			{
				int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(item._0024wtC());
				if (!dictionary.TryGetValue(homologySkillParentIdByChildId, out var value))
				{
					value = new List<ActorSkillBase>();
					dictionary.Add(homologySkillParentIdByChildId, value);
				}
				value.Add(item);
				continue;
			}
			switch (p1)
			{
			case 1:
				if (!item._0024eCA())
				{
					continue;
				}
				break;
			case 2:
				if (item._0024eCA())
				{
					continue;
				}
				break;
			}
			num++;
		}
		foreach (KeyValuePair<int, List<ActorSkillBase>> item2 in dictionary)
		{
			if (p1 == 0)
			{
				num++;
				continue;
			}
			bool flag = false;
			switch (p1)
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
				switch (p1)
				{
				case 1:
					if (!item3._0024eCA())
					{
						break;
					}
					flag = true;
					goto end_IL_010e;
				case 2:
					if (!item3._0024eCA())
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

	public int _0024ciC()
	{
		return _0024CiC(1);
	}

	public int _0024diC()
	{
		return _0024CiC(2);
	}

	public int _0024DiC()
	{
		int num = 0;
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024aTC())
			{
				num++;
			}
		}
		foreach (ActorPassiveSkill item in _0024DL)
		{
			if (item._0024aTC())
			{
				num++;
			}
		}
		return num;
	}

	public int _0024eiC()
	{
		int num = 0;
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024aTC() && skill._0024KhA() > skill._0024khA())
			{
				num++;
			}
		}
		foreach (ActorPassiveSkill item in _0024DL)
		{
			if (item._0024aTC() && item._0024KhA() > item._0024aCA())
			{
				num++;
			}
		}
		return num;
	}

	public virtual ActorSkillBase _0024piC(int p1)
	{
		try
		{
			ActorSkillBase actorSkillBase = _0024fX(p1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
			actorSkillBase = _0024SIC(p1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
			if (m_tempSkill != null && m_tempSkill._0024wtC() == p1)
			{
				return m_tempSkill;
			}
			actorSkillBase = _0024kX(p1);
			if (actorSkillBase != null)
			{
				return actorSkillBase;
			}
		}
		catch
		{
			DebugUtility._0024WDb($"Unvalid SkillID {p1} in actor {m_owner._0024PtC()._0024wgC()}");
			return null;
		}
		return null;
	}

	public ActorSkillBase _0024PiC(int p1)
	{
		if (p1 < m_skills.Count)
		{
			return m_skills.get_Item(p1);
		}
		DebugUtility._0024WDb($"Unvalid Skill index {p1} in actor {m_owner._0024PtC()._0024wgC()}");
		return null;
	}

	public virtual ActorSkillBase _0024RiC(int p1)
	{
		if (!m_id2InnerSkill.ContainsKey(p1))
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(p1, m_owner._0024StC());
			m_id2InnerSkill.Add(actorSkillBase._0024wtC(), actorSkillBase);
		}
		return m_id2InnerSkill.get_Item(p1);
	}

	public virtual bool _0024siC(int p1, out int p2, List<int> p3 = null)
	{
		p2 = 0;
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase == null)
		{
			p2 = 1025;
			return false;
		}
		if (!actorSkillBase._0024bTC(out p2, p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024SiC(int p1, Grid2D p2, Grid2D p3, out int p4, bool p5 = false, bool p6 = false)
	{
		p4 = 0;
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase == null)
		{
			p4 = 1025;
			return false;
		}
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		return actorSkillBase._0024BCA(m_env._0024vFd(p2), m_env._0024vFd(p3), out p4, p6);
	}

	public bool _0024TiC(int p1, Grid2D p2, Grid2D p3, out int p4, Action<bool> p5 = null, bool p6 = false, List<int> p7 = null)
	{
		p4 = 0;
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase == null)
		{
			p4 = 1025;
			return false;
		}
		bool result = _0024Xx(actorSkillBase, p2, p3, out p4, p5, p6, p7);
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			result = true;
		}
		return result;
	}

	public int _0024uiC(int p1)
	{
		return _0024cL._0024fY(p1);
	}

	public void _0024UiC(int p1, int p2, bool p3 = false, bool p4 = false)
	{
		_0024cL._0024DY(p1, p2, p3, p4: false, p4);
	}

	public void _0024viC(int p1, int p2, bool p3 = false)
	{
		_0024cL._0024eY(p1, p2, p3);
	}

	protected bool _0024Xx(ActorSkillBase p1, Grid2D p2, Grid2D p3, out int p4, Action<bool> p5 = null, bool p6 = false, List<int> p7 = null)
	{
		return p1._0024JTC(m_env._0024vFd(p2), m_env._0024vFd(p3), out p4, p5, p6, p7);
	}

	public bool _0024RIC()
	{
		return m_skills.Exists((ActorSkillBase p1) => p1._0024eCA());
	}

	public IEnumerable<ActorSkillBase> _0024sIC()
	{
		return m_extraSkills;
	}

	public ActorSkillBase _0024SIC(int p1)
	{
		foreach (ActorSkillBase extraSkill in m_extraSkills)
		{
			if (extraSkill._0024wtC() == p1)
			{
				return extraSkill;
			}
		}
		return null;
	}

	public void _0024tIC(int p1)
	{
		ActorSkillBase actorSkillBase = _0024SIC(p1);
		if (actorSkillBase == null)
		{
			actorSkillBase = ActorSkillFactory._0024CFA(p1, m_owner._0024StC());
			actorSkillBase._0024gCA();
			m_extraSkills.Add(actorSkillBase);
		}
	}

	public bool _0024TIC(ISkill p1)
	{
		return m_extraSkills.Remove(p1 as ActorSkillBase);
	}

	public virtual bool _0024qrC()
	{
		return false;
	}

	public virtual bool _0024QrC()
	{
		return false;
	}

	protected void _0024yx(ActorSkillBase p1)
	{
		m_skills.Add(p1);
		_0024zx(p1);
	}

	protected void _0024Yx(ActorSkillBase p1)
	{
		m_skills.Remove(p1);
	}

	protected void _0024zx(ActorSkillBase p1)
	{
		if (p1._0024aTC())
		{
			m_hasAngerSkill = true;
		}
		if (p1._0024YtC())
		{
			m_hasSwapSkill = true;
		}
	}

	public int _0024qiC(int p1)
	{
		return m_skills.FindIndex((ActorSkillBase actorSkillBase) => actorSkillBase._0024wtC() == p1);
	}

	public ActorPassiveSkill _0024QiC(int p1)
	{
		if (p1 >= 0 && p1 < _0024DL.Count)
		{
			return _0024DL.get_Item(p1);
		}
		DebugUtility._0024WDb($"Unvalid m_passiveSkills index {p1} in actor {m_owner._0024PtC()._0024wgC()}");
		return null;
	}

	public int _0024riC(int p1)
	{
		return _0024DL.FindIndex((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024wtC() == p1);
	}

	public IEnumerable<ActorSkillBase> _0024rrC()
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
		if (m_tempSkill != null && m_tempSkill._0024bDA() != 0)
		{
			yield return m_tempSkill;
		}
	}

	private void _0024Zx(int p1)
	{
		if (!m_skills.Exists((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024wtC() == p1))
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(p1, m_owner._0024StC());
			if (actorSkillBase != null)
			{
				_0024yx(actorSkillBase);
			}
		}
		if (_0024AX(p1))
		{
			_0024BX(p1);
			_0024bX(p1);
		}
	}

	private void _0024aX(int p1)
	{
		ActorSkillBase actorSkillBase = _0024fX(p1);
		if (actorSkillBase != null)
		{
			_0024Yx(actorSkillBase);
		}
		if (_0024AX(p1))
		{
			_0024BX(p1);
		}
	}

	private bool _0024AX(int p1)
	{
		return ConfigDataLoader.Instance.IsHomologySkillParentId(p1);
	}

	private void _0024bX(int p1)
	{
		List<ActorSkillBase> list = _0024dL._0024lY(p1);
		if (list == null)
		{
			return;
		}
		foreach (ActorSkillBase item in list)
		{
			_0024yx(item);
		}
	}

	private void _0024BX(int p1)
	{
		List<int> homologySkillChildIdsByParentId = ConfigDataLoader.Instance.GetHomologySkillChildIdsByParentId(p1);
		if (homologySkillChildIdsByParentId == null || homologySkillChildIdsByParentId.Count <= 0)
		{
			return;
		}
		foreach (int item in homologySkillChildIdsByParentId)
		{
			ActorSkillBase actorSkillBase = _0024fX(item);
			if (actorSkillBase != null)
			{
				_0024Yx(actorSkillBase);
			}
		}
	}

	public IEnumerable<ActorPassiveSkill> _0024PIC(bool p1 = true)
	{
		foreach (ActorPassiveSkill item in _0024DL)
		{
			yield return item;
		}
		if (p1 && m_tempPassiveSkill != null)
		{
			yield return m_tempPassiveSkill;
		}
	}

	public IEnumerable<ActorPassiveSkill> _0024qIC()
	{
		foreach (ActorPassiveSkill item in _0024eL)
		{
			yield return item;
		}
	}

	public void _0024QIC(IEnumerable<ActorSkillBase> p1, IEnumerable<ActorPassiveSkill> p2)
	{
		m_initSkills.Clear();
		_0024eL.Clear();
		m_initSkills.AddRange(p1);
		_0024eL.AddRange(p2);
	}

	public ActorPassiveSkill _0024rIC(int p1)
	{
		if (m_tempPassiveSkill != null && m_tempPassiveSkill._0024wtC() == p1)
		{
			return m_tempPassiveSkill;
		}
		return _0024DL.Find((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024wtC() == p1);
	}

	private void _0024cX(int p1)
	{
		if (!_0024DL.Exists((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024wtC() == p1))
		{
			ActorPassiveSkill p2 = ActorSkillFactory._0024dFA(p1, m_owner._0024StC());
			_0024dX(p2);
		}
	}

	private void _0024CX(int p1)
	{
		ActorPassiveSkill actorPassiveSkill = _0024DL.Find((ActorPassiveSkill actorPassiveSkill2) => actorPassiveSkill2._0024wtC() == p1);
		if (actorPassiveSkill != null)
		{
			_0024DX(actorPassiveSkill);
		}
	}

	private void _0024dX(ActorPassiveSkill p1)
	{
		_0024DL.Add(p1);
	}

	private void _0024DX(ActorPassiveSkill p1)
	{
		_0024DL.Remove(p1);
	}

	public LogicEventCategory _0024UPC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024vPC(LogicEvent p1)
	{
		if (p1.m_eventId == LogicEventIDDefine.LogicEventIDDefine_OnEnterBattle)
		{
			_0024eX();
			_0024QIC(m_skills, _0024DL);
		}
		foreach (ActorSkillBase skill in m_skills)
		{
			_0024dL._0024MY(skill, p1);
		}
		foreach (ActorSkillBase skill2 in m_skills)
		{
			_0024cL._0024CY(skill2, p1);
		}
		foreach (ActorPassiveSkill item in _0024DL)
		{
			_0024cL._0024CY(item, p1);
		}
		foreach (ActorSkillBase skill3 in m_skills)
		{
			_0024CL._0024WY(skill3, p1);
		}
		foreach (ActorPassiveSkill item2 in _0024DL)
		{
			_0024CL._0024WY(item2, p1);
		}
		if (p1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_PostCastSkill)
		{
			return;
		}
		LogicEventPostCastSkill logicEventPostCastSkill = p1 as LogicEventPostCastSkill;
		if (m_tempSkill != null && logicEventPostCastSkill.SkillId == m_tempSkill._0024wtC())
		{
			m_tempSkill._0024BDA();
			if (m_isRemoveSkillIfNoUseCount && m_tempSkill._0024bDA() <= 0)
			{
				_0024CIC(m_tempSkill._0024VtC());
			}
		}
	}

	private void _0024eX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024aTC())
			{
				m_hasAngerSkill = true;
			}
			if (skill._0024YtC())
			{
				m_hasSwapSkill = true;
			}
		}
		foreach (ActorPassiveSkill item in _0024DL)
		{
			if (item._0024aTC())
			{
				m_hasAngerSkill = true;
			}
			if (item._0024YtC())
			{
				m_hasSwapSkill = true;
			}
		}
	}

	public void _0024uIC()
	{
		if ((!m_hasAngerSkill && !m_hasSwapSkill) || (!_0024cL._0024kY() && !_0024CL._0024TY()))
		{
			return;
		}
		_0024cL._0024gY();
		if (m_hasAngerSkill && _0024cL._0024kY())
		{
			_0024gX();
		}
		_0024cL._0024KY();
		if (!_0024CL._0024yY())
		{
			return;
		}
		foreach (KeyValuePair<ISkill, ISkill> item in _0024CL._0024zY())
		{
			ISkill key = item.Key;
			ISkill value = item.Value;
			DebugUtility._0024VDb("SkillWap srcId={0} swapTo={1}", key._0024wtC(), value._0024wtC());
			if (key._0024vtC())
			{
				int p = _0024qiC(key._0024wtC());
				_0024JX(p, value as ActorSkillBase);
				_0024dL._0024nY(value, (int num) =>
				{
					foreach (ActorSkillBase skill in m_skills)
					{
						if (skill._0024wtC() == num)
						{
							return skill;
						}
					}
					return (ActorSkillBase)null;
				}, key);
			}
			if (key._0024VtC())
			{
				_0024DL.set_Item(_0024riC(key._0024wtC()), value as ActorPassiveSkill);
				_0024BL._0024HPC(key._0024wtC(), value._0024wtC());
			}
			_0024RrC(key, value);
			_0024GX(key._0024wtC(), value._0024wtC());
			_0024hX(key._0024UtC(), key._0024wtC(), value._0024wtC());
		}
		m_removeCD4TargetSwapSkillInfo.Clear();
		m_env._0024Ngd();
	}

	public void _0024EiC(ISkill p1, int p2 = 0)
	{
		if (p2 != 0)
		{
			_0024CL._0024VY(p1, p2, p3: true);
		}
		else
		{
			_0024CL._0024vY(p1);
		}
	}

	public virtual int _0024fiC()
	{
		return 0;
	}

	protected virtual void _0024RrC(ISkill p1, ISkill p2)
	{
		if (_0024EX(p1))
		{
			int p3 = p1._0024xtC();
			p2._0024XtC(p3);
		}
		int value = 0;
		if (m_removeCD4TargetSwapSkillInfo.TryGetValue(p2._0024wtC(), out value))
		{
			p2._0024ytC(value);
		}
	}

	private bool _0024EX(ISkill p1)
	{
		ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1._0024ztC());
		if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.IsInheritCoolDown > 0)
		{
			return true;
		}
		foreach (int item in p1._0024ZtC())
		{
			configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.IsInheritCoolDown > 0)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024srC()
	{
		bool p = ((BattleActorChar)m_owner)._0024xhC(FightLogicFlag.FightLogicFlag_BanReduceCD4ActiveSkillOrdinarily);
		foreach (ActorSkillBase item in _0024biC())
		{
			item._0024ytC(1, p2: false, p);
		}
		if (m_tempSkill != null)
		{
			m_tempSkill._0024ytC(1, p2: false, p);
		}
	}

	protected ActorSkillBase _0024fX(int p1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024wtC() == p1)
			{
				return skill;
			}
		}
		return null;
	}

	protected ActorSkillBase _0024FX(int p1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			if (skill._0024wtC() == p1)
			{
				return skill;
			}
			if (skill._0024aTC())
			{
				int p2 = skill._0024ATC();
				if (ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p2).AngerSkillIds.Contains(p1))
				{
					return skill;
				}
			}
			if (skill._0024YtC())
			{
				if (skill._0024ztC() == p1)
				{
					return skill;
				}
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skill._0024ztC());
				if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SwapSkill == p1)
				{
					return skill;
				}
				if (skill._0024ZtC().Contains(p1))
				{
					return skill;
				}
			}
		}
		return null;
	}

	private void _0024gX()
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			int p = skill._0024ATC();
			if (skill._0024aTC() && _0024cL._0024fY(p) != skill._0024khA())
			{
				_0024CL._0024vY(skill);
			}
		}
		foreach (ActorPassiveSkill item in _0024DL)
		{
			int p2 = item._0024ATC();
			if (item._0024aTC() && _0024cL._0024fY(p2) != item._0024aCA())
			{
				_0024CL._0024vY(item);
			}
		}
	}

	public void _0024GX(int p1, int p2)
	{
		LogicEventSwapSkill p3 = new LogicEventSwapSkill(p1, p2);
		m_compEventPipe._0024NGC(p3);
	}

	public void _0024hX(SkillTypeEnum p1, int p2, int p3)
	{
		BattleEventActorSwapSkill p4 = new BattleEventActorSwapSkill(m_compBasicCtx._0024wgC(), p1, p2, p3);
		m_env._0024tgd(p4);
	}

	public void _0024SrC(TurnBackTimeSkillInfoOld p1)
	{
		foreach (ActorSkillBase skill in m_skills)
		{
			UTuple<int, int, int> item = new UTuple<int, int, int>(_0024qiC(skill._0024wtC()), skill._0024wtC(), skill._0024xtC());
			p1.m_skillsOld.Add(item);
		}
		_0024CL._0024ZY(p1);
		_0024cL._0024IY(p1);
	}

	public void _0024trC(TurnBackTimeSkillInfoOld p1)
	{
		foreach (int skillIdUsed in p1.m_skillsUsed)
		{
			UTuple<int, int, int> uTuple = p1.m_skillsOld.Find((UTuple<int, int, int> uTuple2) => uTuple2.Item2 == skillIdUsed);
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(skillIdUsed, m_owner._0024StC());
			if (actorSkillBase._0024aTC())
			{
				foreach (int skillId in ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(actorSkillBase._0024ATC()).AngerSkillIds)
				{
					uTuple = p1.m_skillsOld.Find((UTuple<int, int, int> uTuple2) => uTuple2.Item2 == skillId);
					if (uTuple != UTuple<int, int, int>.NULL)
					{
						break;
					}
				}
			}
			if (uTuple != UTuple<int, int, int>.NULL)
			{
				int item = uTuple.Item1;
				ActorSkillBase actorSkillBase2 = ActorSkillFactory._0024CFA(uTuple.Item2, m_owner._0024StC());
				actorSkillBase2._0024XtC(uTuple.Item3);
				_0024IX(actorSkillBase2);
				if (actorSkillBase2._0024YtC())
				{
					_0024iX(actorSkillBase2, p1);
				}
				else if (actorSkillBase2._0024aTC())
				{
					_0024HX(actorSkillBase2, p1);
				}
				_0024jX(item, actorSkillBase2);
				if (actorSkillBase2._0024dTC())
				{
					((IBattleActorCharCompOwner)m_owner)._0024ntC()?._0024XRC(actorSkillBase2._0024wtC());
				}
			}
		}
	}

	private void _0024HX(ActorSkillBase p1, TurnBackTimeSkillInfoOld p2)
	{
		int num = p1._0024ATC();
		if (!p2.m_angerSlotId2AngerOld.TryGetValue(num, out var value))
		{
			_0024cL._0024FY(num, 0);
		}
		else
		{
			_0024cL._0024FY(num, value);
		}
	}

	private void _0024iX(ActorSkillBase p1, TurnBackTimeSkillInfoOld p2)
	{
		ConfigDataSkillSwapInfo swapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1._0024ztC());
		UTuple<int, int> uTuple = UTuple<int, int>.NULL;
		if (swapInfo != null)
		{
			uTuple = p2.m_skillsSwapOld.Find((UTuple<int, int> uTuple2) => uTuple2.Item1 == swapInfo.SwapSkill);
		}
		if (uTuple == UTuple<int, int>.NULL)
		{
			foreach (int item in p1._0024ZtC())
			{
				swapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
				if (swapInfo != null)
				{
					uTuple = p2.m_skillsSwapOld.Find((UTuple<int, int> uTuple2) => uTuple2.Item1 == swapInfo.SwapSkill);
					if (uTuple != UTuple<int, int>.NULL)
					{
						break;
					}
				}
			}
		}
		if (swapInfo != null && uTuple != UTuple<int, int>.NULL)
		{
			ActorSkillBase actorSkillBase = ActorSkillFactory._0024CFA(swapInfo.SwapSkill, m_owner._0024StC());
			actorSkillBase._0024XtC(uTuple.Item2);
			_0024CL._0024rY(actorSkillBase);
		}
	}

	private void _0024IX(ActorSkillBase p1)
	{
		if (p1._0024YtC())
		{
			_0024CL._0024sY(p1._0024wtC());
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1._0024ztC());
			if (configDataSkillSwapInfo == null)
			{
				foreach (int item in p1._0024ZtC())
				{
					configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(item);
					if (configDataSkillSwapInfo != null)
					{
						_0024CL._0024sY(configDataSkillSwapInfo.SwapSkill);
					}
				}
				return;
			}
			_0024CL._0024sY(configDataSkillSwapInfo.SwapSkill);
		}
		else
		{
			if (!p1._0024aTC())
			{
				return;
			}
			_0024CL._0024sY(p1._0024wtC());
			foreach (int angerSkillId in ConfigDataLoader.Instance.GetConfigDataSkillAngerSlotInfo(p1._0024ATC()).AngerSkillIds)
			{
				_0024CL._0024sY(angerSkillId);
			}
		}
	}

	private bool _0024jX(int p1, ISkill p2)
	{
		ActorSkillBase actorSkillBase = _0024PiC(p1);
		if (actorSkillBase == null)
		{
			return false;
		}
		_0024CL._0024pY(actorSkillBase);
		_0024CL._0024PY(p2);
		if (p2._0024vtC())
		{
			_0024JX(p1, p2 as ActorSkillBase);
		}
		_0024hX(actorSkillBase._0024UtC(), actorSkillBase._0024wtC(), p2._0024wtC());
		return true;
	}

	public void _0024TrC()
	{
		foreach (ActorBufSkillBatchChange item in ((BattleActorBase)m_owner)._0024NhC(BufFuncType.BufFuncType_SkillBatchChange).Cast<ActorBufSkillBatchChange>())
		{
			item._0024QlC();
		}
	}

	public bool _0024urC(int p1)
	{
		ConfigDataSkillBatchChangeInfo configDataSkillBatchChangeInfo = ConfigDataLoader.Instance.GetConfigDataSkillBatchChangeInfo(p1);
		if (configDataSkillBatchChangeInfo == null)
		{
			DebugUtility._0024WDb("GetConfigDataSkillBatchChangeInfo error , id ={0}", p1);
			return false;
		}
		List<ActorSkillBase> list = new List<ActorSkillBase>();
		list.AddRange(m_skills);
		foreach (ActorSkillBase item in list)
		{
			if (!item._0024vtC() || item._0024dTC())
			{
				continue;
			}
			ActorSkillBase actorSkillBase = null;
			foreach (RelationForSkillBatchChange changeSkillIdAToB in configDataSkillBatchChangeInfo.ChangeSkillIdAToBs)
			{
				if (item._0024wtC() == changeSkillIdAToB.SkillIdFrom)
				{
					actorSkillBase = ActorSkillFactory._0024CFA(changeSkillIdAToB.SkillIdTo, m_owner._0024StC());
					int p2 = _0024qiC(item._0024wtC());
					_0024JX(p2, actorSkillBase);
					break;
				}
			}
			if (actorSkillBase != null)
			{
				_0024IX(item);
				if (item._0024aTC())
				{
					_0024cL._0024JY(item, actorSkillBase);
				}
				_0024CL._0024pY(item);
				_0024CL._0024PY(actorSkillBase);
				_0024RrC(item, actorSkillBase);
				_0024GX(item._0024wtC(), actorSkillBase._0024wtC());
				_0024hX(item._0024UtC(), item._0024wtC(), actorSkillBase._0024wtC());
			}
		}
		return true;
	}

	public void _0024ViC(int p1)
	{
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase != null)
		{
			_0024CL._0024pY(actorSkillBase);
			_0024bL._0024HiC(p1);
			_0024IX(actorSkillBase);
			_0024GX(p1, 0);
			_0024hX(actorSkillBase._0024UtC(), p1, 0);
		}
	}

	public void _0024wiC(int p1)
	{
		_0024bL._0024GiC(p1);
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase != null)
		{
			_0024CL._0024PY(actorSkillBase);
			_0024GX(0, p1);
			_0024hX(actorSkillBase._0024UtC(), 0, p1);
		}
	}

	public void _0024WiC(int p1)
	{
		ActorPassiveSkill actorPassiveSkill = _0024rIC(p1);
		if (actorPassiveSkill != null)
		{
			_0024CL._0024pY(actorPassiveSkill);
			_0024bL._0024liC(p1);
			_0024GX(actorPassiveSkill._0024wtC(), 0);
			_0024hX(actorPassiveSkill._0024UtC(), actorPassiveSkill._0024wtC(), 0);
		}
	}

	public void _0024xiC(int p1)
	{
		_0024bL._0024kiC(p1);
		ActorPassiveSkill actorPassiveSkill = _0024rIC(p1);
		if (actorPassiveSkill != null)
		{
			_0024CL._0024PY(actorPassiveSkill);
			_0024GX(0, p1);
			_0024hX(actorPassiveSkill._0024UtC(), 0, p1);
		}
	}

	public virtual ActorSkillBase _0024XiC(int p1)
	{
		return null;
	}

	public virtual void _0024yiC(int p1)
	{
	}

	public void _0024YiC(int p1, int p2)
	{
		if (p1 >= 0 && p1 < m_skills.Count)
		{
			ActorSkillBase p3 = ActorSkillFactory._0024CFA(p2, m_owner._0024StC());
			_0024JX(p1, p3);
		}
	}

	public void _0024ziC(int p1, int p2)
	{
		if (p1 >= 0 && p1 < _0024DL.Count)
		{
			ActorPassiveSkill value = ActorSkillFactory._0024dFA(p2, m_owner._0024StC());
			_0024DL.set_Item(p1, value);
		}
	}

	public ActorSkillBase _0024ZiC(int p1)
	{
		ActorSkillBase actorSkillBase = _0024piC(p1);
		if (actorSkillBase != null)
		{
			return actorSkillBase;
		}
		return m_previewSkills.Find((ActorSkillBase actorSkillBase2) => actorSkillBase2._0024wtC() == p1);
	}

	public void _0024aIC(List<int> p1, List<int> p2)
	{
		List<int> list = new List<int>(p1);
		List<int> list2 = new List<int>(p2);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int item = list.get_Item(num);
			if (list2.Contains(item))
			{
				list.Remove(item);
				list2.Remove(item);
			}
		}
		List<int> list3 = new List<int>();
		BattleActorBase p3 = (BattleActorBase)m_owner;
		foreach (int item2 in list)
		{
			ActorSkillBase actorSkillBase = _0024FX(item2);
			if (actorSkillBase != null && actorSkillBase._0024wtC() != _0024fiC())
			{
				int num2 = actorSkillBase._0024wtC();
				_0024CL._0024pY(actorSkillBase);
				_0024bL._0024aPC(num2);
				_0024IX(actorSkillBase);
				if (actorSkillBase._0024aTC() && !list3.Contains(actorSkillBase._0024ATC()))
				{
					list3.Add(actorSkillBase._0024ATC());
				}
				_0024GX(num2, 0);
				_0024hX(actorSkillBase._0024UtC(), num2, 0);
				m_env._0024lEd(p3, SkillTypeEnum.PositiveSkill, num2, p4: false);
			}
		}
		foreach (int item3 in list3)
		{
			if (!_0024SX(item3))
			{
				_0024cL._0024jY(item3);
			}
		}
		foreach (int item4 in list2)
		{
			_0024bL._0024APC(item4);
			ActorSkillBase actorSkillBase2 = _0024piC(item4);
			if (actorSkillBase2 != null && actorSkillBase2._0024wtC() != _0024fiC())
			{
				_0024CL._0024PY(actorSkillBase2);
				_0024GX(0, item4);
				_0024hX(actorSkillBase2._0024UtC(), 0, item4);
				m_env._0024lEd(p3, SkillTypeEnum.PositiveSkill, item4, p4: true);
			}
		}
	}

	private bool _0024SX(int p1)
	{
		if (!m_skills.Any((ActorSkillBase actorSkillBase) => actorSkillBase._0024ATC() == p1) && !_0024PIC().Any((ActorPassiveSkill actorPassiveSkill) => actorPassiveSkill._0024ATC() == p1) && !m_extraSkills.Any((ActorSkillBase actorSkillBase) => actorSkillBase._0024ATC() == p1))
		{
			if (m_tempSkill != null)
			{
				return m_tempSkill._0024ATC() == p1;
			}
			return false;
		}
		return true;
	}

	public void _0024AIC(List<int> p1, List<int> p2)
	{
		List<int> list = new List<int>(p1);
		List<int> list2 = new List<int>(p2);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			int item = list.get_Item(num);
			if (list2.Contains(item))
			{
				list.Remove(item);
				list2.Remove(item);
			}
		}
		BattleActorBase p3 = (BattleActorBase)m_owner;
		foreach (int item2 in list)
		{
			ActorPassiveSkill actorPassiveSkill = _0024rIC(item2);
			if (actorPassiveSkill != null)
			{
				_0024CL._0024pY(actorPassiveSkill);
				_0024bL._0024bPC(item2);
				_0024GX(item2, 0);
				_0024hX(actorPassiveSkill._0024UtC(), item2, 0);
				m_env._0024lEd(p3, SkillTypeEnum.PassiveSkill, item2, p4: false);
			}
		}
		foreach (int item3 in list2)
		{
			_0024bL._0024BPC(item3);
			ActorPassiveSkill actorPassiveSkill2 = _0024rIC(item3);
			if (actorPassiveSkill2 != null)
			{
				_0024CL._0024PY(actorPassiveSkill2);
				_0024GX(0, item3);
				_0024hX(actorPassiveSkill2._0024UtC(), 0, item3);
				m_env._0024lEd(p3, SkillTypeEnum.PassiveSkill, item3, p4: true);
			}
		}
	}

	public void _0024bIC(int p1, int p2, bool p3, bool p4, bool p5 = true)
	{
		ISkill skill = null;
		ISkill skill2 = null;
		bool flag = false;
		if (p3)
		{
			if (m_tempPassiveSkill != null)
			{
				skill = m_tempPassiveSkill;
				flag = m_tempPassiveSkill._0024wtC() == p1;
			}
			if (!flag)
			{
				m_tempPassiveSkill = ActorSkillFactory._0024dFA(p1, m_owner._0024StC());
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
				flag = m_tempSkill._0024wtC() == p1;
			}
			if (!flag)
			{
				m_tempSkill = ActorSkillFactory._0024CFA(p1, m_owner._0024StC());
			}
			if (m_tempSkill != null)
			{
				m_tempSkill._0024aDA(p2);
				skill2 = m_tempSkill;
				m_isRemoveSkillIfNoUseCount = p4;
			}
		}
		if (p5 || !flag)
		{
			if (skill != null)
			{
				_0024CL._0024pY(skill);
			}
			if (skill2 != null)
			{
				_0024CL._0024PY(skill2);
			}
		}
	}

	public bool _0024BIC(out ActorSkillBase p1, out int p2, out ActorPassiveSkill p3)
	{
		bool p4;
		return _0024cIC(out p1, out p2, out p3, out p4);
	}

	public bool _0024cIC(out ActorSkillBase p1, out int p2, out ActorPassiveSkill p3, out bool p4)
	{
		p1 = m_tempSkill;
		p3 = m_tempPassiveSkill;
		p4 = m_isRemoveSkillIfNoUseCount;
		if (p1 == null)
		{
			p2 = 0;
			return false;
		}
		p2 = p1._0024bDA();
		return true;
	}

	public void _0024CIC(bool p1)
	{
		ISkill skill = null;
		if (p1)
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
			_0024CL._0024pY(skill);
		}
	}

	public virtual void _0024dIC()
	{
		m_isInForceWeakAction = true;
		m_useableSkills.Clear();
	}

	public void _0024DIC()
	{
		m_isInForceWeakAction = false;
		m_useableSkills.Clear();
	}

	public bool _0024eIC()
	{
		return m_isInForceWeakAction;
	}

	public void _0024EIC()
	{
		_0024FIC();
	}

	public void _0024fIC()
	{
		_0024FIC();
	}

	public void _0024FIC()
	{
		if (!m_isInForceWeakAction && m_compAction._0024vHC(p1: false) && !m_compAction._0024vHC())
		{
			_0024dIC();
		}
	}

	public void _0024gIC(int p1, int p2)
	{
		int value = 0;
		if (m_removeCD4TargetSwapSkillInfo.TryGetValue(p1, out value))
		{
			value += p2;
		}
		else
		{
			m_removeCD4TargetSwapSkillInfo.set_Item(p1, p2);
		}
	}

	protected void _0024JX(int p1, ActorSkillBase p2)
	{
		ActorSkillBase oldSkill = m_skills.get_Item(p1);
		m_skills.set_Item(p1, p2);
		_0024zx(p2);
		oldSkill._0024EDA(p2);
		p1 = m_previewSkills.FindIndex((ActorSkillBase actorSkillBase) => actorSkillBase._0024wtC() == oldSkill._0024wtC());
		if (p1 >= 0)
		{
			m_previewSkills.set_Item(p1, oldSkill);
		}
		else
		{
			m_previewSkills.Add(oldSkill);
		}
	}

	protected ActorSkillBase _0024kX(int p1)
	{
		BattleTeamBase battleTeamBase = m_compBasicCtx._0024cGC();
		if (battleTeamBase == null)
		{
			return null;
		}
		ActorSkillBase actorSkillBase = battleTeamBase._0024kIA(p1);
		if (actorSkillBase == null)
		{
			return null;
		}
		actorSkillBase._0024qTC((BattleActorBase)m_owner);
		return actorSkillBase;
	}
}
