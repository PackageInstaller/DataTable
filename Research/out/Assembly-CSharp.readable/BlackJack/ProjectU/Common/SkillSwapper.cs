using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SkillSwapper
{
	private List<KeyValuePair<ISkill, ISkill>> _0024vn = new List<KeyValuePair<ISkill, ISkill>>();

	protected List<ISkill> m_skillsSwap = new List<ISkill>();

	protected List<ISkill> m_passiveSkillsSwap = new List<ISkill>();

	private readonly Dictionary<ISkill, int> _0024Vn = new Dictionary<ISkill, int>();

	private readonly List<ISkill> _0024wn = new List<ISkill>();

	private readonly BattleActorChar _0024Wn;

	protected readonly ISkillEnv m_skillEnv;

	protected readonly IBattleActorCompSkill m_ownerCompSkill;

	public SkillSwapper(BattleActorChar p1, ISkillEnv p2)
	{
		_0024Wn = p1;
		m_skillEnv = p2;
		m_ownerCompSkill = ((IBattleActorCompOwner)_0024Wn)._0024ttC();
	}

	public bool _0024OY(ISkill p1, ISkill p2)
	{
		p2._0024CTC(p1);
		_0024pY(p1);
		_0024rY(p1);
		_0024RY(p2);
		_0024PY(p2);
		BattleActorBase battleActorBase = p1._0024WtC();
		if (battleActorBase != null)
		{
			IEnumerable<int> source = battleActorBase._0024giC();
			if (!p2._0024aTC() && !source.Contains(p2._0024wtC()))
			{
				p2._0024XtC(0);
			}
		}
		return true;
	}

	public void _0024pY(ISkill p1)
	{
		IEnumerable<int> enumerable = p1._0024BTC();
		if (!enumerable.Any())
		{
			return;
		}
		foreach (int item in enumerable)
		{
			ActorBufBase actorBufBase = _0024Wn._0024lhC(item);
			if (actorBufBase != null)
			{
				_0024Wn._0024bHC(actorBufBase);
			}
		}
	}

	public void _0024PY(ISkill p1)
	{
		foreach (int item in p1._0024cTC())
		{
			if (p1._0024vtC())
			{
				_0024Wn._0024AHC(item, 1, -1, BufSrcType.SkillSelf, _0024Wn, p1 as ActorSkillBase, null, null);
			}
			else
			{
				_0024Wn._0024AHC(item, 1, -1, BufSrcType.PassiveSkill, _0024Wn, null, p1 as ActorPassiveSkill, null);
			}
		}
	}

	public ISkill _0024qY(int p1, SkillTypeEnum p2)
	{
		try
		{
			ISkill skill = _0024QY(p1, p2);
			if (skill != null)
			{
				return skill;
			}
			skill = _0024tY(p1, p2);
			if (skill != null)
			{
				_0024rY(skill);
				return skill;
			}
			DebugUtility._0024WDb($"BattleActorCompSkill::GetSwapSkill fail swapSkillId {p1}");
		}
		catch
		{
			DebugUtility._0024WDb($"BattleActorCompSkill::GetSwapSkill swapSkillId {p1}");
		}
		return null;
	}

	private ISkill _0024QY(int p1, SkillTypeEnum p2)
	{
		return p2 switch
		{
			SkillTypeEnum.PositiveSkill => m_skillsSwap.FirstOrDefault((ISkill skill) => skill._0024wtC() == p1), 
			SkillTypeEnum.PassiveSkill => m_passiveSkillsSwap.FirstOrDefault((ISkill skill) => skill._0024wtC() == p1), 
			_ => null, 
		};
	}

	public void _0024rY(ISkill p1)
	{
		if (p1._0024VtC())
		{
			m_passiveSkillsSwap.Add(p1);
		}
		else
		{
			m_skillsSwap.Add(p1);
		}
	}

	private void _0024RY(ISkill p1)
	{
		if (p1._0024VtC())
		{
			if (m_passiveSkillsSwap.Contains(p1))
			{
				m_passiveSkillsSwap.Remove(p1);
			}
		}
		else if (m_skillsSwap.Contains(p1))
		{
			m_skillsSwap.Remove(p1);
		}
	}

	public void _0024sY(int p1)
	{
		ISkill skill = m_skillsSwap.Find((ISkill skill2) => skill2._0024wtC() == p1);
		if (skill != null)
		{
			m_skillsSwap.Remove(skill);
		}
		foreach (KeyValuePair<ISkill, int> item3 in _0024Vn)
		{
			if (item3.Key != null && item3.Key._0024wtC() == p1)
			{
				_0024Vn.Remove(item3.Key);
				break;
			}
		}
		KeyValuePair<ISkill, ISkill> item = _0024vn.Find((KeyValuePair<ISkill, ISkill> keyValuePair) => keyValuePair.Key._0024wtC() == p1);
		if (_0024vn.Contains(item))
		{
			_0024vn.Remove(item);
		}
		KeyValuePair<ISkill, ISkill> item2 = _0024vn.Find((KeyValuePair<ISkill, ISkill> keyValuePair) => keyValuePair.Value._0024wtC() == p1);
		if (_0024vn.Contains(item2))
		{
			_0024vn.Remove(item2);
		}
	}

	public IEnumerable<ISkill> _0024SY(SkillTypeEnum p1)
	{
		if (p1 == SkillTypeEnum.PositiveSkill)
		{
			return m_skillsSwap;
		}
		return m_passiveSkillsSwap;
	}

	protected ISkill _0024tY(int p1, SkillTypeEnum p2)
	{
		return p2 switch
		{
			SkillTypeEnum.PositiveSkill => (ISkill)ActorSkillFactory._0024CFA(p1, m_skillEnv), 
			SkillTypeEnum.PassiveSkill => ActorSkillFactory._0024dFA(p1, m_skillEnv), 
			_ => null, 
		};
	}

	public bool _0024TY()
	{
		if (_0024Vn.Count == 0)
		{
			return _0024wn.Count != 0;
		}
		return true;
	}

	private Dictionary<ISkill, int> _0024uY()
	{
		return _0024Vn;
	}

	public IEnumerable<ISkill> _0024UY()
	{
		return _0024wn;
	}

	public void _0024vY(ISkill p1)
	{
		if (p1._0024YtC())
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1._0024ztC());
			if (configDataSkillSwapInfo != null)
			{
				_0024VY(p1, configDataSkillSwapInfo.SwapSkill);
			}
		}
		else
		{
			_0024VY(p1, 0);
		}
	}

	public void _0024VY(ISkill p1, int p2, bool p3 = false)
	{
		if (p1._0024vtC())
		{
			if (!_0024Vn.ContainsKey(p1) | p3)
			{
				_0024Vn.set_Item(p1, p2);
			}
		}
		else if (!_0024wn.Contains(p1))
		{
			_0024wn.Add(p1);
		}
	}

	private void _0024wY()
	{
		_0024Vn.Clear();
		_0024wn.Clear();
	}

	public void _0024WY(ISkill p1, LogicEvent p2)
	{
		if (p1._0024YtC())
		{
			ConfigDataSkillSwapInfo configDataSkillSwapInfo = _0024xY(p1, p2, p1._0024wtC());
			if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.NeedSuccessiveCheck && _0024Vn.TryGetValue(p1, out var value))
			{
				_0024xY(p1, p2, value);
			}
		}
	}

	private ConfigDataSkillSwapInfo _0024xY(ISkill p1, LogicEvent p2, int p3)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3);
		if (configDataSkillInfo != null)
		{
			if (configDataSkillInfo.SkillSwap != 0)
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(configDataSkillInfo.SkillSwap);
				if (_0024XY(p2, configDataSkillSwapInfo))
				{
					_0024VY(p1, configDataSkillSwapInfo.SwapSkill, p3: true);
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
						if (_0024XY(p2, configDataSkillSwapInfo2))
						{
							_0024VY(p1, configDataSkillSwapInfo2.SwapSkill, p3: true);
						}
					}
					return configDataSkillSwapInfo2;
				}
			}
		}
		return null;
	}

	private bool _0024XY(LogicEvent p1, ConfigDataSkillSwapInfo p2)
	{
		if (p2 == null)
		{
			return false;
		}
		switch (p1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_PostCastSkill:
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo in p2.SwapCondInfos)
			{
				LogicEventPostCastSkill logicEventPostCastSkill = p1 as LogicEventPostCastSkill;
				if (swapCondInfo.CondType == SkillSwapCondType.SkillSwapCondType_UseSkill && swapCondInfo.Param1 == logicEventPostCastSkill.SkillId)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_PostActionExec:
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo2 in p2.SwapCondInfos)
			{
				if ((p1 as LogicEventPostActionExec).IsWait && swapCondInfo2.CondType == SkillSwapCondType.SkillSwapCondType_Wait)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_KillTarget:
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo3 in p2.SwapCondInfos)
			{
				if (swapCondInfo3.CondType == SkillSwapCondType.SkillSwapCondType_KillTarget)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_Attack:
		{
			AttackStage attackStage = (p1 as LogicEventAttack).AttackStage;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo4 in p2.SwapCondInfos)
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
			ActorBufBase buf = (p1 as LogicEventBufIsTrigger).Buf;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo5 in p2.SwapCondInfos)
			{
				if (swapCondInfo5.CondType == SkillSwapCondType.SkillSwapCondType_BufTrigger && swapCondInfo5.Param1 == buf._0024wK())
				{
					return true;
				}
			}
			break;
		}
		case LogicEventIDDefine.LogicEventIDDefine_Damage:
			if ((p1 as LogicEventDamage).DamageInfo.m_srcActor != _0024Wn)
			{
				break;
			}
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo6 in p2.SwapCondInfos)
			{
				if (swapCondInfo6.CondType == SkillSwapCondType.SkillSwapCondType_Damage)
				{
					return true;
				}
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_BufAttach:
		{
			LogicEventBufAttach logicEventBufAttach = p1 as LogicEventBufAttach;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo7 in p2.SwapCondInfos)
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
			LogicEventBufDetach logicEventBufDetach = p1 as LogicEventBufDetach;
			foreach (ConfigDataSkillSwapCondInfo swapCondInfo8 in p2.SwapCondInfos)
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

	public bool _0024yY()
	{
		_0024vn.Clear();
		if (!_0024TY())
		{
			return false;
		}
		foreach (KeyValuePair<ISkill, int> item in _0024uY())
		{
			_0024YY(item.Key, item.Value);
		}
		foreach (ISkill item2 in _0024UY())
		{
			_0024YY(item2);
		}
		_0024wY();
		return true;
	}

	private void _0024YY(ISkill p1, int p2 = 0)
	{
		ISkill skill = null;
		int num = 0;
		if (p1._0024aTC())
		{
			num = ConfigDataLoader.Instance.GetAngerSkillIdByAngerSlotIdAndPoint(p1._0024ATC(), _0024Wn._0024uiC(p1._0024ATC()));
		}
		else
		{
			num = ((p2 != 0) ? p2 : ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(p1._0024ztC()).SwapSkill);
		}
		skill = _0024qY(num, p1._0024UtC());
		_0024OY(p1, skill);
		_0024vn.Add(new KeyValuePair<ISkill, ISkill>(p1, skill));
	}

	public List<KeyValuePair<ISkill, ISkill>> _0024zY()
	{
		return _0024vn;
	}

	public void _0024ZY(TurnBackTimeSkillInfoOld p1)
	{
		foreach (ISkill item2 in m_skillsSwap)
		{
			UTuple<int, int> item = new UTuple<int, int>(item2._0024wtC(), item2._0024xtC());
			p1.m_skillsSwapOld.Add(item);
		}
	}
}
