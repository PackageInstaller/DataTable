using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private int _0024RSA;

	[CompilerGenerated]
	private BattleType _0024sSA;

	[CompilerGenerated]
	private SouShenPVPPlayerSimpleInfo _0024SSA;

	[CompilerGenerated]
	private SouShenPVPPlayerSimpleInfo _0024tSA;

	[CompilerGenerated]
	private string _0024TSA;

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024RSA;
		}
		[CompilerGenerated]
		set
		{
			_0024RSA = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024sSA;
		}
		[CompilerGenerated]
		set
		{
			_0024sSA = value;
		}
	}

	public SouShenPVPPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024SSA;
		}
		[CompilerGenerated]
		set
		{
			_0024SSA = value;
		}
	}

	public SouShenPVPPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024tSA;
		}
		[CompilerGenerated]
		set
		{
			_0024tSA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024TSA;
		}
		[CompilerGenerated]
		set
		{
			_0024TSA = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.SouShenPVP;

	public bool _0024kMb(string p1)
	{
		if (p1 == null || WinUserId == null)
		{
			return false;
		}
		return WinUserId == p1;
	}

	public bool _0024KMb()
	{
		if (WinUserId != null)
		{
			return WinUserId == "";
		}
		return true;
	}

	public override string _0024Eid(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public SouShenPVPPlayerSimpleInfo _0024lMb(string p1)
	{
		if (p1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
