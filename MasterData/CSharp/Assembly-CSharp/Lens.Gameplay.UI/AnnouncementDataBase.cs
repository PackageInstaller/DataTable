using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Framework.Core;

namespace Lens.Gameplay.UI;

[Serializable]
public class AnnouncementDataBase
{
	public Dictionary<string, AnnouncementRespondMetaData> dic_meta;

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

	public AnnouncementDataBase()
	{
		meta = null;
		orderId = 0;
		tabId = 0;
		endTime = 0L;
		id = 0;
		type = 0;
		jumpId = string.Empty;
		hide = false;
		publishTime = 0L;
		showPosition = 0;
		cacheTimeOut = true;
	}

	public virtual void Populate(AnnouncementDataBase info)
	{
		name = info.name;
		orderId = info.orderId;
		tabId = info.tabId;
		endTime = info.endTime;
		id = info.id;
		type = info.type;
		jumpId = info.jumpId;
		hide = info.hide;
		showPosition = info.showPosition;
		publishTime = info.publishTime;
		cacheTimeOut = !IsValid(force: true);
		dic_meta = new Dictionary<string, AnnouncementRespondMetaData>();
		if (info.meta == null)
		{
			return;
		}
		foreach (AnnouncementRespondMetaData metum in info.meta)
		{
			dic_meta.set_Item(metum.language, metum);
		}
	}

	public bool IsValid(bool force)
	{
		if (hide)
		{
			return false;
		}
		if (!force && cacheTimeOut)
		{
			return false;
		}
		if (id <= 0)
		{
			return false;
		}
		double nowServer = TimeUtility.NowServer;
		if (!(nowServer >= (double)publishTime) || !(nowServer <= (double)endTime))
		{
			return false;
		}
		return true;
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

	public virtual string GetContent()
	{
		return GetDataByLanguage()?.content ?? "";
	}

	public string GetJumpId()
	{
		return jumpId;
	}

	public AnnouncementRespondMetaData GetDataByLanguage()
	{
		if (dic_meta == null)
		{
			return null;
		}
		string language = Define.language;
		string key = "chs";
		if (language != "chs")
		{
			key = language;
		}
		if (dic_meta.TryGetValue(key, out var value))
		{
			return value;
		}
		return null;
	}

	public string GetTitle()
	{
		return GetDataByLanguage()?.title ?? "";
	}

	public long GetEndTime()
	{
		return endTime;
	}

	public double GetStartInterval()
	{
		double nowServer = TimeUtility.NowServer;
		double num = (double)publishTime - nowServer;
		if (num < 0.0)
		{
			num = -1.0;
		}
		return num;
	}

	public double GetReleaseTime()
	{
		double nowServer = TimeUtility.NowServer;
		double num = (double)endTime - nowServer;
		if (num < 0.0)
		{
			num = -1.0;
		}
		return num;
	}
}
