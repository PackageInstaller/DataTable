using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Misc;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Utility;

public class LocalConfig
{
	private string m_userSavePath;

	private static LocalConfig s_instance;

	private static string m_fileName;

	private LocalConfigData m_data;

	private const int m_maxRecentLoginServerCount = 2;

	public LocalConfigData Data => m_data;

	public static LocalConfig Instance
	{
		get
		{
			return s_instance;
		}
		set
		{
			s_instance = value;
		}
	}

	public LocalConfig()
	{
		m_data = new LocalConfigData();
	}

	public void SetFileName(string _1)
	{
		m_fileName = _1;
	}

	public bool Save()
	{
		if (string.IsNullOrEmpty(m_fileName))
		{
			return false;
		}
		string text = JsonConvert.SerializeObject(m_data);
		return FileUtility.WriteText(m_fileName, text);
	}

	public bool Load()
	{
		if (string.IsNullOrEmpty(m_fileName))
		{
			return false;
		}
		if (!FileUtility.IsFileExist(m_fileName))
		{
			return false;
		}
		string value = FileUtility.ReadText(m_fileName);
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		try
		{
			LocalConfigData localConfigData = JsonConvert.DeserializeObject<LocalConfigData>(value);
			if (localConfigData != null)
			{
				m_data = localConfigData;
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
		return true;
	}

	public void AddRecentLoginServerId(int _1)
	{
		List<int> list = ((Data.RecentLoginServerIDs == null) ? new List<int>() : new List<int>(Data.RecentLoginServerIDs));
		if (list.Count == 0)
		{
			list.Add(_1);
			Data.RecentLoginServerIDs = list.ToArray();
		}
		else if (list.get_Item(0) != _1)
		{
			list.Insert(0, _1);
			if (list.Count > 2)
			{
				list.RemoveRange(2, list.Count - 2);
			}
			Data.RecentLoginServerIDs = list.ToArray();
		}
	}

	public bool CanChatComplaint(string _1)
	{
		if (m_data == null || m_data.ChatComplaintPlayers == null || !m_data.ChatComplaintPlayers.ContainsKey(_1))
		{
			return true;
		}
		return m_data.ChatComplaintPlayers.get_Item(_1).AddDays(1.0) < DateTime.Now;
	}

	public void AddChatComplaint(string _1)
	{
		if (m_data.ChatComplaintPlayers == null)
		{
			m_data.ChatComplaintPlayers = new Dictionary<string, DateTime>();
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, DateTime> chatComplaintPlayer in m_data.ChatComplaintPlayers)
		{
			if (chatComplaintPlayer.Value.AddDays(1.0) < DateTime.Now)
			{
				list.Add(chatComplaintPlayer.Key);
			}
		}
		list.ForEach((string key) =>
		{
			m_data.ChatComplaintPlayers.Remove(key);
		});
		m_data.ChatComplaintPlayers.set_Item(_1, DateTime.Now);
		Save();
	}

	public void ApplyVolume(AudioType _1, bool _1 = false)
	{
		switch (_1)
		{
		case AudioType.BGMusic:
			if (m_data.MusicVolume < 0f)
			{
				m_data.MusicVolume = (m_data.MusicOn ? 1f : 0f);
			}
			AudioPlayUtility.SetVolume(AudioType.BGMusic, m_data.MusicVolume * 100f);
			break;
		case AudioType.Sound:
			if (m_data.SoundVolumn < 0f)
			{
				m_data.SoundVolumn = (m_data.SoundOn ? 1f : 0f);
			}
			AudioPlayUtility.SetVolume(AudioType.Sound, m_data.SoundVolumn * 100f);
			break;
		case AudioType.NpcSpeech:
			if (m_data.VoiceVolume < 0f)
			{
				m_data.VoiceVolume = (m_data.VoiceOn ? 1f : 0f);
			}
			AudioPlayUtility.SetVolume(AudioType.NpcSpeech, m_data.VoiceVolume * 100f);
			break;
		case AudioType.PlayerVoice:
			break;
		}
	}

	public void Apply(bool _1 = false)
	{
	}

	public void SetUserSavePath(string _1)
	{
		m_userSavePath = _1;
	}

	public string GetChatHistorySavePathFormat()
	{
		return m_userSavePath + "ChatHistory_{0}.bin";
	}

	public string GetRedPointSavePathFormat()
	{
		return m_userSavePath + "RedPoint_{0}.bin";
	}
}
