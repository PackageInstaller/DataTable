using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuChallengeRecordInfo
{
	[CompilerGenerated]
	private int _0024VrA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024wrA;

	[CompilerGenerated]
	private List<int> _0024WrA;

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024VrA;
		}
		[CompilerGenerated]
		set
		{
			_0024VrA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024wrA;
		}
		[CompilerGenerated]
		set
		{
			_0024wrA = value;
		}
	}

	[JsonProperty]
	public List<int> EquippedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024WrA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WrA = value;
		}
	}

	public SixXuanXuChallengeRecordInfo()
	{
		CharInfos = new List<CharSimpleInfo>();
		EquippedTalismanIds = new List<int>();
	}
}
