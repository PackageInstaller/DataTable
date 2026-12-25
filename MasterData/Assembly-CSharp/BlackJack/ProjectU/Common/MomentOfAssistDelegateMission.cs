using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfAssistDelegateMission : GuildMomentInfo
{
	[CompilerGenerated]
	private int _0024giA;

	[CompilerGenerated]
	private bool _0024GiA;

	public List<string> AssistMembers = new List<string>();

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024giA;
		}
		[CompilerGenerated]
		set
		{
			_0024giA = value;
		}
	}

	public bool IsPending
	{
		[CompilerGenerated]
		get
		{
			return _0024GiA;
		}
		[CompilerGenerated]
		set
		{
			_0024GiA = value;
		}
	}
}
