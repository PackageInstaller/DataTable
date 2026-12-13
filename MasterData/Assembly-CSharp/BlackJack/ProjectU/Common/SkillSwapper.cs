using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SkillSwapper
{
	private List<KeyValuePair<ISkill, ISkill>> _0024qn = new List<KeyValuePair<ISkill, ISkill>>();

	protected List<ISkill> m_skillsSwap = new List<ISkill>();

	protected List<ISkill> m_passiveSkillsSwap = new List<ISkill>();

	private readonly Dictionary<ISkill, int> _0024Qn = new Dictionary<ISkill, int>();

	private readonly List<ISkill> _0024rn = new List<ISkill>();

	private readonly BattleActorChar _0024Rn;

	protected readonly ISkillEnv m_skillEnv;

	protected readonly IBattleActorCompSkill m_ownerCompSkill;

	public SkillSwapper(BattleActorChar _1, ISkillEnv _1)
	{
		_0024Rn = _1;
		m_skillEnv = _1;
		m_ownerCompSkill = ((IBattleActorCompOwner)_0024Rn)._0024UsC();
	}

	public bool _0024KY(ISkill _1, ISkill _1)
	{
		_1._0024eSC(_1);
		_0024lY(_1);
		_0024nY(_1);
		_0024NY(_1);
		_0024LY(_1);
		BattleActorBase battleActorBase = _1._0024ysC();
		if (battleActorBase != null)
		{
			IEnumerable<int> source = battleActorBase._0024khC();
			if (!_1._0024BSC() && !source.Contains(_1._0024XsC()))
			{
				_1._0024zsC(0);
			}
		}
		return true;
	}

	public void _0024lY(ISkill _1)
	{
		IEnumerable<int> enumerable = _1._0024dSC();
		if (!enumerable.Any())
		{
			return;
		}
		foreach (int item in enumerable)
		{
			ActorBufBase actorBufBase = _0024Rn._0024pgC(item);
			if (actorBufBase != null)
			{
				_0024Rn._0024fGC(actorBufBase);
			}
		}
	}

	public void _0024LY(ISkill _1)
	{
		foreach (int item in _1._0024DSC())
		{
			if (_1._0024WsC())
			{
				_0024Rn._0024EGC(item, 1, -1, BufSrcType.SkillSelf, _0024Rn, _1 as ActorSkillBase, null, null);
			}
			else
			{
				_0024Rn._0024EGC(item, 1, -1, BufSrcType.PassiveSkill, _0024Rn, null, _1 as ActorPassiveSkill, null);
			}
		}
	}

	public ISkill _0024mY(int _1, SkillTypeEnum _1)
	{
		try
		{
			ISkill skill = _0024MY(_1, _1);
			if (skill != null)
			{
				return skill;
			}
			skill = _0024pY(_1, _1);
			if (skill != null)
			{
				_0024nY(skill);
				return skill;
			}
			DebugUtility._0024rdb($"BattleActorCompSkill::GetSwapSkill fail swapSkillId {_1}");
		}
		catch
		{
			DebugUtility._0024rdb($"BattleActorCompSkill::GetSwapSkill swapSkillId {_1}");
		}
		return null;
	}

	private ISkill _0024MY(int _1, SkillTypeEnum _1)
	{
		return _1 switch
		{
			SkillTypeEnum.PositiveSkill => m_skillsSwap.FirstOrDefault((ISkill skill) => skill._0024XsC() == _1), 
			SkillTypeEnum.PassiveSkill => m_passiveSkillsSwap.FirstOrDefault((ISkill skill) => skill._0024XsC() == _1), 
			_ => null, 
		};
	}

	public void _0024nY(ISkill _1)
	{
		if (_1._0024xsC())
		{
			m_passiveSkillsSwap.Add(_1);
		}
		else
		{
			m_skillsSwap.Add(_1);
		}
	}

	private void _0024NY(ISkill _1)
	{
		if (_1._0024xsC())
		{
			if (m_passiveSkillsSwap.Contains(_1))
			{
				m_passiveSkillsSwap.Remove(_1);
			}
		}
		else if (m_skillsSwap.Contains(_1))
		{
			m_skillsSwap.Remove(_1);
		}
	}

	public void _0024oY(int _1)
	{
		ISkill skill = m_skillsSwap.Find((ISkill skill2) => skill2._0024XsC() == _1);
		if (skill != null)
		{
			m_skillsSwap.Remove(skill);
		}
		foreach (KeyValuePair<ISkill, int> item3 in _0024Qn)
		{
			if (item3.Key != null && item3.Key._0024XsC() == _1)
			{
				_0024Qn.Remove(item3.Key);
				break;
			}
		}
		KeyValuePair<ISkill, ISkill> item = _0024qn.Find((KeyValuePair<ISkill, ISkill> keyValuePair) => keyValuePair.Key._0024XsC() == _1);
		if (_0024qn.Contains(item))
		{
			_0024qn.Remove(item);
		}
		KeyValuePair<ISkill, ISkill> item2 = _0024qn.Find((KeyValuePair<ISkill, ISkill> keyValuePair) => keyValuePair.Value._0024XsC() == _1);
		if (_0024qn.Contains(item2))
		{
			_0024qn.Remove(item2);
		}
	}

	public IEnumerable<ISkill> _0024OY(SkillTypeEnum _1)
	{
		if (_1 == SkillTypeEnum.PositiveSkill)
		{
			return m_skillsSwap;
		}
		return m_passiveSkillsSwap;
	}

	protected ISkill _0024pY(int _1, SkillTypeEnum _1)
	{
		return _1 switch
		{
			SkillTypeEnum.PositiveSkill => (ISkill)ActorSkillFactory._0024xfA(_1, m_skillEnv), 
			SkillTypeEnum.PassiveSkill => ActorSkillFactory._0024XfA(_1, m_skillEnv), 
			_ => null, 
		};
	}

	public bool _0024PY()
	{
		if (_0024Qn.Count == 0)
		{
			return _0024rn.Count != 0;
		}
		return true;
	}

	private Dictionary<ISkill, int> _0024qY()
	{
		return _0024Qn;
	}

	public IEnumerable<ISkill> _0024QY()
	{
		return _0024rn;
	}

	public void _0024rY(ISkill _1)
	{
		if (_1._0024aSC())
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024ASC());
			if (configDataSkillSwapInfo != null)
			{
				_0024RY(_1, configDataSkillSwapInfo.SwapSkill);
			}
		}
		else
		{
			_0024RY(_1, 0);
		}
	}

	public void _0024RY(ISkill _1, int _1, bool _1 = false)
	{
		if (_1._0024WsC())
		{
			if (!_0024Qn.ContainsKey(_1) | _1)
			{
				_0024Qn.set_Item(_1, _1);
			}
		}
		else if (!_0024rn.Contains(_1))
		{
			_0024rn.Add(_1);
		}
	}

	private void _0024sY()
	{
		_0024Qn.Clear();
		_0024rn.Clear();
	}

	public void _0024SY(ISkill _1, LogicEvent _1)
	{
		if (_1._0024aSC())
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = _0024tY(_1, _1, _1._0024XsC());
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.NeedSuccessiveCheck && _0024Qn.TryGetValue(_1, out var value))
			{
				_0024tY(_1, _1, value);
			}
		}
	}

	private ConfigDataSkillSwapInfo _0024tY(ISkill _1, LogicEvent _1, int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			if (configDataSkillInfo.SkillSwap != 0)
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(configDataSkillInfo.SkillSwap);
				if (_0024TY(_1, configDataSkillSwapInfo))
				{
					_0024RY(_1, configDataSkillSwapInfo.SwapSkill, _1: true);
				}
				return configDataSkillSwapInfo;
			}
			if (configDataSkillInfo.SkillSwapList.Count > 0)
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo2 = null;
				{
					foreach (int skillSwap in configDataSkillInfo.SkillSwapList)
					{
						configDataSkillSwapInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(skillSwap);
						if (_0024TY(_1, configDataSkillSwapInfo2))
						{
							_0024RY(_1, configDataSkillSwapInfo2.SwapSkill, _1: true);
						}
					}
					return configDataSkillSwapInfo2;
				}
			}
		}
		return null;
	}

	private bool _0024TY(LogicEvent _1, ConfigDataSkillSwapInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo in _1.SwapCondInfos)
			{
				LogicEventPostCastSkill logicEventPostCastSkill = _1 as LogicEventPostCastSkill;
				if (swapCondInfo.CondType == SkillSwapCondType.SkillSwapCondType_UseSkill && swapCondInfo.Param1 == logicEventPostCastSkill.SkillId)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_PostActionExec:
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo2 in _1.SwapCondInfos)
			{
				if ((_1 as LogicEventPostActionExec).IsWait && swapCondInfo2.CondType == SkillSwapCondType.SkillSwapCondType_Wait)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_KillTarget:
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo3 in _1.SwapCondInfos)
			{
				if (swapCondInfo3.CondType == SkillSwapCondType.SkillSwapCondType_KillTarget)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_Attack:
		{
			AttackStage attackStage = (_1 as LogicEventAttack).AttackStage;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo4 in _1.SwapCondInfos)
			{
				if ((swapCondInfo4.CondType == SkillSwapCondType.SkillSwapCondType_DoubleHit && attackStage == AttackStage.NormalAttackStage_Double) || (swapCondInfo4.CondType == SkillSwapCondType.SkillSwapCondType_AttackFast && attackStage == AttackStage.NormalAttackStage_AttackFast) || (swapCondInfo4.CondType == SkillSwapCondType.SkillSwapCondType_FightBack && attackStage == AttackStage.NormalAttackStage_Fightback) || (swapCondInfo4.CondType == SkillSwapCondType.SkillSwapCondType_ChasingStrike && (attackStage == AttackStage.NormalAttackStage_ChasingStrike || attackStage == AttackStage.NormalAttackStage_ChasingStrikeFast)))
				{
					return true;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_BufIsTrigger:
		{
			ActorBufBase buf = (_1 as LogicEventBufIsTrigger).Buf;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo5 in _1.SwapCondInfos)
			{
				if (swapCondInfo5.CondType == SkillSwapCondType.SkillSwapCondType_BufTrigger && swapCondInfo5.Param1 == buf._0024wK())
				{
					return true;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_Damage:
			if ((_1 as LogicEventDamage).DamageInfo.m_srcActor != _0024Rn)
			{
				break;
			}
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo6 in _1.SwapCondInfos)
			{
				if (swapCondInfo6.CondType == SkillSwapCondType.SkillSwapCondType_Damage)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_BufAttach:
		{
			LogicEventBufAttach logicEventBufAttach = _1 as LogicEventBufAttach;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo7 in _1.SwapCondInfos)
			{
				if (swapCondInfo7.CondType == SkillSwapCondType.SkillSwapCondType_BufAttach && logicEventBufAttach.Buf._0024wK() == swapCondInfo7.Param1)
				{
					return true;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_BufDetach:
		{
			LogicEventBufDetach logicEventBufDetach = _1 as LogicEventBufDetach;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo8 in _1.SwapCondInfos)
			{
				if (swapCondInfo8.CondType == SkillSwapCondType.SkillSwapCondType_BufDetach && logicEventBufDetach.Buf._0024wK() == swapCondInfo8.Param1)
				{
					return true;
				}
			}
			break;
		}
		}
		return false;
	}

	public bool _0024uY()
	{
		_0024qn.Clear();
		if (!_0024PY())
		{
			return false;
		}
		foreach (KeyValuePair<ISkill, int> item in _0024qY())
		{
			_0024UY(item.Key, item.Value);
		}
		foreach (ISkill item2 in _0024QY())
		{
			_0024UY(item2);
		}
		_0024sY();
		return true;
	}

	private void _0024UY(ISkill _1, int _1 = 0)
	{
		ISkill skill = null;
		int num = 0;
		if (_1._0024BSC())
		{
			num = ConfigDataLoader.Instance.GetAngerSkillIdByAngerSlotIdAndPoint(_1._0024cSC(), _0024Rn._0024yhC(_1._0024cSC()));
		}
		else
		{
			num = ((_1 != 0) ? _1 : ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024ASC()).SwapSkill);
		}
		skill = _0024mY(num, _1._0024wsC());
		_0024KY(_1, skill);
		_0024qn.Add(new KeyValuePair<ISkill, ISkill>(_1, skill));
	}

	public List<KeyValuePair<ISkill, ISkill>> _0024vY()
	{
		return _0024qn;
	}

	public void _0024VY(TurnBackTimeSkillInfoOld _1)
	{
		foreach (ISkill item2 in m_skillsSwap)
		{
			UTuple<int, int> item = new UTuple<int, int>(item2._0024XsC(), item2._0024YsC());
			_1.m_skillsSwapOld.Add(item);
		}
	}
}
