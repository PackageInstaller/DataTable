using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleReportSharedCommonInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private PlayerSimpleInfo _0024lZ;

	[CompilerGenerated]
	private PlayerSimpleInfo _0024LZ;

	[CompilerGenerated]
	private BattleType _0024mZ;

	[CompilerGenerated]
	private string _0024MZ;

	public PlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024lZ;
		}
		[CompilerGenerated]
		set
		{
			_0024lZ = value;
		}
	}

	public PlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024LZ;
		}
		[CompilerGenerated]
		set
		{
			_0024LZ = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024mZ;
		}
		[CompilerGenerated]
		set
		{
			_0024mZ = value;
		}
	}

	public string WinnerUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024MZ;
		}
		[CompilerGenerated]
		set
		{
			_0024MZ = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.Common;

	public override string _0024Eid(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public bool _0024Pfb(string p1)
	{
		return WinnerUserId == p1;
	}
}
