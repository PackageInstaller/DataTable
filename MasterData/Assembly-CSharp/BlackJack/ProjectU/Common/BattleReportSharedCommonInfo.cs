using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReportSharedCommonInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private PlayerSimpleInfo _0024tz;

	[CompilerGenerated]
	private PlayerSimpleInfo _0024Tz;

	[CompilerGenerated]
	private BattleType _0024uz;

	[CompilerGenerated]
	private string _0024Uz;

	public PlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024tz;
		}
		[CompilerGenerated]
		set
		{
			_0024tz = value;
		}
	}

	public PlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Tz;
		}
		[CompilerGenerated]
		set
		{
			_0024Tz = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024uz;
		}
		[CompilerGenerated]
		set
		{
			_0024uz = value;
		}
	}

	public string WinnerUserId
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

	public override BattleRecordType BattleRecordType => BattleRecordType.Common;

	public override string _0024Chd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public bool _0024JEb(string _1)
	{
		return WinnerUserId == _1;
	}
}
