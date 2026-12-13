using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildActivityDataContainerBase : IGuildActivityDataContainerBase, IGuildExpeditionActivityDataContainerBase
{
	protected GuildActivityDataSectionBase m_dsBase;

	public virtual void _0024YXc(GuildActivityDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public List<GuildActivityInfo> _0024WXc()
	{
		return m_dsBase.m_activityInfos;
	}

	public bool _0024xXc(GuildActivityInfo _1)
	{
		m_dsBase.m_activityInfos.Add(_1);
		m_dsBase._0024scd();
		return true;
	}

	public bool _0024XXc(ulong _1)
	{
		GuildActivityInfo guildActivityInfo = _0024yXc(_1);
		if (guildActivityInfo == null)
		{
			return false;
		}
		m_dsBase.m_activityInfos.Remove(guildActivityInfo);
		m_dsBase._0024scd();
		return true;
	}

	public GuildActivityInfo _0024yXc(ulong _1)
	{
		return m_dsBase.m_activityInfos.Find((GuildActivityInfo guildActivityInfo) => guildActivityInfo.InstanceId == _1);
	}

	public int _0024sXc()
	{
		return m_dsBase.m_lastSuccessExpeditionLevelId;
	}

	public void _0024SXc(int _1)
	{
		m_dsBase.m_lastSuccessExpeditionLevelId = _1;
		m_dsBase._0024scd();
	}

	public void _0024tXc(ulong _1, ExpeditionBossInfo _1)
	{
		if (_0024yXc(_1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo)
		{
			guildExpeditionActivityInfo.ExpedtionInfos.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024TXc(ulong _1, int _1)
	{
		if (_0024yXc(_1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo)
		{
			ExpeditionBossInfo expeditionBossInfo = _0024PG(_1, _1);
			if (expeditionBossInfo != null)
			{
				guildExpeditionActivityInfo.ExpedtionInfos.Remove(expeditionBossInfo);
				m_dsBase._0024scd();
			}
		}
	}

	public ExpeditionBossInfo _0024PG(ulong _1, int _1)
	{
		if (!(_0024yXc(_1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo))
		{
			return null;
		}
		return guildExpeditionActivityInfo.ExpedtionInfos.Find((ExpeditionBossInfo expeditionBossInfo) => expeditionBossInfo.BossId == _1);
	}

	public void _0024uXc(ulong _1, int _1, int _1, GuildExpeditionFightInfo _1 = null)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024PG(_1, _1);
		if (expeditionBossInfo == null)
		{
			return;
		}
		expeditionBossInfo.Fight += _1;
		if (_1 != null)
		{
			if (!expeditionBossInfo.FightMemebers.Contains(_1.UserId))
			{
				expeditionBossInfo.FightMemebers.Add(_1.UserId);
			}
			if (expeditionBossInfo.ExpeditionFightRecords.Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildExpeditionMaxCount))
			{
				expeditionBossInfo.ExpeditionFightRecords.RemoveAt(0);
			}
			expeditionBossInfo.ExpeditionFightRecords.Add(_1);
		}
		m_dsBase._0024scd();
	}

	public void _0024UXc(ulong _1, int _1, string _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024PG(_1, _1);
		if (expeditionBossInfo != null && !expeditionBossInfo.GetRewardMembers.Contains(_1))
		{
			expeditionBossInfo.GetRewardMembers.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024vXc(ulong _1, int _1, string _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024PG(_1, _1);
		if (expeditionBossInfo == null || !expeditionBossInfo.FightMemebers.Contains(_1))
		{
			return;
		}
		expeditionBossInfo.FightMemebers.Remove(_1);
		List<GuildExpeditionFightInfo> expeditionFightRecords = expeditionBossInfo.ExpeditionFightRecords;
		for (int i = 0; i < expeditionFightRecords.Count; i++)
		{
			GuildExpeditionFightInfo guildExpeditionFightInfo = expeditionFightRecords.get_Item(i);
			if (guildExpeditionFightInfo.UserId == _1)
			{
				expeditionBossInfo.Fight -= guildExpeditionFightInfo.Fight;
				expeditionFightRecords.RemoveAt(i);
				break;
			}
		}
		m_dsBase._0024scd();
	}

	public void _0024VXc(ulong _1, int _1, string _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024PG(_1, _1);
		if (expeditionBossInfo != null && expeditionBossInfo.GetRewardMembers.Contains(_1))
		{
			expeditionBossInfo.GetRewardMembers.Remove(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024wXc(ulong _1, int _1, DateTime _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024PG(_1, _1);
		if (expeditionBossInfo != null)
		{
			expeditionBossInfo.FightMemebers.Clear();
			expeditionBossInfo.GetRewardMembers.Clear();
			expeditionBossInfo.FightStartTime = _1;
			expeditionBossInfo.ExpeditionFightRecords.Clear();
			m_dsBase._0024scd();
		}
	}
}
