using System;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildBasicDataContainerBase : IGuildBasicDataContainerBase
{
	protected GuildBasicDataSectionBase m_dsBase;

	public virtual void _0024NDC(GuildBasicDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public ulong _0024qdC()
	{
		return m_dsBase.m_guildBasicInfo.GuildId;
	}

	public void _0024QdC(ulong p1)
	{
		m_dsBase.m_guildBasicInfo.GuildId = p1;
		m_dsBase._0024wHd();
	}

	public string _0024rdC()
	{
		return m_dsBase.m_guildBasicInfo.GuildName;
	}

	public void _0024RdC(string p1)
	{
		m_dsBase.m_guildBasicInfo.GuildName = p1;
		m_dsBase._0024wHd();
	}

	public string _0024sdC()
	{
		return m_dsBase.m_guildBasicInfo.Announcement;
	}

	public void _0024SdC(string p1)
	{
		m_dsBase.m_guildBasicInfo.Announcement = p1;
		m_dsBase._0024wHd();
	}

	public void _0024tdC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.CreateTime = p1;
		m_dsBase._0024wHd();
	}

	public bool _0024TdC()
	{
		return m_dsBase.m_guildBasicInfo.AutoJoin;
	}

	public void _0024udC(bool p1)
	{
		m_dsBase.m_guildBasicInfo.AutoJoin = p1;
		m_dsBase._0024wHd();
	}

	public bool _0024ydC()
	{
		return m_dsBase.m_guildBasicInfo.IsInImpeachProcess;
	}

	public void _0024YdC(bool p1)
	{
		m_dsBase.m_guildBasicInfo.IsInImpeachProcess = p1;
		m_dsBase._0024wHd();
	}

	public string _0024VdC()
	{
		return m_dsBase.m_guildBasicInfo.DemiseTargetUserId;
	}

	public bool _0024UdC()
	{
		return m_dsBase.m_guildBasicInfo.IsInDemiseProcess;
	}

	public void _0024vdC(bool p1, string p2 = null)
	{
		m_dsBase.m_guildBasicInfo.IsInDemiseProcess = p1;
		m_dsBase.m_guildBasicInfo.DemiseTargetUserId = p2;
		m_dsBase._0024wHd();
	}

	public DateTime _0024wdC()
	{
		return m_dsBase.m_guildBasicInfo.NextDemiseTime;
	}

	public void _0024WdC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.NextDemiseTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024xdC()
	{
		return m_dsBase.m_guildBasicInfo.ApplyDemiseTime;
	}

	public void _0024XdC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.ApplyDemiseTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024zdC()
	{
		return m_dsBase.m_guildBasicInfo.NextImpeachTime;
	}

	public void _0024ZdC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.NextImpeachTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024aDC()
	{
		return m_dsBase.m_guildBasicInfo.ApplyImpeachTime;
	}

	public void _0024ADC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.ApplyImpeachTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024bDC()
	{
		return m_dsBase.m_guildBasicInfo.NextDailyTime;
	}

	public void _0024BDC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.NextDailyTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024cDC()
	{
		return m_dsBase.m_guildBasicInfo.NextWeeklyTime;
	}

	public void _0024CDC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.NextWeeklyTime = p1;
		m_dsBase._0024wHd();
	}

	public void _0024dDC(int p1)
	{
		m_dsBase.m_guildBasicInfo.TotalActivityPoint = p1;
		m_dsBase._0024wHd();
	}

	public void _0024DDC(int p1)
	{
		m_dsBase.m_guildBasicInfo.TotalActivityPoint += p1;
		m_dsBase._0024wHd();
	}

	public int _0024eDC()
	{
		return m_dsBase.m_guildBasicInfo.TotalActivityPoint;
	}

	public void _0024EDC()
	{
		m_dsBase.m_guildBasicInfo.QuitMemberAmount++;
		m_dsBase._0024wHd();
	}

	public void _0024fDC()
	{
		m_dsBase.m_guildBasicInfo.QuitMemberAmount = 0;
		m_dsBase._0024wHd();
	}

	public int _0024FDC()
	{
		return m_dsBase.m_guildBasicInfo.QuitMemberAmount;
	}

	public void _0024gDC(bool p1)
	{
		if (m_dsBase.m_guildBasicInfo.IsAdvertise != p1)
		{
			m_dsBase.m_guildBasicInfo.IsAdvertise = p1;
			m_dsBase._0024wHd();
		}
	}

	public void _0024GDC()
	{
		m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays++;
		m_dsBase._0024wHd();
	}

	public int _0024hDC()
	{
		return m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays;
	}

	public void _0024HDC()
	{
		m_dsBase.m_guildBasicInfo.ChairmanContinueLessActiveLevelDays = 0;
		m_dsBase._0024wHd();
	}

	public void _0024iDC()
	{
		m_dsBase.m_guildBasicInfo.RecruitCount = 0;
		m_dsBase.m_guildBasicInfo.NextRecruitTime = DateTime.MinValue;
		m_dsBase._0024wHd();
	}

	public int _0024IDC()
	{
		return m_dsBase.m_guildBasicInfo.RecruitCount;
	}

	public void _0024jDC(int p1)
	{
		m_dsBase.m_guildBasicInfo.RecruitCount = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024JDC()
	{
		return m_dsBase.m_guildBasicInfo.NextRecruitTime;
	}

	public void _0024kDC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.NextRecruitTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024KDC()
	{
		return m_dsBase.m_guildBasicInfo.ChangeNameEndTime;
	}

	public void _0024lDC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.ChangeNameEndTime = p1;
		m_dsBase._0024wHd();
	}

	public void _0024LDC(long p1)
	{
		m_dsBase.m_guildBasicInfo.LastWeekMemberActivity = p1;
		m_dsBase._0024wHd();
	}

	public long _0024mDC()
	{
		return m_dsBase.m_guildBasicInfo.LastWeekMemberActivity;
	}

	public void _0024MDC(DateTime p1)
	{
		m_dsBase.m_guildBasicInfo.LastRecruitTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024nDC()
	{
		return m_dsBase.m_guildBasicInfo.LastRecruitTime;
	}
}
