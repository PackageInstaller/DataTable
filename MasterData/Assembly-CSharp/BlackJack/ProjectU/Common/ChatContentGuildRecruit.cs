using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentGuildRecruit : ChatInfo
{
	[CompilerGenerated]
	private ulong _0024vdA;

	[CompilerGenerated]
	private string _0024VdA;

	public ulong GuildId
	{
		[CompilerGenerated]
		get
		{
			return _0024vdA;
		}
		[CompilerGenerated]
		set
		{
			_0024vdA = value;
		}
	}

	public string GuildName
	{
		[CompilerGenerated]
		get
		{
			return _0024VdA;
		}
		[CompilerGenerated]
		set
		{
			_0024VdA = value;
		}
	}
}
