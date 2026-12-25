using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildDelegateMission : ChatInfo
{
	[CompilerGenerated]
	private int _0024JDA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024JDA;
		}
		[CompilerGenerated]
		set
		{
			_0024JDA = value;
		}
	}
}
