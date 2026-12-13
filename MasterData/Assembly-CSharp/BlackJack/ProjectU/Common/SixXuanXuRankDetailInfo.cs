using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuRankDetailInfo
{
	[CompilerGenerated]
	private int _0024MQA;

	[CompilerGenerated]
	private string _0024nQA;

	[CompilerGenerated]
	private int _0024NQA;

	[CompilerGenerated]
	private Dictionary<int, SixXuanXuChallengeRecordInfo> _0024oQA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024MQA;
		}
		[CompilerGenerated]
		set
		{
			_0024MQA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024nQA;
		}
		[CompilerGenerated]
		set
		{
			_0024nQA = value;
		}
	}

	public int TotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024NQA;
		}
		[CompilerGenerated]
		set
		{
			_0024NQA = value;
		}
	}

	[JsonProperty]
	public Dictionary<int, SixXuanXuChallengeRecordInfo> ChallengeRecords
	{
		[CompilerGenerated]
		get
		{
			return _0024oQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024oQA = value;
		}
	}

	public SixXuanXuRankDetailInfo()
	{
		ChallengeRecords = new Dictionary<int, SixXuanXuChallengeRecordInfo>();
	}
}
