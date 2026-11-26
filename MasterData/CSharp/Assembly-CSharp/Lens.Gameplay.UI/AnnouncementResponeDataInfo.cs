using System.Collections.Generic;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Framework.Core;

namespace Lens.Gameplay.UI;

public class AnnouncementResponeDataInfo : AnnouncementDataBase
{
	public Dictionary<string, AnnouncementMetaData> announcementMetaDataList;

	public AnnouncementResponeDataInfo(AnnouncementRespondDataInfo csAnnouncementResponeDataInfo)
	{
		if (csAnnouncementResponeDataInfo == null)
		{
			return;
		}
		name = csAnnouncementResponeDataInfo.name;
		orderId = csAnnouncementResponeDataInfo.orderId;
		tabId = csAnnouncementResponeDataInfo.tabId;
		endTime = csAnnouncementResponeDataInfo.endTime;
		id = csAnnouncementResponeDataInfo.id;
		type = csAnnouncementResponeDataInfo.type;
		jumpId = csAnnouncementResponeDataInfo.jumpId;
		hide = csAnnouncementResponeDataInfo.hide;
		showPosition = csAnnouncementResponeDataInfo.showPosition;
		publishTime = csAnnouncementResponeDataInfo.publishTime;
		announcementMetaDataList = new Dictionary<string, AnnouncementMetaData>();
		List<AnnouncementRespondMetaData> list = csAnnouncementResponeDataInfo.meta;
		if (list == null)
		{
			return;
		}
		foreach (AnnouncementRespondMetaData item in list)
		{
			string language = item.language;
			announcementMetaDataList.set_Item(language, new AnnouncementMetaData(item));
		}
	}

	public AnnouncementMetaData GetAnnouncementMetaData(string language = null)
	{
		language = language ?? Define.language;
		string key = "chs";
		if (language != "chs")
		{
			key = language;
		}
		announcementMetaDataList.TryGetValue(key, out var value);
		return value;
	}
}
