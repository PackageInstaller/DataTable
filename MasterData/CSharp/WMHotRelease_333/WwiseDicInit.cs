using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;
using UnityEngine.Networking;

public class WwiseDicInit : HotBehaviour
{
	public class SoundConfigXML
	{
		public string id;

		public string EventName;

		public uint EventId;

		public string BankNameForEvent;

		public float MaxAttenuation;

		public float Length;

		public string DurationType;

		public uint BankID;

		public SoundConfigXML(string id, string eventName, uint eventId, string bankNameForEvent, float maxAttenuation, float length, string durationType, uint bankId)
		{
			try
			{
				this.id = id;
				EventName = eventName;
				EventId = eventId;
				BankNameForEvent = bankNameForEvent;
				MaxAttenuation = maxAttenuation;
				Length = length;
				DurationType = durationType;
				BankID = bankId;
			}
			catch (Exception message)
			{
				Debug.Log(message);
			}
		}
	}

	public static Dictionary<string, uint> wBankToID = new Dictionary<string, uint>();

	private string filePath;

	public static string tmp;

	private Action _onCompleted;

	public string wid;

	public string wEventName;

	public uint wEventId;

	public string wDurationType;

	public string wBankNameForEvent;

	public float wMaxAttenuation;

	public float wLength;

	public uint wBankID;

	public static Dictionary<string, SoundConfigXML> configs = new Dictionary<string, SoundConfigXML>();

	private XmlDocument xmlDoc = new XmlDocument();

	public void LoadXML(Action onCompleted)
	{
		_onCompleted = onCompleted;
		ReadXMLAllInfo(onCompleted);
	}

	public void ReadXML()
	{
		ReviewToArray();
		SetVoiceLanguage();
	}

	public void ReviewToArray()
	{
		CheckPlatform();
		XmlNodeList elementsByTagName = xmlDoc.GetElementsByTagName("SoundBank");
		foreach (XmlNode item in elementsByTagName)
		{
			uint.TryParse(item.Attributes.get_ItemOf("Id").Value, out var result);
			XmlNode xmlNode2 = item.SelectSingleNode("ShortName");
			string innerText = xmlNode2.InnerText;
			if (!wBankToID.ContainsKey(innerText))
			{
				wBankToID.Add(innerText, result);
			}
			XmlNode xmlNode3 = item.SelectSingleNode("IncludedEvents");
			if (xmlNode3 == null)
			{
				continue;
			}
			XmlNodeList xmlNodeList = xmlNode3.SelectNodes("Event");
			foreach (XmlElement item2 in xmlNodeList)
			{
				XmlElement xmlElement2 = item2;
				string attribute = xmlElement2.GetAttribute("Name");
				if (!configs.ContainsKey(attribute))
				{
					wid = attribute;
					wEventName = attribute;
					wEventId = uint.Parse(item2.Attributes.get_ItemOf("Id").Value);
					wDurationType = item2.Attributes.get_ItemOf("DurationType").Value;
					wBankNameForEvent = innerText;
					wBankID = result;
					if (item2.HasAttribute("MaxAttenuation"))
					{
						float.TryParse(item2.Attributes.get_ItemOf("MaxAttenuation").Value, out wMaxAttenuation);
					}
					if (item2.HasAttribute("DurationMax"))
					{
						wLength = float.Parse(item2.Attributes.get_ItemOf("DurationMax").Value);
					}
					SoundConfigXML value = new SoundConfigXML(wid, wEventName, wEventId, wBankNameForEvent, wMaxAttenuation, wLength, wDurationType, wBankID);
					configs.Add(wid, value);
				}
			}
		}
	}

	private IEnumerator LoadXML(string spath, Action onCompleted)
	{
		UnityWebRequest webRequest = UnityWebRequest.Get(spath);
		yield return webRequest.SendWebRequest();
		while (!webRequest.isDone)
		{
		}
		tmp = webRequest.downloadHandler.text;
		onCompleted?.Invoke();
	}

	private void ReadXMLAllInfo(Action onCompleted)
	{
		string text = null;
		switch (WMUtilPlatform.OSPlatform)
		{
		case WMOSPlatform.ANDROID:
			text = "Android";
			break;
		case WMOSPlatform.IOS:
			text = "iOS";
			break;
		case WMOSPlatform.WIN:
			text = "Windows";
			break;
		}
		string path = Application.persistentDataPath + "/Audio/" + text + "/SoundbanksInfo.xml";
		string spath = Application.streamingAssetsPath + "/Audio/GeneratedSoundBanks/" + text + "/SoundbanksInfo.xml";
		if (WMUtilPlatform.IsEditor)
		{
			tmp = Application.streamingAssetsPath + "/Audio/configs";
			filePath = Application.dataPath + "/ResourcesHot/Audio/GeneratedSoundBanks/Android/SoundbanksInfo.xml";
			StartCoroutine(LoadXML(filePath, onCompleted));
		}
		else if (File.Exists(path))
		{
			Debug.LogError("xmlHotPath");
			tmp = File.ReadAllText(path);
			filePath = path;
			onCompleted?.Invoke();
		}
		else
		{
			Debug.LogError("xmlNoHotPath");
			filePath = spath;
			StartCoroutine(LoadXML(spath, onCompleted));
		}
	}

	public void SetVoiceLanguage(string LA = "Japanese")
	{
		AkSoundEngine.SetCurrentLanguage(LA);
		if (WMUtilPlatform.IsEditor)
		{
			Debug.Log("已初始化wwise多国语音： " + LA);
		}
	}

	private void CheckPlatform()
	{
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.IOS || WMUtilPlatform.OSPlatform == WMOSPlatform.MACOS)
		{
			CheckXMLInfo(filePath);
			xmlDoc.Load(filePath);
			if (WMUtilPlatform.IsEditor)
			{
				Debug.Log("READ: " + filePath);
			}
		}
		else
		{
			CheckXMLInfo(tmp);
			xmlDoc.LoadXml(tmp);
		}
	}

	private void CheckXMLInfo(string str)
	{
		if (!string.IsNullOrEmpty(str))
		{
			return;
		}
		ReadXMLAllInfo(() =>
		{
			Debug.LogError("WwiseXML读取失败，2秒后重试");
			WMTimer.Delay(2f, () =>
			{
				ReadXML();
			});
		});
	}
}
