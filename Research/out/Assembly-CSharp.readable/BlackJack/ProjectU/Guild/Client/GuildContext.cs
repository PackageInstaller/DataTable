using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildContext : IGuildContextEnv, IGuildContextEnvBase
{
	private Guild m_guild;

	protected List<IGuildDataSection> m_dataSections = new List<IGuildDataSection>();

	private IGameEnv m_gameEnv;

	public GuildContext(IGameEnv p1)
	{
		m_gameEnv = p1;
	}

	public Guild GetGuild()
	{
		return m_guild;
	}

	protected T CreateDS<T>() where T : GuildSelfDataSectionBase, IGuildDataSection, new()
	{
		T val = new T();
		m_dataSections.Add(val);
		return val;
	}

	public IGuildDataSection GetDS(GuildDataSectionId p1)
	{
		foreach (IGuildDataSection dataSection in m_dataSections)
		{
			if (dataSection._0024ReC() == p1)
			{
				return dataSection;
			}
		}
		return null;
	}

	public IEnumerable<IGuildDataSection> GetAllDS()
	{
		return m_dataSections;
	}

	public Guild CreateGuildFromPB(ProGuildInfo p1)
	{
		GuildDataContainerProvider guildDataContainerProvider = new GuildDataContainerProvider();
		GuildBasicDataSection guildBasicDataSection = CreateDS<GuildBasicDataSection>();
		guildBasicDataSection.InitFromPB(p1.BasicInfo);
		GuildBasicDataContainer guildBasicDataContainer = new GuildBasicDataContainer();
		guildBasicDataContainer._0024NDC(guildBasicDataSection);
		guildDataContainerProvider._0024RG(guildBasicDataContainer);
		GuildMembersDataSection guildMembersDataSection = CreateDS<GuildMembersDataSection>();
		guildMembersDataSection.InitFromPB(p1.MembersInfo);
		GuildMembersDataContainer guildMembersDataContainer = new GuildMembersDataContainer();
		guildMembersDataContainer._0024EeC(guildMembersDataSection);
		guildDataContainerProvider._0024sG(guildMembersDataContainer);
		GuildMomentDataSection guildMomentDataSection = CreateDS<GuildMomentDataSection>();
		guildMomentDataSection.InitFromPB(p1.MomentDSInfo);
		GuildMomentDataContainer guildMomentDataContainer = new GuildMomentDataContainer();
		guildMomentDataContainer._0024MeC(guildMomentDataSection);
		guildDataContainerProvider._0024SG(guildMomentDataContainer);
		GuildMissionDataSection guildMissionDataSection = CreateDS<GuildMissionDataSection>();
		guildMissionDataSection.InitFromPB(p1.MissionDSInfo);
		GuildMissionDataContainer guildMissionDataContainer = new GuildMissionDataContainer();
		guildMissionDataContainer._0024IeC(guildMissionDataSection);
		guildDataContainerProvider._0024tG(guildMissionDataContainer);
		GuildLogDataSection guildLogDataSection = CreateDS<GuildLogDataSection>();
		guildLogDataSection.InitFromPB(p1.LogDSInfo);
		GuildLogDataContainer guildLogDataContainer = new GuildLogDataContainer();
		guildLogDataContainer._0024xG(guildLogDataSection);
		guildDataContainerProvider._0024TG(guildLogDataContainer);
		GuildActivityDataSection guildActivityDataSection = CreateDS<GuildActivityDataSection>();
		guildActivityDataSection.InitFromPB(p1.ActivityDSInfo);
		GuildActivityDataContainer guildActivityDataContainer = new GuildActivityDataContainer();
		guildActivityDataContainer._0024PdC(guildActivityDataSection);
		guildDataContainerProvider._0024uG(guildActivityDataContainer);
		GuildOperationalActivityDataSection guildOperationalActivityDataSection = CreateDS<GuildOperationalActivityDataSection>();
		guildOperationalActivityDataSection.InitFromPB(p1.OperationalActivityDSInfo);
		GuildOperationalActivityDataContainer guildOperationalActivityDataContainer = new GuildOperationalActivityDataContainer();
		guildOperationalActivityDataContainer._0024OeC(guildOperationalActivityDataSection);
		guildDataContainerProvider._0024UG(guildOperationalActivityDataContainer);
		GuildTalentDataSection guildTalentDataSection = CreateDS<GuildTalentDataSection>();
		guildTalentDataSection.InitFromPB(p1.GuildTalentDSInfo);
		GuildTalentDataContainer guildTalentDataContainer = new GuildTalentDataContainer();
		guildTalentDataContainer.Init(guildTalentDataSection);
		guildDataContainerProvider._0024vG(guildTalentDataContainer);
		GuildExpeditionTeamDataSection guildExpeditionTeamDataSection = CreateDS<GuildExpeditionTeamDataSection>();
		guildExpeditionTeamDataSection.InitFromPB(p1.ExpeditionTeamDSInfo);
		GuildExpeditionTeamDataContainer guildExpeditionTeamDataContainer = new GuildExpeditionTeamDataContainer();
		guildExpeditionTeamDataContainer.Init(guildExpeditionTeamDataSection);
		guildDataContainerProvider._0024VG(guildExpeditionTeamDataContainer);
		GuildBattlePveDataSection p2 = CreateDS<GuildBattlePveDataSection>();
		GuildBattlePveDataContainer guildBattlePveDataContainer = new GuildBattlePveDataContainer();
		guildBattlePveDataContainer.Init(p2);
		guildDataContainerProvider._0024wG(guildBattlePveDataContainer);
		GuildGuildBattleDataSection guildGuildBattleDataSection = CreateDS<GuildGuildBattleDataSection>();
		guildGuildBattleDataSection.InitFromPB(p1.BattleDSInfo);
		GuildGuildBattleDataContainer guildGuildBattleDataContainer = new GuildGuildBattleDataContainer();
		guildGuildBattleDataContainer.Init(guildGuildBattleDataSection);
		guildDataContainerProvider._0024WG(guildGuildBattleDataContainer);
		m_guild = new Guild(guildDataContainerProvider, this);
		m_guild._0024adC();
		return m_guild;
	}

	public void SetTalentTodayItemInfo(int p1, DateTime p2)
	{
		GuildTalentDataSection guildTalentDataSection = (GuildTalentDataSection)GetDS(GuildDataSectionId.TalentDS);
		if (guildTalentDataSection != null)
		{
			guildTalentDataSection.TodayItemId = p1;
			guildTalentDataSection.NextRefreshTime = p2;
		}
	}

	public void UpdateGuildFromPB(ProGuildInfo p1)
	{
		if (p1.BasicInfo != null)
		{
			GetDS(GuildDataSectionId.BasicDS).InitFromPB(p1.BasicInfo);
		}
		if (p1.MembersInfo != null)
		{
			GetDS(GuildDataSectionId.MembersDS).InitFromPB(p1.MembersInfo);
		}
		if (p1.MomentDSInfo != null)
		{
			GetDS(GuildDataSectionId.MomentDS).InitFromPB(p1.MomentDSInfo);
		}
		if (p1.MissionDSInfo != null)
		{
			GetDS(GuildDataSectionId.MissionDS).InitFromPB(p1.MissionDSInfo);
		}
		if (p1.LogDSInfo != null)
		{
			GetDS(GuildDataSectionId.LogDS).InitFromPB(p1.LogDSInfo);
		}
		if (p1.ActivityDSInfo != null)
		{
			GetDS(GuildDataSectionId.ActivityDS).InitFromPB(p1.ActivityDSInfo);
		}
		if (p1.OperationalActivityDSInfo != null)
		{
			GetDS(GuildDataSectionId.OperationalActivityDS).InitFromPB(p1.OperationalActivityDSInfo);
		}
		if (p1.GuildTalentDSInfo != null)
		{
			GetDS(GuildDataSectionId.TalentDS).InitFromPB(p1.GuildTalentDSInfo);
		}
		if (p1.ExpeditionTeamDSInfo != null)
		{
			GetDS(GuildDataSectionId.ExpeditionTeamDS).InitFromPB(p1.ExpeditionTeamDSInfo);
		}
		if (p1.BattleDSInfo != null)
		{
			GetDS(GuildDataSectionId.GuildBattleDS).InitFromPB(p1.BattleDSInfo);
		}
		m_guild._0024adC();
	}

	public DateTime GetCurrDateTime()
	{
		return m_gameEnv.GetCurrServerTime();
	}
}
