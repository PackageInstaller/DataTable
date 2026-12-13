using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildMissionInfo
{
	[CompilerGenerated]
	private int _0024oHA;

	[CompilerGenerated]
	private DateTime _0024OHA;

	public List<int> CompleteCondProgress = new List<int>();

	[CompilerGenerated]
	private bool _0024pHA;

	public List<string> GetRewardMembers = new List<string>();

	[CompilerGenerated]
	private int _0024PHA;

	public int MissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024oHA;
		}
		[CompilerGenerated]
		set
		{
			_0024oHA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OHA;
		}
		[CompilerGenerated]
		set
		{
			_0024OHA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024pHA;
		}
		[CompilerGenerated]
		set
		{
			_0024pHA = value;
		}
	}

	public int FromScheduleId
	{
		[CompilerGenerated]
		get
		{
			return _0024PHA;
		}
		[CompilerGenerated]
		set
		{
			_0024PHA = value;
		}
	}
}
