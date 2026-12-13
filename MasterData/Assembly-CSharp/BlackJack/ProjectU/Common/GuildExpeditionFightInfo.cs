using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionFightInfo
{
	[CompilerGenerated]
	private string _0024iiA;

	public List<int> Characters = new List<int>();

	[CompilerGenerated]
	private int _0024IiA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iiA;
		}
		[CompilerGenerated]
		set
		{
			_0024iiA = value;
		}
	}

	public int Fight
	{
		[CompilerGenerated]
		get
		{
			return _0024IiA;
		}
		[CompilerGenerated]
		set
		{
			_0024IiA = value;
		}
	}
}
