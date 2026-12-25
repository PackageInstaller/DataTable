using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompStat(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompStat, IBattleCompBase, IBattleEventProcessor, IBattleStat
{
	private IBattleCompFightBase _0024ex;

	private IBattleCompRecord _0024Ex;

	private IBattleActorContainer _0024fx;

	private IBattleCompFormationSetupBase _0024Fx;

	private List<BattleActorDeadInfo> _0024gx = new List<BattleActorDeadInfo>();

	private List<BattleActorOnHitInfo> _0024Gx = new List<BattleActorOnHitInfo>();

	private List<BattleActorOnHealInfo> _0024hx = new List<BattleActorOnHealInfo>();

	private readonly Dictionary<int, int> _0024Hx = new Dictionary<int, int>();

	private readonly Dictionary<int, Dictionary<int, int>> _0024ix = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, Dictionary<int, int>> _0024Ix = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<string, PlayerBattleStatistics> _0024jx = new Dictionary<string, PlayerBattleStatistics>();

	private readonly Dictionary<string, Dictionary<int, int>> _0024Jx = new Dictionary<string, Dictionary<int, int>>();

	private readonly Dictionary<int, CampBattleStatistics> _0024kx = new Dictionary<int, CampBattleStatistics>();

	private readonly Dictionary<int, NpcBattleStatistics> _0024Kx = new Dictionary<int, NpcBattleStatistics>();

	private List<ActorHpRemainWhenBattleEnd> _0024lx = new List<ActorHpRemainWhenBattleEnd>();

	private List<LBBattleStatCondition> _0024Lx = new List<LBBattleStatCondition>();

	private List<IBattleStatWithCondInfo> _0024mx = new List<IBattleStatWithCondInfo>();

	private int _0024Mx;

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024ex = m_owner._0024VDd();
		_0024Ex = m_owner._0024xDd();
		_0024fx = m_owner._0024tDd();
		_0024Fx = m_owner._0024TDd();
		_0024ccb();
		m_owner._0024yDd()._0024UCd((BattleActorChar p1) =>
		{
			CharacterBattleStatistics characterBattleStatistics = _0024Ecb(p1);
			if (characterBattleStatistics != null)
			{
				characterBattleStatistics.TreasureBoxes++;
			}
		});
		return true;
	}

	public void _0024ccb()
	{
		foreach (int battleStatCondId in m_compBasicCtx._0024yeC().BattleStatCondIds)
		{
			_0024ocb(battleStatCondId);
		}
	}

	public void _0024lVC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024jcb(p1);
			break;
		case BattleEventType.BattleEventType_OnBattleCampStart:
			_0024dcb(p1);
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			_0024Jcb(p1);
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			_0024Ccb(p1);
			break;
		case BattleEventType.BattleEventType_OnActorOnHeal:
			_0024Gcb(p1);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			_0024kcb(p1);
			break;
		case BattleEventType.BattleEventType_OnWin:
			_0024Icb(p1);
			break;
		case BattleEventType.BattleEventType_OnLose:
			_0024icb(p1);
			break;
		case BattleEventType.BattleEventType_CooperateDefend:
			_0024Kcb(p1);
			break;
		case BattleEventType.BattleEventType_CooperateAttack:
			_0024lcb(p1);
			break;
		case BattleEventType.BattleEventType_UseSkill:
			_0024Lcb(p1);
			break;
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
			_0024mcb(p1);
			break;
		case BattleEventType.BattleEventType_BufAttach:
			_0024Mcb(p1);
			break;
		case BattleEventType.BattleEventType_OnGuardAttackTrigger:
			_0024ncb(p1);
			break;
		case BattleEventType.BattleEventType_SouShen_Milling:
			_0024Ncb(p1);
			break;
		}
		foreach (LBBattleStatCondition item in _0024Lx)
		{
			_0024pcb(p1, item);
		}
	}

	public int _0024Rhd(int p1, List<int> p2)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_attackActor != null && p1 == (int)BattleCampHelper._0024gEb(item.m_attackActor._0024BGC()) && p2.Contains(item.m_deadActor._0024mGC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024shd(BattleTeamType p1, Func<BattleActorChar, bool> p2 = null)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_deadActor._0024BGC() == p1 && (p2 == null || p2(item.m_deadActor)))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024Shd(BattleTeamType p1, bool p2)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_deadActor._0024BGC() == p1 && (p2 || item.m_deadActor._0024vgC() != BattleActorSourceType.Summon))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024thd(BattleTeamType p1, bool p2, bool p3)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_deadActor._0024BGC() == p1 && (p2 || item.m_deadActor._0024vgC() != BattleActorSourceType.Summon) && (p3 || !item.m_deadActor._0024FJC()))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024Thd(BattleCamp p1, bool p2)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (BattleCampHelper._0024gEb(item.m_deadActor._0024BGC()) == p1 && (p2 || item.m_deadActor._0024vgC() != BattleActorSourceType.Summon))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024uhd(Func<BattleActorChar, bool> p1)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (p1(item.m_deadActor))
			{
				num++;
			}
		}
		return num;
	}

	public IEnumerable<int> _0024Uhd(ControllerId p1)
	{
		List<int> list = null;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			BattleActorChar deadActor = item.m_deadActor;
			if (deadActor._0024cGC()._0024CiA() == p1 && deadActor._0024vgC() == BattleActorSourceType.Formation)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.Add(item.m_deadActor._0024IJC());
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyInts;
		}
		return list;
	}

	public bool _0024vhd(int p1)
	{
		return _0024gx.Exists((BattleActorDeadInfo battleActorDeadInfo) => battleActorDeadInfo.m_deadActor._0024wgC() == p1);
	}

	public bool _0024Vhd(int p1)
	{
		return _0024Gx.Exists((BattleActorOnHitInfo battleActorOnHitInfo) => battleActorOnHitInfo.m_actor._0024wgC() == p1 && (battleActorOnHitInfo.m_damageInfo.m_damageFlag & 0x20) != 0);
	}

	public void _0024whd(int p1)
	{
		if (_0024Hx.ContainsKey(p1))
		{
			_0024Hx.get_Item(p1)++;
		}
		else
		{
			_0024Hx.Add(p1, 1);
		}
	}

	public bool _0024Whd(List<int> p1, int p2)
	{
		int num = 0;
		for (int i = 0; i < p1.Count; i++)
		{
			int value = 0;
			if (_0024Hx.TryGetValue(p1.get_Item(i), out value))
			{
				num += value;
			}
		}
		return num >= p2;
	}

	public int _0024xhd(int p1)
	{
		_0024Hx.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024Xhd(int p1)
	{
		if (_0024Hx.ContainsKey(p1))
		{
			_0024Hx.Remove(p1);
		}
	}

	public void _0024yhd(int p1, int p2, int p3)
	{
		if (!_0024ix.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024ix.Add(p1, value);
		}
		int value2 = 0;
		if (value.TryGetValue(p2, out value2))
		{
			value.set_Item(p2, value2 + p3);
		}
		else
		{
			value.Add(p2, p3);
		}
	}

	public int _0024Yhd(int p1, int p2)
	{
		if (p1 != 0)
		{
			if (!_0024ix.TryGetValue(p1, out var value))
			{
				return 0;
			}
			int value2 = 0;
			if (!value.TryGetValue(p2, out value2))
			{
				return 0;
			}
			return value2;
		}
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<int, int>> item in _0024ix)
		{
			int value3 = 0;
			if (item.Value.TryGetValue(p2, out value3))
			{
				num += value3;
			}
		}
		return num;
	}

	public void _0024zhd(int p1, int p2, int p3)
	{
		if (!_0024Ix.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024Ix.Add(p1, value);
		}
		int value2 = 0;
		if (value.TryGetValue(p2, out value2))
		{
			value.set_Item(p2, value2 + p3);
		}
		else
		{
			value.Add(p2, p3);
		}
	}

	public int _0024Zhd(int p1, int p2)
	{
		if (p1 != 0)
		{
			if (!_0024Ix.TryGetValue(p1, out var value))
			{
				return 0;
			}
			int value2 = 0;
			if (!value.TryGetValue(p2, out value2))
			{
				return 0;
			}
			return value2;
		}
		int num = 0;
		foreach (KeyValuePair<int, Dictionary<int, int>> item in _0024Ix)
		{
			int value3 = 0;
			if (item.Value.TryGetValue(p2, out value3))
			{
				num += value3;
			}
		}
		return num;
	}

	public List<int> _0024aHd()
	{
		List<int> list = new List<int>();
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_attackActor != null && item.m_attackActor._0024BGC()._0024cYA())
			{
				list.Add(item.m_deadActor._0024IJC());
			}
		}
		return list;
	}

	public int _0024AHd(List<int> p1, bool p2)
	{
		int num = 0;
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_deadActor._0024BGC()._0024CYA() && (p2 || item.m_deadActor.MasterID <= 0 || item.m_deadActor.Master == null || item.m_deadActor.Master._0024HJC()) && (p1.Count == 0 || p1.Contains(item.m_deadActor._0024IJC())))
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<string, PlayerBattleStatistics> _0024bHd()
	{
		return _0024jx;
	}

	public Dictionary<int, NpcBattleStatistics> _0024BHd()
	{
		return _0024Kx;
	}

	public void _0024cHd(int p1)
	{
		if (p1 > _0024Mx)
		{
			_0024Mx = p1;
		}
	}

	public int _0024CHd()
	{
		return _0024Mx;
	}

	public int _0024yfd(string p1)
	{
		return _0024jx._0024YEb(p1);
	}

	public int _0024Yfd(string p1)
	{
		return _0024jx._0024zEb(p1);
	}

	public IEnumerable<BattleActorChar> _0024zfd()
	{
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			yield return item.m_deadActor;
		}
	}

	public int _0024dHd(int p1)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024fx._0024QVC())
		{
			if (item._0024wgC() == p1)
			{
				CharacterBattleStatistics characterBattleStatistics = _0024Ecb(item);
				if (characterBattleStatistics != null)
				{
					num += characterBattleStatistics.LastTurnBeDamaged;
				}
			}
		}
		return num;
	}

	public bool _0024DHd(ControllerId p1)
	{
		foreach (BattleActorChar item in _0024fx._0024QVC())
		{
			if (item._0024cGC()._0024CiA() == p1)
			{
				CharacterBattleStatistics characterBattleStatistics = _0024Ecb(item);
				if (characterBattleStatistics != null && characterBattleStatistics.BeDamaged > 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public Dictionary<int, int> _0024eHd(ControllerId p1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleActorOnHitInfo item in _0024Gx)
		{
			DamageInfo damageInfo = item.m_damageInfo;
			if (damageInfo.m_srcActor != null && damageInfo.m_srcActor._0024cGC()._0024CiA() == p1 && damageInfo.m_sourceInfo != null && damageInfo.m_sourceInfo.m_srcType == DamageSourceType.Skill)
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

	public int _0024EHd(ControllerId p1)
	{
		int num = 0;
		foreach (BattleActorOnHealInfo item in _0024hx)
		{
			HealInfo healInfo = item.m_healInfo;
			if (healInfo.m_srcActor._0024cGC()._0024CiA() == p1)
			{
				num += healInfo.m_heal;
			}
		}
		return num;
	}

	public bool _0024fHd(BattleActorChar p1, out int p2, out int p3)
	{
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(p1);
		if (characterBattleStatistics == null)
		{
			p2 = 0;
			p3 = 0;
			return false;
		}
		p2 = characterBattleStatistics.Damage;
		p3 = characterBattleStatistics.MaxDamage;
		return true;
	}

	public int _0024FHd(ControllerId p1, int p2, int p3)
	{
		string text = _0024Fx._0024cYC(p1);
		if (string.IsNullOrEmpty(text))
		{
			return 0;
		}
		return _0024jx._0024ZEb(text, p2, p3);
	}

	public int _0024gHd(BattleActorChar p1)
	{
		return _0024Ecb(p1)?.BossDamgage ?? 0;
	}

	public int _0024GHd(ControllerId p1, int p2, int p3)
	{
		string text = _0024Fx._0024cYC(p1);
		if (string.IsNullOrEmpty(text) || !_0024Jx.TryGetValue(text, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> item in value)
		{
			if (item.Key >= p2 && item.Key <= p3)
			{
				num += item.Value;
			}
		}
		return num;
	}

	public BattleActorDeadInfo _0024hHd(int p1)
	{
		foreach (BattleActorDeadInfo item in _0024gx)
		{
			if (item.m_deadActor != null && item.m_deadActor._0024IJC() == p1)
			{
				return item;
			}
		}
		return null;
	}

	private void _0024Ccb(BattleEvent p1)
	{
		BattleEventOnActorOnHit battleEventOnActorOnHit = p1 as BattleEventOnActorOnHit;
		BattleActorOnHitInfo item = new BattleActorOnHitInfo
		{
			m_actor = battleEventOnActorOnHit.Actor,
			m_damageInfo = battleEventOnActorOnHit.DamageInfo
		};
		_0024Gx.Add(item);
		_0024ecb(p1);
	}

	private void _0024dcb(BattleEvent p1)
	{
		foreach (BattleActorChar item in _0024fx._0024QVC())
		{
			CharacterBattleStatistics characterBattleStatistics = _0024Ecb(item);
			if (characterBattleStatistics != null)
			{
				characterBattleStatistics.LastTurnBeDamaged = characterBattleStatistics.CurTurnBeDamaged;
				characterBattleStatistics.CurTurnBeDamaged = 0;
			}
		}
	}

	private static BattleActorChar _0024Dcb(BattleActorBase p1)
	{
		BattleActorChar battleActorChar = p1 as BattleActorChar;
		if (battleActorChar == null)
		{
			return null;
		}
		for (BattleActorChar battleActorChar2 = p1._0024aI(); battleActorChar2 != null; battleActorChar2 = battleActorChar._0024aI())
		{
			battleActorChar = battleActorChar2;
		}
		return battleActorChar;
	}

	private void _0024ecb(BattleEvent p1)
	{
		DamageInfo damageInfo = (p1 as BattleEventOnActorOnHit).DamageInfo;
		BattleActorChar battleActorChar = _0024Dcb(damageInfo.m_destActor);
		BattleActorChar battleActorChar2 = _0024Dcb(damageInfo.m_srcActor);
		if (battleActorChar2 != null && battleActorChar2.MasterID > 0 && battleActorChar2.Master != null && !battleActorChar2.Master._0024HJC())
		{
			battleActorChar2 = battleActorChar2.Master;
		}
		if (battleActorChar != null && battleActorChar2 != null && battleActorChar._0024sKC() == battleActorChar2._0024sKC())
		{
			return;
		}
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.BeDamaged += damageInfo.AllDamage;
			characterBattleStatistics.CurTurnBeDamaged += damageInfo.AllDamage;
			if ((damageInfo.m_damageFlag & 2) != 0)
			{
				characterBattleStatistics.Dodge++;
			}
		}
		CharacterBattleStatistics characterBattleStatistics2 = _0024Ecb(battleActorChar2);
		if (characterBattleStatistics2 == null)
		{
			return;
		}
		characterBattleStatistics2.Damage += damageInfo.AllDamage;
		if (battleActorChar != null && battleActorChar._0024Hi())
		{
			characterBattleStatistics2.BossDamgage += damageInfo.AllDamage;
			string text = _0024Fx._0024cYC(battleActorChar2._0024sKC());
			if (!battleActorChar2._0024EJC() && !string.IsNullOrEmpty(text))
			{
				if (!_0024Jx.TryGetValue(text, out var value))
				{
					value = new Dictionary<int, int>();
					_0024Jx.Add(text, value);
				}
				int key = _0024ex._0024jad();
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
		int key2 = _0024ex._0024jad();
		if (characterBattleStatistics2.TurnDamageDict.ContainsKey(key2))
		{
			characterBattleStatistics2.TurnDamageDict.get_Item(key2) += damageInfo.AllDamage;
		}
		else
		{
			characterBattleStatistics2.TurnDamageDict.set_Item(key2, damageInfo.AllDamage);
		}
	}

	private CharacterBattleStatistics _0024Ecb(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return null;
		}
		int num = p1._0024IJC();
		int num2 = ((p1.Master != null) ? p1.Master._0024IJC() : 0);
		if (num2 == num)
		{
			num2 = 0;
		}
		if (p1._0024EJC())
		{
			CharacterBattleStatistics characterBattleStatistics = _0024gcb(p1);
			if (characterBattleStatistics != null && characterBattleStatistics.MasterCharId == 0)
			{
				characterBattleStatistics.MasterCharId = num2;
			}
			_0024Fcb(characterBattleStatistics, p1);
			return characterBattleStatistics;
		}
		ControllerId controllerId = p1._0024sKC();
		if (controllerId == ControllerId.ControllerId_None)
		{
			return null;
		}
		string text = _0024Fx._0024cYC(controllerId);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		CharacterBattleStatistics characterBattleStatistics2 = _0024fcb(text, num, num2);
		_0024Fcb(characterBattleStatistics2, p1);
		return characterBattleStatistics2;
	}

	private CharacterBattleStatistics _0024fcb(string p1, int p2, int p3)
	{
		if (!_0024jx.TryGetValue(p1, out var value))
		{
			value = new PlayerBattleStatistics();
			_0024jx.Add(p1, value);
		}
		CharacterBattleStatistics characterBattleStatistics = value.ChacterBattleStatisticsInfos.Find((CharacterBattleStatistics characterBattleStatistics2) => characterBattleStatistics2.CharId == p2 && characterBattleStatistics2.MasterCharId == p3);
		if (characterBattleStatistics == null)
		{
			characterBattleStatistics = new CharacterBattleStatistics
			{
				CharId = p2,
				MasterCharId = p3
			};
			value.ChacterBattleStatisticsInfos.Add(characterBattleStatistics);
		}
		return characterBattleStatistics;
	}

	private static void _0024Fcb(CharacterBattleStatistics p1, BattleActorChar p2)
	{
		if (p1 != null && p2 != null)
		{
			if (p1.SkinId == 0)
			{
				p1.SkinId = p2._0024JJC();
			}
			if (p1.Star == 0)
			{
				p1.Star = p2._0024xgC();
			}
			if (p1.Level == 0)
			{
				p1.Level = p2._0024WgC();
			}
		}
	}

	private CharacterBattleStatistics _0024gcb(BattleActorChar p1)
	{
		if (!m_compBasicCtx._0024yeC().IsOpenNpcStatistics)
		{
			return null;
		}
		int charId = p1._0024IJC();
		int actorId = p1._0024wgC();
		if (!_0024Kx.TryGetValue(charId, out var value))
		{
			value = new NpcBattleStatistics();
			_0024Kx.Add(charId, value);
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

	public CampBattleStatistics _0024HHd(int p1)
	{
		if (_0024kx.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	private void _0024Gcb(BattleEvent p1)
	{
		BattleEventOnActorOnHeal battleEventOnActorOnHeal = p1 as BattleEventOnActorOnHeal;
		BattleActorOnHealInfo item = new BattleActorOnHealInfo
		{
			m_actor = battleEventOnActorOnHeal.Actor,
			m_healInfo = battleEventOnActorOnHeal.HealInfo
		};
		_0024hx.Add(item);
		_0024hcb(p1);
	}

	private void _0024hcb(BattleEvent p1)
	{
		HealInfo healInfo = (p1 as BattleEventOnActorOnHeal).HealInfo;
		BattleActorChar p2 = _0024Dcb(healInfo.m_srcActor);
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(p2);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.Heal += healInfo.m_heal;
			characterBattleStatistics.HealNum++;
		}
	}

	private void _0024Hcb(BattleActorChar p1)
	{
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(p1);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.TreasureBoxes++;
		}
	}

	private void _0024icb(BattleEvent p1)
	{
		foreach (PlayerBattleStatistics value in _0024jx.Values)
		{
			foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
			{
				chacterBattleStatisticsInfo.TreasureBoxes = 0;
			}
		}
		_0024iHd();
	}

	private void _0024Icb(BattleEvent p1)
	{
		_0024iHd();
	}

	private void _0024jcb(BattleEvent p1)
	{
		_0024iHd();
	}

	private void _0024Jcb(BattleEvent p1)
	{
		_0024iHd();
	}

	public void _0024iHd()
	{
		_0024lx.Clear();
		foreach (BattleActorChar item2 in _0024fx._0024QVC())
		{
			ActorHpRemainWhenBattleEnd item = new ActorHpRemainWhenBattleEnd
			{
				ActorId = item2._0024wgC(),
				CharId = item2._0024IJC(),
				HpRemainPercent = item2.GetHpPercent(),
				HpRemainValue = item2.GetCurrHp(),
				SourceType = (int)item2._0024vgC(),
				BattleTeamType = (int)item2._0024BGC()
			};
			_0024lx.Add(item);
		}
	}

	public List<ActorHpRemainWhenBattleEnd> _0024IHd()
	{
		return _0024lx;
	}

	private void _0024kcb(BattleEvent p1)
	{
		BattleEventOnActorDie battleEventOnActorDie = p1 as BattleEventOnActorDie;
		BattleActorChar deadActor = battleEventOnActorDie.DeadActor;
		BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
		BattleActorChar statDeadActor = _0024Dcb(deadActor);
		BattleActorChar battleActorChar = _0024Dcb(attackActor);
		DamageSourceInfo damageSourceInfo = battleEventOnActorDie.DamageSourceInfo;
		BattleActorDeadInfo battleActorDeadInfo = new BattleActorDeadInfo
		{
			m_deadActor = deadActor,
			m_attackActor = attackActor,
			m_deadTurn = _0024ex._0024jad(),
			m_killSourceInfo = damageSourceInfo
		};
		bool flag = statDeadActor != null && _0024gx.Exists((BattleActorDeadInfo battleActorDeadInfo2) => _0024Dcb(battleActorDeadInfo2.m_deadActor) == statDeadActor);
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(battleActorChar);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.KillEnemies++;
			if (statDeadActor != null && statDeadActor.Master == null && !flag)
			{
				characterBattleStatistics.KillCharacterEnemies++;
			}
			int key = _0024ex._0024jad();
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
			characterBattleStatistics = _0024Ecb(_0024Dcb(attackActor.Master));
			if (characterBattleStatistics != null && statDeadActor != null && statDeadActor.Master == null && !flag)
			{
				characterBattleStatistics.KillCharacterEnemies++;
			}
		}
		CharacterBattleStatistics characterBattleStatistics2 = ((statDeadActor != null && statDeadActor.Master != null && statDeadActor.Master._0024IJC() == statDeadActor._0024IJC()) ? null : _0024Ecb(statDeadActor));
		if (characterBattleStatistics2 != null)
		{
			characterBattleStatistics2.DeadTurn = _0024ex._0024jad() + 1;
			BattleActorChar battleActorChar2 = battleActorChar;
			if (battleActorChar2 == null && attackActor != null && attackActor.Master != null)
			{
				battleActorChar2 = _0024Dcb(attackActor.Master);
			}
			if (battleActorChar2 != null && battleActorChar2.Master != null)
			{
				BattleActorChar battleActorChar3 = _0024Dcb(battleActorChar2.Master);
				if (battleActorChar3 != null)
				{
					battleActorChar2 = battleActorChar3;
				}
			}
			if (battleActorChar2 != null)
			{
				characterBattleStatistics2.KillerId = battleActorChar2._0024IJC();
			}
		}
		if (!_0024gx.Exists((BattleActorDeadInfo battleActorDeadInfo2) => battleActorDeadInfo2.m_deadActor == deadActor))
		{
			_0024gx.Add(battleActorDeadInfo);
			if (battleActorDeadInfo.m_attackActor != null && battleActorDeadInfo.m_attackActor._0024BGC()._0024cYA())
			{
				int item = battleActorDeadInfo.m_deadActor._0024IJC();
				if (!_0024Ex._0024YBd().m_attackerKillEnemyList.Contains(item))
				{
					_0024Ex._0024YBd().m_attackerKillEnemyList.Add(item);
				}
			}
		}
		else
		{
			DebugUtility._0024WDb("deadInfo duplicate");
		}
	}

	private void _0024Kcb(BattleEvent p1)
	{
		BattleActorChar actor = (p1 as BattleEventOnActorOnCooperateDefend).Actor;
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(actor);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.Guard++;
		}
		if (actor._0024cGC() != null)
		{
			BattleCamp battleCamp = actor._0024cGC()._0024ciA();
			if (!_0024kx.TryGetValue((int)battleCamp, out var value))
			{
				value = new CampBattleStatistics();
				_0024kx.Add((int)battleCamp, value);
			}
			DebugUtility._0024VDb("OnEventActorCooperateDefend trigger {0}", (int)battleCamp);
			value.GuardTriggerTimes++;
		}
	}

	private void _0024lcb(BattleEvent p1)
	{
		BattleActorChar actor = (p1 as BattleEventOnActorOnCooperateAttack).Actor;
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(actor);
		if (characterBattleStatistics != null)
		{
			characterBattleStatistics.CooperateAttack++;
		}
	}

	private void _0024Lcb(BattleEvent p1)
	{
		BattleEventOnActorUseSkill obj = p1 as BattleEventOnActorUseSkill;
		BattleActorChar actor = obj.Actor;
		int skillId = obj.SkillId;
		CharacterBattleStatistics characterBattleStatistics = _0024Ecb(actor);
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

	private void _0024mcb(BattleEvent p1)
	{
		BattleActorChar actor = (p1 as BattleEventOnActorEnterBattle).Actor;
		BattleCamp battleCamp = actor._0024cGC()._0024ciA();
		if (!_0024kx.TryGetValue((int)battleCamp, out var value))
		{
			value = new CampBattleStatistics();
			_0024kx.Add((int)battleCamp, value);
		}
		List<BattleTeamBase> list = _0024fx._0024kVC();
		int num = 0;
		foreach (BattleTeamBase item in list)
		{
			if (item._0024ciA() != battleCamp)
			{
				continue;
			}
			foreach (BattleActorBase item2 in item._0024yHA())
			{
				if (item2._0024vgC() == BattleActorSourceType.Summon && !item2._0024iGC() && (item2._0024VgC() == BattleActorType.Npc || item2._0024VgC() == BattleActorType.Player))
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
			value.PlacedFacilityActorIdSet.Add(actor._0024wgC());
		}
	}

	private void _0024Mcb(BattleEvent p1)
	{
	}

	private void _0024ncb(BattleEvent p1)
	{
		BattleCamp battleCamp = (p1 as BattleEventOnGuardAttackTrigger).Actor._0024cGC()._0024ciA();
		if (!_0024kx.TryGetValue((int)battleCamp, out var value))
		{
			value = new CampBattleStatistics();
			_0024kx.Add((int)battleCamp, value);
		}
		DebugUtility._0024VDb("OnEventGuardAttackTrigger trigger {0}", (int)battleCamp);
		int key = _0024ex._0024jad();
		if (value.GuardAttackTriggerTimesPerTurn.ContainsKey(key))
		{
			value.GuardAttackTriggerTimesPerTurn.get_Item(key)++;
		}
		else
		{
			value.GuardAttackTriggerTimesPerTurn.set_Item(key, 1);
		}
	}

	private void _0024Ncb(BattleEvent p1)
	{
		if (p1 is BattleEventOnSouShenMilling battleEventOnSouShenMilling)
		{
			BattleCamp battleCamp = ControllerIdHelper._0024IEb(battleEventOnSouShenMilling.ControllerId);
			if (!_0024kx.TryGetValue((int)battleCamp, out var value))
			{
				value = new CampBattleStatistics();
				_0024kx.Add((int)battleCamp, value);
			}
			DebugUtility._0024VDb("OnEventSouShenMilling trigger {0}", (int)battleCamp);
			value.MillingCardCount++;
		}
	}

	public List<IBattleStatWithCondInfo> _0024jHd()
	{
		return _0024mx;
	}

	public List<BattleActorOnHitInfo> _0024JHd()
	{
		return _0024Gx;
	}

	public List<BattleActorOnHealInfo> _0024kHd()
	{
		return _0024hx;
	}

	private void _0024ocb(int p1)
	{
		if (!_0024Lx.Exists((LBBattleStatCondition lBBattleStatCondition) => lBBattleStatCondition._0024Wfb() == p1))
		{
			LBBattleStatCondition item = new LBBattleStatCondition(p1);
			_0024Lx.Add(item);
		}
	}

	private void _0024Ocb(IBattleStatWithCondInfo p1)
	{
		_0024mx.Add(p1);
	}

	private void _0024pcb(BattleEvent p1, LBBattleStatCondition p2)
	{
		if (!p2._0024Yfb())
		{
			return;
		}
		bool flag = false;
		IBattleStatWithCondInfo p3 = null;
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnActorMove:
			if (p2._0024xfb() == BattleStatCondType.BattleStatCondType_PlayerActorReachPosition)
			{
				BattleEventOnActorMove battleEventOnActorMove = p1 as BattleEventOnActorMove;
				flag = _0024Pcb(p2, battleEventOnActorMove.Actor, out p3);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (p2._0024xfb() == BattleStatCondType.BattleStatCondType_TeamActorDead)
			{
				BattleEventOnActorDie battleEventOnActorDie = p1 as BattleEventOnActorDie;
				flag = _0024qcb(p2, battleEventOnActorDie.DeadActor, out p3);
			}
			break;
		case BattleEventType.BattleEventType_FacilitieTrigger:
			if (p2._0024xfb() == BattleStatCondType.BattleStatCondType_FacilitieTrigger)
			{
				BattleEventFacilitieTrigger battleEventFacilitieTrigger = p1 as BattleEventFacilitieTrigger;
				flag = _0024Qcb(p2, battleEventFacilitieTrigger.CharacterId, battleEventFacilitieTrigger.ActorId, out p3);
			}
			break;
		}
		if (flag && p3 != null)
		{
			_0024Ocb(p3);
			p2._0024Xfb();
		}
	}

	private bool _0024Pcb(LBBattleStatCondition p1, BattleActorChar p2, out IBattleStatWithCondInfo p3)
	{
		p3 = null;
		if (!_0024rcb(p1, p2))
		{
			return false;
		}
		p3 = _0024Scb(p1, p2);
		return true;
	}

	private bool _0024qcb(LBBattleStatCondition p1, BattleActorChar p2, out IBattleStatWithCondInfo p3)
	{
		p3 = null;
		if (!_0024Rcb(p1, p2))
		{
			return false;
		}
		p3 = _0024Scb(p1, p2);
		return true;
	}

	private bool _0024Qcb(LBBattleStatCondition p1, int p2, int p3, out IBattleStatWithCondInfo p4)
	{
		p4 = null;
		if (!_0024scb(p1, p2))
		{
			return false;
		}
		BattleStatWithCondForActorInfo battleStatWithCondForActorInfo = new BattleStatWithCondForActorInfo(p1._0024Wfb());
		battleStatWithCondForActorInfo.m_characterId = p2;
		battleStatWithCondForActorInfo.m_actorId = p3;
		p4 = battleStatWithCondForActorInfo;
		return true;
	}

	private bool _0024rcb(LBBattleStatCondition p1, BattleActorChar p2)
	{
		if (!p2._0024fJC())
		{
			return false;
		}
		RepeatedField<int> p3 = p1._0024wfb().P1;
		if (p3.Count > 0 && p3.get_Item(0) != 0)
		{
			foreach (IBattleStatWithCondInfo item in _0024mx)
			{
				if (item._0024Kid() == p1._0024Wfb() && item is BattleStatWithCondForActorInfo && (item as BattleStatWithCondForActorInfo).m_characterId == p2._0024IJC())
				{
					return false;
				}
			}
		}
		Grid2D p4 = p2._0024GGC();
		foreach (GridPosition item2 in p1._0024wfb().P3)
		{
			if (item2._0024ZH(p4))
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024Rcb(LBBattleStatCondition p1, BattleActorChar p2)
	{
		BattleTeamType battleTeamType = (BattleTeamType)p1._0024wfb().P1.get_Item(0);
		bool flag = p1._0024wfb().P2.Count > 0 && p1._0024wfb().P2.get_Item(0) != 0;
		if (p2._0024BGC() != battleTeamType)
		{
			return false;
		}
		if (!flag && p2._0024vgC() == BattleActorSourceType.Summon)
		{
			return false;
		}
		return true;
	}

	private bool _0024scb(LBBattleStatCondition p1, int p2)
	{
		if (p1._0024wfb().P1.Contains(p2))
		{
			return true;
		}
		return false;
	}

	private BattleStatWithCondForActorInfo _0024Scb(LBBattleStatCondition p1, BattleActorChar p2)
	{
		return new BattleStatWithCondForActorInfo(p1._0024Wfb())
		{
			m_characterId = p2._0024IJC(),
			m_actorId = p2._0024wgC(),
			m_turn = _0024ex._0024jad(),
			m_location = p2._0024GGC()
		};
	}
}
