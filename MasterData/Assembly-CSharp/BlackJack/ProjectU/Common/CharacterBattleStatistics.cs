using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class CharacterBattleStatistics
{
	[CompilerGenerated]
	private int _0024sZ;

	[CompilerGenerated]
	private int _0024SZ;

	[CompilerGenerated]
	private int _0024tZ;

	[CompilerGenerated]
	private int _0024TZ;

	[CompilerGenerated]
	private int _0024uZ;

	[CompilerGenerated]
	private int _0024UZ;

	[CompilerGenerated]
	private int _0024vZ;

	[CompilerGenerated]
	private int _0024VZ;

	[CompilerGenerated]
	private int _0024wZ;

	[CompilerGenerated]
	private int _0024WZ;

	[CompilerGenerated]
	private int _0024xZ;

	[CompilerGenerated]
	private int _0024XZ;

	[CompilerGenerated]
	private int _0024yZ;

	[CompilerGenerated]
	private int _0024YZ;

	[CompilerGenerated]
	private int _0024zZ;

	[CompilerGenerated]
	private int _0024ZZ;

	[CompilerGenerated]
	private int _0024aaA;

	[CompilerGenerated]
	private int _0024AaA;

	[CompilerGenerated]
	private int _0024baA;

	[CompilerGenerated]
	private int _0024BaA;

	[CompilerGenerated]
	private int _0024caA;

	public Dictionary<int, int> UseSkill = new Dictionary<int, int>();

	public Dictionary<int, int> Turn2KillEnemyCount = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024CaA;

	[CompilerGenerated]
	private int _0024daA;

	[CompilerGenerated]
	private int _0024DaA;

	[CompilerGenerated]
	private int _0024eaA;

	[CompilerGenerated]
	private int _0024EaA;

	[CompilerGenerated]
	private DamageSourceInfo _0024faA;

	public Dictionary<int, int> TurnDamageDict = new Dictionary<int, int>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024sZ;
		}
		[CompilerGenerated]
		set
		{
			_0024sZ = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024SZ;
		}
		[CompilerGenerated]
		set
		{
			_0024SZ = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024tZ;
		}
		[CompilerGenerated]
		set
		{
			_0024tZ = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024TZ;
		}
		[CompilerGenerated]
		set
		{
			_0024TZ = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024uZ;
		}
		[CompilerGenerated]
		set
		{
			_0024uZ = value;
		}
	}

	public int MasterCharId
	{
		[CompilerGenerated]
		get
		{
			return _0024UZ;
		}
		[CompilerGenerated]
		set
		{
			_0024UZ = value;
		}
	}

	public int Guard
	{
		[CompilerGenerated]
		get
		{
			return _0024vZ;
		}
		[CompilerGenerated]
		set
		{
			_0024vZ = value;
		}
	}

	public int DoubleAttack
	{
		[CompilerGenerated]
		get
		{
			return _0024VZ;
		}
		[CompilerGenerated]
		set
		{
			_0024VZ = value;
		}
	}

	public int ChasingStrike
	{
		[CompilerGenerated]
		get
		{
			return _0024wZ;
		}
		[CompilerGenerated]
		set
		{
			_0024wZ = value;
		}
	}

	public int AttackFast
	{
		[CompilerGenerated]
		get
		{
			return _0024WZ;
		}
		[CompilerGenerated]
		set
		{
			_0024WZ = value;
		}
	}

	public int Dodge
	{
		[CompilerGenerated]
		get
		{
			return _0024xZ;
		}
		[CompilerGenerated]
		set
		{
			_0024xZ = value;
		}
	}

	public int Critical
	{
		[CompilerGenerated]
		get
		{
			return _0024XZ;
		}
		[CompilerGenerated]
		set
		{
			_0024XZ = value;
		}
	}

	public int CooperateAttack
	{
		[CompilerGenerated]
		get
		{
			return _0024yZ;
		}
		[CompilerGenerated]
		set
		{
			_0024yZ = value;
		}
	}

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024YZ;
		}
		[CompilerGenerated]
		set
		{
			_0024YZ = value;
		}
	}

	public int BossDamgage
	{
		[CompilerGenerated]
		get
		{
			return _0024zZ;
		}
		[CompilerGenerated]
		set
		{
			_0024zZ = value;
		}
	}

	public int BeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024ZZ;
		}
		[CompilerGenerated]
		set
		{
			_0024ZZ = value;
		}
	}

	public int CurTurnBeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024aaA;
		}
		[CompilerGenerated]
		set
		{
			_0024aaA = value;
		}
	}

	public int LastTurnBeDamaged
	{
		[CompilerGenerated]
		get
		{
			return _0024AaA;
		}
		[CompilerGenerated]
		set
		{
			_0024AaA = value;
		}
	}

	public int Heal
	{
		[CompilerGenerated]
		get
		{
			return _0024baA;
		}
		[CompilerGenerated]
		set
		{
			_0024baA = value;
		}
	}

	public int HealNum
	{
		[CompilerGenerated]
		get
		{
			return _0024BaA;
		}
		[CompilerGenerated]
		set
		{
			_0024BaA = value;
		}
	}

	public int TreasureBoxes
	{
		[CompilerGenerated]
		get
		{
			return _0024caA;
		}
		[CompilerGenerated]
		set
		{
			_0024caA = value;
		}
	}

	public int DeadTurn
	{
		[CompilerGenerated]
		get
		{
			return _0024CaA;
		}
		[CompilerGenerated]
		set
		{
			_0024CaA = value;
		}
	}

	public int KillEnemies
	{
		[CompilerGenerated]
		get
		{
			return _0024daA;
		}
		[CompilerGenerated]
		set
		{
			_0024daA = value;
		}
	}

	public int KillCharacterEnemies
	{
		[CompilerGenerated]
		get
		{
			return _0024DaA;
		}
		[CompilerGenerated]
		set
		{
			_0024DaA = value;
		}
	}

	public int KillerId
	{
		[CompilerGenerated]
		get
		{
			return _0024eaA;
		}
		[CompilerGenerated]
		set
		{
			_0024eaA = value;
		}
	}

	public int MaxDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024EaA;
		}
		[CompilerGenerated]
		set
		{
			_0024EaA = value;
		}
	}

	public DamageSourceInfo MaxDamageSource
	{
		[CompilerGenerated]
		get
		{
			return _0024faA;
		}
		[CompilerGenerated]
		set
		{
			_0024faA = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is CharacterBattleStatistics characterBattleStatistics))
		{
			return false;
		}
		if (CharId != characterBattleStatistics.CharId)
		{
			DebugUtility._0024WDb("CharId not match, src={0} dest={1}", CharId, characterBattleStatistics.CharId);
			return false;
		}
		if (ActorId != characterBattleStatistics.ActorId)
		{
			DebugUtility._0024WDb("ActorId not match, src={0} dest={1}", ActorId, characterBattleStatistics.ActorId);
			return false;
		}
		if (SkinId != characterBattleStatistics.SkinId)
		{
			DebugUtility._0024WDb("SkinId not match, src={0} dest={1}", SkinId, characterBattleStatistics.SkinId);
			return false;
		}
		if (Star != characterBattleStatistics.Star)
		{
			DebugUtility._0024WDb("Star not match, src={0} dest={1}", Star, characterBattleStatistics.Star);
			return false;
		}
		if (Level != characterBattleStatistics.Level)
		{
			DebugUtility._0024WDb("Level not match, src={0} dest={1}", Level, characterBattleStatistics.Level);
			return false;
		}
		if (MasterCharId != characterBattleStatistics.MasterCharId)
		{
			DebugUtility._0024WDb("MasterCharId not match, src={0} dest={1}", MasterCharId, characterBattleStatistics.MasterCharId);
			return false;
		}
		if (Guard != characterBattleStatistics.Guard)
		{
			DebugUtility._0024WDb("Guard not match, src={0} dest={1}", Guard, characterBattleStatistics.Guard);
			return false;
		}
		if (DoubleAttack != characterBattleStatistics.DoubleAttack)
		{
			DebugUtility._0024WDb("DoubleAttack not match, src={0} dest={1}", DoubleAttack, characterBattleStatistics.DoubleAttack);
			return false;
		}
		if (ChasingStrike != characterBattleStatistics.ChasingStrike)
		{
			DebugUtility._0024WDb("ChasingStrike not match, src={0} dest={1}", ChasingStrike, characterBattleStatistics.ChasingStrike);
			return false;
		}
		if (AttackFast != characterBattleStatistics.AttackFast)
		{
			DebugUtility._0024WDb("AttackFast not match, src={0} dest={1}", AttackFast, characterBattleStatistics.AttackFast);
			return false;
		}
		if (Dodge != characterBattleStatistics.Dodge)
		{
			DebugUtility._0024WDb("Dodge not match, src={0} dest={1}", Dodge, characterBattleStatistics.Dodge);
			return false;
		}
		if (Critical != characterBattleStatistics.Critical)
		{
			DebugUtility._0024WDb("Critical not match, src={0} dest={1}", Critical, characterBattleStatistics.Critical);
			return false;
		}
		if (CooperateAttack != characterBattleStatistics.CooperateAttack)
		{
			DebugUtility._0024WDb("CooperateAttack not match, src={0} dest={1}", CooperateAttack, characterBattleStatistics.CooperateAttack);
			return false;
		}
		if (Damage != characterBattleStatistics.Damage)
		{
			DebugUtility._0024WDb("Damage not match, src={0} dest={1}", Damage, characterBattleStatistics.Damage);
			return false;
		}
		if (BossDamgage != characterBattleStatistics.BossDamgage)
		{
			DebugUtility._0024WDb("BossDamgage not match, src={0} dest={1}", BossDamgage, characterBattleStatistics.BossDamgage);
			return false;
		}
		if (BeDamaged != characterBattleStatistics.BeDamaged)
		{
			DebugUtility._0024WDb("BeDamaged not match, src={0} dest={1}", BeDamaged, characterBattleStatistics.BeDamaged);
			return false;
		}
		if (CurTurnBeDamaged != characterBattleStatistics.CurTurnBeDamaged)
		{
			DebugUtility._0024WDb("CurTurnBeDamaged not match, src={0} dest={1}", CurTurnBeDamaged, characterBattleStatistics.CurTurnBeDamaged);
			return false;
		}
		if (LastTurnBeDamaged != characterBattleStatistics.LastTurnBeDamaged)
		{
			DebugUtility._0024WDb("LastTurnBeDamaged not match, src={0} dest={1}", LastTurnBeDamaged, characterBattleStatistics.LastTurnBeDamaged);
			return false;
		}
		if (Heal != characterBattleStatistics.Heal)
		{
			DebugUtility._0024WDb("Heal not match, src={0} dest={1}", Heal, characterBattleStatistics.Heal);
			return false;
		}
		if (HealNum != characterBattleStatistics.HealNum)
		{
			DebugUtility._0024WDb("HealNum not match, src={0} dest={1}", HealNum, characterBattleStatistics.HealNum);
			return false;
		}
		if (TreasureBoxes != characterBattleStatistics.TreasureBoxes)
		{
			DebugUtility._0024WDb("TreasureBoxes not match, src={0} dest={1}", TreasureBoxes, characterBattleStatistics.TreasureBoxes);
			return false;
		}
		if (DeadTurn != characterBattleStatistics.DeadTurn)
		{
			DebugUtility._0024WDb("DeadTurn not match, src={0} dest={1}", DeadTurn, characterBattleStatistics.DeadTurn);
			return false;
		}
		if (KillEnemies != characterBattleStatistics.KillEnemies)
		{
			DebugUtility._0024WDb("KillEnemies not match, src={0} dest={1}", KillEnemies, characterBattleStatistics.KillEnemies);
			return false;
		}
		if (KillCharacterEnemies != characterBattleStatistics.KillCharacterEnemies)
		{
			DebugUtility._0024WDb("KillCharacterEnemies not match, src={0} dest={1}", KillCharacterEnemies, characterBattleStatistics.KillCharacterEnemies);
			return false;
		}
		if (KillerId != characterBattleStatistics.KillerId)
		{
			DebugUtility._0024WDb("KillerId not match, src={0} dest={1}", KillerId, characterBattleStatistics.KillerId);
			return false;
		}
		foreach (KeyValuePair<int, int> item in UseSkill)
		{
			if (!characterBattleStatistics.UseSkill.ContainsKey(item.Key))
			{
				DebugUtility._0024WDb("UseSkill not contain, skillid={0}", item.Key);
				return false;
			}
			if (characterBattleStatistics.UseSkill.get_Item(item.Key) != item.Value)
			{
				DebugUtility._0024WDb("UseSkill not match, skillid={0} src={1} dest={1}", item.Key, item.Value, characterBattleStatistics.UseSkill.get_Item(item.Key));
				return false;
			}
		}
		if (MaxDamage != characterBattleStatistics.MaxDamage)
		{
			DebugUtility._0024WDb("MaxDamage not match, src={0} dest={1}", MaxDamage, characterBattleStatistics.MaxDamage);
			return false;
		}
		if (MaxDamageSource != null && !MaxDamageSource.Equals(characterBattleStatistics.MaxDamageSource))
		{
			DebugUtility._0024WDb("MaxDamageSource not match, src={0} dest={1}", MaxDamageSource, characterBattleStatistics.MaxDamageSource);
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

	public bool _0024zfb()
	{
		return DeadTurn != 0;
	}

	public int _0024Zfb()
	{
		if (Turn2KillEnemyCount.Count == 0)
		{
			return 0;
		}
		return Turn2KillEnemyCount.Max((KeyValuePair<int, int> p1) => p1.Value);
	}

	public int _0024aFb(int p1, int p2)
	{
		int num = 0;
		for (int i = p1; i <= p2; i++)
		{
			if (TurnDamageDict.TryGetValue(i, out var value))
			{
				num += value;
			}
		}
		return num;
	}
}
