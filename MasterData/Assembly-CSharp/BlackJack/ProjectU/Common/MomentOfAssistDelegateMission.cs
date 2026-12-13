using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfAssistDelegateMission : GuildMomentInfo
{
	[CompilerGenerated]
	private int _0024oHA;

	[CompilerGenerated]
	private bool _0024OHA;

	public List<string> AssistMembers = new List<string>();

	public int DelegateMissionId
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

	public bool IsPending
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
}
