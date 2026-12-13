using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReportSharedCommonInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private PlayerSimpleInfo _0024qz;

	[CompilerGenerated]
	private PlayerSimpleInfo _0024Qz;

	[CompilerGenerated]
	private BattleType _0024rz;

	[CompilerGenerated]
	private string _0024Rz;

	public PlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024qz;
		}
		[CompilerGenerated]
		set
		{
			_0024qz = value;
		}
	}

	public PlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Qz;
		}
		[CompilerGenerated]
		set
		{
			_0024Qz = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024rz;
		}
		[CompilerGenerated]
		set
		{
			_0024rz = value;
		}
	}

	public string WinnerUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024Rz;
		}
		[CompilerGenerated]
		set
		{
			_0024Rz = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.Common;

	public override string _0024ACd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public bool _0024iEb(string _1)
	{
		return WinnerUserId == _1;
	}
}
