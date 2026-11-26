using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Framework.Core;

namespace Lens.Gameplay.UI;

[Serializable]
public class MarqueeData
{
	public List<AnnouncementRespondMetaData> meta;

	public string name;

	public int orderId;

	public int tabId;

	public int id;

	public int type;

	public string jumpId;

	public bool hide;

	public long publishTime;

	public long endTime;

	public int showPosition;

	public bool cacheTimeOut;

	private int m_priority;

	private int m_showPositionScrolling;

	public void Populate(MarqueeRespondDataInfo info)
	{
		if (info != null)
		{
			meta = info.meta;
			name = info.name;
			orderId = info.orderId;
			tabId = info.tabId;
			id = info.id;
			type = info.type;
			jumpId = info.jumpId;
			hide = info.hide;
			publishTime = info.publishTime;
			endTime = info.endTime;
			showPosition = info.showPosition;
			m_priority = info.priority;
			m_showPositionScrolling = info.showPositionScrolling;
			cacheTimeOut = false;
		}
	}

	public bool IsEmpty()
	{
		return id <= 0;
	}

	public bool IsValid(bool force)
	{
		return IsValid(force, TimeUtility.NowServer);
	}

	public bool IsValid(bool force, double currentTime)
	{
		if (hide || id <= 0)
		{
			return false;
		}
		if (!force && cacheTimeOut)
		{
			return false;
		}
		if (currentTime >= (double)publishTime)
		{
			return currentTime <= (double)endTime;
		}
		return false;
	}

	public int GetAnnouncementTab()
	{
		return tabId;
	}

	public int GetAnnouncementType()
	{
		return type;
	}

	public int GetId()
	{
		return id;
	}

	public int GetOrderId()
	{
		return orderId;
	}

	public long GetPublishTime()
	{
		return publishTime;
	}

	public string GetJumpId()
	{
		return jumpId;
	}

	public long GetEndTime()
	{
		return endTime;
	}

	public int GetPositionScrolling()
	{
		return m_showPositionScrolling;
	}

	public int GetPriority()
	{
		return m_priority;
	}

	public string GetContent()
	{
		return GetDataByLanguage()?.content ?? string.Empty;
	}

	public AnnouncementRespondMetaData GetDataByLanguage()
	{
		if (meta == null)
		{
			return null;
		}
		string language = Define.language;
		string text = ((language == "chs") ? "chs" : language);
		for (int i = 0; i < meta.Count; i++)
		{
			AnnouncementRespondMetaData announcementRespondMetaData = meta.get_Item(i);
			if (announcementRespondMetaData != null && announcementRespondMetaData.language == text)
			{
				return announcementRespondMetaData;
			}
		}
		return null;
	}

	public string GetTitle()
	{
		return GetDataByLanguage()?.title ?? string.Empty;
	}

	public double GetStartInterval()
	{
		double num = (double)publishTime - TimeUtility.NowServer;
		if (!(num < 0.0))
		{
			return num;
		}
		return -1.0;
	}

	public double GetReleaseTime()
	{
		double num = (double)endTime - TimeUtility.NowServer;
		if (!(num < 0.0))
		{
			return num;
		}
		return -1.0;
	}
}
