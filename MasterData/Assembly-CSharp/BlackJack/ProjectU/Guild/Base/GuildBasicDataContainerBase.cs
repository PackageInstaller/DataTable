using System;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildBasicDataContainerBase : IGuildBasicDataContainerBase
{
	protected GuildBasicDataSectionBase m_dsBase;

	public virtual void _0024Wyc(GuildBasicDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public ulong _0024zXc()
	{
		return m_dsBase.m_guildBasicInfo.GuildId;
	}

	public void _0024ZXc(ulong _1)
	{
		m_dsBase.m_guildBasicInfo.GuildId = _1;
		m_dsBase._0024scd();
	}

	public string _0024ayc()
	{
		return m_dsBase.m_guildBasicInfo.GuildName;
	}

	public void _0024Ayc(string _1)
	{
		m_dsBase.m_guildBasicInfo.GuildName = _1;
		m_dsBase._0024scd();
	}

	public string _0024byc()
	{
		return m_dsBase.m_guildBasicInfo.Announcement;
	}

	public void _0024Byc(string _1)
	{
		m_dsBase.m_guildBasicInfo.Announcement = _1;
		m_dsBase._0024scd();
	}

	public void _0024cyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.CreateTime = _1;
		m_dsBase._0024scd();
	}

	public bool _0024Cyc()
	{
		return m_dsBase.m_guildBasicInfo.AutoJoin;
	}

	public void _0024dyc(bool _1)
	{
		m_dsBase.m_guildBasicInfo.AutoJoin = _1;
		m_dsBase._0024scd();
	}

	public bool _0024hyc()
	{
		return m_dsBase.m_guildBasicInfo.IsInImpeachProcess;
	}

	public void _0024Hyc(bool _1)
	{
		m_dsBase.m_guildBasicInfo.IsInImpeachProcess = _1;
		m_dsBase._0024scd();
	}

	public string _0024Eyc()
	{
		return m_dsBase.m_guildBasicInfo.DemiseTargetUserId;
	}

	public bool _0024Dyc()
	{
		return m_dsBase.m_guildBasicInfo.IsInDemiseProcess;
	}

	public void _0024eyc(bool _1, string _1 = null)
	{
		m_dsBase.m_guildBasicInfo.IsInDemiseProcess = _1;
		m_dsBase.m_guildBasicInfo.DemiseTargetUserId = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024fyc()
	{
		return m_dsBase.m_guildBasicInfo.NextDemiseTime;
	}

	public void _0024Fyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextDemiseTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024gyc()
	{
		return m_dsBase.m_guildBasicInfo.ApplyDemiseTime;
	}

	public void _0024Gyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.ApplyDemiseTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024iyc()
	{
		return m_dsBase.m_guildBasicInfo.NextImpeachTime;
	}

	public void _0024Iyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextImpeachTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024jyc()
	{
		return m_dsBase.m_guildBasicInfo.ApplyImpeachTime;
	}

	public void _0024Jyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.ApplyImpeachTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024kyc()
	{
		return m_dsBase.m_guildBasicInfo.NextDailyTime;
	}

	public void _0024Kyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextDailyTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024lyc()
	{
		return m_dsBase.m_guildBasicInfo.NextWeeklyTime;
	}

	public void _0024Lyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextWeeklyTime = _1;
		m_dsBase._0024scd();
	}

	public void _0024myc(int _1)
	{
		m_dsBase.m_guildBasicInfo.TotalActivityPoint = _1;
		m_dsBase._0024scd();
	}

	public void _0024Myc(int _1)
	{
		m_dsBase.m_guildBasicInfo.TotalActivityPoint += _1;
		m_dsBase._0024scd();
	}

	public int _0024nyc()
	{
		return m_dsBase.m_guildBasicInfo.TotalActivityPoint;
	}

	public void _0024Nyc()
	{
		m_dsBase.m_guildBasicInfo.QuitMemberAmount++;
		m_dsBase._0024scd();
	}

	public void _0024oyc()
	{
		m_dsBase.m_guildBasicInfo.QuitMemberAmount = 0;
		m_dsBase._0024scd();
	}

	public int _0024Oyc()
	{
		return m_dsBase.m_guildBasicInfo.QuitMemberAmount;
	}

	public void _0024pyc(bool _1)
	{
		if (m_dsBase.m_guildBasicInfo.IsAdvertise != _1)
		{
			m_dsBase.m_guildBasicInfo.IsAdvertise = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024Pyc()
	{
		m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays++;
		m_dsBase._0024scd();
	}

	public int _0024qyc()
	{
		return m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays;
	}

	public void _0024Qyc()
	{
		m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays = 0;
		m_dsBase._0024scd();
	}

	public void _0024ryc()
	{
		m_dsBase.m_guildBasicInfo.RecruitCount = 0;
		m_dsBase.m_guildBasicInfo.NextRecruitTime = DateTime.MinValue;
		m_dsBase._0024scd();
	}

	public int _0024Ryc()
	{
		return m_dsBase.m_guildBasicInfo.RecruitCount;
	}

	public void _0024syc(int _1)
	{
		m_dsBase.m_guildBasicInfo.RecruitCount = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024Syc()
	{
		return m_dsBase.m_guildBasicInfo.NextRecruitTime;
	}

	public void _0024tyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.NextRecruitTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024Tyc()
	{
		return m_dsBase.m_guildBasicInfo.ChangeNameEndTime;
	}

	public void _0024uyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.ChangeNameEndTime = _1;
		m_dsBase._0024scd();
	}

	public void _0024Uyc(long _1)
	{
		m_dsBase.m_guildBasicInfo.LastWeekMemberActivity = _1;
		m_dsBase._0024scd();
	}

	public long _0024vyc()
	{
		return m_dsBase.m_guildBasicInfo.LastWeekMemberActivity;
	}

	public void _0024Vyc(DateTime _1)
	{
		m_dsBase.m_guildBasicInfo.LastRecruitTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024wyc()
	{
		return m_dsBase.m_guildBasicInfo.LastRecruitTime;
	}
}
