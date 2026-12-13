using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompStat(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompStat, IBattleCompBase, IBattleEventProcessor, IBattleStat
{
	private IBattleCompFightBase _0024NW;

	private IBattleCompRecord _0024oW;

	private IBattleActorContainer _0024OW;

	private IBattleCompFormationSetupBase _0024pW;

	private List<BattleActorDeadInfo> _0024PW = new List<BattleActorDeadInfo>();

	private List<BattleActorOnHitInfo> _0024qW = new List<BattleActorOnHitInfo>();

	private List<BattleActorOnHealInfo> _0024QW = new List<BattleActorOnHealInfo>();

	private readonly Dictionary<int, int> _0024rW = new Dictionary<int, int>();

	private readonly Dictionary<int, Dictionary<int, int>> _0024RW = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, Dictionary<int, int>> _0024sW = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<string, PlayerBattleStatistics> _0024SW = new Dictionary<string, PlayerBattleStatistics>();

	private readonly Dictionary<string, Dictionary<int, int>> _0024tW = new Dictionary<string, Dictionary<int, int>>();

	private readonly Dictionary<int, CampBattleStatistics> _0024TW = new Dictionary<int, CampBattleStatistics>();

	private readonly Dictionary<int, NpcBattleStatistics> _0024uW = new Dictionary<int, NpcBattleStatistics>();

	private List<ActorHpRemainWhenBattleEnd> _0024UW = new List<ActorHpRemainWhenBattleEnd>();

	private List<LBBattleStatCondition> _0024vW = new List<LBBattleStatCondition>();

	private List<IBattleStatWithCondInfo> _0024VW = new List<IBattleStatWithCondInfo>();

	private int _0024wW;

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024NW = m_owner._0024TCd();
		_0024oW = m_owner._0024vCd();
		_0024OW = m_owner._0024rCd();
		_0024pW = m_owner._0024RCd();
		_0024xbb();
		m_owner._0024wCd()._0024TBd((BattleActorChar battleActorChar) =>
		{
			CharacterBattleStatistics characterBattleStatistics = _0024Zbb(battleActorChar);
			if (characterBattleStatistics != null)
			{
				characterBattleStatistics.TreasureBoxes++;
			}
		});
		return true;
	}

	public void _0024xbb()
	{
		foreach (int battleStatCondId in m_compBasicCtx._0024dDC().BattleStatCondIds)
		{
			_0024jBb(battleStatCondId);
		}
	}

	public void _0024KUC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024eBb(_1);
			break;
		case BattleEventType.BattleEventType_OnBattleCampStart:
			_0024ybb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			_0024EBb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			_0024Xbb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorOnHeal:
			_0024BBb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			_0024fBb(_1);
			break;
		case BattleEventType.BattleEventType_OnWin:
			_0024DBb(_1);
			break;
		case BattleEventType.BattleEventType_OnLose:
			_0024dBb(_1);
			break;
		case BattleEventType.BattleEventType_CooperateDefend:
			_0024FBb(_1);
			break;
		case BattleEventType.BattleEventType_CooperateAttack:
			_0024gBb(_1);
			break;
		case BattleEventType.BattleEventType_UseSkill:
			_0024GBb(_1);
			break;
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
			_0024hBb(_1);
			break;
		case BattleEventType.BattleEventType_BufAttach:
			_0024HBb(_1);
			break;
		case BattleEventType.BattleEventType_OnGuardAttackTrigger:
			_0024iBb(_1);
			break;
		case BattleEventType.BattleEventType_SouShen_Milling:
			_0024IBb(_1);
			break;
		}
		foreach (LBBattleStatCondition item in _0024vW)
		{
			_0024kBb(_1, item);
		}
	}

	public int _0024Pgd(int _1, List<int> _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_attackActor != null && _1 == (int)BattleCampHelper._0024Aeb(item.m_attackActor._0024gFC()) && _1.Contains(item.m_deadActor._0024QFC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024qgd(BattleTeamType _1, Func<BattleActorChar, bool> _1 = null)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_deadActor._0024gFC() == _1 && (_1 == null || _1(item.m_deadActor)))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024Qgd(BattleTeamType _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_deadActor._0024gFC() == _1 && (_1 || item.m_deadActor._0024ZfC() != BattleActorSourceType.Summon))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024rgd(BattleTeamType _1, bool _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_deadActor._0024gFC() == _1 && (_1 || item.m_deadActor._0024ZfC() != BattleActorSourceType.Summon) && (_1 || !item.m_deadActor._0024JIC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024Rgd(BattleCamp _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (BattleCampHelper._0024Aeb(item.m_deadActor._0024gFC()) == _1 && (_1 || item.m_deadActor._0024ZfC() != BattleActorSourceType.Summon))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024sgd(Func<BattleActorChar, bool> _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (_1(item.m_deadActor))
			{
				num++;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024Sgd(ControllerId _1)
	{
		List<int> list = null;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			BattleActorChar deadActor = item.m_deadActor;
			if (deadActor._0024GFC()._0024oHA() == _1 && deadActor._0024ZfC() == BattleActorSourceType.Formation)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_deadActor._0024MIC());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return list;
	}

	public bool _0024tgd(int _1)
	{
		return _0024PW.Exists((BattleActorDeadInfo battleActorDeadInfo) => battleActorDeadInfo.m_deadActor._0024AFC() == _1);
	}

	public bool _0024Tgd(int _1)
	{
		return _0024qW.Exists((BattleActorOnHitInfo battleActorOnHitInfo) => battleActorOnHitInfo.m_actor._0024AFC() == _1 && (battleActorOnHitInfo.m_damageInfo.m_damageFlag & 0x20) != 0);
	}

	public void _0024ugd(int _1)
	{
		if (_0024rW.ContainsKey(_1))
		{
			_0024rW.get_Item(_1)++;
		}
		else
		{
			_0024rW.Add(_1, 1);
		}
	}

	public bool _0024Ugd(List<int> _1, int _1)
	{
		int num = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			int value = 0;
			if (_0024rW.TryGetValue(_1.get_Item(i), out value))
			{
				num += value;
			}
		}
		return num >= _1;
	}

	public int _0024vgd(int _1)
	{
		_0024rW.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024Vgd(int _1)
	{
		if (_0024rW.ContainsKey(_1))
		{
			_0024rW.Remove(_1);
		}
	}

	public void _0024wgd(int _1, int _1, int _1)
	{
		if (!_0024RW.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024RW.Add(_1, value);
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

	public int _0024Wgd(int _1, int _1)
	{
		if (_1 != 0)
		{
			if (!_0024RW.TryGetValue(_1, out var value))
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
		foreach (KeyValuePair<int, Dictionary<int, int>> item in _0024RW)
		{
			int value3 = 0;
			if (item.Value.TryGetValue(_1, out value3))
			{
				num += value3;
			}
		}
		return num;
	}

	public void _0024xgd(int _1, int _1, int _1)
	{
		if (!_0024sW.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024sW.Add(_1, value);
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

	public int _0024Xgd(int _1, int _1)
	{
		if (_1 != 0)
		{
			if (!_0024sW.TryGetValue(_1, out var value))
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
		foreach (KeyValuePair<int, Dictionary<int, int>> item in _0024sW)
		{
			int value3 = 0;
			if (item.Value.TryGetValue(_1, out value3))
			{
				num += value3;
			}
		}
		return num;
	}

	public List<int> _0024ygd()
	{
		List<int> list = new List<int>();
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_attackActor != null && item.m_attackActor._0024gFC()._0024iyA())
			{
				list.Add(item.m_deadActor._0024MIC());
			}
		}
		return list;
	}

	public int _0024Ygd(List<int> _1, bool _1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_deadActor._0024gFC()._0024IyA() && (_1 || item.m_deadActor.MasterID <= 0 || item.m_deadActor.Master == null || item.m_deadActor.Master._0024LIC()) && (_1.Count == 0 || _1.Contains(item.m_deadActor._0024MIC())))
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<string, PlayerBattleStatistics> _0024zgd()
	{
		return _0024SW;
	}

	public Dictionary<int, NpcBattleStatistics> _0024Zgd()
	{
		return _0024uW;
	}

	public void _0024aGd(int _1)
	{
		if (_1 > _0024wW)
		{
			_0024wW = _1;
		}
	}

	public int _0024AGd()
	{
		return _0024wW;
	}

	public int _0024wed(string _1)
	{
		return _0024SW._0024Seb(_1);
	}

	public int _0024Wed(string _1)
	{
		return _0024SW._0024teb(_1);
	}

	public IEnumerable<BattleActorChar> _0024xed()
	{
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			yield return item.m_deadActor;
		}
	}

	public int _0024bGd(int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024OW._0024qUC())
		{
			if (item._0024AFC() == _1)
			{
				CharacterBattleStatistics characterBattleStatistics = _0024Zbb(item);
				if (characterBattleStatistics != null)
				{
					num += characterBattleStatistics.LastTurnBeDamaged;
				}
			}
		}
		return num;
	}

	public bool _0024BGd(ControllerId _1)
	{
		foreach (BattleActorChar item in _0024OW._0024qUC())
		{
			if (item._0024GFC()._0024oHA() == _1)
			{
				CharacterBattleStatistics characterBattleStatistics = _0024Zbb(item);
				if (characterBattleStatistics != null && characterBattleStatistics.BeDamaged > 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public Dictionary<int, int> _0024cGd(ControllerId _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleActorOnHitInfo item in _0024qW)
		{
			DamageInfo damageInfo = item.m_damageInfo;
			if (damageInfo.m_srcActor != null && damageInfo.m_srcActor._0024GFC()._0024oHA() == _1 && damageInfo.m_sourceInfo != null && damageInfo.m_sourceInfo.m_srcType == DamageSourceType.Skill)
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

	public int _0024CGd(ControllerId _1)
	{
		int num = 0;
		foreach (BattleActorOnHealInfo item in _0024QW)
		{
			HealInfo healInfo = item.m_healInfo;
			if (healInfo.m_srcActor._0024GFC()._0024oHA() == _1)
			{
				num += healInfo.m_heal;
			}
		}
		return num;
	}

	public bool _0024dGd(BattleActorChar _1, out int _1, out int _1)
	{
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(_1);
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

	public int _0024DGd(ControllerId _1, int _1, int _1)
	{
		string text = _0024pW._0024BXC(_1);
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return _0024SW._0024Teb(text, _1, _1);
	}

	public int _0024eGd(BattleActorChar _1)
	{
		return _0024Zbb(_1)?.BossDamgage ?? 0;
	}

	public int _0024EGd(ControllerId _1, int _1, int _1)
	{
		string text = _0024pW._0024BXC(_1);
		if (string.IsNullOrEmpty(text) || !_0024tW.TryGetValue(text, out var value))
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

	public BattleActorDeadInfo _0024fGd(int _1)
	{
		foreach (BattleActorDeadInfo item in _0024PW)
		{
			if (item.m_deadActor != null && item.m_deadActor._0024MIC() == _1)
			{
				return item;
			}
		}
		return null;
	}

	private void _0024Xbb(BattleEvent _1)
	{
		BattleEventOnActorOnHit battleEventOnActorOnHit = _1 as BattleEventOnActorOnHit;
		BattleActorOnHitInfo item = new BattleActorOnHitInfo
		{
			m_actor = battleEventOnActorOnHit.Actor,
			m_damageInfo = battleEventOnActorOnHit.DamageInfo
		};
		_0024qW.Add(item);
		_0024zbb(_1);
	}

	private void _0024ybb(BattleEvent _1)
	{
		foreach (BattleActorChar item in _0024OW._0024qUC())
		{
			CharacterBattleStatistics characterBattleStatistics = _0024Zbb(item);
			if (characterBattleStatistics != null)
			{
				characterBattleStatistics.LastTurnBeDamaged = characterBattleStatistics.CurTurnBeDamaged;
				characterBattleStatistics.CurTurnBeDamaged = 0;
			}
		}
	}

	private static BattleActorChar _0024Ybb(BattleActorBase _1)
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

	private void _0024zbb(BattleEvent _1)
	{
		DamageInfo damageInfo = (_1 as BattleEventOnActorOnHit).DamageInfo;
		BattleActorChar battleActorChar = _0024Ybb(damageInfo.m_destActor);
		BattleActorChar battleActorChar2 = _0024Ybb(damageInfo.m_srcActor);
		if (battleActorChar2 != null && battleActorChar2.MasterID > 0 && battleActorChar2.Master != null && !battleActorChar2.Master._0024LIC())
		{
			battleActorChar2 = battleActorChar2.Master;
		}
		if (battleActorChar != null && battleActorChar2 != null && battleActorChar._0024UJC() == battleActorChar2._0024UJC())
		{
			return;
		}
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.BeDamaged += damageInfo.AllDamage;
			characterBattleStatistics.CurTurnBeDamaged += damageInfo.AllDamage;
			if ((damageInfo.m_damageFlag & 2) != 0)
			{
				characterBattleStatistics.Dodge++;
			}
		}
		CharacterBattleStatistics characterBattleStatistics2 = _0024Zbb(battleActorChar2);
		if (characterBattleStatistics2 == null)
		{
			return;
		}
		characterBattleStatistics2.Damage += damageInfo.AllDamage;
		if (battleActorChar != null && battleActorChar._0024Hi())
		{
			characterBattleStatistics2.BossDamgage += damageInfo.AllDamage;
			string text = _0024pW._0024BXC(battleActorChar2._0024UJC());
			if (!battleActorChar2._0024IIC() && !string.IsNullOrEmpty(text))
			{
				if (!_0024tW.TryGetValue(text, out var value))
				{
					value = new Dictionary<int, int>();
					_0024tW.Add(text, value);
				}
				int key = _0024NW._0024izC();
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
		int key2 = _0024NW._0024izC();
		if (characterBattleStatistics2.TurnDamageDict.ContainsKey(key2))
		{
			characterBattleStatistics2.TurnDamageDict.get_Item(key2) += damageInfo.AllDamage;
		}
		else
		{
			characterBattleStatistics2.TurnDamageDict.set_Item(key2, damageInfo.AllDamage);
		}
	}

	private CharacterBattleStatistics _0024Zbb(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return null;
		}
		int num = _1._0024MIC();
		int num2 = ((_1.Master != null) ? _1.Master._0024MIC() : 0);
		if (num2 == num)
		{
			num2 = 0;
		}
		if (_1._0024IIC())
		{
			CharacterBattleStatistics characterBattleStatistics = _0024bBb(_1);
			if (characterBattleStatistics != null && characterBattleStatistics.MasterCharId == 0)
			{
				characterBattleStatistics.MasterCharId = num2;
			}
			_0024ABb(characterBattleStatistics, _1);
			return characterBattleStatistics;
		}
		ControllerId controllerId = _1._0024UJC();
		if (controllerId == ControllerId.ControllerId_None)
		{
			return null;
		}
		string text = _0024pW._0024BXC(controllerId);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		CharacterBattleStatistics characterBattleStatistics2 = _0024aBb(text, num, num2);
		_0024ABb(characterBattleStatistics2, _1);
		return characterBattleStatistics2;
	}

	private CharacterBattleStatistics _0024aBb(string _1, int _1, int _1)
	{
		if (!_0024SW.TryGetValue(_1, out var value))
		{
			value = new PlayerBattleStatistics();
			_0024SW.Add(_1, value);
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

	private static void _0024ABb(CharacterBattleStatistics _1, BattleActorChar _1)
	{
		if (_1 != null && _1 != null)
		{
			if (_1.SkinId == 0)
			{
				_1.SkinId = _1._0024NIC();
			}
			if (_1.Star == 0)
			{
				_1.Star = _1._0024BFC();
			}
			if (_1.Level == 0)
			{
				_1.Level = _1._0024bFC();
			}
		}
	}

	private CharacterBattleStatistics _0024bBb(BattleActorChar _1)
	{
		if (!m_compBasicCtx._0024dDC().IsOpenNpcStatistics)
		{
			return null;
		}
		int charId = _1._0024MIC();
		int actorId = _1._0024AFC();
		if (!_0024uW.TryGetValue(charId, out var value))
		{
			value = new NpcBattleStatistics();
			_0024uW.Add(charId, value);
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

	public CampBattleStatistics _0024FGd(int _1)
	{
		if (_0024TW.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	private void _0024BBb(BattleEvent _1)
	{
		BattleEventOnActorOnHeal battleEventOnActorOnHeal = _1 as BattleEventOnActorOnHeal;
		BattleActorOnHealInfo item = new BattleActorOnHealInfo
		{
			m_actor = battleEventOnActorOnHeal.Actor,
			m_healInfo = battleEventOnActorOnHeal.HealInfo
		};
		_0024QW.Add(item);
		_0024cBb(_1);
	}

	private void _0024cBb(BattleEvent _1)
	{
		HealInfo healInfo = (_1 as BattleEventOnActorOnHeal).HealInfo;
		BattleActorChar battleActorChar = _0024Ybb(healInfo.m_srcActor);
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.Heal += healInfo.m_heal;
			characterBattleStatistics.HealNum++;
		}
	}

	private void _0024CBb(BattleActorChar _1)
	{
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(_1);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.TreasureBoxes++;
		}
	}

	private void _0024dBb(BattleEvent _1)
	{
		foreach (PlayerBattleStatistics value in _0024SW.Values)
		{
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
			{
				chacterBattleStatisticsInfo.TreasureBoxes = 0;
			}
		}
		_0024gGd();
	}

	private void _0024DBb(BattleEvent _1)
	{
		_0024gGd();
	}

	private void _0024eBb(BattleEvent _1)
	{
		_0024gGd();
	}

	private void _0024EBb(BattleEvent _1)
	{
		_0024gGd();
	}

	public void _0024gGd()
	{
		_0024UW.Clear();
		foreach (BattleActorChar item2 in _0024OW._0024qUC())
		{
			ActorHpRemainWhenBattleEnd item = new ActorHpRemainWhenBattleEnd
			{
				ActorId = item2._0024AFC(),
				CharId = item2._0024MIC(),
				HpRemainPercent = item2.GetHpPercent(),
				HpRemainValue = item2.GetCurrHp(),
				SourceType = (int)item2._0024ZfC(),
				BattleTeamType = (int)item2._0024gFC()
			};
			_0024UW.Add(item);
		}
	}

	public List<ActorHpRemainWhenBattleEnd> _0024GGd()
	{
		return _0024UW;
	}

	private void _0024fBb(BattleEvent _1)
	{
		BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
		BattleActorChar deadActor = battleEventOnActorDie.DeadActor;
		BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
		BattleActorChar statDeadActor = _0024Ybb(deadActor);
		BattleActorChar battleActorChar = _0024Ybb(attackActor);
		DamageSourceInfo damageSourceInfo = battleEventOnActorDie.DamageSourceInfo;
		BattleActorDeadInfo battleActorDeadInfo = new BattleActorDeadInfo
		{
			m_deadActor = deadActor,
			m_attackActor = attackActor,
			m_deadTurn = _0024NW._0024izC(),
			m_killSourceInfo = damageSourceInfo
		};
		bool flag = statDeadActor != null && _0024PW.Exists((BattleActorDeadInfo battleActorDeadInfo2) => _0024Ybb(battleActorDeadInfo2.m_deadActor) == statDeadActor);
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.KillEnemies++;
			if (statDeadActor != null && statDeadActor.Master == null && !flag)
			{
				characterBattleStatistics.KillCharacterEnemies++;
			}
			int key = _0024NW._0024izC();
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
			characterBattleStatistics = _0024Zbb(_0024Ybb(attackActor.Master));
			if (characterBattleStatistics != null && statDeadActor != null && statDeadActor.Master == null && !flag)
			{
				characterBattleStatistics.KillCharacterEnemies++;
			}
		}
		CharacterBattleStatistics characterBattleStatistics2 = ((statDeadActor != null && statDeadActor.Master != null && statDeadActor.Master._0024MIC() == statDeadActor._0024MIC()) ? null : _0024Zbb(statDeadActor));
		if (characterBattleStatistics2 != null)
		{
			characterBattleStatistics2.DeadTurn = _0024NW._0024izC() + 1;
			BattleActorChar battleActorChar2 = battleActorChar;
			if (battleActorChar2 == null && attackActor != null && attackActor.Master != null)
			{
				battleActorChar2 = _0024Ybb(attackActor.Master);
			}
			if (battleActorChar2 != null && battleActorChar2.Master != null)
			{
				BattleActorChar battleActorChar3 = _0024Ybb(battleActorChar2.Master);
				if (battleActorChar3 != null)
				{
					battleActorChar2 = battleActorChar3;
				}
			}
			if (battleActorChar2 != null)
			{
				characterBattleStatistics2.KillerId = battleActorChar2._0024MIC();
			}
		}
		if (!_0024PW.Exists((BattleActorDeadInfo battleActorDeadInfo2) => battleActorDeadInfo2.m_deadActor == deadActor))
		{
			_0024PW.Add(battleActorDeadInfo);
			if (battleActorDeadInfo.m_attackActor != null && battleActorDeadInfo.m_attackActor._0024gFC()._0024iyA())
			{
				int item = battleActorDeadInfo.m_deadActor._0024MIC();
				if (!_0024oW._0024XAd().m_attackerKillEnemyList.Contains(item))
				{
					_0024oW._0024XAd().m_attackerKillEnemyList.Add(item);
				}
			}
		}
		else
		{
			DebugUtility._0024rdb("deadInfo duplicate");
		}
	}

	private void _0024FBb(BattleEvent _1)
	{
		BattleActorChar actor = (_1 as BattleEventOnActorOnCooperateDefend).Actor;
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(actor);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.Guard++;
		}
		if (actor._0024GFC() != null)
		{
			BattleCamp battleCamp = actor._0024GFC()._0024NHA();
			if (!_0024TW.TryGetValue((int)battleCamp, out var value))
			{
				value = new CampBattleStatistics();
				_0024TW.Add((int)battleCamp, value);
			}
			DebugUtility._0024qdb("OnEventActorCooperateDefend trigger {0}", (int)battleCamp);
			value.GuardTriggerTimes++;
		}
	}

	private void _0024gBb(BattleEvent _1)
	{
		BattleActorChar actor = (_1 as BattleEventOnActorOnCooperateAttack).Actor;
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(actor);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.CooperateAttack++;
		}
	}

	private void _0024GBb(BattleEvent _1)
	{
		BattleEventOnActorUseSkill obj = _1 as BattleEventOnActorUseSkill;
		BattleActorChar actor = obj.Actor;
		int skillId = obj.SkillId;
		CharacterBattleStatistics characterBattleStatistics = _0024Zbb(actor);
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

	private void _0024hBb(BattleEvent _1)
	{
		BattleActorChar actor = (_1 as BattleEventOnActorEnterBattle).Actor;
		BattleCamp battleCamp = actor._0024GFC()._0024NHA();
		if (!_0024TW.TryGetValue((int)battleCamp, out var value))
		{
			value = new CampBattleStatistics();
			_0024TW.Add((int)battleCamp, value);
		}
		List<BattleTeamBase> list = _0024OW._0024JUC();
		int num = 0;
		foreach (BattleTeamBase item in list)
		{
			if (item._0024NHA() != battleCamp)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024JHA())
			{
				if (item2._0024ZfC() == BattleActorSourceType.Summon && !item2._0024MFC() && (item2._0024aFC() == BattleActorType.Npc || item2._0024aFC() == BattleActorType.Player))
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
			value.PlacedFacilityActorIdSet.Add(actor._0024AFC());
		}
	}

	private void _0024HBb(BattleEvent _1)
	{
	}

	private void _0024iBb(BattleEvent _1)
	{
		BattleCamp battleCamp = (_1 as BattleEventOnGuardAttackTrigger).Actor._0024GFC()._0024NHA();
		if (!_0024TW.TryGetValue((int)battleCamp, out var value))
		{
			value = new CampBattleStatistics();
			_0024TW.Add((int)battleCamp, value);
		}
		DebugUtility._0024qdb("OnEventGuardAttackTrigger trigger {0}", (int)battleCamp);
		int key = _0024NW._0024izC();
		if (value.GuardAttackTriggerTimesPerTurn.ContainsKey(key))
		{
			value.GuardAttackTriggerTimesPerTurn.get_Item(key)++;
		}
		else
		{
			value.GuardAttackTriggerTimesPerTurn.set_Item(key, 1);
		}
	}

	private void _0024IBb(BattleEvent _1)
	{
		if (_1 is BattleEventOnSouShenMilling battleEventOnSouShenMilling)
		{
			BattleCamp battleCamp = ControllerIdHelper._0024deb(battleEventOnSouShenMilling.ControllerId);
			if (!_0024TW.TryGetValue((int)battleCamp, out var value))
			{
				value = new CampBattleStatistics();
				_0024TW.Add((int)battleCamp, value);
			}
			DebugUtility._0024qdb("OnEventSouShenMilling trigger {0}", (int)battleCamp);
			value.MillingCardCount++;
		}
	}

	public List<IBattleStatWithCondInfo> _0024hGd()
	{
		return _0024VW;
	}

	public List<BattleActorOnHitInfo> _0024HGd()
	{
		return _0024qW;
	}

	public List<BattleActorOnHealInfo> _0024iGd()
	{
		return _0024QW;
	}

	private void _0024jBb(int _1)
	{
		if (!_0024vW.Exists((LBBattleStatCondition lBBattleStatCondition) => lBBattleStatCondition._0024QEb() == _1))
		{
			LBBattleStatCondition item = new LBBattleStatCondition(_1);
			_0024vW.Add(item);
		}
	}

	private void _0024JBb(IBattleStatWithCondInfo _1)
	{
		_0024VW.Add(_1);
	}

	private void _0024kBb(BattleEvent _1, LBBattleStatCondition _1)
	{
		if (!_1._0024SEb())
		{
			return;
		}
		bool flag = false;
		IBattleStatWithCondInfo _2 = null;
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnActorMove:
			if (_1._0024rEb() == BattleStatCondType.BattleStatCondType_PlayerActorReachPosition)
			{
				BattleEventOnActorMove battleEventOnActorMove = _1 as BattleEventOnActorMove;
				flag = _0024KBb(_1, battleEventOnActorMove.Actor, out _2);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (_1._0024rEb() == BattleStatCondType.BattleStatCondType_TeamActorDead)
			{
				BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
				flag = _0024lBb(_1, battleEventOnActorDie.DeadActor, out _2);
			}
			break;
		case BattleEventType.BattleEventType_FacilitieTrigger:
			if (_1._0024rEb() == BattleStatCondType.BattleStatCondType_FacilitieTrigger)
			{
				BattleEventFacilitieTrigger battleEventFacilitieTrigger = _1 as BattleEventFacilitieTrigger;
				flag = _0024LBb(_1, battleEventFacilitieTrigger.CharacterId, battleEventFacilitieTrigger.ActorId, out _2);
			}
			break;
		}
		if (flag && _2 != null)
		{
			_0024JBb(_2);
			_1._0024REb();
		}
	}

	private bool _0024KBb(LBBattleStatCondition _1, BattleActorChar _1, out IBattleStatWithCondInfo _1)
	{
		_1 = null;
		if (!_0024mBb(_1, _1))
		{
			return false;
		}
		_1 = _0024NBb(_1, _1);
		return true;
	}

	private bool _0024lBb(LBBattleStatCondition _1, BattleActorChar _1, out IBattleStatWithCondInfo _1)
	{
		_1 = null;
		if (!_0024MBb(_1, _1))
		{
			return false;
		}
		_1 = _0024NBb(_1, _1);
		return true;
	}

	private bool _0024LBb(LBBattleStatCondition _1, int _1, int _1, out IBattleStatWithCondInfo _1)
	{
		_1 = null;
		if (!_0024nBb(_1, _1))
		{
			return false;
		}
		BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = new BattleStatWithCondForActorInfo(_1._0024QEb());
		battleStatWithCondForActorInfo.m_characterId = _1;
		battleStatWithCondForActorInfo.m_actorId = _1;
		_1 = battleStatWithCondForActorInfo;
		return true;
	}

	private bool _0024mBb(LBBattleStatCondition _1, BattleActorChar _1)
	{
		if (!_1._0024jIC())
		{
			return false;
		}
		RepeatedField<int> p = _1._0024qEb().P1;
		if (p.Count > 0 && p.get_Item(0) != 0)
		{
			foreach (IBattleStatWithCondInfo item in _0024VW)
			{
				if (item._0024Ihd() == _1._0024QEb() && item is BattleStatWithCondForActorInfo && (item as BattleStatWithCondForActorInfo).m_characterId == _1._0024MIC())
				{
					return false;
				}
			}
		}
		Grid2D grid2D = _1._0024lFC();
		foreach (GridPosition item2 in _1._0024qEb().P3)
		{
			if (item2._0024ZH(grid2D))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024MBb(LBBattleStatCondition _1, BattleActorChar _1)
	{
		BattleTeamType battleTeamType = (BattleTeamType)_1._0024qEb().P1.get_Item(0);
		bool flag = _1._0024qEb().P2.Count > 0 && _1._0024qEb().P2.get_Item(0) != 0;
		if (_1._0024gFC() != battleTeamType)
		{
			return false;
		}
		if (!flag && _1._0024ZfC() == BattleActorSourceType.Summon)
		{
			return false;
		}
		return true;
	}

	private bool _0024nBb(LBBattleStatCondition _1, int _1)
	{
		if (_1._0024qEb().P1.Contains(_1))
		{
			return true;
		}
		return false;
	}

	private BattleStatWithCondForActorInfo _0024NBb(LBBattleStatCondition _1, BattleActorChar _1)
	{
		return new BattleStatWithCondForActorInfo(_1._0024QEb())
		{
			m_characterId = _1._0024MIC(),
			m_actorId = _1._0024AFC(),
			m_turn = _0024NW._0024izC(),
			m_location = _1._0024lFC()
		};
	}
}
