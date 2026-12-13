using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class DelegateMissionGuildSharedInfo
{
	[CompilerGenerated]
	private ulong _0024neA;

	public List<string> SharedAssistUsers = new List<string>();

	[CompilerGenerated]
	private DateTime _0024NeA;

	public ulong Seq
	{
		[CompilerGenerated]
		get
		{
			return _0024neA;
		}
		[CompilerGenerated]
		set
		{
			_0024neA = value;
		}
	}

	public DateTime NextAskSharedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024NeA;
		}
		[CompilerGenerated]
		set
		{
			_0024NeA = value;
		}
	}

	public int _0024uGb()
	{
		return SharedAssistUsers.Count;
	}
}
