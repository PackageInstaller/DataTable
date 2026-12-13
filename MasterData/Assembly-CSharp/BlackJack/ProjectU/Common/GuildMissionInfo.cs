using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildMissionInfo
{
	[CompilerGenerated]
	private int _0024rHA;

	[CompilerGenerated]
	private DateTime _0024RHA;

	public List<int> CompleteCondProgress = new List<int>();

	[CompilerGenerated]
	private bool _0024sHA;

	public List<string> GetRewardMembers = new List<string>();

	[CompilerGenerated]
	private int _0024SHA;

	public int MissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024rHA;
		}
		[CompilerGenerated]
		set
		{
			_0024rHA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024RHA;
		}
		[CompilerGenerated]
		set
		{
			_0024RHA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024sHA;
		}
		[CompilerGenerated]
		set
		{
			_0024sHA = value;
		}
	}

	public int FromScheduleId
	{
		[CompilerGenerated]
		get
		{
			return _0024SHA;
		}
		[CompilerGenerated]
		set
		{
			_0024SHA = value;
		}
	}
}
