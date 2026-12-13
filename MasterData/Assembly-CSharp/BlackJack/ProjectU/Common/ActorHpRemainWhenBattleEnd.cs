using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActorHpRemainWhenBattleEnd
{
	[CompilerGenerated]
	private int _0024bz;

	[CompilerGenerated]
	private int _0024Bz;

	[CompilerGenerated]
	private int _0024cz;

	[CompilerGenerated]
	private int _0024Cz;

	[CompilerGenerated]
	private int _0024dz;

	[CompilerGenerated]
	private int _0024Dz;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024bz;
		}
		[CompilerGenerated]
		set
		{
			_0024bz = value;
		}
	}

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024Bz;
		}
		[CompilerGenerated]
		set
		{
			_0024Bz = value;
		}
	}

	public int HpRemainPercent
	{
		[CompilerGenerated]
		get
		{
			return _0024cz;
		}
		[CompilerGenerated]
		set
		{
			_0024cz = value;
		}
	}

	public int HpRemainValue
	{
		[CompilerGenerated]
		get
		{
			return _0024Cz;
		}
		[CompilerGenerated]
		set
		{
			_0024Cz = value;
		}
	}

	public int SourceType
	{
		[CompilerGenerated]
		get
		{
			return _0024dz;
		}
		[CompilerGenerated]
		set
		{
			_0024dz = value;
		}
	}

	public int BattleTeamType
	{
		[CompilerGenerated]
		get
		{
			return _0024Dz;
		}
		[CompilerGenerated]
		set
		{
			_0024Dz = value;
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
			DebugUtility._0024Pdb("ActorId not match, src={0} dest={1}", ActorId, actorHpRemainWhenBattleEnd.ActorId);
			return false;
		}
		if (CharId != actorHpRemainWhenBattleEnd.CharId)
		{
			DebugUtility._0024Pdb("CharId not match, src={0} dest={1}", CharId, actorHpRemainWhenBattleEnd.CharId);
			return false;
		}
		if (HpRemainPercent != actorHpRemainWhenBattleEnd.HpRemainPercent)
		{
			DebugUtility._0024Pdb("HpRemainPercent not match, src={0} dest={1}", HpRemainPercent, actorHpRemainWhenBattleEnd.HpRemainPercent);
			return false;
		}
		if (SourceType != actorHpRemainWhenBattleEnd.SourceType)
		{
			DebugUtility._0024Pdb("SourceType not match, src={0} dest={1}", SourceType, actorHpRemainWhenBattleEnd.SourceType);
			return false;
		}
		if (BattleTeamType != actorHpRemainWhenBattleEnd.BattleTeamType)
		{
			DebugUtility._0024Pdb("BattleTeamType not match, src={0} dest={1}", BattleTeamType, actorHpRemainWhenBattleEnd.BattleTeamType);
			return false;
		}
		if (HpRemainValue != actorHpRemainWhenBattleEnd.HpRemainValue)
		{
			DebugUtility._0024Pdb("HpRemainValue not match, src={0} dest={1}", HpRemainValue, actorHpRemainWhenBattleEnd.HpRemainValue);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
