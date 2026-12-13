using System;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildBasicDataContainerBase : IGuildBasicDataContainerBase
{
	protected GuildBasicDataSectionBase m_dsBase;

	public virtual void _0024SCC(GuildBasicDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public ulong _0024vcC()
	{
		return m_dsBase.m_guildBasicInfo.GuildId;
	}

	public void _0024VcC(ulong _1)
	{
		m_dsBase.m_guildBasicInfo.GuildId = _1;
		m_dsBase._0024uGd();
	}

	public string _0024wcC()
	{
		return m_dsBase.m_guildBasicInfo.GuildName;
	}

	public void _0024WcC(string _1)
	{
		m_dsBase.m_guildBasicInfo.GuildName = _1;
		m_dsBase._0024uGd();
	}

	public string _0024xcC()
	{
		return m_dsBase.m_guildBasicInfo.Announcement;
	}

	public void _0024XcC(string _1)
	{
		m_dsBase.m_guildBasicInfo.Announcement = _1;
		m_dsBase._0024uGd();
	}

	public void _0024ycC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.CreateTime = _1;
		m_dsBase._0024uGd();
	}

	public bool _0024YcC()
	{
		return m_dsBase.m_guildBasicInfo.AutoJoin;
	}

	public void _0024zcC(bool _1)
	{
		m_dsBase.m_guildBasicInfo.AutoJoin = _1;
		m_dsBase._0024uGd();
	}

	public bool _0024dCC()
	{
		return m_dsBase.m_guildBasicInfo.IsInImpeachProcess;
	}

	public void _0024DCC(bool _1)
	{
		m_dsBase.m_guildBasicInfo.IsInImpeachProcess = _1;
		m_dsBase._0024uGd();
	}

	public string _0024ACC()
	{
		return m_dsBase.m_guildBasicInfo.DemiseTargetUserId;
	}

	public bool _0024ZcC()
	{
		return m_dsBase.m_guildBasicInfo.IsInDemiseProcess;
	}

	public void _0024aCC(bool _1, string _1 = null)
	{
		m_dsBase.m_guildBasicInfo.IsInDemiseProcess = _1;
		m_dsBase.m_guildBasicInfo.DemiseTargetUserId = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024bCC()
	{
		return m_dsBase.m_guildBasicInfo.NextDemiseTime;
	}

	public void _0024BCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextDemiseTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024cCC()
	{
		return m_dsBase.m_guildBasicInfo.ApplyDemiseTime;
	}

	public void _0024CCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.ApplyDemiseTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024eCC()
	{
		return m_dsBase.m_guildBasicInfo.NextImpeachTime;
	}

	public void _0024ECC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextImpeachTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024fCC()
	{
		return m_dsBase.m_guildBasicInfo.ApplyImpeachTime;
	}

	public void _0024FCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.ApplyImpeachTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024gCC()
	{
		return m_dsBase.m_guildBasicInfo.NextDailyTime;
	}

	public void _0024GCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextDailyTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024hCC()
	{
		return m_dsBase.m_guildBasicInfo.NextWeeklyTime;
	}

	public void _0024HCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextWeeklyTime = _1;
		m_dsBase._0024uGd();
	}

	public void _0024iCC(int _1)
	{
		m_dsBase.m_guildBasicInfo.TotalActivityPoint = _1;
		m_dsBase._0024uGd();
	}

	public void _0024ICC(int _1)
	{
		m_dsBase.m_guildBasicInfo.TotalActivityPoint += _1;
		m_dsBase._0024uGd();
	}

	public int _0024jCC()
	{
		return m_dsBase.m_guildBasicInfo.TotalActivityPoint;
	}

	public void _0024JCC()
	{
		m_dsBase.m_guildBasicInfo.QuitMemberAmount++;
		m_dsBase._0024uGd();
	}

	public void _0024kCC()
	{
		m_dsBase.m_guildBasicInfo.QuitMemberAmount = 0;
		m_dsBase._0024uGd();
	}

	public int _0024KCC()
	{
		return m_dsBase.m_guildBasicInfo.QuitMemberAmount;
	}

	public void _0024lCC(bool _1)
	{
		if (m_dsBase.m_guildBasicInfo.IsAdvertise != _1)
		{
			m_dsBase.m_guildBasicInfo.IsAdvertise = _1;
			m_dsBase._0024uGd();
		}
	}

	public void _0024LCC()
	{
		m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays++;
		m_dsBase._0024uGd();
	}

	public int _0024mCC()
	{
		return m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays;
	}

	public void _0024MCC()
	{
		m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays = 0;
		m_dsBase._0024uGd();
	}

	public void _0024nCC()
	{
		m_dsBase.m_guildBasicInfo.RecruitCount = 0;
		m_dsBase.m_guildBasicInfo.NextRecruitTime = DateTime.MinValue;
		m_dsBase._0024uGd();
	}

	public int _0024NCC()
	{
		return m_dsBase.m_guildBasicInfo.RecruitCount;
	}

	public void _0024oCC(int _1)
	{
		m_dsBase.m_guildBasicInfo.RecruitCount = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024OCC()
	{
		return m_dsBase.m_guildBasicInfo.NextRecruitTime;
	}

	public void _0024pCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextRecruitTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024PCC()
	{
		return m_dsBase.m_guildBasicInfo.ChangeNameEndTime;
	}

	public void _0024qCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.ChangeNameEndTime = _1;
		m_dsBase._0024uGd();
	}

	public void _0024QCC(long _1)
	{
		m_dsBase.m_guildBasicInfo.LastWeekMemberActivity = _1;
		m_dsBase._0024uGd();
	}

	public long _0024rCC()
	{
		return m_dsBase.m_guildBasicInfo.LastWeekMemberActivity;
	}

	public void _0024RCC(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.LastRecruitTime = _1;
		m_dsBase._0024uGd();
	}

	public DateTime _0024sCC()
	{
		return m_dsBase.m_guildBasicInfo.LastRecruitTime;
	}
}
