using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private string _0024TMA;

	[CompilerGenerated]
	private PVPLobbyPlayerSimpleInfo _0024uMA;

	[CompilerGenerated]
	private PVPLobbyPlayerSimpleInfo _0024UMA;

	[CompilerGenerated]
	private int _0024vMA;

	[CompilerGenerated]
	private string _0024VMA;

	public Dictionary<GameInitParamType, int> BattleParamExt = new Dictionary<GameInitParamType, int>();

	[CompilerGenerated]
	private PVPLobbyBattleModeType _0024wMA;

	public string ReportName
	{
		[CompilerGenerated]
		get
		{
			return _0024TMA;
		}
		[CompilerGenerated]
		set
		{
			_0024TMA = value;
		}
	}

	public PVPLobbyPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024uMA;
		}
		[CompilerGenerated]
		set
		{
			_0024uMA = value;
		}
	}

	public PVPLobbyPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024UMA;
		}
		[CompilerGenerated]
		set
		{
			_0024UMA = value;
		}
	}

	public int BattleLastMillisecond
	{
		[CompilerGenerated]
		get
		{
			return _0024vMA;
		}
		[CompilerGenerated]
		set
		{
			_0024vMA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024VMA;
		}
		[CompilerGenerated]
		set
		{
			_0024VMA = value;
		}
	}

	public PVPLobbyBattleModeType BattleMode
	{
		[CompilerGenerated]
		get
		{
			return _0024wMA;
		}
		[CompilerGenerated]
		set
		{
			_0024wMA = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.PVPLobby;

	public override string _0024ACd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public PVPLobbyPlayerSimpleInfo _0024nkb(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
