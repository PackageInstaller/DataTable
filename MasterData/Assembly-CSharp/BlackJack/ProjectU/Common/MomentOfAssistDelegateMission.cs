using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfAssistDelegateMission : GuildMomentInfo
{
	[CompilerGenerated]
	private int _0024lHA;

	[CompilerGenerated]
	private bool _0024LHA;

	public List<string> AssistMembers = new List<string>();

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024lHA;
		}
		[CompilerGenerated]
		set
		{
			_0024lHA = value;
		}
	}

	public bool IsPending
	{
		[CompilerGenerated]
		get
		{
			return _0024LHA;
		}
		[CompilerGenerated]
		set
		{
			_0024LHA = value;
		}
	}
}
