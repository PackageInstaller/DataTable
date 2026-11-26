using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.Modules.AzurSystem;

public static class AnnouncementDataCreator
{
	public static AnnouncementRespond CreateAnnouncementData(SCAnnounceSync data)
	{
		AnnouncementRespondData announcementRespondData = new AnnouncementRespondData();
		if (data.notics != null)
		{
			List<AnnouncementRespondDataInfo> list = new List<AnnouncementRespondDataInfo>();
			foreach (AnnounceNotice notic in data.notics)
			{
				if (notic == null)
				{
					continue;
				}
				List<AnnouncementRespondMetaData> list2 = new List<AnnouncementRespondMetaData>();
				foreach (NoticeMeta meta in notic.metas)
				{
					if (meta != null)
					{
						list2.Add(new AnnouncementRespondMetaData
						{
							content = meta.content,
							title = meta.title,
							language = meta.language
						});
					}
				}
				list.Add(new AnnouncementRespondDataInfo
				{
					meta = list2,
					name = "",
					publishTime = notic.publishTime,
					orderId = (int)notic.orderId,
					tabId = (int)notic.tabId,
					endTime = notic.endTime,
					id = (int)notic.id,
					type = (int)notic.type,
					jumpId = notic.jumpId,
					hide = notic.hide,
					showPosition = (int)notic.showPosition
				});
			}
			announcementRespondData.infos = list;
		}
		if (data.scrollings != null)
		{
			List<MarqueeRespondDataInfo> list3 = new List<MarqueeRespondDataInfo>();
			foreach (AnnounceNoticeScrolling scrolling in data.scrollings)
			{
				if (scrolling == null)
				{
					continue;
				}
				List<AnnouncementRespondMetaData> list4 = new List<AnnouncementRespondMetaData>();
				foreach (NoticeMeta meta2 in scrolling.metas)
				{
					if (meta2 != null)
					{
						list4.Add(new AnnouncementRespondMetaData
						{
							content = meta2.content,
							title = meta2.title,
							language = meta2.language
						});
					}
				}
				list3.Add(new MarqueeRespondDataInfo
				{
					meta = list4,
					name = "",
					publishTime = scrolling.publishTime,
					orderId = (int)scrolling.orderId,
					tabId = (int)scrolling.tabId,
					endTime = scrolling.endTime,
					id = (int)scrolling.id,
					type = (int)scrolling.type,
					jumpId = scrolling.jumpId,
					hide = scrolling.hide,
					showPosition = (int)scrolling.showPosition,
					priority = (int)scrolling.priority,
					showPositionScrolling = (int)scrolling.showPositionScrolling
				});
			}
			announcementRespondData.scrolling = list3;
		}
		announcementRespondData.gateway = ((AnnouncementManager.GetAnnouncementRespondCache() == null || AnnouncementManager.GetAnnouncementRespondCache().data == null) ? null : AnnouncementManager.GetAnnouncementRespondCache().data.gateway);
		return new AnnouncementRespond
		{
			data = announcementRespondData
		};
	}

	public static AnnouncementRespond CreatePaomaLightData(SCPaomaLightSync data)
	{
		AnnouncementRespondData announcementRespondData = new AnnouncementRespondData();
		if (data.notics != null)
		{
			List<AnnouncementRespondDataInfo> list = new List<AnnouncementRespondDataInfo>();
			foreach (PaomaLightNotice notic in data.notics)
			{
				if (notic == null)
				{
					continue;
				}
				List<AnnouncementRespondMetaData> list2 = new List<AnnouncementRespondMetaData>();
				foreach (NoticeMeta meta in notic.metas)
				{
					if (meta != null)
					{
						list2.Add(new AnnouncementRespondMetaData
						{
							content = meta.content,
							title = meta.title,
							language = meta.language
						});
					}
				}
				list.Add(new AnnouncementRespondDataInfo
				{
					meta = list2,
					name = "",
					publishTime = notic.beginTime,
					endTime = notic.endTime
				});
			}
			announcementRespondData.infos = list;
		}
		announcementRespondData.gateway = ((AnnouncementManager.GetAnnouncementRespondCache() == null || AnnouncementManager.GetAnnouncementRespondCache().data == null) ? null : AnnouncementManager.GetAnnouncementRespondCache().data.gateway);
		return new AnnouncementRespond
		{
			data = announcementRespondData
		};
	}
}
