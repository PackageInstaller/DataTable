using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfCooperateDelegateMission : GuildMomentInfo
{
	[CompilerGenerated]
	private int _0024kHA;

	[CompilerGenerated]
	private string _0024KHA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024kHA;
		}
		[CompilerGenerated]
		set
		{
			_0024kHA = value;
		}
	}

	public string AssistUser
	{
		[CompilerGenerated]
		get
		{
			return _0024KHA;
		}
		[CompilerGenerated]
		set
		{
			_0024KHA = value;
		}
	}

	public bool _0024eIb()
	{
		return !string.IsNullOrEmpty(AssistUser);
	}
}
