using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuRankDetailInfo
{
	[CompilerGenerated]
	private int _0024qRA;

	[CompilerGenerated]
	private string _0024QRA;

	[CompilerGenerated]
	private int _0024rRA;

	[CompilerGenerated]
	private Dictionary<int, SixXuanXuChallengeRecordInfo> _0024RRA;

	public int EntryId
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

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024QRA;
		}
		[CompilerGenerated]
		set
		{
			_0024QRA = value;
		}
	}

	public int TotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024rRA;
		}
		[CompilerGenerated]
		set
		{
			_0024rRA = value;
		}
	}

	[JsonProperty]
	public Dictionary<int, SixXuanXuChallengeRecordInfo> ChallengeRecords
	{
		[CompilerGenerated]
		get
		{
			return _0024RRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RRA = value;
		}
	}

	public SixXuanXuRankDetailInfo()
	{
		ChallengeRecords = new Dictionary<int, SixXuanXuChallengeRecordInfo>();
	}
}
