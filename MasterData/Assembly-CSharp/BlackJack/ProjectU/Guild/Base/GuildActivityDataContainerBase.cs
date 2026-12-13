using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildActivityDataContainerBase : IGuildActivityDataContainerBase, IGuildExpeditionActivityDataContainerBase
{
	protected GuildActivityDataSectionBase m_dsBase;

	public virtual void _0024UcC(GuildActivityDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public List<GuildActivityInfo> _0024ScC()
	{
		return m_dsBase.m_activityInfos;
	}

	public bool _0024tcC(GuildActivityInfo _1)
	{
		m_dsBase.m_activityInfos.Add(_1);
		m_dsBase._0024uGd();
		return true;
	}

	public bool _0024TcC(ulong _1)
	{
		GuildActivityInfo guildActivityInfo = _0024ucC(_1);
		if (guildActivityInfo == null)
		{
			return false;
		}
		m_dsBase.m_activityInfos.Remove(guildActivityInfo);
		m_dsBase._0024uGd();
		return true;
	}

	public GuildActivityInfo _0024ucC(ulong _1)
	{
		return m_dsBase.m_activityInfos.Find((GuildActivityInfo guildActivityInfo) => guildActivityInfo.InstanceId == _1);
	}

	public int _0024ocC()
	{
		return m_dsBase.m_lastSuccessExpeditionLevelId;
	}

	public void _0024OcC(int _1)
	{
		m_dsBase.m_lastSuccessExpeditionLevelId = _1;
		m_dsBase._0024uGd();
	}

	public void _0024pcC(ulong _1, ExpeditionBossInfo _1)
	{
		if (_0024ucC(_1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo)
		{
			guildExpeditionActivityInfo.ExpedtionInfos.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024PcC(ulong _1, int _1)
	{
		if (_0024ucC(_1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo)
		{
			ExpeditionBossInfo expeditionBossInfo = _0024qG(_1, _1);
			if (expeditionBossInfo != null)
			{
				guildExpeditionActivityInfo.ExpedtionInfos.Remove(expeditionBossInfo);
				m_dsBase._0024uGd();
			}
		}
	}

	public ExpeditionBossInfo _0024qG(ulong _1, int _1)
	{
		if (!(_0024ucC(_1) is GuildExpeditionActivityInfo guildExpeditionActivityInfo))
		{
			return null;
		}
		return guildExpeditionActivityInfo.ExpedtionInfos.Find((ExpeditionBossInfo expeditionBossInfo) => expeditionBossInfo.BossId == _1);
	}

	public void _0024qcC(ulong _1, int _1, int _1, GuildExpeditionFightInfo _1 = null)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(_1, _1);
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
		m_dsBase._0024uGd();
	}

	public void _0024QcC(ulong _1, int _1, string _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(_1, _1);
		if (expeditionBossInfo != null && !expeditionBossInfo.GetRewardMembers.Contains(_1))
		{
			expeditionBossInfo.GetRewardMembers.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024rcC(ulong _1, int _1, string _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(_1, _1);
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
		m_dsBase._0024uGd();
	}

	public void _0024RcC(ulong _1, int _1, string _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(_1, _1);
		if (expeditionBossInfo != null && expeditionBossInfo.GetRewardMembers.Contains(_1))
		{
			expeditionBossInfo.GetRewardMembers.Remove(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024scC(ulong _1, int _1, DateTime _1)
	{
		ExpeditionBossInfo expeditionBossInfo = _0024qG(_1, _1);
		if (expeditionBossInfo != null)
		{
			expeditionBossInfo.FightMemebers.Clear();
			expeditionBossInfo.GetRewardMembers.Clear();
			expeditionBossInfo.FightStartTime = _1;
			expeditionBossInfo.ExpeditionFightRecords.Clear();
			m_dsBase._0024uGd();
		}
	}
}
