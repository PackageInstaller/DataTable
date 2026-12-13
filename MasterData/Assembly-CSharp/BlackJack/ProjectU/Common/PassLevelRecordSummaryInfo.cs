using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class PassLevelRecordSummaryInfo
{
	[CompilerGenerated]
	private int _0024ELA;

	[CompilerGenerated]
	private int _0024fLA;

	public List<PassLevelRecordCharInfo> CharInfoList = new List<PassLevelRecordCharInfo>();

	[CompilerGenerated]
	private ulong _0024FLA;

	[CompilerGenerated]
	private string _0024gLA;

	public int TurnCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ELA;
		}
		[CompilerGenerated]
		set
		{
			_0024ELA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024fLA;
		}
		[CompilerGenerated]
		set
		{
			_0024fLA = value;
		}
	}

	[JsonIgnore]
	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024FLA;
		}
		[CompilerGenerated]
		set
		{
			_0024FLA = value;
		}
	}

	public string InstanceKey
	{
		[CompilerGenerated]
		get
		{
			return _0024gLA;
		}
		[CompilerGenerated]
		set
		{
			_0024gLA = value;
		}
	}
}
