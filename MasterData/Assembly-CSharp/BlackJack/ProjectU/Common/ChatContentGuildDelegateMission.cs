using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildDelegateMission : ChatInfo
{
	[CompilerGenerated]
	private int _0024OdA;

	public int DelegateMissionId
	{
		[CompilerGenerated]
		get
		{
			return _0024OdA;
		}
		[CompilerGenerated]
		set
		{
			_0024OdA = value;
		}
	}
}
