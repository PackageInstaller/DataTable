using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildDelegateMission : ChatInfo
{
	[CompilerGenerated]
	private int _0024RdA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024RdA;
		}
		[CompilerGenerated]
		set
		{
			_0024RdA = value;
		}
	}
}
