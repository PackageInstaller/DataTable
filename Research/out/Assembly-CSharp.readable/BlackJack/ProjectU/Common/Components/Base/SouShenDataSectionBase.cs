using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SouShenDataSectionBase : DataSection
{
	[CompilerGenerated]
	private SouShenGuildHallInfo _0024zTb;

	[CompilerGenerated]
	private SouShenSelectCardInfo _0024ZTb;

	[CompilerGenerated]
	private SouShenActiveTaskInfo _0024aub;

	public Dictionary<int, SouShenAchievementTypeInfo> AchievmentTypeInfoDict = new Dictionary<int, SouShenAchievementTypeInfo>();

	public HashSet<int> FinishedExploreEvents = new HashSet<int>();

	public Dictionary<int, DateTime> ExploreEventStartTimes = new Dictionary<int, DateTime>();

	public Dictionary<int, SouShenExploreClientData> ExploreClientDatas = new Dictionary<int, SouShenExploreClientData>();

	public SouShenGuildHallInfo GuildHallInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024zTb;
		}
		[CompilerGenerated]
		set
		{
			_0024zTb = value;
		}
	}

	public SouShenSelectCardInfo SelectCardInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ZTb;
		}
		[CompilerGenerated]
		set
		{
			_0024ZTb = value;
		}
	}

	public SouShenActiveTaskInfo ActiveTaskInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aub;
		}
		[CompilerGenerated]
		set
		{
			_0024aub = value;
		}
	}

	public override DataSectionId _0024YqD()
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
