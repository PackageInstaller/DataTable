using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionTeamInfo
{
	[CompilerGenerated]
	private bool _0024yIA;

	[CompilerGenerated]
	private List<int> _0024YIA;

	public bool ColdState
	{
		[CompilerGenerated]
		get
		{
			return _0024yIA;
		}
		[CompilerGenerated]
		set
		{
			_0024yIA = value;
		}
	}

	public List<int> CharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YIA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YIA = value;
		}
	}

	public GuildExpeditionTeamInfo()
	{
		ColdState = true;
		CharIds = new List<int>();
	}
}
