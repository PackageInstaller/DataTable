using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuRankDetailInfo
{
	[CompilerGenerated]
	private int _0024xrA;

	[CompilerGenerated]
	private string _0024XrA;

	[CompilerGenerated]
	private int _0024yrA;

	[CompilerGenerated]
	private Dictionary<int, SixXuanXuChallengeRecordInfo> _0024YrA;

	public int EntryId
	{
		[CompilerGenerated]
		get
		{
			return _0024xrA;
		}
		[CompilerGenerated]
		set
		{
			_0024xrA = value;
		}
	}

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024XrA;
		}
		[CompilerGenerated]
		set
		{
			_0024XrA = value;
		}
	}

	public int TotalDamage
	{
		[CompilerGenerated]
		get
		{
			return _0024yrA;
		}
		[CompilerGenerated]
		set
		{
			_0024yrA = value;
		}
	}

	[JsonProperty]
	public Dictionary<int, SixXuanXuChallengeRecordInfo> ChallengeRecords
	{
		[CompilerGenerated]
		get
		{
			return _0024YrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YrA = value;
		}
	}

	public SixXuanXuRankDetailInfo()
	{
		ChallengeRecords = new Dictionary<int, SixXuanXuChallengeRecordInfo>();
	}
}
