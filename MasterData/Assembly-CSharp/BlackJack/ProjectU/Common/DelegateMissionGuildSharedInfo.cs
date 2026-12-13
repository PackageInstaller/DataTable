using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class DelegateMissionGuildSharedInfo
{
	[CompilerGenerated]
	private ulong _0024keA;

	public List<string> SharedAssistUsers = new List<string>();

	[CompilerGenerated]
	private DateTime _0024KeA;

	public ulong Seq
	{
		[CompilerGenerated]
		get
		{
			return _0024keA;
		}
		[CompilerGenerated]
		set
		{
			_0024keA = value;
		}
	}

	public DateTime NextAskSharedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024KeA;
		}
		[CompilerGenerated]
		set
		{
			_0024KeA = value;
		}
	}

	public int _0024RGb()
	{
		return SharedAssistUsers.Count;
	}
}
