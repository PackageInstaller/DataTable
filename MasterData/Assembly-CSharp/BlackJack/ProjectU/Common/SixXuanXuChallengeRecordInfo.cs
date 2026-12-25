using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class SixXuanXuChallengeRecordInfo
{
	[CompilerGenerated]
	private int _0024ORA;

	[CompilerGenerated]
	private List<CharSimpleInfo> _0024pRA;

	[CompilerGenerated]
	private List<int> _0024PRA;

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024ORA;
		}
		[CompilerGenerated]
		set
		{
			_0024ORA = value;
		}
	}

	public List<CharSimpleInfo> CharInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024pRA;
		}
		[CompilerGenerated]
		set
		{
			_0024pRA = value;
		}
	}

	[JsonProperty]
	public List<int> EquippedTalismanIds
	{
		[CompilerGenerated]
		get
		{
			return _0024PRA;
		}
		[CompilerGenerated]
		private set
		{
			_0024PRA = value;
		}
	}

	public SixXuanXuChallengeRecordInfo()
	{
		CharInfos = new List<CharSimpleInfo>();
		EquippedTalismanIds = new List<int>();
	}
}
