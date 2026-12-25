using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class PassLevelRecordSummaryInfo
{
	[CompilerGenerated]
	private int _0024XLA;

	[CompilerGenerated]
	private int _0024yLA;

	public List<PassLevelRecordCharInfo> CharInfoList = new List<PassLevelRecordCharInfo>();

	[CompilerGenerated]
	private ulong _0024YLA;

	[CompilerGenerated]
	private string _0024zLA;

	public int TurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024XLA;
		}
		[CompilerGenerated]
		set
		{
			_0024XLA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024yLA;
		}
		[CompilerGenerated]
		set
		{
			_0024yLA = value;
		}
	}

	[JsonIgnore]
	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024YLA;
		}
		[CompilerGenerated]
		set
		{
			_0024YLA = value;
		}
	}

	public string InstanceKey
	{
		[CompilerGenerated]
		get
		{
			return _0024zLA;
		}
		[CompilerGenerated]
		set
		{
			_0024zLA = value;
		}
	}
}
