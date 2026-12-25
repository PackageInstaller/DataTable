using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private string _0024xNA;

	[CompilerGenerated]
	private PVPLobbyPlayerSimpleInfo _0024XNA;

	[CompilerGenerated]
	private PVPLobbyPlayerSimpleInfo _0024yNA;

	[CompilerGenerated]
	private int _0024YNA;

	[CompilerGenerated]
	private string _0024zNA;

	public Dictionary<GameInitParamType, int> BattleParamExt = new Dictionary<GameInitParamType, int>();

	[CompilerGenerated]
	private PVPLobbyBattleModeType _0024ZNA;

	public string ReportName
	{
		[CompilerGenerated]
		get
		{
			return _0024xNA;
		}
		[CompilerGenerated]
		set
		{
			_0024xNA = value;
		}
	}

	public PVPLobbyPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XNA;
		}
		[CompilerGenerated]
		set
		{
			_0024XNA = value;
		}
	}

	public PVPLobbyPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024yNA;
		}
		[CompilerGenerated]
		set
		{
			_0024yNA = value;
		}
	}

	public int BattleLastMillisecond
	{
		[CompilerGenerated]
		get
		{
			return _0024YNA;
		}
		[CompilerGenerated]
		set
		{
			_0024YNA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024zNA;
		}
		[CompilerGenerated]
		set
		{
			_0024zNA = value;
		}
	}

	public PVPLobbyBattleModeType BattleMode
	{
		[CompilerGenerated]
		get
		{
			return _0024ZNA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZNA = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.PVPLobby;

	public override string _0024Eid(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public PVPLobbyPlayerSimpleInfo _0024WKb(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
