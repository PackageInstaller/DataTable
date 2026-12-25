using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleResultSixXuanXuExtraInfo : BattleResultExtraInfo
{
	[CompilerGenerated]
	private int _0024PZ;

	[CompilerGenerated]
	private int _0024qZ;

	[CompilerGenerated]
	private int _0024QZ;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024PZ;
		}
		[CompilerGenerated]
		set
		{
			_0024PZ = value;
		}
	}

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024qZ;
		}
		[CompilerGenerated]
		set
		{
			_0024qZ = value;
		}
	}

	public int MaxBattleRate
	{
		[CompilerGenerated]
		get
		{
			return _0024QZ;
		}
		[CompilerGenerated]
		set
		{
			_0024QZ = value;
		}
	}

	public override BattleResultExtraInfoType _0024kid()
	{
		return BattleResultExtraInfoType.SixXuanXu;
	}
}
