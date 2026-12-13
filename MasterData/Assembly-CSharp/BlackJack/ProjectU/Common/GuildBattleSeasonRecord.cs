using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSeasonRecord
{
	[CompilerGenerated]
	private int _0024LIA;

	[CompilerGenerated]
	private long _0024mIA;

	[CompilerGenerated]
	private List<GuildBattleSeasonRecordGuildInfo> _0024MIA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024LIA;
		}
		[CompilerGenerated]
		set
		{
			_0024LIA = value;
		}
	}

	public long SeasonStartDate
	{
		[CompilerGenerated]
		get
		{
			return _0024mIA;
		}
		[CompilerGenerated]
		set
		{
			_0024mIA = value;
		}
	}

	public List<GuildBattleSeasonRecordGuildInfo> GuildInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024MIA;
		}
		[CompilerGenerated]
		private set
		{
			_0024MIA = value;
		}
	}

	public GuildBattleSeasonRecord()
	{
		GuildInfos = new List<GuildBattleSeasonRecordGuildInfo>();
	}
}
