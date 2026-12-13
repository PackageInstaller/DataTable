using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionTeamInfo
{
	[CompilerGenerated]
	private bool _0024gIA;

	[CompilerGenerated]
	private List<int> _0024GIA;

	public bool ColdState
	{
		[CompilerGenerated]
		get
		{
			return _0024gIA;
		}
		[CompilerGenerated]
		set
		{
			_0024gIA = value;
		}
	}

	public List<int> CharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024GIA;
		}
		[CompilerGenerated]
		private set
		{
			_0024GIA = value;
		}
	}

	public GuildExpeditionTeamInfo()
	{
		ColdState = true;
		CharIds = new List<int>();
	}
}
