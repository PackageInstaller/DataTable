using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class MomentOfCooperateDelegateMission : GuildMomentInfo
{
	[CompilerGenerated]
	private int _0024fiA;

	[CompilerGenerated]
	private string _0024FiA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024fiA;
		}
		[CompilerGenerated]
		set
		{
			_0024fiA = value;
		}
	}

	public string AssistUser
	{
		[CompilerGenerated]
		get
		{
			return _0024FiA;
		}
		[CompilerGenerated]
		set
		{
			_0024FiA = value;
		}
	}

	public bool _0024Mjb()
	{
		return !string.IsNullOrEmpty(AssistUser);
	}
}
