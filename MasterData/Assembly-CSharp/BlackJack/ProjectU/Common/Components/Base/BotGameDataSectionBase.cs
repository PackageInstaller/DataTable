using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class BotGameDataSectionBase : DataSection
{
	public readonly Dictionary<int, BotGameGSEntryInfo> m_entryInfos = new Dictionary<int, BotGameGSEntryInfo>();

	[CompilerGenerated]
	private BotGameBottedInfo _0024lqb;

	[CompilerGenerated]
	private BotGameSeasonRedisInfo _0024Lqb;

	public Dictionary<ulong, int> m_instanceId2CacheIndex = new Dictionary<ulong, int>();

	public UpdateCacheList<BotGameAidLogInfo> m_aidLogInfos = new UpdateCacheList<BotGameAidLogInfo>();

	public int m_nextAidLogIndex;

	public BotGameBottedInfo CurBottedInfoRT
	{
		[CompilerGenerated]
		get
		{
			return _0024lqb;
		}
		[CompilerGenerated]
		set
		{
			_0024lqb = value;
		}
	}

	public BotGameSeasonRedisInfo CurSeasonInfoRT
	{
		[CompilerGenerated]
		get
		{
			return _0024Lqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Lqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_BotGame;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_entryInfos.Clear();
		m_aidLogInfos._0024bnb();
		m_instanceId2CacheIndex.Clear();
	}
}
