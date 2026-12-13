using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private int _0024oRA;

	[CompilerGenerated]
	private BattleType _0024ORA;

	[CompilerGenerated]
	private SouShenPVPPlayerSimpleInfo _0024pRA;

	[CompilerGenerated]
	private SouShenPVPPlayerSimpleInfo _0024PRA;

	[CompilerGenerated]
	private string _0024qRA;

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024oRA;
		}
		[CompilerGenerated]
		set
		{
			_0024oRA = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024ORA;
		}
		[CompilerGenerated]
		set
		{
			_0024ORA = value;
		}
	}

	public SouShenPVPPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024pRA;
		}
		[CompilerGenerated]
		set
		{
			_0024pRA = value;
		}
	}

	public SouShenPVPPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024PRA;
		}
		[CompilerGenerated]
		set
		{
			_0024PRA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024qRA;
		}
		[CompilerGenerated]
		set
		{
			_0024qRA = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.SouShenPVP;

	public bool _0024Amb(string _1)
	{
		if (_1 == null || WinUserId == null)
		{
			return false;
		}
		return WinUserId == _1;
	}

	public bool _0024bmb()
	{
		if (WinUserId != null)
		{
			return WinUserId == "";
		}
		return true;
	}

	public override string _0024ACd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public SouShenPVPPlayerSimpleInfo _0024Bmb(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
