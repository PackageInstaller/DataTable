using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildHelpDelegateMission : ChatInfo
{
	[CompilerGenerated]
	private int _0024kDA;

	[CompilerGenerated]
	private string _0024KDA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024kDA;
		}
		[CompilerGenerated]
		set
		{
			_0024kDA = value;
		}
	}

	public string TargetName
	{
		[CompilerGenerated]
		get
		{
			return _0024KDA;
		}
		[CompilerGenerated]
		set
		{
			_0024KDA = value;
		}
	}
}
