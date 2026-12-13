using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class PassLevelRecordSummaryInfo
{
	[CompilerGenerated]
	private int _0024uKA;

	[CompilerGenerated]
	private int _0024UKA;

	public List<PassLevelRecordCharInfo> CharInfoList = new List<PassLevelRecordCharInfo>();

	[CompilerGenerated]
	private ulong _0024vKA;

	[CompilerGenerated]
	private string _0024VKA;

	public int TurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024uKA;
		}
		[CompilerGenerated]
		set
		{
			_0024uKA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024UKA;
		}
		[CompilerGenerated]
		set
		{
			_0024UKA = value;
		}
	}

	[JsonIgnore]
	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024vKA;
		}
		[CompilerGenerated]
		set
		{
			_0024vKA = value;
		}
	}

	public string InstanceKey
	{
		[CompilerGenerated]
		get
		{
			return _0024VKA;
		}
		[CompilerGenerated]
		set
		{
			_0024VKA = value;
		}
	}
}
