using System;
using System.Collections.Generic;
using ThinkingAnalytics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TAExample : MonoBehaviour, IDynamicSuperProperties, IAutoTrackEventCallback
{
	public GUISkin skin;

	private Vector2 scrollPosition = Vector2.zero;

	private static Color MainColor = new Color(84f / 255f, 116f / 255f, 241f / 255f);

	private static Color TextColor = new Color(0.6f, 0.6f, 0.6f);

	private static int Margin = 20;

	private static int Height = 60;

	private static float ContainerWidth = Screen.width - 2 * Margin;

	public Dictionary<string, object> GetDynamicSuperProperties()
	{
		return new Dictionary<string, object> { 
		{
			"dynamic_property",
			DateTime.Now
		} };
	}

	public Dictionary<string, object> AutoTrackEventCallback(int type, Dictionary<string, object> properties)
	{
		return new Dictionary<string, object> { 
		{
			"auto_track_dynamic",
			DateTime.Today
		} };
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(Margin, (float)Screen.height * 0.15f, Screen.width - 2 * Margin, Screen.height));
		scrollPosition = GUILayout.BeginScrollView(new Vector2(0f, 0f), GUILayout.Width(Screen.width - 2 * Margin), GUILayout.Height(Screen.height - 100));
		GUIStyle label = GUI.skin.label;
		label.fontSize = 25;
		GUILayout.Label("Initialization / UserIDSetting", label);
		GUI.skin.button.fontSize = 20;
		GUILayout.BeginHorizontal(GUI.skin.box, GUILayout.Height(Height));
		if (GUILayout.Button("ManualInitialization", GUILayout.Height(Height)))
		{
			new GameObject("ThinkingAnalytics", typeof(ThinkingAnalyticsAPI));
			string serverUrl = "https://receiver-ta-dev.thinkingdata.cn";
			ThinkingAnalyticsAPI.StartThinkingAnalytics("22e445595b0f42bd8c5fe35bc44b88d6", serverUrl);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("SetAccountID", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.Login("TA");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("SetDistinctID", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.Identify("TA_DistinctID");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("ClearAccountID", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.Logout();
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("EventTracking", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("TrackEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("channel", (object)"ta");
			dictionary.set_Item("age", (object)1);
			dictionary.set_Item("weight", (object)5.46);
			dictionary.set_Item("balance", (object)(-0.4));
			dictionary.set_Item("isVip", (object)true);
			dictionary.set_Item("birthday", (object)new DateTime(2022, 1, 1));
			dictionary.set_Item("object", (object)new Dictionary<string, object> { { "key", "value" } });
			dictionary.set_Item("object_arr", (object)new List<object>
			{
				new Dictionary<string, object> { { "key", "value" } }
			});
			dictionary.set_Item("arr", (object)new List<object> { "value" });
			ThinkingAnalyticsAPI.Track("TA", dictionary);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackFirstEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.set_Item("status", (object)1);
			ThinkingAnalyticsAPI.Track(new TDFirstEvent("DEVICE_FIRST", dictionary2));
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackUpdateEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
			dictionary3.set_Item("status", (object)2);
			ThinkingAnalyticsAPI.Track(new TDUpdatableEvent("UPDATABLE_EVENT", dictionary3, "test_event_id")
			{
				EventTime = DateTime.Now,
				EventTimeZone = TimeZoneInfo.Local
			});
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackOverwriteEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> dictionary4 = new Dictionary<string, object>();
			dictionary4.set_Item("status", (object)3);
			ThinkingAnalyticsAPI.Track(new TDOverWritableEvent("OVERWRITABLE_EVENT", dictionary4, "test_event_id")
			{
				EventTime = DateTime.Now,
				EventTimeZone = TimeZoneInfo.Utc
			});
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("TimeEvent", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.TimeEvent("TATimeEvent");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Track-TimeEvent", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.Track("TATimeEvent");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackEventWithDate", GUILayout.Height(Height)))
		{
			Dictionary<string, object> properties = new Dictionary<string, object>();
			ThinkingAnalyticsAPI.Track("TA_Utc", properties, DateTime.Now.AddDays(1.0), TimeZoneInfo.Utc);
			ThinkingAnalyticsAPI.Track("TA_Local", properties, DateTime.Now.AddDays(1.0), TimeZoneInfo.Local);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackEventWithLightInstance", GUILayout.Height(Height)))
		{
			string appId = ThinkingAnalyticsAPI.CreateLightInstance();
			ThinkingAnalyticsAPI.Login("light_account", appId);
			ThinkingAnalyticsAPI.Track("light_event", appId);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("UserProperty", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("UserSet", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.UserSet(new Dictionary<string, object> { ["age"] = 1 });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserSetOnce", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.UserSetOnce(new Dictionary<string, object> { ["gender"] = 1 });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserAdd", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.UserAdd("usercoin", 1);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserUnset", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.UserUnset("usercoin");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserDelete", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.UserDelete();
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserAppend", GUILayout.Height(Height)))
		{
			List<string> list = new List<string>();
			list.Add("ball");
			ThinkingAnalyticsAPI.UserAppend(new Dictionary<string, object> { ["prop"] = list });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserUniqAppend", GUILayout.Height(Height)))
		{
			List<string> list2 = new List<string>();
			list2.Add("apple");
			ThinkingAnalyticsAPI.UserUniqAppend(new Dictionary<string, object> { ["prop"] = list2 });
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("OtherSetting", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("Flush", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.Flush();
		}
		GUILayout.Space(20f);
		GUILayout.Button("GetDeviceID", GUILayout.Height(Height));
		GUILayout.Space(20f);
		if (GUILayout.Button("Pause", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetTrackStatus(TA_TRACK_STATUS.PAUSE);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Stop", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetTrackStatus(TA_TRACK_STATUS.STOP);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("SaveOnly", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetTrackStatus(TA_TRACK_STATUS.SAVE_ONLY);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Normal", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetTrackStatus(TA_TRACK_STATUS.NORMAL);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("CalibrateTime", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.CalibrateTime(1608782412000L);
			ThinkingAnalyticsAPI.CalibrateTimeWithNtp("time.apple.com");
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("PropertiesSetting", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("SetSuperProperties", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetSuperProperties(new Dictionary<string, object>
			{
				["VipLevel"] = 1,
				["VipTitle"] = "Supreme King"
			});
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UpdateSuperProperties", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetSuperProperties(new Dictionary<string, object> { ["VipLevel"] = 2 });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("ClearSuperProperties", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.UnsetSuperProperty("VipLevel");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("ClearAllSuperProperties", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.ClearSuperProperties();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("SetDynamicSuperProperties", GUILayout.Height(Height)))
		{
			ThinkingAnalyticsAPI.SetDynamicSuperProperties(this);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("GetSuperProperties", GUILayout.Height(Height)))
		{
			Dictionary<string, object> superProperties = ThinkingAnalyticsAPI.GetSuperProperties();
			string text = "  ";
			foreach (KeyValuePair<string, object> item in superProperties)
			{
				text = text + item.Key + " = " + item.Value?.ToString() + "\n  ";
			}
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("GetPresetProperties", GUILayout.Height(Height)))
		{
			TDPresetProperties presetProperties = ThinkingAnalyticsAPI.GetPresetProperties();
			_ = presetProperties.DeviceModel;
			Dictionary<string, object> dictionary5 = presetProperties.ToEventPresetProperties();
			string text2 = "  ";
			foreach (KeyValuePair<string, object> item2 in dictionary5)
			{
				text2 = text2 + item2.Key + " = " + item2.Value?.ToString() + "\n  ";
			}
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("LoadScene", GUILayout.Height(Height)))
		{
			SceneManager.LoadScene("OtherScene", LoadSceneMode.Single);
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}
}
