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

	public GuildContext(IGameEnv _1)
	{
		m_gameEnv = _1;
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

	public IGuildDataSection GetDS(GuildDataSectionId _1)
	{
		foreach (IGuildDataSection dataSection in m_dataSections)
		{
			if (dataSection._0024WdC() == _1)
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

	public Guild CreateGuildFromPB(ProGuildInfo _1)
	{
		GuildDataContainerProvider guildDataContainerProvider = new GuildDataContainerProvider();
		GuildBasicDataSection guildBasicDataSection = CreateDS<GuildBasicDataSection>();
		guildBasicDataSection.InitFromPB(_1.BasicInfo);
		GuildBasicDataContainer guildBasicDataContainer = new GuildBasicDataContainer();
		guildBasicDataContainer._0024SCC(guildBasicDataSection);
		guildDataContainerProvider._0024RG(guildBasicDataContainer);
		GuildMembersDataSection guildMembersDataSection = CreateDS<GuildMembersDataSection>();
		guildMembersDataSection.InitFromPB(_1.MembersInfo);
		GuildMembersDataContainer guildMembersDataContainer = new GuildMembersDataContainer();
		guildMembersDataContainer._0024JdC(guildMembersDataSection);
		guildDataContainerProvider._0024sG(guildMembersDataContainer);
		GuildMomentDataSection guildMomentDataSection = CreateDS<GuildMomentDataSection>();
		guildMomentDataSection.InitFromPB(_1.MomentDSInfo);
		GuildMomentDataContainer guildMomentDataContainer = new GuildMomentDataContainer();
		guildMomentDataContainer._0024RdC(guildMomentDataSection);
		guildDataContainerProvider._0024SG(guildMomentDataContainer);
		GuildMissionDataSection guildMissionDataSection = CreateDS<GuildMissionDataSection>();
		guildMissionDataSection.InitFromPB(_1.MissionDSInfo);
		GuildMissionDataContainer guildMissionDataContainer = new GuildMissionDataContainer();
		guildMissionDataContainer._0024NdC(guildMissionDataSection);
		guildDataContainerProvider._0024tG(guildMissionDataContainer);
		GuildLogDataSection guildLogDataSection = CreateDS<GuildLogDataSection>();
		guildLogDataSection.InitFromPB(_1.LogDSInfo);
		GuildLogDataContainer guildLogDataContainer = new GuildLogDataContainer();
		guildLogDataContainer._0024xG(guildLogDataSection);
		guildDataContainerProvider._0024TG(guildLogDataContainer);
		GuildActivityDataSection guildActivityDataSection = CreateDS<GuildActivityDataSection>();
		guildActivityDataSection.InitFromPB(_1.ActivityDSInfo);
		GuildActivityDataContainer guildActivityDataContainer = new GuildActivityDataContainer();
		guildActivityDataContainer._0024UcC(guildActivityDataSection);
		guildDataContainerProvider._0024uG(guildActivityDataContainer);
		GuildOperationalActivityDataSection guildOperationalActivityDataSection = CreateDS<GuildOperationalActivityDataSection>();
		guildOperationalActivityDataSection.InitFromPB(_1.OperationalActivityDSInfo);
		GuildOperationalActivityDataContainer guildOperationalActivityDataContainer = new GuildOperationalActivityDataContainer();
		guildOperationalActivityDataContainer._0024TdC(guildOperationalActivityDataSection);
		guildDataContainerProvider._0024UG(guildOperationalActivityDataContainer);
		GuildTalentDataSection guildTalentDataSection = CreateDS<GuildTalentDataSection>();
		guildTalentDataSection.InitFromPB(_1.GuildTalentDSInfo);
		GuildTalentDataContainer guildTalentDataContainer = new GuildTalentDataContainer();
		guildTalentDataContainer.Init(guildTalentDataSection);
		guildDataContainerProvider._0024vG(guildTalentDataContainer);
		GuildExpeditionTeamDataSection guildExpeditionTeamDataSection = CreateDS<GuildExpeditionTeamDataSection>();
		guildExpeditionTeamDataSection.InitFromPB(_1.ExpeditionTeamDSInfo);
		GuildExpeditionTeamDataContainer guildExpeditionTeamDataContainer = new GuildExpeditionTeamDataContainer();
		guildExpeditionTeamDataContainer.Init(guildExpeditionTeamDataSection);
		guildDataContainerProvider._0024VG(guildExpeditionTeamDataContainer);
		GuildBattlePveDataSection guildBattlePveDataSection = CreateDS<GuildBattlePveDataSection>();
		GuildBattlePveDataContainer guildBattlePveDataContainer = new GuildBattlePveDataContainer();
		guildBattlePveDataContainer.Init(guildBattlePveDataSection);
		guildDataContainerProvider._0024wG(guildBattlePveDataContainer);
		GuildGuildBattleDataSection guildGuildBattleDataSection = CreateDS<GuildGuildBattleDataSection>();
		guildGuildBattleDataSection.InitFromPB(_1.BattleDSInfo);
		GuildGuildBattleDataContainer guildGuildBattleDataContainer = new GuildGuildBattleDataContainer();
		guildGuildBattleDataContainer.Init(guildGuildBattleDataSection);
		guildDataContainerProvider._0024WG(guildGuildBattleDataContainer);
		m_guild = new Guild(guildDataContainerProvider, this);
		m_guild._0024fcC();
		return m_guild;
	}

	public void SetTalentTodayItemInfo(int _1, DateTime _1)
	{
		GuildTalentDataSection guildTalentDataSection = (GuildTalentDataSection)GetDS(GuildDataSectionId.TalentDS);
		if (guildTalentDataSection != null)
		{
			guildTalentDataSection.TodayItemId = _1;
			guildTalentDataSection.NextRefreshTime = _1;
		}
	}

	public void UpdateGuildFromPB(ProGuildInfo _1)
	{
		if (_1.BasicInfo != null)
		{
			GetDS(GuildDataSectionId.BasicDS).InitFromPB(_1.BasicInfo);
		}
		if (_1.MembersInfo != null)
		{
			GetDS(GuildDataSectionId.MembersDS).InitFromPB(_1.MembersInfo);
		}
		if (_1.MomentDSInfo != null)
		{
			GetDS(GuildDataSectionId.MomentDS).InitFromPB(_1.MomentDSInfo);
		}
		if (_1.MissionDSInfo != null)
		{
			GetDS(GuildDataSectionId.MissionDS).InitFromPB(_1.MissionDSInfo);
		}
		if (_1.LogDSInfo != null)
		{
			GetDS(GuildDataSectionId.LogDS).InitFromPB(_1.LogDSInfo);
		}
		if (_1.ActivityDSInfo != null)
		{
			GetDS(GuildDataSectionId.ActivityDS).InitFromPB(_1.ActivityDSInfo);
		}
		if (_1.OperationalActivityDSInfo != null)
		{
			GetDS(GuildDataSectionId.OperationalActivityDS).InitFromPB(_1.OperationalActivityDSInfo);
		}
		if (_1.GuildTalentDSInfo != null)
		{
			GetDS(GuildDataSectionId.TalentDS).InitFromPB(_1.GuildTalentDSInfo);
		}
		if (_1.ExpeditionTeamDSInfo != null)
		{
			GetDS(GuildDataSectionId.ExpeditionTeamDS).InitFromPB(_1.ExpeditionTeamDSInfo);
		}
		if (_1.BattleDSInfo != null)
		{
			GetDS(GuildDataSectionId.GuildBattleDS).InitFromPB(_1.BattleDSInfo);
		}
		m_guild._0024fcC();
	}

	public DateTime GetCurrDateTime()
	{
		return m_gameEnv.GetCurrServerTime();
	}
}
