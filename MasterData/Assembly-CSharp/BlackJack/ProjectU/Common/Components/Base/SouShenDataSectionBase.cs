using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SouShenDataSectionBase : DataSection
{
	[CompilerGenerated]
	private SouShenGuildHallInfo _0024FQb;

	[CompilerGenerated]
	private SouShenSelectCardInfo _0024gQb;

	[CompilerGenerated]
	private SouShenActiveTaskInfo _0024GQb;

	public Dictionary<int, SouShenAchievementTypeInfo> AchievmentTypeInfoDict = new Dictionary<int, SouShenAchievementTypeInfo>();

	public HashSet<int> FinishedExploreEvents = new HashSet<int>();

	public Dictionary<int, DateTime> ExploreEventStartTimes = new Dictionary<int, DateTime>();

	public Dictionary<int, SouShenExploreClientData> ExploreClientDatas = new Dictionary<int, SouShenExploreClientData>();

	public SouShenGuildHallInfo GuildHallInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024FQb;
		}
		[CompilerGenerated]
		set
		{
			_0024FQb = value;
		}
	}

	public SouShenSelectCardInfo SelectCardInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024gQb;
		}
		[CompilerGenerated]
		set
		{
			_0024gQb = value;
		}
	}

	public SouShenActiveTaskInfo ActiveTaskInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024GQb;
		}
		[CompilerGenerated]
		set
		{
			_0024GQb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_SouShen;
	}

	public override void ClearInitedData()
	{
		GuildHallInfo = null;
		SelectCardInfo = null;
		ActiveTaskInfo = null;
		AchievmentTypeInfoDict.Clear();
		FinishedExploreEvents.Clear();
		ExploreEventStartTimes.Clear();
		ExploreClientDatas.Clear();
	}
}
