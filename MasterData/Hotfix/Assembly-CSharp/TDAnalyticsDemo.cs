using System;
using System.Collections.Generic;
using System.Threading;
using ThinkingData.Analytics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TDAnalyticsDemo : MonoBehaviour, TDDynamicSuperPropertiesHandler, TDAutoTrackEventHandler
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
		_ = Thread.CurrentThread;
		return new Dictionary<string, object>
		{
			{
				"dynamic_property",
				DateTime.Now
			},
			{
				"dynamic_property1",
				DateTime.Now
			},
			{
				"dynamic_property2",
				DateTime.Now
			},
			{
				"dynamic_property3",
				DateTime.Now
			},
			{
				"dynamicTime4",
				DateTime.Now
			}
		};
	}

	public Dictionary<string, object> GetAutoTrackEventProperties(int type, Dictionary<string, object> properties)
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

	private void Update()
	{
	}

	private void SampleDemo()
	{
		string serverUrl = "https://your.server.url";
		TDAnalytics.Init("your-app-id", serverUrl);
		TDAnalytics.Login("Tiki");
		Dictionary<string, object> properties = new Dictionary<string, object>
		{
			{ "product_name", "Majin Taito" },
			{ "product_price", 6 },
			{ "is_on_sale", true },
			{
				"begin_time",
				DateTime.Now
			},
			{
				"skins_name",
				new List<string> { "Master Alchemist", "Knights of the Round Table", "Taotie", "Glam Rock" }
			}
		};
		TDAnalytics.Track("product_buy", properties);
		TDAnalytics.UserSet(new Dictionary<string, object>
		{
			{ "email", "tiki@thinkingdata.cn" },
			{ "diamond", 888 },
			{ "is_svip", true },
			{
				"last_payment_time",
				DateTime.Now
			},
			{
				"owned_skins",
				new List<string> { "Gun of Travel", "Bow of Demigods", "Golden Sagittarius" }
			}
		});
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
			string serverUrl = "https://receiver.ta.thinkingdata.cn";
			TDConfig tDConfig = new TDConfig("1b1c1fef65e3482bad5c9d0e6a823356", serverUrl);
			int version = 0;
			string publicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCIPi6aHymT1jdETRci6f1ck535n13IX3p9XNLFu5xncfzNFl6kFVMiMSXMIwWSW2lF6ELtIlDJ0B00qE9C02n6YbIAV+VvVkchydbWrm8VdnEJk/6tIydoUxGyM9pDT6U/PaoEiItl/BawDj3/+KW6U7AejYPij9uTQ4H3bQqj1wIDAQAB";
			tDConfig.EnableEncrypt(publicKey, version);
			TDAnalytics.Init(tDConfig);
			TDAnalytics.SetDynamicSuperProperties(this);
			TDAnalytics.EnableAutoTrack(TDAutoTrackEventType.All);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("SetAccountID", GUILayout.Height(Height)))
		{
			TDAnalytics.Login("TA");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("SetDistinctID", GUILayout.Height(Height)))
		{
			TDAnalytics.SetDistinctId("TD_DistinctID");
			TDAnalytics.GetDistinctId();
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("ClearAccountID", GUILayout.Height(Height)))
		{
			TDAnalytics.Logout();
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("EventTracking", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("TrackEvent", GUILayout.Height(Height)))
		{
			decimal num = 1m;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("channel", (object)"ta");
			dictionary.set_Item("age", (object)1);
			dictionary.set_Item("weight", (object)5.46);
			dictionary.set_Item("balance", (object)(-0.4));
			dictionary.set_Item("isVip", (object)true);
			dictionary.set_Item("date1", (object)default(DateTime));
			dictionary.set_Item("date2", (object)default(DateTime));
			dictionary.set_Item("date3", (object)default(DateTime));
			dictionary.set_Item("date4", (object)default(DateTime));
			dictionary.set_Item("date5", (object)default(DateTime));
			dictionary.set_Item("num", (object)num);
			dictionary.set_Item("birthday", (object)new DateTime(2022, 1, 1));
			dictionary.set_Item("object", (object)new Dictionary<string, object>
			{
				{ "key", "value" },
				{
					"data1",
					default(DateTime)
				},
				{
					"data2",
					default(DateTime)
				},
				{
					"data3",
					default(DateTime)
				},
				{
					"data4",
					default(DateTime)
				},
				{
					"data5",
					default(DateTime)
				}
			});
			dictionary.set_Item("object_arr", (object)new List<object>
			{
				new Dictionary<string, object>
				{
					{ "key", "value" },
					{
						"data1",
						default(DateTime)
					},
					{
						"data2",
						default(DateTime)
					},
					{
						"data3",
						default(DateTime)
					},
					{
						"data4",
						default(DateTime)
					},
					{
						"data5",
						default(DateTime)
					}
				}
			});
			dictionary.set_Item("arr", (object)new List<object>
			{
				"value",
				default(DateTime),
				default(DateTime),
				default(DateTime),
				default(DateTime),
				default(DateTime)
			});
			TDAnalytics.Track("TA", dictionary);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackFirstEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> properties = new Dictionary<string, object> { { "status", 1 } };
			TDAnalytics.Track(new TDFirstEventModel("first_event")
			{
				Properties = properties
			});
			Dictionary<string, object> properties2 = new Dictionary<string, object> { { "status", 11 } };
			TDAnalytics.Track(new TDFirstEventModel("first_event", "first_check_id")
			{
				Properties = properties2
			});
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackUpdateEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> properties3 = new Dictionary<string, object> { { "status", 2 } };
			TDUpdatableEventModel tDUpdatableEventModel = new TDUpdatableEventModel("updatable_event", "test_event_id");
			tDUpdatableEventModel.Properties = properties3;
			tDUpdatableEventModel.SetTime(DateTime.Now, TimeZoneInfo.Local);
			TDAnalytics.Track(tDUpdatableEventModel);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackOverwriteEvent", GUILayout.Height(Height)))
		{
			Dictionary<string, object> properties4 = new Dictionary<string, object> { { "status", 3 } };
			TDOverwritableEventModel tDOverwritableEventModel = new TDOverwritableEventModel("overwritable_event", "test_event_id");
			tDOverwritableEventModel.Properties = properties4;
			tDOverwritableEventModel.SetTime(DateTime.Now, TimeZoneInfo.Utc);
			TDAnalytics.Track(tDOverwritableEventModel);
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("TimeEvent", GUILayout.Height(Height)))
		{
			TDAnalytics.TimeEvent("TATimeEvent");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Track-TimeEvent", GUILayout.Height(Height)))
		{
			TDAnalytics.Track("TATimeEvent");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackEventWithDate", GUILayout.Height(Height)))
		{
			Dictionary<string, object> properties5 = new Dictionary<string, object>();
			TDAnalytics.Track("TA_Utc", properties5, DateTime.Now.AddDays(1.0), TimeZoneInfo.Utc);
			TDAnalytics.Track("TA_Local", properties5, DateTime.Now.AddDays(1.0), TimeZoneInfo.Local);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackEvent-LightInstance", GUILayout.Height(Height)))
		{
			string appId = TDAnalytics.LightInstance();
			TDAnalytics.Login("light_account", appId);
			TDAnalytics.Track("light_event", appId);
			TDAnalytics.Flush();
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("TrackEvent-MultiInstance", GUILayout.Height(Height)))
		{
			string appId2 = "cf918051b394495ca85d1b7787ad7243";
			string serverUrl2 = "https://receiver-ta-dev.thinkingdata.cn";
			TDAnalytics.Init(new TDConfig(appId2, serverUrl2)
			{
				mode = TDMode.Normal,
				timeZone = TDTimeZone.UTC
			});
			TDAnalytics.Login("Tiki", appId2);
			TDAnalytics.Track("TA", appId2);
			TDAnalytics.UserSet(new Dictionary<string, object> { { "age", 18 } }, appId2);
			TDAnalytics.Flush(appId2);
			string appId3 = "ThinkingData";
			TDAnalytics.Init(new TDConfig(appId2, serverUrl2)
			{
				name = appId3
			});
			TDAnalytics.Login("Thinker", appId3);
			TDAnalytics.Track("TA", appId3);
			TDAnalytics.UserSet(new Dictionary<string, object> { { "age", 18 } }, appId3);
			TDAnalytics.Flush(appId3);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("UserProperty", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("UserSet", GUILayout.Height(Height)))
		{
			TDAnalytics.UserSet(new Dictionary<string, object> { { "age", 18 } });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserSetOnce", GUILayout.Height(Height)))
		{
			TDAnalytics.UserSetOnce(new Dictionary<string, object> { { "gender", 1 } });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserAdd", GUILayout.Height(Height)))
		{
			TDAnalytics.UserAdd("user_coin", 1);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserUnset", GUILayout.Height(Height)))
		{
			TDAnalytics.UserUnset("user_coin");
			TDAnalytics.UserUnset(new List<string> { "user_coin", "user_vip" });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserDelete", GUILayout.Height(Height)))
		{
			TDAnalytics.UserDelete();
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserAppend", GUILayout.Height(Height)))
		{
			List<string> value = new List<string> { "apple", "ball" };
			TDAnalytics.UserAppend(new Dictionary<string, object> { { "prop", value } });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UserUniqAppend", GUILayout.Height(Height)))
		{
			List<string> value2 = new List<string> { "apple", "banana" };
			TDAnalytics.UserUniqAppend(new Dictionary<string, object> { { "prop", value2 } });
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("OtherSetting", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("Flush", GUILayout.Height(Height)))
		{
			TDAnalytics.Flush();
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("GetDeviceID", GUILayout.Height(Height)))
		{
			TDAnalytics.GetDeviceId();
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Pause", GUILayout.Height(Height)))
		{
			TDAnalytics.SetTrackStatus(TDTrackStatus.Pause);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Stop", GUILayout.Height(Height)))
		{
			TDAnalytics.SetTrackStatus(TDTrackStatus.Stop);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("SaveOnly", GUILayout.Height(Height)))
		{
			TDAnalytics.SetTrackStatus(TDTrackStatus.SaveOnly);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("Normal", GUILayout.Height(Height)))
		{
			TDAnalytics.SetTrackStatus(TDTrackStatus.Normal);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("CalibrateTime", GUILayout.Height(Height)))
		{
			TDAnalytics.CalibrateTime(1672531200000L);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("CalibrateTime-NTP", GUILayout.Height(Height)))
		{
			TDAnalytics.CalibrateTimeWithNtp("time.apple.com");
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(20f);
		GUILayout.Label("PropertiesSetting", GUI.skin.label);
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("SetSuperProperties", GUILayout.Height(Height)))
		{
			TDAnalytics.SetSuperProperties(new Dictionary<string, object>
			{
				{ "vip_level", 1 },
				{ "vip_title", "Supreme King" }
			});
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("UpdateSuperProperties", GUILayout.Height(Height)))
		{
			TDAnalytics.SetSuperProperties(new Dictionary<string, object> { { "vip_level", 2 } });
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("ClearSuperProperties", GUILayout.Height(Height)))
		{
			TDAnalytics.UnsetSuperProperty("vip_level");
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("ClearAllSuperProperties", GUILayout.Height(Height)))
		{
			TDAnalytics.ClearSuperProperties();
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(GUI.skin.textArea, GUILayout.Height(Height));
		if (GUILayout.Button("SetDynamicSuperProperties", GUILayout.Height(Height)))
		{
			TDAnalytics.SetDynamicSuperProperties(this);
		}
		GUILayout.Space(20f);
		if (GUILayout.Button("GetSuperProperties", GUILayout.Height(Height)))
		{
			Dictionary<string, object> superProperties = TDAnalytics.GetSuperProperties();
			string text = "  ";
			foreach (KeyValuePair<string, object> item in superProperties)
			{
				text = text + item.Key + " = " + item.Value?.ToString() + "\n  ";
			}
		}
		GUILayout.Space(20f);
		GUILayout.Button("GetPresetProperties", GUILayout.Height(Height));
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
