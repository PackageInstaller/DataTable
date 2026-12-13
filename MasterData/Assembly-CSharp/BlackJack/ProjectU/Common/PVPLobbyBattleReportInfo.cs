using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PVPLobbyBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private string _0024eNA;

	[CompilerGenerated]
	private PVPLobbyPlayerSimpleInfo _0024ENA;

	[CompilerGenerated]
	private PVPLobbyPlayerSimpleInfo _0024fNA;

	[CompilerGenerated]
	private int _0024FNA;

	[CompilerGenerated]
	private string _0024gNA;

	public Dictionary<GameInitParamType, int> BattleParamExt = new Dictionary<GameInitParamType, int>();

	[CompilerGenerated]
	private PVPLobbyBattleModeType _0024GNA;

	public string ReportName
	{
		[CompilerGenerated]
		get
		{
			return _0024eNA;
		}
		[CompilerGenerated]
		set
		{
			_0024eNA = value;
		}
	}

	public PVPLobbyPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ENA;
		}
		[CompilerGenerated]
		set
		{
			_0024ENA = value;
		}
	}

	public PVPLobbyPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024fNA;
		}
		[CompilerGenerated]
		set
		{
			_0024fNA = value;
		}
	}

	public int BattleLastMillisecond
	{
		[CompilerGenerated]
		get
		{
			return _0024FNA;
		}
		[CompilerGenerated]
		set
		{
			_0024FNA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024gNA;
		}
		[CompilerGenerated]
		set
		{
			_0024gNA = value;
		}
	}

	public PVPLobbyBattleModeType BattleMode
	{
		[CompilerGenerated]
		get
		{
			return _0024GNA;
		}
		[CompilerGenerated]
		set
		{
			_0024GNA = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.PVPLobby;

	public override string _0024Chd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public PVPLobbyPlayerSimpleInfo _0024Qkb(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
