using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleResultSixXuanXuExtraInfo : BattleResultExtraInfo
{
	[CompilerGenerated]
	private int _0024Uz;

	[CompilerGenerated]
	private int _0024vz;

	[CompilerGenerated]
	private int _0024Vz;

	public int EntryId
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

	public int LevelId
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

	public int MaxBattleRate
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

	public override BattleResultExtraInfoType _0024gCd()
	{
		return BattleResultExtraInfoType.SixXuanXu;
	}
}
