using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildRecruit : ChatInfo
{
	[CompilerGenerated]
	private ulong _0024nDA;

	[CompilerGenerated]
	private string _0024NDA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024nDA;
		}
		[CompilerGenerated]
		set
		{
			_0024nDA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024NDA;
		}
		[CompilerGenerated]
		set
		{
			_0024NDA = value;
		}
	}
}
