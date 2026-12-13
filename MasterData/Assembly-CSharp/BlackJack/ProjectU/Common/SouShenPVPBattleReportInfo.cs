using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPBattleReportInfo : BattleReportInfoBase
{
	[CompilerGenerated]
	private int _0024YsA;

	[CompilerGenerated]
	private BattleType _0024zsA;

	[CompilerGenerated]
	private SouShenPVPPlayerSimpleInfo _0024ZsA;

	[CompilerGenerated]
	private SouShenPVPPlayerSimpleInfo _0024aSA;

	[CompilerGenerated]
	private string _0024ASA;

	public int BattleSceneId
	{
		[CompilerGenerated]
		get
		{
			return _0024YsA;
		}
		[CompilerGenerated]
		set
		{
			_0024YsA = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024zsA;
		}
		[CompilerGenerated]
		set
		{
			_0024zsA = value;
		}
	}

	public SouShenPVPPlayerSimpleInfo AttackerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ZsA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZsA = value;
		}
	}

	public SouShenPVPPlayerSimpleInfo DefenderInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aSA;
		}
		[CompilerGenerated]
		set
		{
			_0024aSA = value;
		}
	}

	public string WinUserId
	{
		[CompilerGenerated]
		get
		{
			return _0024ASA;
		}
		[CompilerGenerated]
		set
		{
			_0024ASA = value;
		}
	}

	public override BattleRecordType BattleRecordType => BattleRecordType.SouShenPVP;

	public bool _0024emb(string _1)
	{
		if (_1 == null || WinUserId == null)
		{
			return false;
		}
		return WinUserId == _1;
	}

	public bool _0024Emb()
	{
		if (WinUserId != null)
		{
			return WinUserId == "";
		}
		return true;
	}

	public override string _0024Chd(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo.Name;
		}
		return AttackerInfo.Name;
	}

	public SouShenPVPPlayerSimpleInfo _0024fmb(string _1)
	{
		if (_1 == AttackerInfo.UserId)
		{
			return DefenderInfo;
		}
		return AttackerInfo;
	}
}
