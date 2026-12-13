using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSeasonRecord
{
	[CompilerGenerated]
	private int _0024OIA;

	[CompilerGenerated]
	private long _0024pIA;

	[CompilerGenerated]
	private List<GuildBattleSeasonRecordGuildInfo> _0024PIA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024OIA;
		}
		[CompilerGenerated]
		set
		{
			_0024OIA = value;
		}
	}

	public long SeasonStartDate
	{
		[CompilerGenerated]
		get
		{
			return _0024pIA;
		}
		[CompilerGenerated]
		set
		{
			_0024pIA = value;
		}
	}

	public List<GuildBattleSeasonRecordGuildInfo> GuildInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024PIA;
		}
		[CompilerGenerated]
		private set
		{
			_0024PIA = value;
		}
	}

	public GuildBattleSeasonRecord()
	{
		GuildInfos = new List<GuildBattleSeasonRecordGuildInfo>();
	}
}
