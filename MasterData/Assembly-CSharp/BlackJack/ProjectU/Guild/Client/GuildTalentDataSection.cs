using System;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Guild.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Guild.Client;

public class GuildTalentDataSection : GuildTalentDataSectionBase, IGuildDataSection, IGuildSelfDataSectionBase
{
	public int TodayItemId { get; set; }

	public DateTime NextRefreshTime { get; set; }

	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ProGuildTalentDSInfo proGuildTalentDSInfo = _1 as ProGuildTalentDSInfo;
		foreach (ProGuildTalentStatusInfo item in proGuildTalentDSInfo.GuildTalentInfo)
		{
			m_talentId2Exp.Add(item.TalentID, PBTransformer._0024uAB(item));
		}
		m_recommendedTalentId = proGuildTalentDSInfo.RecommendedTalentID;
		_0024Kcb((ushort)proGuildTalentDSInfo.Version, (ushort)proGuildTalentDSInfo.Version);
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		TodayItemId = 0;
		NextRefreshTime = DateTime.MinValue;
	}
}
