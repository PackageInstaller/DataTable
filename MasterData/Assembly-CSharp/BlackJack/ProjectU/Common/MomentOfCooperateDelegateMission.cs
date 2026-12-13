using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfCooperateDelegateMission : GuildMomentInfo
{
	[CompilerGenerated]
	private int _0024nHA;

	[CompilerGenerated]
	private string _0024NHA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024nHA;
		}
		[CompilerGenerated]
		set
		{
			_0024nHA = value;
		}
	}

	public string AssistUser
	{
		[CompilerGenerated]
		get
		{
			return _0024NHA;
		}
		[CompilerGenerated]
		set
		{
			_0024NHA = value;
		}
	}

	public bool _0024GIb()
	{
		return !string.IsNullOrEmpty(AssistUser);
	}
}
