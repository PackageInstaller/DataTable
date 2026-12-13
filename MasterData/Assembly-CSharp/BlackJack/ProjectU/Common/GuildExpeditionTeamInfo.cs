using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildExpeditionTeamInfo
{
	[CompilerGenerated]
	private bool _0024dIA;

	[CompilerGenerated]
	private List<int> _0024DIA;

	public bool ColdState
	{
		[CompilerGenerated]
		get
		{
			return _0024dIA;
		}
		[CompilerGenerated]
		set
		{
			_0024dIA = value;
		}
	}

	public List<int> CharIds
	{
		[CompilerGenerated]
		get
		{
			return _0024DIA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DIA = value;
		}
	}

	public GuildExpeditionTeamInfo()
	{
		ColdState = true;
		CharIds = new List<int>();
	}
}
