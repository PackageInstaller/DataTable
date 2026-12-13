using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleResultSixXuanXuExtraInfo : BattleResultExtraInfo
{
	[CompilerGenerated]
	private int _0024Xz;

	[CompilerGenerated]
	private int _0024yz;

	[CompilerGenerated]
	private int _0024Yz;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024Xz;
		}
		[CompilerGenerated]
		set
		{
			_0024Xz = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024yz;
		}
		[CompilerGenerated]
		set
		{
			_0024yz = value;
		}
	}

	public int MaxBattleRate
	{
		[CompilerGenerated]
		get
		{
			return _0024Yz;
		}
		[CompilerGenerated]
		set
		{
			_0024Yz = value;
		}
	}

	public override BattleResultExtraInfoType _0024ihd()
	{
		return BattleResultExtraInfoType.SixXuanXu;
	}
}
