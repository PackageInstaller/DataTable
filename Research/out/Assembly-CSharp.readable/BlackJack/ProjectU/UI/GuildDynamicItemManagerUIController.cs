using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildDynamicItemManagerUIController : ScrollItemBaseUIController
{
	public EasyObjectPool m_scrollPool;

	public Action<GuildMomentInfo> EventOnItemMomentClick;

	public Action<GuildMomentInfo> EventOnHeadClick;

	public static readonly string m_managerPool = "ItemMananger";

	public static readonly string m_systemItemPool = "SystemChat";

	public static readonly string m_leftAssitPool = "LeftAssist";

	public static readonly string m_rightAssitPool = "RightAssist";

	public static readonly string m_leftSpeedPool = "LeftSpeed";

	public static readonly string m_rightSpeedPool = "RightSpeed";

	public static readonly string m_leftPlayBackPool = "LeftShare";

	public static readonly string m_rightPlayBackPool = "RightShare";

	public static readonly string m_leftPeakArenaPlayBackPool = "LeftSharePeakArena";

	public static readonly string m_rightPeakArenaPlayBackPool = "RightSharePeakArena";

	public void InitPool(EasyObjectPool p1)
	{
		m_scrollPool = p1;
		Init(this, p2: false);
	}

	public void UpdateInfo(GuildMomentInfo p1, bool p2)
	{
		if (p1 == null)
		{
			return;
		}
		GuildDynamicItemBaseUIController guildDynamicItemBaseUIController = ((transform.childCount > 0) ? transform.GetChild(0).GetComponent<GuildDynamicItemBaseUIController>() : null);
		if (!(guildDynamicItemBaseUIController != null) || Moment2PoolName(guildDynamicItemBaseUIController.MomentInfo) != Moment2PoolName(p1))
		{
			if (guildDynamicItemBaseUIController != null)
			{
				m_scrollPool.ReturnObjectToPool(transform.GetChild(0).gameObject);
			}
			GameObject objectFromPool = m_scrollPool.GetObjectFromPool(Moment2PoolName(p1));
			if (null == objectFromPool)
			{
				return;
			}
			objectFromPool.transform.SetParent(transform, worldPositionStays: false);
			Type type = Moment2ItemType(p1);
			guildDynamicItemBaseUIController = ((type != null) ? (objectFromPool.GetComponent(type) as GuildDynamicItemBaseUIController) : null);
			if (null == guildDynamicItemBaseUIController && null != type)
			{
				guildDynamicItemBaseUIController = objectFromPool.AddComponent(type) as GuildDynamicItemBaseUIController;
				GuildDynamicItemBaseUIController guildDynamicItemBaseUIController2 = guildDynamicItemBaseUIController;
				guildDynamicItemBaseUIController2.EventOnMomentItemClick = (Action<GuildMomentInfo>)Delegate.Combine(guildDynamicItemBaseUIController2.EventOnMomentItemClick, EventOnItemMomentClick);
				GuildDynamicItemBaseUIController guildDynamicItemBaseUIController3 = guildDynamicItemBaseUIController;
				guildDynamicItemBaseUIController3.EventOnMomentHeadItemClick = (Action<GuildMomentInfo>)Delegate.Combine(guildDynamicItemBaseUIController3.EventOnMomentHeadItemClick, EventOnHeadClick);
			}
		}
		if (null != guildDynamicItemBaseUIController)
		{
			guildDynamicItemBaseUIController.UpdateInfo(p1, p2);
		}
		LayoutElement component = transform.GetComponent<LayoutElement>();
		component.minHeight = Moment2ItemSize(p1);
		component.preferredHeight = component.minHeight;
	}

	public static string Moment2PoolName(GuildMomentInfo p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return string.Empty;
		}
		bool flag = projectUPlayerContext.GamePlayer._0024qkD() == p1.UserId;
		switch (p1.MomentType)
		{
		case GuildMomentType.ArenaBattleShared:
		case GuildMomentType.CommonBattleReportShared:
			if (flag)
			{
				return m_rightPlayBackPool;
			}
			return m_leftPlayBackPool;
		case GuildMomentType.AssistDelegateMission:
			if (flag)
			{
				return m_rightSpeedPool;
			}
			return m_leftSpeedPool;
		case GuildMomentType.CooperateDelegateMission:
			if (flag)
			{
				return m_rightAssitPool;
			}
			return m_leftAssitPool;
		case GuildMomentType.SystemLog:
			return m_systemItemPool;
		case GuildMomentType.PeakArenaBattleShared:
			if (flag)
			{
				return m_rightPeakArenaPlayBackPool;
			}
			return m_leftPeakArenaPlayBackPool;
		default:
			return string.Empty;
		}
	}

	public static Type Moment2ItemType(GuildMomentInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		switch (p1.MomentType)
		{
		case GuildMomentType.ArenaBattleShared:
		case GuildMomentType.CommonBattleReportShared:
			return typeof(GuildDynamicPlayBackItemUIController);
		case GuildMomentType.AssistDelegateMission:
			return typeof(GuildDynamicSpeedItemUIController);
		case GuildMomentType.CooperateDelegateMission:
			return typeof(GuildDynamicAssistItemUIController);
		case GuildMomentType.SystemLog:
			return typeof(GuildDynamicSystemItemUIController);
		case GuildMomentType.PeakArenaBattleShared:
			return typeof(GuildDynamicPeakArenaPlayBackItemUIController);
		default:
			return null;
		}
	}

	public static float Moment2ItemSize(GuildMomentInfo p1)
	{
		if (p1 == null)
		{
			return 120f;
		}
		switch (p1.MomentType)
		{
		case GuildMomentType.ArenaBattleShared:
		case GuildMomentType.CommonBattleReportShared:
			return 400f;
		case GuildMomentType.AssistDelegateMission:
			return 381f;
		case GuildMomentType.CooperateDelegateMission:
			return 418f;
		case GuildMomentType.SystemLog:
			return 127f;
		case GuildMomentType.PeakArenaBattleShared:
			return 400f;
		default:
			return 120f;
		}
	}
}
