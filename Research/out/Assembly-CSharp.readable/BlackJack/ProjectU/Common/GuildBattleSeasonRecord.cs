using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleSeasonRecord
{
	[CompilerGenerated]
	private int _0024GjA;

	[CompilerGenerated]
	private long _0024hjA;

	[CompilerGenerated]
	private List<GuildBattleSeasonRecordGuildInfo> _0024HjA;

	public int SeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024GjA;
		}
		[CompilerGenerated]
		set
		{
			_0024GjA = value;
		}
	}

	public long SeasonStartDate
	{
		[CompilerGenerated]
		get
		{
			return _0024hjA;
		}
		[CompilerGenerated]
		set
		{
			_0024hjA = value;
		}
	}

	public List<GuildBattleSeasonRecordGuildInfo> GuildInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024HjA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HjA = value;
		}
	}

	public GuildBattleSeasonRecord()
	{
		GuildInfos = new List<GuildBattleSeasonRecordGuildInfo>();
	}
}
