using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompStat(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompStat, IBattleCompBase, IBattleEventProcessor, IBattleStat
{
	private IBattleCompFightBase _0024KW;

	private IBattleCompRecord _0024lW;

	private IBattleActorContainer _0024LW;

	private IBattleCompFormationSetupBase _0024mW;

	private List<BattleActorDeadInfo> _0024MW = new List<BattleActorDeadInfo>();

	private List<BattleActorOnHitInfo> _0024nW = new List<BattleActorOnHitInfo>();

	private List<BattleActorOnHealInfo> _0024NW = new List<BattleActorOnHealInfo>();

	private readonly Dictionary<int, int> _0024oW = new Dictionary<int, int>();

	private readonly Dictionary<int, Dictionary<int, int>> _0024OW = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, Dictionary<int, int>> _0024pW = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<string, PlayerBattleStatistics> _0024PW = new Dictionary<string, PlayerBattleStatistics>();

	private readonly Dictionary<string, Dictionary<int, int>> _0024qW = new Dictionary<string, Dictionary<int, int>>();

	private readonly Dictionary<int, CampBattleStatistics> _0024QW = new Dictionary<int, CampBattleStatistics>();

	private readonly Dictionary<int, NpcBattleStatistics> _0024rW = new Dictionary<int, NpcBattleStatistics>();

	private List<ActorHpRemainWhenBattleEnd> _0024RW = new List<ActorHpRemainWhenBattleEnd>();

	private List<LBBattleStatCondition> _0024sW = new List<LBBattleStatCondition>();

	private List<IBattleStatWithCondInfo> _0024SW = new List<IBattleStatWithCondInfo>();

	private int _0024tW;

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024KW = m_owner._0024RyC();
		_0024lW = m_owner._0024tyC();
		_0024LW = m_owner._0024pyC();
		_0024mW = m_owner._0024PyC();
		_0024Vbb();
		m_owner._0024uyC()._0024RxC((BattleActorChar battleActorChar) =>
		{
			CharacterBattleStatistics characterBattleStatistics = _0024ybb(battleActorChar);
			if (characterBattleStatistics != null)
			{
				characterBattleStatistics.TreasureBoxes++;
			}
		});
		return true;
	}

	public void _0024Vbb()
	{
		foreach (int battleStatCondId in m_compBasicCtx._0024hzc().BattleStatCondIds)
		{
			_0024HBb(battleStatCondId);
		}
	}

	public void _0024iqC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024CBb(_1);
			break;
		case BattleEventType.BattleEventType_OnBattleCampStart:
			_0024Wbb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			_0024dBb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			_0024wbb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorOnHeal:
			_0024aBb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			_0024DBb(_1);
			break;
		case BattleEventType.BattleEventType_OnWin:
			_0024cBb(_1);
			break;
		case BattleEventType.BattleEventType_OnLose:
			_0024BBb(_1);
			break;
		case BattleEventType.BattleEventType_CooperateDefend:
			_0024eBb(_1);
			break;
		case BattleEventType.BattleEventType_CooperateAttack:
			_0024EBb(_1);
			break;
		case BattleEventType.BattleEventType_UseSkill:
			_0024fBb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
			_0024FBb(_1);
			break;
		case BattleEventType.BattleEventType_BufAttach:
			_0024gBb(_1);
			break;
		case BattleEventType.BattleEventType_OnGuardAttackTrigger:
			_0024GBb(_1);
			break;
		case BattleEventType.BattleEventType_SouShen_Milling:
			_0024hBb(_1);
			break;
		}
		foreach (LBBattleStatCondition item in _0024sW)
		{
			_0024IBb(_1, item);
		}
	}

	public int _0024NBd(int _1, List<int> _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_attackActor != null && _1 == (int)BattleCampHelper._0024zDb(item.m_attackActor._0024kbC()) && _1.Contains(item.m_deadActor._0024UbC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024oBd(BattleTeamType _1, Func<BattleActorChar, bool> _1 = null)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_deadActor._0024kbC() == _1 && (_1 == null || _1(item.m_deadActor)))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024OBd(BattleTeamType _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_deadActor._0024kbC() == _1 && (_1 || item.m_deadActor._0024DbC() != BattleActorSourceType.Summon))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024pBd(BattleTeamType _1, bool _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_deadActor._0024kbC() == _1 && (_1 || item.m_deadActor._0024DbC() != BattleActorSourceType.Summon) && (_1 || !item.m_deadActor._0024oeC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024PBd(BattleCamp _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (BattleCampHelper._0024zDb(item.m_deadActor._0024kbC()) == _1 && (_1 || item.m_deadActor._0024DbC() != BattleActorSourceType.Summon))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024qBd(Func<BattleActorChar, bool> _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (_1(item.m_deadActor))
			{
				num++;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024QBd(ControllerId _1)
	{
		List<int> list = null;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			BattleActorChar deadActor = item.m_deadActor;
			if (deadActor._0024KbC()._0024rHA() == _1 && deadActor._0024DbC() == BattleActorSourceType.Formation)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_deadActor._0024QeC());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return list;
	}

	public bool _0024rBd(int _1)
	{
		return _0024MW.Exists((BattleActorDeadInfo battleActorDeadInfo) => battleActorDeadInfo.m_deadActor._0024EbC() == _1);
	}

	public bool _0024RBd(int _1)
	{
		return _0024nW.Exists((BattleActorOnHitInfo battleActorOnHitInfo) => battleActorOnHitInfo.m_actor._0024EbC() == _1 && (battleActorOnHitInfo.m_damageInfo.m_damageFlag & 0x20) != 0);
	}

	public void _0024sBd(int _1)
	{
		if (_0024oW.ContainsKey(_1))
		{
			_0024oW.get_Item(_1)++;
		}
		else
		{
			_0024oW.Add(_1, 1);
		}
	}

	public bool _0024SBd(List<int> _1, int _1)
	{
		int num = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			int value = 0;
			if (_0024oW.TryGetValue(_1.get_Item(i), out value))
			{
				num += value;
			}
		}
		return num >= _1;
	}

	public int _0024tBd(int _1)
	{
		_0024oW.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024TBd(int _1)
	{
		if (_0024oW.ContainsKey(_1))
		{
			_0024oW.Remove(_1);
		}
	}

	public void _0024uBd(int _1, int _1, int _1)
	{
		if (!_0024OW.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024OW.Add(_1, value);
		}
		int value2 = 0;
		if (value.TryGetValue(_1, out value2))
		{
			value.set_Item(_1, value2 + _1);
		}
		else
		{
			value.Add(_1, _1);
		}
	}

	public int _0024UBd(int _1, int _1)
	{
		if (_1 != 0)
		{
			if (!_0024OW.TryGetValue(_1, out var value))
			{
				return 0;
			}
			int value2 = 0;
			if (!value.TryGetValue(_1, out value2))
			{
				return 0;
			}
			return value2;
		}
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<int, int>> item in _0024OW)
		{
			int value3 = 0;
			if (item.Value.TryGetValue(_1, out value3))
			{
				num += value3;
			}
		}
		return num;
	}

	public void _0024vBd(int _1, int _1, int _1)
	{
		if (!_0024pW.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024pW.Add(_1, value);
		}
		int value2 = 0;
		if (value.TryGetValue(_1, out value2))
		{
			value.set_Item(_1, value2 + _1);
		}
		else
		{
			value.Add(_1, _1);
		}
	}

	public int _0024VBd(int _1, int _1)
	{
		if (_1 != 0)
		{
			if (!_0024pW.TryGetValue(_1, out var value))
			{
				return 0;
			}
			int value2 = 0;
			if (!value.TryGetValue(_1, out value2))
			{
				return 0;
			}
			return value2;
		}
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<int, int>> item in _0024pW)
		{
			int value3 = 0;
			if (item.Value.TryGetValue(_1, out value3))
			{
				num += value3;
			}
		}
		return num;
	}

	public List<int> _0024wBd()
	{
		List<int> list = new List<int>();
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_attackActor != null && item.m_attackActor._0024kbC()._0024GyA())
			{
				list.Add(item.m_deadActor._0024QeC());
			}
		}
		return list;
	}

	public int _0024WBd(List<int> _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_deadActor._0024kbC()._0024hyA() && (_1 || item.m_deadActor.MasterID <= 0 || item.m_deadActor.Master == null || item.m_deadActor.Master._0024qeC()) && (_1.Count == 0 || _1.Contains(item.m_deadActor._0024QeC())))
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<string, PlayerBattleStatistics> _0024xBd()
	{
		return _0024PW;
	}

	public Dictionary<int, NpcBattleStatistics> _0024XBd()
	{
		return _0024rW;
	}

	public void _0024yBd(int _1)
	{
		if (_1 > _0024tW)
		{
			_0024tW = _1;
		}
	}

	public int _0024YBd()
	{
		return _0024tW;
	}

	public int _0024uZC(string _1)
	{
		return _0024PW._0024reb(_1);
	}

	public int _0024UZC(string _1)
	{
		return _0024PW._0024Reb(_1);
	}

	public IEnumerable<BattleActorChar> _0024vZC()
	{
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			yield return item.m_deadActor;
		}
	}

	public int _0024zBd(int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024LW._0024NqC())
		{
			if (item._0024EbC() == _1)
			{
				CharacterBattleStatistics characterBattleStatistics = _0024ybb(item);
				if (characterBattleStatistics != null)
				{
					num += characterBattleStatistics.LastTurnBeDamaged;
				}
			}
		}
		return num;
	}

	public bool _0024ZBd(ControllerId _1)
	{
		foreach (BattleActorChar item in _0024LW._0024NqC())
		{
			if (item._0024KbC()._0024rHA() == _1)
			{
				CharacterBattleStatistics characterBattleStatistics = _0024ybb(item);
				if (characterBattleStatistics != null && characterBattleStatistics.BeDamaged > 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public Dictionary<int, int> _0024acd(ControllerId _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleActorOnHitInfo item in _0024nW)
		{
			DamageInfo damageInfo = item.m_damageInfo;
			if (damageInfo.m_srcActor != null && damageInfo.m_srcActor._0024KbC()._0024rHA() == _1 && damageInfo.m_sourceInfo != null && damageInfo.m_sourceInfo.m_srcType == DamageSourceType.Skill)
			{
				if (!dictionary.ContainsKey(damageInfo.m_sourceInfo.m_srcParam1))
				{
					dictionary.set_Item(damageInfo.m_sourceInfo.m_srcParam1, damageInfo.m_damage);
				}
				else
				{
					dictionary.get_Item(damageInfo.m_sourceInfo.m_srcParam1) += damageInfo.m_damage;
				}
			}
		}
		return dictionary;
	}

	public int _0024Acd(ControllerId _1)
	{
		int num = 0;
		foreach (BattleActorOnHealInfo item in _0024NW)
		{
			HealInfo healInfo = item.m_healInfo;
			if (healInfo.m_srcActor._0024KbC()._0024rHA() == _1)
			{
				num += healInfo.m_heal;
			}
		}
		return num;
	}

	public bool _0024bcd(BattleActorChar _1, out int _1, out int _1)
	{
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(_1);
		if (characterBattleStatistics == null)
		{
			_1 = 0;
			_1 = 0;
			return false;
		}
		_1 = characterBattleStatistics.Damage;
		_1 = characterBattleStatistics.MaxDamage;
		return true;
	}

	public int _0024Bcd(ControllerId _1, int _1, int _1)
	{
		string text = _0024mW._0024zSC(_1);
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return _0024PW._0024seb(text, _1, _1);
	}

	public int _0024ccd(BattleActorChar _1)
	{
		return _0024ybb(_1)?.BossDamgage ?? 0;
	}

	public int _0024Ccd(ControllerId _1, int _1, int _1)
	{
		string text = _0024mW._0024zSC(_1);
		if (string.IsNullOrEmpty(text) || !_0024qW.TryGetValue(text, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in value)
		{
			if (item.Key >= _1 && item.Key <= _1)
			{
				num += item.Value;
			}
		}
		return num;
	}

	public BattleActorDeadInfo _0024dcd(int _1)
	{
		foreach (BattleActorDeadInfo item in _0024MW)
		{
			if (item.m_deadActor != null && item.m_deadActor._0024QeC() == _1)
			{
				return item;
			}
		}
		return null;
	}

	private void _0024wbb(BattleEvent _1)
	{
		BattleEventOnActorOnHit battleEventOnActorOnHit = _1 as BattleEventOnActorOnHit;
		BattleActorOnHitInfo item = new BattleActorOnHitInfo
		{
			m_actor = battleEventOnActorOnHit.Actor,
			m_damageInfo = battleEventOnActorOnHit.DamageInfo
		};
		_0024nW.Add(item);
		_0024Xbb(_1);
	}

	private void _0024Wbb(BattleEvent _1)
	{
		foreach (BattleActorChar item in _0024LW._0024NqC())
		{
			CharacterBattleStatistics characterBattleStatistics = _0024ybb(item);
			if (characterBattleStatistics != null)
			{
				characterBattleStatistics.LastTurnBeDamaged = characterBattleStatistics.CurTurnBeDamaged;
				characterBattleStatistics.CurTurnBeDamaged = 0;
			}
		}
	}

	private static BattleActorChar _0024xbb(BattleActorBase _1)
	{
		BattleActorChar battleActorChar = _1 as BattleActorChar;
		if (battleActorChar == null)
		{
			return null;
		}
		for (BattleActorChar battleActorChar2 = _1._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	private void _0024Xbb(BattleEvent _1)
	{
		DamageInfo damageInfo = (_1 as BattleEventOnActorOnHit).DamageInfo;
		BattleActorChar battleActorChar = _0024xbb(damageInfo.m_destActor);
		BattleActorChar battleActorChar2 = _0024xbb(damageInfo.m_srcActor);
		if (battleActorChar2 != null && battleActorChar2.MasterID > 0 && battleActorChar2.Master != null && !battleActorChar2.Master._0024qeC())
		{
			battleActorChar2 = battleActorChar2.Master;
		}
		if (battleActorChar != null && battleActorChar2 != null && battleActorChar._0024yfC() == battleActorChar2._0024yfC())
		{
			return;
		}
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.BeDamaged += damageInfo.AllDamage;
			characterBattleStatistics.CurTurnBeDamaged += damageInfo.AllDamage;
			if ((damageInfo.m_damageFlag & 2) != 0)
			{
				characterBattleStatistics.Dodge++;
			}
		}
		CharacterBattleStatistics characterBattleStatistics2 = _0024ybb(battleActorChar2);
		if (characterBattleStatistics2 == null)
		{
			return;
		}
		characterBattleStatistics2.Damage += damageInfo.AllDamage;
		if (battleActorChar != null && battleActorChar._0024Hi())
		{
			characterBattleStatistics2.BossDamgage += damageInfo.AllDamage;
			string text = _0024mW._0024zSC(battleActorChar2._0024yfC());
			if (!battleActorChar2._0024neC() && !string.IsNullOrEmpty(text))
			{
				if (!_0024qW.TryGetValue(text, out var value))
				{
					value = new Dictionary<int, int>();
					_0024qW.Add(text, value);
				}
				int key = _0024KW._0024gUC();
				value.TryGetValue(key, out var value2);
				value.set_Item(key, value2 + damageInfo.AllDamage);
			}
		}
		if ((damageInfo.m_damageFlag & 1) != 0)
		{
			characterBattleStatistics2.Critical++;
		}
		if ((damageInfo.m_damageFlag & 0x80) != 0)
		{
			characterBattleStatistics2.DoubleAttack++;
		}
		if ((damageInfo.m_damageFlag & 0x100) != 0)
		{
			characterBattleStatistics2.ChasingStrike++;
		}
		if ((damageInfo.m_damageFlag & 0x40) != 0)
		{
			characterBattleStatistics2.AttackFast++;
		}
		if (damageInfo.m_sourceInfo != null && damageInfo.m_sourceInfo.m_srcType == DamageSourceType.Skill && damageInfo.AllDamage > characterBattleStatistics2.MaxDamage)
		{
			characterBattleStatistics2.MaxDamage = damageInfo.AllDamage;
			if (characterBattleStatistics2.MaxDamageSource == null)
			{
				characterBattleStatistics2.MaxDamageSource = new DamageSourceInfo(damageInfo.m_sourceInfo);
			}
			else
			{
				characterBattleStatistics2.MaxDamageSource.m_srcType = damageInfo.m_sourceInfo.m_srcType;
				characterBattleStatistics2.MaxDamageSource.m_srcParam1 = damageInfo.m_sourceInfo.m_srcParam1;
			}
		}
		int key2 = _0024KW._0024gUC();
		if (characterBattleStatistics2.TurnDamageDict.ContainsKey(key2))
		{
			characterBattleStatistics2.TurnDamageDict.get_Item(key2) += damageInfo.AllDamage;
		}
		else
		{
			characterBattleStatistics2.TurnDamageDict.set_Item(key2, damageInfo.AllDamage);
		}
	}

	private CharacterBattleStatistics _0024ybb(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return null;
		}
		int num = _1._0024QeC();
		int num2 = ((_1.Master != null) ? _1.Master._0024QeC() : 0);
		if (num2 == num)
		{
			num2 = 0;
		}
		if (_1._0024neC())
		{
			CharacterBattleStatistics characterBattleStatistics = _0024Zbb(_1);
			if (characterBattleStatistics != null && characterBattleStatistics.MasterCharId == 0)
			{
				characterBattleStatistics.MasterCharId = num2;
			}
			_0024zbb(characterBattleStatistics, _1);
			return characterBattleStatistics;
		}
		ControllerId controllerId = _1._0024yfC();
		if (controllerId == ControllerId.ControllerId_None)
		{
			return null;
		}
		string text = _0024mW._0024zSC(controllerId);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		CharacterBattleStatistics characterBattleStatistics2 = _0024Ybb(text, num, num2);
		_0024zbb(characterBattleStatistics2, _1);
		return characterBattleStatistics2;
	}

	private CharacterBattleStatistics _0024Ybb(string _1, int _1, int _1)
	{
		if (!_0024PW.TryGetValue(_1, out var value))
		{
			value = new PlayerBattleStatistics();
			_0024PW.Add(_1, value);
		}
		CharacterBattleStatistics characterBattleStatistics = value.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == _1 && characterBattleStatistics2.MasterCharId == _1);
		if (characterBattleStatistics == null)
		{
			characterBattleStatistics = new CharacterBattleStatistics
			{
				CharId = _1,
				MasterCharId = _1
			};
			value.ChacterBattleStatisticsInfos.Add(characterBattleStatistics);
		}
		return characterBattleStatistics;
	}

	private static void _0024zbb(CharacterBattleStatistics _1, BattleActorChar _1)
	{
		if (_1 != null && _1 != null)
		{
			if (_1.SkinId == 0)
			{
				_1.SkinId = _1._0024ReC();
			}
			if (_1.Star == 0)
			{
				_1.Star = _1._0024FbC();
			}
			if (_1.Level == 0)
			{
				_1.Level = _1._0024fbC();
			}
		}
	}

	private CharacterBattleStatistics _0024Zbb(BattleActorChar _1)
	{
		if (!m_compBasicCtx._0024hzc().IsOpenNpcStatistics)
		{
			return null;
		}
		int charId = _1._0024QeC();
		int actorId = _1._0024EbC();
		if (!_0024rW.TryGetValue(charId, out var value))
		{
			value = new NpcBattleStatistics();
			_0024rW.Add(charId, value);
		}
		CharacterBattleStatistics characterBattleStatistics = value.CharacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == charId && characterBattleStatistics2.ActorId == actorId);
		if (characterBattleStatistics == null)
		{
			characterBattleStatistics = new CharacterBattleStatistics
			{
				CharId = charId,
				ActorId = actorId
			};
			value.CharacterBattleStatisticsInfos.Add(characterBattleStatistics);
		}
		return characterBattleStatistics;
	}

	public CampBattleStatistics _0024Dcd(int _1)
	{
		if (_0024QW.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	private void _0024aBb(BattleEvent _1)
	{
		BattleEventOnActorOnHeal battleEventOnActorOnHeal = _1 as BattleEventOnActorOnHeal;
		BattleActorOnHealInfo item = new BattleActorOnHealInfo
		{
			m_actor = battleEventOnActorOnHeal.Actor,
			m_healInfo = battleEventOnActorOnHeal.HealInfo
		};
		_0024NW.Add(item);
		_0024ABb(_1);
	}

	private void _0024ABb(BattleEvent _1)
	{
		HealInfo healInfo = (_1 as BattleEventOnActorOnHeal).HealInfo;
		BattleActorChar battleActorChar = _0024xbb(healInfo.m_srcActor);
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.Heal += healInfo.m_heal;
			characterBattleStatistics.HealNum++;
		}
	}

	private void _0024bBb(BattleActorChar _1)
	{
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(_1);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.TreasureBoxes++;
		}
	}

	private void _0024BBb(BattleEvent _1)
	{
		foreach (PlayerBattleStatistics value in _0024PW.Values)
		{
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
			{
				chacterBattleStatisticsInfo.TreasureBoxes = 0;
			}
		}
		_0024ecd();
	}

	private void _0024cBb(BattleEvent _1)
	{
		_0024ecd();
	}

	private void _0024CBb(BattleEvent _1)
	{
		_0024ecd();
	}

	private void _0024dBb(BattleEvent _1)
	{
		_0024ecd();
	}

	public void _0024ecd()
	{
		_0024RW.Clear();
		foreach (BattleActorChar item2 in _0024LW._0024NqC())
		{
			ActorHpRemainWhenBattleEnd item = new ActorHpRemainWhenBattleEnd
			{
				ActorId = item2._0024EbC(),
				CharId = item2._0024QeC(),
				HpRemainPercent = item2.GetHpPercent(),
				HpRemainValue = item2.GetCurrHp(),
				SourceType = (int)item2._0024DbC(),
				BattleTeamType = (int)item2._0024kbC()
			};
			_0024RW.Add(item);
		}
	}

	public List<ActorHpRemainWhenBattleEnd> _0024Ecd()
	{
		return _0024RW;
	}

	private void _0024DBb(BattleEvent _1)
	{
		BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
		BattleActorChar deadActor = battleEventOnActorDie.DeadActor;
		BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
		BattleActorChar statDeadActor = _0024xbb(deadActor);
		BattleActorChar battleActorChar = _0024xbb(attackActor);
		DamageSourceInfo damageSourceInfo = battleEventOnActorDie.DamageSourceInfo;
		BattleActorDeadInfo battleActorDeadInfo = new BattleActorDeadInfo
		{
			m_deadActor = deadActor,
			m_attackActor = attackActor,
			m_deadTurn = _0024KW._0024gUC(),
			m_killSourceInfo = damageSourceInfo
		};
		bool flag = statDeadActor != null && _0024MW.Exists((BattleActorDeadInfo battleActorDeadInfo2) => _0024xbb(battleActorDeadInfo2.m_deadActor) == statDeadActor);
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.KillEnemies++;
			if (statDeadActor != null && statDeadActor.Master == null && !flag)
			{
				characterBattleStatistics.KillCharacterEnemies++;
			}
			int key = _0024KW._0024gUC();
			if (characterBattleStatistics.Turn2KillEnemyCount.ContainsKey(key))
			{
				characterBattleStatistics.Turn2KillEnemyCount.get_Item(key)++;
			}
			else
			{
				characterBattleStatistics.Turn2KillEnemyCount.set_Item(key, 1);
			}
		}
		else if (attackActor != null && attackActor.Master != null)
		{
			characterBattleStatistics = _0024ybb(_0024xbb(attackActor.Master));
			if (characterBattleStatistics != null && statDeadActor != null && statDeadActor.Master == null && !flag)
			{
				characterBattleStatistics.KillCharacterEnemies++;
			}
		}
		CharacterBattleStatistics characterBattleStatistics2 = ((statDeadActor != null && statDeadActor.Master != null && statDeadActor.Master._0024QeC() == statDeadActor._0024QeC()) ? null : _0024ybb(statDeadActor));
		if (characterBattleStatistics2 != null)
		{
			characterBattleStatistics2.DeadTurn = _0024KW._0024gUC() + 1;
			BattleActorChar battleActorChar2 = battleActorChar;
			if (battleActorChar2 == null && attackActor != null && attackActor.Master != null)
			{
				battleActorChar2 = _0024xbb(attackActor.Master);
			}
			if (battleActorChar2 != null && battleActorChar2.Master != null)
			{
				BattleActorChar battleActorChar3 = _0024xbb(battleActorChar2.Master);
				if (battleActorChar3 != null)
				{
					battleActorChar2 = battleActorChar3;
				}
			}
			if (battleActorChar2 != null)
			{
				characterBattleStatistics2.KillerId = battleActorChar2._0024QeC();
			}
		}
		if (!_0024MW.Exists((BattleActorDeadInfo battleActorDeadInfo2) => battleActorDeadInfo2.m_deadActor == deadActor))
		{
			_0024MW.Add(battleActorDeadInfo);
			if (battleActorDeadInfo.m_attackActor != null && battleActorDeadInfo.m_attackActor._0024kbC()._0024GyA())
			{
				int item = battleActorDeadInfo.m_deadActor._0024QeC();
				if (!_0024lW._0024VwC().m_attackerKillEnemyList.Contains(item))
				{
					_0024lW._0024VwC().m_attackerKillEnemyList.Add(item);
				}
			}
		}
		else
		{
			DebugUtility._0024Pdb("deadInfo duplicate");
		}
	}

	private void _0024eBb(BattleEvent _1)
	{
		BattleActorChar actor = (_1 as BattleEventOnActorOnCooperateDefend).Actor;
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(actor);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.Guard++;
		}
		if (actor._0024KbC() != null)
		{
			BattleCamp battleCamp = actor._0024KbC()._0024QHA();
			if (!_0024QW.TryGetValue((int)battleCamp, out var value))
			{
				value = new CampBattleStatistics();
				_0024QW.Add((int)battleCamp, value);
			}
			DebugUtility._0024Odb("OnEventActorCooperateDefend trigger {0}", (int)battleCamp);
			value.GuardTriggerTimes++;
		}
	}

	private void _0024EBb(BattleEvent _1)
	{
		BattleActorChar actor = (_1 as BattleEventOnActorOnCooperateAttack).Actor;
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(actor);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.CooperateAttack++;
		}
	}

	private void _0024fBb(BattleEvent _1)
	{
		BattleEventOnActorUseSkill obj = _1 as BattleEventOnActorUseSkill;
		BattleActorChar actor = obj.Actor;
		int skillId = obj.SkillId;
		CharacterBattleStatistics characterBattleStatistics = _0024ybb(actor);
		if (characterBattleStatistics != null)
		{
			if (characterBattleStatistics.UseSkill.ContainsKey(skillId))
			{
				characterBattleStatistics.UseSkill.get_Item(skillId)++;
			}
			else
			{
				characterBattleStatistics.UseSkill.set_Item(skillId, 1);
			}
		}
	}

	private void _0024FBb(BattleEvent _1)
	{
		BattleActorChar actor = (_1 as BattleEventOnActorEnterBattle).Actor;
		BattleCamp battleCamp = actor._0024KbC()._0024QHA();
		if (!_0024QW.TryGetValue((int)battleCamp, out var value))
		{
			value = new CampBattleStatistics();
			_0024QW.Add((int)battleCamp, value);
		}
		List<BattleTeamBase> list = _0024LW._0024hqC();
		int num = 0;
		foreach (BattleTeamBase item in list)
		{
			if (item._0024QHA() != battleCamp)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024MHA())
			{
				if (item2._0024DbC() == BattleActorSourceType.Summon && !item2._0024QbC() && (item2._0024ebC() == BattleActorType.Npc || item2._0024ebC() == BattleActorType.Player))
				{
					num++;
				}
			}
		}
		if (num > value.MaxSummonActorExistCount)
		{
			value.MaxSummonActorExistCount = num;
		}
		if (actor is BattleActorFacilitie)
		{
			value.PlacedFacilityActorIdSet.Add(actor._0024EbC());
		}
	}

	private void _0024gBb(BattleEvent _1)
	{
	}

	private void _0024GBb(BattleEvent _1)
	{
		BattleCamp battleCamp = (_1 as BattleEventOnGuardAttackTrigger).Actor._0024KbC()._0024QHA();
		if (!_0024QW.TryGetValue((int)battleCamp, out var value))
		{
			value = new CampBattleStatistics();
			_0024QW.Add((int)battleCamp, value);
		}
		DebugUtility._0024Odb("OnEventGuardAttackTrigger trigger {0}", (int)battleCamp);
		int key = _0024KW._0024gUC();
		if (value.GuardAttackTriggerTimesPerTurn.ContainsKey(key))
		{
			value.GuardAttackTriggerTimesPerTurn.get_Item(key)++;
		}
		else
		{
			value.GuardAttackTriggerTimesPerTurn.set_Item(key, 1);
		}
	}

	private void _0024hBb(BattleEvent _1)
	{
		if (_1 is BattleEventOnSouShenMilling battleEventOnSouShenMilling)
		{
			BattleCamp battleCamp = ControllerIdHelper._0024Beb(battleEventOnSouShenMilling.ControllerId);
			if (!_0024QW.TryGetValue((int)battleCamp, out var value))
			{
				value = new CampBattleStatistics();
				_0024QW.Add((int)battleCamp, value);
			}
			DebugUtility._0024Odb("OnEventSouShenMilling trigger {0}", (int)battleCamp);
			value.MillingCardCount++;
		}
	}

	public List<IBattleStatWithCondInfo> _0024fcd()
	{
		return _0024SW;
	}

	public List<BattleActorOnHitInfo> _0024Fcd()
	{
		return _0024nW;
	}

	public List<BattleActorOnHealInfo> _0024gcd()
	{
		return _0024NW;
	}

	private void _0024HBb(int _1)
	{
		if (!_0024sW.Exists((LBBattleStatCondition lBBattleStatCondition) => lBBattleStatCondition._0024pEb() == _1))
		{
			LBBattleStatCondition item = new LBBattleStatCondition(_1);
			_0024sW.Add(item);
		}
	}

	private void _0024iBb(IBattleStatWithCondInfo _1)
	{
		_0024SW.Add(_1);
	}

	private void _0024IBb(BattleEvent _1, LBBattleStatCondition _1)
	{
		if (!_1._0024rEb())
		{
			return;
		}
		bool flag = false;
		IBattleStatWithCondInfo _2 = null;
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnActorMove:
			if (_1._0024PEb() == BattleStatCondType.BattleStatCondType_PlayerActorReachPosition)
			{
				BattleEventOnActorMove battleEventOnActorMove = _1 as BattleEventOnActorMove;
				flag = _0024jBb(_1, battleEventOnActorMove.Actor, out _2);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (_1._0024PEb() == BattleStatCondType.BattleStatCondType_TeamActorDead)
			{
				BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
				flag = _0024JBb(_1, battleEventOnActorDie.DeadActor, out _2);
			}
			break;
		case BattleEventType.BattleEventType_FacilitieTrigger:
			if (_1._0024PEb() == BattleStatCondType.BattleStatCondType_FacilitieTrigger)
			{
				BattleEventFacilitieTrigger battleEventFacilitieTrigger = _1 as BattleEventFacilitieTrigger;
				flag = _0024kBb(_1, battleEventFacilitieTrigger.CharacterId, battleEventFacilitieTrigger.ActorId, out _2);
			}
			break;
		}
		if (flag && _2 != null)
		{
			_0024iBb(_2);
			_1._0024qEb();
		}
	}

	private bool _0024jBb(LBBattleStatCondition _1, BattleActorChar _1, out IBattleStatWithCondInfo _1)
	{
		_1 = null;
		if (!_0024KBb(_1, _1))
		{
			return false;
		}
		_1 = _0024mBb(_1, _1);
		return true;
	}

	private bool _0024JBb(LBBattleStatCondition _1, BattleActorChar _1, out IBattleStatWithCondInfo _1)
	{
		_1 = null;
		if (!_0024lBb(_1, _1))
		{
			return false;
		}
		_1 = _0024mBb(_1, _1);
		return true;
	}

	private bool _0024kBb(LBBattleStatCondition _1, int _1, int _1, out IBattleStatWithCondInfo _1)
	{
		_1 = null;
		if (!_0024LBb(_1, _1))
		{
			return false;
		}
		BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = new BattleStatWithCondForActorInfo(_1._0024pEb());
		battleStatWithCondForActorInfo.m_characterId = _1;
		battleStatWithCondForActorInfo.m_actorId = _1;
		_1 = battleStatWithCondForActorInfo;
		return true;
	}

	private bool _0024KBb(LBBattleStatCondition _1, BattleActorChar _1)
	{
		if (!_1._0024NeC())
		{
			return false;
		}
		RepeatedField<int> p = _1._0024OEb().P1;
		if (p.Count > 0 && p.get_Item(0) != 0)
		{
			foreach (IBattleStatWithCondInfo item in _0024SW)
			{
				if (item._0024GCd() == _1._0024pEb() && item is BattleStatWithCondForActorInfo && (item as BattleStatWithCondForActorInfo).m_characterId == _1._0024QeC())
				{
					return false;
				}
			}
		}
		Grid2D grid2D = _1._0024pbC();
		foreach (GridPosition item2 in _1._0024OEb().P3)
		{
			if (item2._0024zH(grid2D))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024lBb(LBBattleStatCondition _1, BattleActorChar _1)
	{
		BattleTeamType battleTeamType = (BattleTeamType)_1._0024OEb().P1.get_Item(0);
		bool flag = _1._0024OEb().P2.Count > 0 && _1._0024OEb().P2.get_Item(0) != 0;
		if (_1._0024kbC() != battleTeamType)
		{
			return false;
		}
		if (!flag && _1._0024DbC() == BattleActorSourceType.Summon)
		{
			return false;
		}
		return true;
	}

	private bool _0024LBb(LBBattleStatCondition _1, int _1)
	{
		if (_1._0024OEb().P1.Contains(_1))
		{
			return true;
		}
		return false;
	}

	private BattleStatWithCondForActorInfo _0024mBb(LBBattleStatCondition _1, BattleActorChar _1)
	{
		return new BattleStatWithCondForActorInfo(_1._0024pEb())
		{
			m_characterId = _1._0024QeC(),
			m_actorId = _1._0024EbC(),
			m_turn = _0024KW._0024gUC(),
			m_location = _1._0024pbC()
		};
	}
}
