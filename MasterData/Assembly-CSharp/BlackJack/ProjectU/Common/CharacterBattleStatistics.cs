using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class CharacterBattleStatistics
{
	[CompilerGenerated]
	private int _0024aZ;

	[CompilerGenerated]
	private int _0024AZ;

	[CompilerGenerated]
	private int _0024bZ;

	[CompilerGenerated]
	private int _0024BZ;

	[CompilerGenerated]
	private int _0024cZ;

	[CompilerGenerated]
	private int _0024CZ;

	[CompilerGenerated]
	private int _0024dZ;

	[CompilerGenerated]
	private int _0024DZ;

	[CompilerGenerated]
	private int _0024eZ;

	[CompilerGenerated]
	private int _0024EZ;

	[CompilerGenerated]
	private int _0024fZ;

	[CompilerGenerated]
	private int _0024FZ;

	[CompilerGenerated]
	private int _0024gZ;

	[CompilerGenerated]
	private int _0024GZ;

	[CompilerGenerated]
	private int _0024hZ;

	[CompilerGenerated]
	private int _0024HZ;

	[CompilerGenerated]
	private int _0024iZ;

	[CompilerGenerated]
	private int _0024IZ;

	[CompilerGenerated]
	private int _0024jZ;

	[CompilerGenerated]
	private int _0024JZ;

	[CompilerGenerated]
	private int _0024kZ;

	public Dictionary<int, int> UseSkill = new Dictionary<int, int>();

	public Dictionary<int, int> Turn2KillEnemyCount = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024KZ;

	[CompilerGenerated]
	private int _0024lZ;

	[CompilerGenerated]
	private int _0024LZ;

	[CompilerGenerated]
	private int _0024mZ;

	[CompilerGenerated]
	private int _0024MZ;

	[CompilerGenerated]
	private DamageSourceInfo _0024nZ;

	public Dictionary<int, int> TurnDamageDict = new Dictionary<int, int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024aZ;
		}
		[CompilerGenerated]
		set
		{
			_0024aZ = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024AZ;
		}
		[CompilerGenerated]
		set
		{
			_0024AZ = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024bZ;
		}
		[CompilerGenerated]
		set
		{
			_0024bZ = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024BZ;
		}
		[CompilerGenerated]
		set
		{
			_0024BZ = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024cZ;
		}
		[CompilerGenerated]
		set
		{
			_0024cZ = value;
		}
	}

	public int MasterCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024CZ;
		}
		[CompilerGenerated]
		set
		{
			_0024CZ = value;
		}
	}

	public int Guard
	{
		[CompilerGenerated]
		get
		{
			return _0024dZ;
		}
		[CompilerGenerated]
		set
		{
			_0024dZ = value;
		}
	}

	public int DoubleAttack
	{
		[CompilerGenerated]
		get
		{
			return _0024DZ;
		}
		[CompilerGenerated]
		set
		{
			_0024DZ = value;
		}
	}

	public int ChasingStrike
	{
		[CompilerGenerated]
		get
		{
			return _0024eZ;
		}
		[CompilerGenerated]
		set
		{
			_0024eZ = value;
		}
	}

	public int AttackFast
	{
		[CompilerGenerated]
		get
		{
			return _0024EZ;
		}
		[CompilerGenerated]
		set
		{
			_0024EZ = value;
		}
	}

	public int Dodge
	{
		[CompilerGenerated]
		get
		{
			return _0024fZ;
		}
		[CompilerGenerated]
		set
		{
			_0024fZ = value;
		}
	}

	public int Critical
	{
		[CompilerGenerated]
		get
		{
			return _0024FZ;
		}
		[CompilerGenerated]
		set
		{
			_0024FZ = value;
		}
	}

	public int CooperateAttack
	{
		[CompilerGenerated]
		get
		{
			return _0024gZ;
		}
		[CompilerGenerated]
		set
		{
			_0024gZ = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024GZ;
		}
		[CompilerGenerated]
		set
		{
			_0024GZ = value;
		}
	}

	public int BossDamgage
	{
		[CompilerGenerated]
		get
		{
			return _0024hZ;
		}
		[CompilerGenerated]
		set
		{
			_0024hZ = value;
		}
	}

	public int BeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024HZ;
		}
		[CompilerGenerated]
		set
		{
			_0024HZ = value;
		}
	}

	public int CurTurnBeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024iZ;
		}
		[CompilerGenerated]
		set
		{
			_0024iZ = value;
		}
	}

	public int LastTurnBeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024IZ;
		}
		[CompilerGenerated]
		set
		{
			_0024IZ = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024jZ;
		}
		[CompilerGenerated]
		set
		{
			_0024jZ = value;
		}
	}

	public int HealNum
	{
		[CompilerGenerated]
		get
		{
			return _0024JZ;
		}
		[CompilerGenerated]
		set
		{
			_0024JZ = value;
		}
	}

	public int TreasureBoxes
	{
		[CompilerGenerated]
		get
		{
			return _0024kZ;
		}
		[CompilerGenerated]
		set
		{
			_0024kZ = value;
		}
	}

	public int DeadTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024KZ;
		}
		[CompilerGenerated]
		set
		{
			_0024KZ = value;
		}
	}

	public int KillEnemies
	{
		[CompilerGenerated]
		get
		{
			return _0024lZ;
		}
		[CompilerGenerated]
		set
		{
			_0024lZ = value;
		}
	}

	public int KillCharacterEnemies
	{
		[CompilerGenerated]
		get
		{
			return _0024LZ;
		}
		[CompilerGenerated]
		set
		{
			_0024LZ = value;
		}
	}

	public int KillerId
	{
		[CompilerGenerated]
		get
		{
			return _0024mZ;
		}
		[CompilerGenerated]
		set
		{
			_0024mZ = value;
		}
	}

	public int MaxDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024MZ;
		}
		[CompilerGenerated]
		set
		{
			_0024MZ = value;
		}
	}

	public DamageSourceInfo MaxDamageSource
	{
		[CompilerGenerated]
		get
		{
			return _0024nZ;
		}
		[CompilerGenerated]
		set
		{
			_0024nZ = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharacterBattleStatistics characterBattleStatistics))
		{
			return false;
		}
		if (CharId != characterBattleStatistics.CharId)
		{
			DebugUtility._0024rdb("CharId not match, src={0} dest={1}", CharId, characterBattleStatistics.CharId);
			return false;
		}
		if (ActorId != characterBattleStatistics.ActorId)
		{
			DebugUtility._0024rdb("ActorId not match, src={0} dest={1}", ActorId, characterBattleStatistics.ActorId);
			return false;
		}
		if (SkinId != characterBattleStatistics.SkinId)
		{
			DebugUtility._0024rdb("SkinId not match, src={0} dest={1}", SkinId, characterBattleStatistics.SkinId);
			return false;
		}
		if (Star != characterBattleStatistics.Star)
		{
			DebugUtility._0024rdb("Star not match, src={0} dest={1}", Star, characterBattleStatistics.Star);
			return false;
		}
		if (Level != characterBattleStatistics.Level)
		{
			DebugUtility._0024rdb("Level not match, src={0} dest={1}", Level, characterBattleStatistics.Level);
			return false;
		}
		if (MasterCharId != characterBattleStatistics.MasterCharId)
		{
			DebugUtility._0024rdb("MasterCharId not match, src={0} dest={1}", MasterCharId, characterBattleStatistics.MasterCharId);
			return false;
		}
		if (Guard != characterBattleStatistics.Guard)
		{
			DebugUtility._0024rdb("Guard not match, src={0} dest={1}", Guard, characterBattleStatistics.Guard);
			return false;
		}
		if (DoubleAttack != characterBattleStatistics.DoubleAttack)
		{
			DebugUtility._0024rdb("DoubleAttack not match, src={0} dest={1}", DoubleAttack, characterBattleStatistics.DoubleAttack);
			return false;
		}
		if (ChasingStrike != characterBattleStatistics.ChasingStrike)
		{
			DebugUtility._0024rdb("ChasingStrike not match, src={0} dest={1}", ChasingStrike, characterBattleStatistics.ChasingStrike);
			return false;
		}
		if (AttackFast != characterBattleStatistics.AttackFast)
		{
			DebugUtility._0024rdb("AttackFast not match, src={0} dest={1}", AttackFast, characterBattleStatistics.AttackFast);
			return false;
		}
		if (Dodge != characterBattleStatistics.Dodge)
		{
			DebugUtility._0024rdb("Dodge not match, src={0} dest={1}", Dodge, characterBattleStatistics.Dodge);
			return false;
		}
		if (Critical != characterBattleStatistics.Critical)
		{
			DebugUtility._0024rdb("Critical not match, src={0} dest={1}", Critical, characterBattleStatistics.Critical);
			return false;
		}
		if (CooperateAttack != characterBattleStatistics.CooperateAttack)
		{
			DebugUtility._0024rdb("CooperateAttack not match, src={0} dest={1}", CooperateAttack, characterBattleStatistics.CooperateAttack);
			return false;
		}
		if (Damage != characterBattleStatistics.Damage)
		{
			DebugUtility._0024rdb("Damage not match, src={0} dest={1}", Damage, characterBattleStatistics.Damage);
			return false;
		}
		if (BossDamgage != characterBattleStatistics.BossDamgage)
		{
			DebugUtility._0024rdb("BossDamgage not match, src={0} dest={1}", BossDamgage, characterBattleStatistics.BossDamgage);
			return false;
		}
		if (BeDamaged != characterBattleStatistics.BeDamaged)
		{
			DebugUtility._0024rdb("BeDamaged not match, src={0} dest={1}", BeDamaged, characterBattleStatistics.BeDamaged);
			return false;
		}
		if (CurTurnBeDamaged != characterBattleStatistics.CurTurnBeDamaged)
		{
			DebugUtility._0024rdb("CurTurnBeDamaged not match, src={0} dest={1}", CurTurnBeDamaged, characterBattleStatistics.CurTurnBeDamaged);
			return false;
		}
		if (LastTurnBeDamaged != characterBattleStatistics.LastTurnBeDamaged)
		{
			DebugUtility._0024rdb("LastTurnBeDamaged not match, src={0} dest={1}", LastTurnBeDamaged, characterBattleStatistics.LastTurnBeDamaged);
			return false;
		}
		if (Heal != characterBattleStatistics.Heal)
		{
			DebugUtility._0024rdb("Heal not match, src={0} dest={1}", Heal, characterBattleStatistics.Heal);
			return false;
		}
		if (HealNum != characterBattleStatistics.HealNum)
		{
			DebugUtility._0024rdb("HealNum not match, src={0} dest={1}", HealNum, characterBattleStatistics.HealNum);
			return false;
		}
		if (TreasureBoxes != characterBattleStatistics.TreasureBoxes)
		{
			DebugUtility._0024rdb("TreasureBoxes not match, src={0} dest={1}", TreasureBoxes, characterBattleStatistics.TreasureBoxes);
			return false;
		}
		if (DeadTurn != characterBattleStatistics.DeadTurn)
		{
			DebugUtility._0024rdb("DeadTurn not match, src={0} dest={1}", DeadTurn, characterBattleStatistics.DeadTurn);
			return false;
		}
		if (KillEnemies != characterBattleStatistics.KillEnemies)
		{
			DebugUtility._0024rdb("KillEnemies not match, src={0} dest={1}", KillEnemies, characterBattleStatistics.KillEnemies);
			return false;
		}
		if (KillCharacterEnemies != characterBattleStatistics.KillCharacterEnemies)
		{
			DebugUtility._0024rdb("KillCharacterEnemies not match, src={0} dest={1}", KillCharacterEnemies, characterBattleStatistics.KillCharacterEnemies);
			return false;
		}
		if (KillerId != characterBattleStatistics.KillerId)
		{
			DebugUtility._0024rdb("KillerId not match, src={0} dest={1}", KillerId, characterBattleStatistics.KillerId);
			return false;
		}
		foreach (KeyValuePair<int, int> item in UseSkill)
		{
			if (!characterBattleStatistics.UseSkill.ContainsKey(item.Key))
			{
				DebugUtility._0024rdb("UseSkill not contain, skillid={0}", item.Key);
				return false;
			}
			if (characterBattleStatistics.UseSkill.get_Item(item.Key) != item.Value)
			{
				DebugUtility._0024rdb("UseSkill not match, skillid={0} src={1} dest={1}", item.Key, item.Value, characterBattleStatistics.UseSkill.get_Item(item.Key));
				return false;
			}
		}
		if (MaxDamage != characterBattleStatistics.MaxDamage)
		{
			DebugUtility._0024rdb("MaxDamage not match, src={0} dest={1}", MaxDamage, characterBattleStatistics.MaxDamage);
			return false;
		}
		if (MaxDamageSource != null && !MaxDamageSource.Equals(characterBattleStatistics.MaxDamageSource))
		{
			DebugUtility._0024rdb("MaxDamageSource not match, src={0} dest={1}", MaxDamageSource, characterBattleStatistics.MaxDamageSource);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this, Formatting.Indented);
	}

	public bool _0024tEb()
	{
		return DeadTurn != 0;
	}

	public int _0024TEb()
	{
		if (Turn2KillEnemyCount.Count == 0)
		{
			return 0;
		}
		return Turn2KillEnemyCount.Max((KeyValuePair<int, int> keyValuePair) => keyValuePair.Value);
	}

	public int _0024uEb(int _1, int _1)
	{
		int num = 0;
		for (int i = _1; i <= _1; i++)
		{
			if (TurnDamageDict.TryGetValue(i, out var value))
			{
				num += value;
			}
		}
		return num;
	}
}
