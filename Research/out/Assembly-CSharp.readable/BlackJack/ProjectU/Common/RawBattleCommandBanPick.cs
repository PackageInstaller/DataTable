using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandBanPick : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024FhA;

	public List<int> TargetCharIds = new List<int>();

	[CompilerGenerated]
	private uint _0024ghA;

	[CompilerGenerated]
	private long _0024GhA;

	public List<CharInstanceInfo> PickedCharInfos = new List<CharInstanceInfo>();

	public int BanPickType
	{
		[CompilerGenerated]
		get
		{
			return _0024FhA;
		}
		[CompilerGenerated]
		set
		{
			_0024FhA = value;
		}
	}

	public uint UsedPublicBanPickTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024ghA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ghA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024GhA;
		}
		[CompilerGenerated]
		set
		{
			_0024GhA = value;
		}
	}

	public RawBattleCommandBanPick(ControllerId p1, int p2, List<int> p3, uint p4)
		: base(p1, BattleCommandType.BanPick)
	{
		BanPickType = p2;
		TargetCharIds.AddRange(p3);
		UsedPublicBanPickTimeOut = p4;
	}

	public override string ToString()
	{
		string p = $"CommandType:{_0024rId()}, ControllerId:{_0024QId()}, BanPickType:{BanPickType}, TargetCharIds:";
		return CommonReportLog.CollectionReportLog(TargetCharIds, p, ",");
	}

	public void _0024jjb(uint p1)
	{
		UsedPublicBanPickTimeOut = p1;
	}
}
