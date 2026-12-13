using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActorHpRemainWhenBattleEnd
{
	[CompilerGenerated]
	private int _0024ez;

	[CompilerGenerated]
	private int _0024Ez;

	[CompilerGenerated]
	private int _0024fz;

	[CompilerGenerated]
	private int _0024Fz;

	[CompilerGenerated]
	private int _0024gz;

	[CompilerGenerated]
	private int _0024Gz;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024ez;
		}
		[CompilerGenerated]
		set
		{
			_0024ez = value;
		}
	}

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024Ez;
		}
		[CompilerGenerated]
		set
		{
			_0024Ez = value;
		}
	}

	public int HpRemainPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024fz;
		}
		[CompilerGenerated]
		set
		{
			_0024fz = value;
		}
	}

	public int HpRemainValue
	{
		[CompilerGenerated]
		get
		{
			return _0024Fz;
		}
		[CompilerGenerated]
		set
		{
			_0024Fz = value;
		}
	}

	public int SourceType
	{
		[CompilerGenerated]
		get
		{
			return _0024gz;
		}
		[CompilerGenerated]
		set
		{
			_0024gz = value;
		}
	}

	public int BattleTeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024Gz;
		}
		[CompilerGenerated]
		set
		{
			_0024Gz = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is ActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEnd))
		{
			return false;
		}
		if (ActorId != actorHpRemainWhenBattleEnd.ActorId)
		{
			DebugUtility._0024rdb("ActorId not match, src={0} dest={1}", ActorId, actorHpRemainWhenBattleEnd.ActorId);
			return false;
		}
		if (CharId != actorHpRemainWhenBattleEnd.CharId)
		{
			DebugUtility._0024rdb("CharId not match, src={0} dest={1}", CharId, actorHpRemainWhenBattleEnd.CharId);
			return false;
		}
		if (HpRemainPercent != actorHpRemainWhenBattleEnd.HpRemainPercent)
		{
			DebugUtility._0024rdb("HpRemainPercent not match, src={0} dest={1}", HpRemainPercent, actorHpRemainWhenBattleEnd.HpRemainPercent);
			return false;
		}
		if (SourceType != actorHpRemainWhenBattleEnd.SourceType)
		{
			DebugUtility._0024rdb("SourceType not match, src={0} dest={1}", SourceType, actorHpRemainWhenBattleEnd.SourceType);
			return false;
		}
		if (BattleTeamType != actorHpRemainWhenBattleEnd.BattleTeamType)
		{
			DebugUtility._0024rdb("BattleTeamType not match, src={0} dest={1}", BattleTeamType, actorHpRemainWhenBattleEnd.BattleTeamType);
			return false;
		}
		if (HpRemainValue != actorHpRemainWhenBattleEnd.HpRemainValue)
		{
			DebugUtility._0024rdb("HpRemainValue not match, src={0} dest={1}", HpRemainValue, actorHpRemainWhenBattleEnd.HpRemainValue);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
