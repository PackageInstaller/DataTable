using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandBanPick : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024KGA;

	public List<int> TargetCharIds = new List<int>();

	[CompilerGenerated]
	private uint _0024lGA;

	[CompilerGenerated]
	private long _0024LGA;

	public List<CharInstanceInfo> PickedCharInfos = new List<CharInstanceInfo>();

	public int BanPickType
	{
		[CompilerGenerated]
		get
		{
			return _0024KGA;
		}
		[CompilerGenerated]
		set
		{
			_0024KGA = value;
		}
	}

	public uint UsedPublicBanPickTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024lGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024lGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024LGA;
		}
		[CompilerGenerated]
		set
		{
			_0024LGA = value;
		}
	}

	public RawBattleCommandBanPick(ControllerId _1, int _1, List<int> _1, uint _1)
		: base(_1, BattleCommandType.BanPick)
	{
		BanPickType = _1;
		TargetCharIds.AddRange(_1);
		UsedPublicBanPickTimeOut = _1;
	}

	public override string ToString()
	{
		string text = $"CommandType:{_0024ndd()}, ControllerId:{_0024Mdd()}, BanPickType:{BanPickType}, TargetCharIds:";
		return CommonReportLog.CollectionReportLog(TargetCharIds, text, ",");
	}

	public void _0024AIb(uint _1)
	{
		UsedPublicBanPickTimeOut = _1;
	}
}
