using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildHelpDelegateMission : ChatInfo
{
	[CompilerGenerated]
	private int _0024sdA;

	[CompilerGenerated]
	private string _0024SdA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024sdA;
		}
		[CompilerGenerated]
		set
		{
			_0024sdA = value;
		}
	}

	public string TargetName
	{
		[CompilerGenerated]
		get
		{
			return _0024SdA;
		}
		[CompilerGenerated]
		set
		{
			_0024SdA = value;
		}
	}
}
