using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionFightInfo
{
	[CompilerGenerated]
	private string _0024fiA;

	public List<int> Characters = new List<int>();

	[CompilerGenerated]
	private int _0024FiA;

	public string UserId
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

	public int Fight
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
}
