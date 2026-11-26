using System;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public struct FightSetInfo : IEquatable<FightSetInfo>
{
	public EBattleRelationSetType BattleRelationSetType;

	public ulong UUID;

	private ECampType m_campType;

	public ECampType CampType
	{
		get
		{
			if (m_campType != ECampType.None)
			{
				return m_campType;
			}
			if (BattleRelationSetType == EBattleRelationSetType.Player)
			{
				return ECampType.Player;
			}
			if (BattleRelationSetType == EBattleRelationSetType.EnemyGroup)
			{
				return AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(UUID)?.CampType ?? ECampType.Monster;
			}
			return ECampType.None;
		}
		set
		{
			m_campType = value;
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FightSetInfo obj2))
		{
			return false;
		}
		return Equals(obj2);
	}

	public bool Equals(FightSetInfo obj)
	{
		return this == obj;
	}

	public override int GetHashCode()
	{
		return (int)(UUID << 32);
	}

	public override string ToString()
	{
		return BattleRelationSetType.ToName() + UUID;
	}

	public static bool operator ==(FightSetInfo a, FightSetInfo b)
	{
		if (a.BattleRelationSetType == b.BattleRelationSetType)
		{
			return a.UUID == b.UUID;
		}
		return false;
	}

	public static bool operator !=(FightSetInfo a, FightSetInfo b)
	{
		if (a.BattleRelationSetType == b.BattleRelationSetType)
		{
			return a.UUID != b.UUID;
		}
		return true;
	}
}
