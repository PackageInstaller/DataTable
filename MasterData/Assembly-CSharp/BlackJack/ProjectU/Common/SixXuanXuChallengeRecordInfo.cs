using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuChallengeRecordInfo
{
	[CompilerGenerated]
	private int _0024lQA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024LQA;

	[CompilerGenerated]
	private List<int> _0024mQA;

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024lQA;
		}
		[CompilerGenerated]
		set
		{
			_0024lQA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024LQA;
		}
		[CompilerGenerated]
		set
		{
			_0024LQA = value;
		}
	}

	[JsonProperty]
	public List<int> EquippedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024mQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024mQA = value;
		}
	}

	public SixXuanXuChallengeRecordInfo()
	{
		CharInfos = new List<CharSimpleInfo>();
		EquippedTalismanIds = new List<int>();
	}
}
