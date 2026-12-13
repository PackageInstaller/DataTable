using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SkillSwapper
{
	private List<KeyValuePair<ISkill, ISkill>> _0024Un = new List<KeyValuePair<ISkill, ISkill>>();

	protected List<ISkill> m_skillsSwap = new List<ISkill>();

	protected List<ISkill> m_passiveSkillsSwap = new List<ISkill>();

	private readonly Dictionary<ISkill, int> _0024vn = new Dictionary<ISkill, int>();

	private readonly List<ISkill> _0024Vn = new List<ISkill>();

	private readonly BattleActorChar _0024wn;

	protected readonly ISkillEnv m_skillEnv;

	protected readonly IBattleActorCompSkill m_ownerCompSkill;

	public SkillSwapper(BattleActorChar _1, ISkillEnv _1)
	{
		_0024wn = _1;
		m_skillEnv = _1;
		m_ownerCompSkill = ((IBattleActorCompOwner)_0024wn)._0024XNC();
	}

	public bool _0024mY(ISkill _1, ISkill _1)
	{
		_1._0024hoC(_1);
		_0024MY(_1);
		_0024OY(_1);
		_0024pY(_1);
		_0024nY(_1);
		BattleActorBase battleActorBase = _1._0024boC();
		if (battleActorBase != null)
		{
			IEnumerable<int> source = battleActorBase._0024OCC();
			if (!_1._0024EoC() && !source.Contains(_1._0024AoC()))
			{
				_1._0024coC(0);
			}
		}
		return true;
	}

	public void _0024MY(ISkill _1)
	{
		IEnumerable<int> enumerable = _1._0024goC();
		if (!enumerable.Any())
		{
			return;
		}
		foreach (int item in enumerable)
		{
			ActorBufBase actorBufBase = _0024wn._0024TBC(item);
			if (actorBufBase != null)
			{
				_0024wn._0024JcC(actorBufBase);
			}
		}
	}

	public void _0024nY(ISkill _1)
	{
		foreach (int item in _1._0024GoC())
		{
			if (_1._0024ZNC())
			{
				_0024wn._0024jcC(item, 1, -1, BufSrcType.SkillSelf, _0024wn, _1 as ActorSkillBase, null, null);
			}
			else
			{
				_0024wn._0024jcC(item, 1, -1, BufSrcType.PassiveSkill, _0024wn, null, _1 as ActorPassiveSkill, null);
			}
		}
	}

	public ISkill _0024NY(int _1, SkillTypeEnum _1)
	{
		try
		{
			ISkill skill = _0024oY(_1, _1);
			if (skill != null)
			{
				return skill;
			}
			skill = _0024QY(_1, _1);
			if (skill != null)
			{
				_0024OY(skill);
				return skill;
			}
			DebugUtility._0024Pdb($"BattleActorCompSkill::GetSwapSkill fail swapSkillId {_1}");
		}
		catch
		{
			DebugUtility._0024Pdb($"BattleActorCompSkill::GetSwapSkill swapSkillId {_1}");
		}
		return null;
	}

	private ISkill _0024oY(int _1, SkillTypeEnum _1)
	{
		return _1 switch
		{
			SkillTypeEnum.PositiveSkill => m_skillsSwap.FirstOrDefault((ISkill skill) => skill._0024AoC() == _1), 
			SkillTypeEnum.PassiveSkill => m_passiveSkillsSwap.FirstOrDefault((ISkill skill) => skill._0024AoC() == _1), 
			_ => null, 
		};
	}

	public void _0024OY(ISkill _1)
	{
		if (_1._0024aoC())
		{
			m_passiveSkillsSwap.Add(_1);
		}
		else
		{
			m_skillsSwap.Add(_1);
		}
	}

	private void _0024pY(ISkill _1)
	{
		if (_1._0024aoC())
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

	public void _0024PY(int _1)
	{
		ISkill skill = m_skillsSwap.Find((ISkill skill2) => skill2._0024AoC() == _1);
		if (skill != null)
		{
			m_skillsSwap.Remove(skill);
		}
		foreach (KeyValuePair<ISkill, int> item3 in _0024vn)
		{
			if (item3.Key != null && item3.Key._0024AoC() == _1)
			{
				_0024vn.Remove(item3.Key);
				break;
			}
		}
		KeyValuePair<ISkill, ISkill> item = _0024Un.Find((KeyValuePair<ISkill, ISkill> keyValuePair) => keyValuePair.Key._0024AoC() == _1);
		if (_0024Un.Contains(item))
		{
			_0024Un.Remove(item);
		}
		KeyValuePair<ISkill, ISkill> item2 = _0024Un.Find((KeyValuePair<ISkill, ISkill> keyValuePair) => keyValuePair.Value._0024AoC() == _1);
		if (_0024Un.Contains(item2))
		{
			_0024Un.Remove(item2);
		}
	}

	public IEnumerable<ISkill> _0024qY(SkillTypeEnum _1)
	{
		if (_1 == SkillTypeEnum.PositiveSkill)
		{
			return m_skillsSwap;
		}
		return m_passiveSkillsSwap;
	}

	protected ISkill _0024QY(int _1, SkillTypeEnum _1)
	{
		return _1 switch
		{
			SkillTypeEnum.PositiveSkill => (ISkill)ActorSkillFactory._0024zfA(_1, m_skillEnv), 
			SkillTypeEnum.PassiveSkill => ActorSkillFactory._0024ZfA(_1, m_skillEnv), 
			_ => null, 
		};
	}

	public bool _0024rY()
	{
		if (_0024vn.Count == 0)
		{
			return _0024Vn.Count != 0;
		}
		return true;
	}

	private Dictionary<ISkill, int> _0024RY()
	{
		return _0024vn;
	}

	public IEnumerable<ISkill> _0024sY()
	{
		return _0024Vn;
	}

	public void _0024SY(ISkill _1)
	{
		if (_1._0024doC())
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024DoC());
			if (configDataSkillSwapInfo != null)
			{
				_0024tY(_1, configDataSkillSwapInfo.SwapSkill);
			}
		}
		else
		{
			_0024tY(_1, 0);
		}
	}

	public void _0024tY(ISkill _1, int _1, bool _1 = false)
	{
		if (_1._0024ZNC())
		{
			if (!_0024vn.ContainsKey(_1) | _1)
			{
				_0024vn.set_Item(_1, _1);
			}
		}
		else if (!_0024Vn.Contains(_1))
		{
			_0024Vn.Add(_1);
		}
	}

	private void _0024TY()
	{
		_0024vn.Clear();
		_0024Vn.Clear();
	}

	public void _0024uY(ISkill _1, LogicEvent _1)
	{
		if (_1._0024doC())
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = _0024UY(_1, _1, _1._0024AoC());
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.NeedSuccessiveCheck && _0024vn.TryGetValue(_1, out var value))
			{
				_0024UY(_1, _1, value);
			}
		}
	}

	private ConfigDataSkillSwapInfo _0024UY(ISkill _1, LogicEvent _1, int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			if (configDataSkillInfo.SkillSwap != 0)
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(configDataSkillInfo.SkillSwap);
				if (_0024vY(_1, configDataSkillSwapInfo))
				{
					_0024tY(_1, configDataSkillSwapInfo.SwapSkill, _1: true);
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
						if (_0024vY(_1, configDataSkillSwapInfo2))
						{
							_0024tY(_1, configDataSkillSwapInfo2.SwapSkill, _1: true);
						}
					}
					return configDataSkillSwapInfo2;
				}
			}
		}
		return null;
	}

	private bool _0024vY(LogicEvent _1, ConfigDataSkillSwapInfo _1)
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
			if ((_1 as LogicEventDamage).DamageInfo.m_srcActor != _0024wn)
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

	public bool _0024VY()
	{
		_0024Un.Clear();
		if (!_0024rY())
		{
			return false;
		}
		foreach (KeyValuePair<ISkill, int> item in _0024RY())
		{
			_0024wY(item.Key, item.Value);
		}
		foreach (ISkill item2 in _0024sY())
		{
			_0024wY(item2);
		}
		_0024TY();
		return true;
	}

	private void _0024wY(ISkill _1, int _1 = 0)
	{
		ISkill skill = null;
		int num = 0;
		if (_1._0024EoC())
		{
			num = ConfigDataLoader.Instance.GetAngerSkillIdByAngerSlotIdAndPoint(_1._0024foC(), _0024wn._0024CdC(_1._0024foC()));
		}
		else
		{
			num = ((_1 != 0) ? _1 : ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(_1._0024DoC()).SwapSkill);
		}
		skill = _0024NY(num, _1._0024zNC());
		_0024mY(_1, skill);
		_0024Un.Add(new KeyValuePair<ISkill, ISkill>(_1, skill));
	}

	public List<KeyValuePair<ISkill, ISkill>> _0024WY()
	{
		return _0024Un;
	}

	public void _0024xY(TurnBackTimeSkillInfoOld _1)
	{
		foreach (ISkill item2 in m_skillsSwap)
		{
			UTuple<int, int> item = new UTuple<int, int>(item2._0024AoC(), item2._0024BoC());
			_1.m_skillsSwapOld.Add(item);
		}
	}
}
