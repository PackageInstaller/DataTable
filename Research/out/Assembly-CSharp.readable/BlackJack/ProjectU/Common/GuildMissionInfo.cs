using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildMissionInfo
{
	[CompilerGenerated]
	private int _0024jiA;

	[CompilerGenerated]
	private DateTime _0024JiA;

	public List<int> CompleteCondProgress = new List<int>();

	[CompilerGenerated]
	private bool _0024kiA;

	public List<string> GetRewardMembers = new List<string>();

	[CompilerGenerated]
	private int _0024KiA;

	public int MissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024jiA;
		}
		[CompilerGenerated]
		set
		{
			_0024jiA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JiA;
		}
		[CompilerGenerated]
		set
		{
			_0024JiA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024kiA;
		}
		[CompilerGenerated]
		set
		{
			_0024kiA = value;
		}
	}

	public int FromScheduleId
	{
		[CompilerGenerated]
		get
		{
			return _0024KiA;
		}
		[CompilerGenerated]
		set
		{
			_0024KiA = value;
		}
	}
}
