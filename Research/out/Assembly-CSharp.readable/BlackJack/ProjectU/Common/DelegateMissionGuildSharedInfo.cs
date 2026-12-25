using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class DelegateMissionGuildSharedInfo
{
	[CompilerGenerated]
	private ulong _0024fEA;

	public List<string> SharedAssistUsers = new List<string>();

	[CompilerGenerated]
	private DateTime _0024FEA;

	public ulong Seq
	{
		[CompilerGenerated]
		get
		{
			return _0024fEA;
		}
		[CompilerGenerated]
		set
		{
			_0024fEA = value;
		}
	}

	public DateTime NextAskSharedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FEA;
		}
		[CompilerGenerated]
		set
		{
			_0024FEA = value;
		}
	}

	public int _0024aHb()
	{
		return SharedAssistUsers.Count;
	}
}
