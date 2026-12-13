using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandBanPick : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024NGA;

	public List<int> TargetCharIds = new List<int>();

	[CompilerGenerated]
	private uint _0024oGA;

	[CompilerGenerated]
	private long _0024OGA;

	public List<CharInstanceInfo> PickedCharInfos = new List<CharInstanceInfo>();

	public int BanPickType
	{
		[CompilerGenerated]
		get
		{
			return _0024NGA;
		}
		[CompilerGenerated]
		set
		{
			_0024NGA = value;
		}
	}

	public uint UsedPublicBanPickTimeOut
	{
		[CompilerGenerated]
		get
		{
			return _0024oGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024oGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OGA;
		}
		[CompilerGenerated]
		set
		{
			_0024OGA = value;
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
		string text = $"CommandType:{_0024pHd()}, ControllerId:{_0024OHd()}, BanPickType:{BanPickType}, TargetCharIds:";
		return CommonReportLog.CollectionReportLog(TargetCharIds, text, ",");
	}

	public void _0024dIb(uint _1)
	{
		UsedPublicBanPickTimeOut = _1;
	}
}
