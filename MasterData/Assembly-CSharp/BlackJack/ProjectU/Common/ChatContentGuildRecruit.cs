using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildRecruit : ChatInfo
{
	[CompilerGenerated]
	private ulong _0024sdA;

	[CompilerGenerated]
	private string _0024SdA;

	public ulong GuildId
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

	public string GuildName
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
