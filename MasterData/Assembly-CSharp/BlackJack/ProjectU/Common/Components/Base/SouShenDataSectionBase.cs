using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SouShenDataSectionBase : DataSection
{
	[CompilerGenerated]
	private SouShenGuildHallInfo _0024CTb;

	[CompilerGenerated]
	private SouShenSelectCardInfo _0024dTb;

	[CompilerGenerated]
	private SouShenActiveTaskInfo _0024DTb;

	public Dictionary<int, SouShenAchievementTypeInfo> AchievmentTypeInfoDict = new Dictionary<int, SouShenAchievementTypeInfo>();

	public HashSet<int> FinishedExploreEvents = new HashSet<int>();

	public Dictionary<int, DateTime> ExploreEventStartTimes = new Dictionary<int, DateTime>();

	public Dictionary<int, SouShenExploreClientData> ExploreClientDatas = new Dictionary<int, SouShenExploreClientData>();

	public SouShenGuildHallInfo GuildHallInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CTb;
		}
		[CompilerGenerated]
		set
		{
			_0024CTb = value;
		}
	}

	public SouShenSelectCardInfo SelectCardInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024dTb;
		}
		[CompilerGenerated]
		set
		{
			_0024dTb = value;
		}
	}

	public SouShenActiveTaskInfo ActiveTaskInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024DTb;
		}
		[CompilerGenerated]
		set
		{
			_0024DTb = value;
		}
	}

	public override DataSectionId _0024WpD()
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
