using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActorHpRemainWhenBattleEnd
{
	[CompilerGenerated]
	private int _0024Uz;

	[CompilerGenerated]
	private int _0024vz;

	[CompilerGenerated]
	private int _0024Vz;

	[CompilerGenerated]
	private int _0024wz;

	[CompilerGenerated]
	private int _0024Wz;

	[CompilerGenerated]
	private int _0024xz;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024Uz;
		}
		[CompilerGenerated]
		set
		{
			_0024Uz = value;
		}
	}

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024vz;
		}
		[CompilerGenerated]
		set
		{
			_0024vz = value;
		}
	}

	public int HpRemainPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024Vz;
		}
		[CompilerGenerated]
		set
		{
			_0024Vz = value;
		}
	}

	public int HpRemainValue
	{
		[CompilerGenerated]
		get
		{
			return _0024wz;
		}
		[CompilerGenerated]
		set
		{
			_0024wz = value;
		}
	}

	public int SourceType
	{
		[CompilerGenerated]
		get
		{
			return _0024Wz;
		}
		[CompilerGenerated]
		set
		{
			_0024Wz = value;
		}
	}

	public int BattleTeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024xz;
		}
		[CompilerGenerated]
		set
		{
			_0024xz = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is ActorHpRemainWhenBattleEnd actorHpRemainWhenBattleEnd))
		{
			return false;
		}
		if (ActorId != actorHpRemainWhenBattleEnd.ActorId)
		{
			DebugUtility._0024WDb("ActorId not match, src={0} dest={1}", ActorId, actorHpRemainWhenBattleEnd.ActorId);
			return false;
		}
		if (CharId != actorHpRemainWhenBattleEnd.CharId)
		{
			DebugUtility._0024WDb("CharId not match, src={0} dest={1}", CharId, actorHpRemainWhenBattleEnd.CharId);
			return false;
		}
		if (HpRemainPercent != actorHpRemainWhenBattleEnd.HpRemainPercent)
		{
			DebugUtility._0024WDb("HpRemainPercent not match, src={0} dest={1}", HpRemainPercent, actorHpRemainWhenBattleEnd.HpRemainPercent);
			return false;
		}
		if (SourceType != actorHpRemainWhenBattleEnd.SourceType)
		{
			DebugUtility._0024WDb("SourceType not match, src={0} dest={1}", SourceType, actorHpRemainWhenBattleEnd.SourceType);
			return false;
		}
		if (BattleTeamType != actorHpRemainWhenBattleEnd.BattleTeamType)
		{
			DebugUtility._0024WDb("BattleTeamType not match, src={0} dest={1}", BattleTeamType, actorHpRemainWhenBattleEnd.BattleTeamType);
			return false;
		}
		if (HpRemainValue != actorHpRemainWhenBattleEnd.HpRemainValue)
		{
			DebugUtility._0024WDb("HpRemainValue not match, src={0} dest={1}", HpRemainValue, actorHpRemainWhenBattleEnd.HpRemainValue);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
