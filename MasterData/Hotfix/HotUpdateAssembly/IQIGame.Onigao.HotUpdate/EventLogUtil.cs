using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.USDK;
using UnityEngine;

namespace IQIGame.Onigao.HotUpdate;

internal class EventLogUtil : Singleton<EventLogUtil>
{
	private float startHotUpdateTime;

	private EventLogUtil()
	{
	}

	private void Track(Dictionary<string, object> eventData)
	{
		eventData.set_Item("appkey", (object)FrameworkEntry.ProjectSetting.BuildInfo.FileName);
		eventData.set_Item("client_version", (object)((PatchLogicUtility.CurrResVersion == null) ? "0" : PatchLogicUtility.CurrResVersion.Revision.ToString()));
		eventData.set_Item("buess_time", (object)((DateTime.UtcNow.Ticks - 621355968000000000L) / 10000000).ToString());
		if (FrameworkEntry.ProjectSetting.IsSDKMode())
		{
			IQIUSDK.Instance.track(eventData);
		}
	}

	public void TrackHotUpdate(PatchLogicContext patchContext, int update_id, int update_state = 1, string error = "")
	{
		try
		{
			if (update_id == 201)
			{
				startHotUpdateTime = Time.realtimeSinceStartup;
			}
			int num = (int)(Time.realtimeSinceStartup - startHotUpdateTime);
			Dictionary<string, object> eventData = new Dictionary<string, object>
			{
				{ "event_id", "20002" },
				{
					"update_id",
					update_id.ToString()
				},
				{
					"update_state",
					update_state.ToString()
				},
				{
					"duration_time",
					num.ToString()
				},
				{ "error", error },
				{
					"update_tags",
					patchContext.UpdateTagsDesc()
				}
			};
			Track(eventData);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}
}
