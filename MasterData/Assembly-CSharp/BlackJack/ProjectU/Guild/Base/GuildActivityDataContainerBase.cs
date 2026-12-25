using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildActivityDataContainerBase : IGuildActivityDataContainerBase, IGuildExpeditionActivityDataContainerBase
{
	protected GuildActivityDataSectionBase m_dsBase;

	public virtual void _0024PdC(GuildActivityDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public List<GuildActivityInfo> _0024NdC()
	{
		return m_dsBase.m_activityInfos;
	}

	public bool _0024odC(GuildActivityInfo p1)
	{
		m_dsBase.m_activityInfos.Add(p1);
		m_dsBase._0024wHd();
		return true;
	}

	public bool _0024OdC(ulong p1)
	{
		GuildActivityInfo guildActivityInfo = _0024pdC(p1);
		if (guildActivityInfo == null)
		{
			return false;
		}
		m_dsBase.m_activityInfos.Remove(guildActivityInfo);
		m_dsBase._0024wHd();
		return true;
	}

	public GuildActivityInfo _0024pdC(ulong p1)
	{
		return m_dsBase.m_activityInfos.Find((GuildActivityInfo guildActivityInfo) => guildActivityInfo.InstanceId == p1);
	}

	public int _0024jdC()
	{
		return m_dsBase.m_lastSuccessExpeditionLevelId;
	}

	public void _0024JdC(int p1)
	{
		m_dsBase.m_lastSuccessExpeditionLevelId = p1;
		m_dsBase._0024wHd();
	}

	public void _0024kdC(ulong p1, ExpeditionBossInfo p2)
	{
		if (_0024pdC(p1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo)
		{
			guildExpeditionActivityInfo.ExpedtionInfos.Add(p2);
			m_dsBase._0024wHd();
		}
	}

	public void _0024KdC(ulong p1, int p2)
	{
		if (_0024pdC(p1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo)
		{
			ExpeditionBossInfo expeditionBossInfo = _0024qG(p1, p2);
			if (expeditionBossInfo != null)
			{
				guildExpeditionActivityInfo.ExpedtionInfos.Remove(expeditionBossInfo);
				m_dsBase._0024wHd();
			}
		}
	}

	public ExpeditionBossInfo _0024qG(ulong p1, int p2)
	{
		if (!(_0024pdC(p1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo))
		{
			return null;
		}
		return guildExpeditionActivityInfo.ExpedtionInfos.Find((ExpeditionBossInfo expeditionBossInfo) => expeditionBossInfo.BossId == p2);
	}

	public void _0024ldC(ulong p1, int p2, int p3, GuildExpeditionFightInfo p4 = null)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(p1, p2);
		if (expeditionBossInfo == null)
		{
			return;
		}
		expeditionBossInfo.Fight += p3;
		if (p4 != null)
		{
			if (!expeditionBossInfo.FightMemebers.Contains(p4.UserId))
			{
				expeditionBossInfo.FightMemebers.Add(p4.UserId);
			}
			if (expeditionBossInfo.ExpeditionFightRecords.Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildExpeditionMaxCount))
			{
				expeditionBossInfo.ExpeditionFightRecords.RemoveAt(0);
			}
			expeditionBossInfo.ExpeditionFightRecords.Add(p4);
		}
		m_dsBase._0024wHd();
	}

	public void _0024LdC(ulong p1, int p2, string p3)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(p1, p2);
		if (expeditionBossInfo != null && !expeditionBossInfo.GetRewardMembers.Contains(p3))
		{
			expeditionBossInfo.GetRewardMembers.Add(p3);
			m_dsBase._0024wHd();
		}
	}

	public void _0024mdC(ulong p1, int p2, string p3)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(p1, p2);
		if (expeditionBossInfo == null || !expeditionBossInfo.FightMemebers.Contains(p3))
		{
			return;
		}
		expeditionBossInfo.FightMemebers.Remove(p3);
		List<GuildExpeditionFightInfo> expeditionFightRecords = expeditionBossInfo.ExpeditionFightRecords;
		for (int i = 0; i < expeditionFightRecords.Count; i++)
		{
			GuildExpeditionFightInfo guildExpeditionFightInfo = expeditionFightRecords.get_Item(i);
			if (guildExpeditionFightInfo.UserId == p3)
			{
				expeditionBossInfo.Fight -= guildExpeditionFightInfo.Fight;
				expeditionFightRecords.RemoveAt(i);
				break;
			}
		}
		m_dsBase._0024wHd();
	}

	public void _0024MdC(ulong p1, int p2, string p3)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(p1, p2);
		if (expeditionBossInfo != null && expeditionBossInfo.GetRewardMembers.Contains(p3))
		{
			expeditionBossInfo.GetRewardMembers.Remove(p3);
			m_dsBase._0024wHd();
		}
	}

	public void _0024ndC(ulong p1, int p2, DateTime p3)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(p1, p2);
		if (expeditionBossInfo != null)
		{
			expeditionBossInfo.FightMemebers.Clear();
			expeditionBossInfo.GetRewardMembers.Clear();
			expeditionBossInfo.FightStartTime = p3;
			expeditionBossInfo.ExpeditionFightRecords.Clear();
			m_dsBase._0024wHd();
		}
	}
}
