using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using LitJson;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class FlybookUtils
{
	public enum Group
	{
		Coder,
		DesignerVSCoder,
		ArtForSceneBake,
		DesignForSceneBake
	}

	private static Dictionary<Group, KeyValuePair<string, string>> urlDict = new Dictionary<Group, KeyValuePair<string, string>>
	{
		{
			Group.Coder,
			new KeyValuePair<string, string>("P3", "https://open.feishu.cn/open-apis/bot/v2/hook/74e26c74-12f0-4ce3-a915-ad4b39b323be")
		},
		{
			Group.DesignerVSCoder,
			new KeyValuePair<string, string>(null, "https://open.feishu.cn/open-apis/bot/v2/hook/3402c58c-b4bb-4b10-8fa8-9eb0baa18e54")
		},
		{
			Group.ArtForSceneBake,
			new KeyValuePair<string, string>(null, "https://open.feishu.cn/open-apis/bot/v2/hook/f6d00b75-ee90-4b7f-bf42-8b70fe83b722")
		},
		{
			Group.DesignForSceneBake,
			new KeyValuePair<string, string>("P3", "https://open.feishu.cn/open-apis/bot/v2/hook/74e26c74-12f0-4ce3-a915-ad4b39b323be")
		}
	};

	public static void Send(string msg, Group group = Group.Coder, bool raiseException = true)
	{
		if (!urlDict.TryGetValue(group, out var value))
		{
			if (raiseException)
			{
				Debug.LogError("组不存在");
				return;
			}
			throw new Exception("组不存在");
		}
		string key = value.Key;
		string value2 = value.Value;
		HttpManager httpManager = null;
		if (!Singleton<HttpManager>.isInstanced)
		{
			httpManager = Singleton<HttpManager>.GetInstance();
		}
		JsonData jsonData = new JsonData
		{
			["msg_type"] = "text",
			["content"] = new JsonData()
		};
		if (key != null)
		{
			jsonData.get_Item("content").set_Item("text", (JsonData)("safe word:" + key + "\n" + msg));
		}
		else
		{
			jsonData.get_Item("content").set_Item("text", (JsonData)msg);
		}
		string json = jsonData.ToJson();
		HttpManager.PostJsonForText(value2, json, (string s) =>
		{
		}, (string s) =>
		{
			Debug.LogError(s);
		});
		httpManager?.Dispose();
	}
}
