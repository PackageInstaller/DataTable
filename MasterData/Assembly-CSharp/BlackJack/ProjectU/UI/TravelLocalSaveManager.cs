using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelLocalSaveManager : Singleton<TravelLocalSaveManager>
{
	private const string TravelLocalSaveKey = "Travel_{0}";

	private readonly bool m_enableEncrypt = true;

	private TravelLocalData m_travelLocalData;

	private const string Key_RijndaelManaged = "02345679323456796234567992345679";

	public static void Initialize(string _1)
	{
		if (Singleton<TravelLocalSaveManager>.HasInstance)
		{
			Singleton<TravelLocalSaveManager>.DestroyInstance();
		}
	}

	protected override void Init()
	{
		base.Init();
		Load();
	}

	protected override void UnInit()
	{
		base.UnInit();
		m_travelLocalData = null;
	}

	public string GetRealPrefKey()
	{
		string arg = GameStaticVar.gamePlayer._0024PeD();
		return $"Travel_{arg}";
	}

	public TravelLocalData GetTravelLocalData()
	{
		return m_travelLocalData;
	}

	public string GetPrefValue(bool _1)
	{
		try
		{
			string realPrefKey = GetRealPrefKey();
			if (PlayerPrefs.HasKey(realPrefKey))
			{
				string text = PlayerPrefs.GetString(realPrefKey);
				if (!string.IsNullOrEmpty(text) && _1)
				{
					text = Decrypt_RijndaelManaged(text);
				}
				return text;
			}
			return string.Empty;
		}
		catch (Exception ex)
		{
			LogException(ex, "GetPrefValue failed: ");
			return string.Empty;
		}
	}

	public TravelLocalSaveManager Load()
	{
		try
		{
			string realPrefKey = GetRealPrefKey();
			if (PlayerPrefs.HasKey(realPrefKey))
			{
				string text = PlayerPrefs.GetString(realPrefKey);
				if (!string.IsNullOrEmpty(text))
				{
					if (m_enableEncrypt)
					{
						text = Decrypt_RijndaelManaged(text);
					}
					Log("Load TravelLocalData: " + text);
					m_travelLocalData = JsonConvert.DeserializeObject<TravelLocalData>(text);
				}
				else
				{
					Log("Load TravelLocalData: PrefValue is empty, create new one");
					m_travelLocalData = new TravelLocalData();
				}
			}
			else
			{
				Log("Load TravelLocalData: PrefKey not exist, create new one");
				m_travelLocalData = new TravelLocalData();
			}
		}
		catch (Exception ex)
		{
			LogException(ex, "Load failed: ");
			m_travelLocalData = new TravelLocalData();
		}
		return this;
	}

	public void Save()
	{
		string text = JsonConvert.SerializeObject(m_travelLocalData);
		string text2 = text;
		if (m_enableEncrypt)
		{
			text2 = Encrypt_RijndaelManaged(text);
		}
		PlayerPrefs.SetString(GetRealPrefKey(), text2);
		PlayerPrefs.Save();
		if (m_enableEncrypt)
		{
			Log("Save TravelLocalData: " + text2);
		}
	}

	public void Delete()
	{
		Log("Delete TravelLocalData");
		PlayerPrefs.DeleteKey(GetRealPrefKey());
		PlayerPrefs.Save();
		m_travelLocalData = new TravelLocalData();
	}

	public TravelSnapshot GetTravelSnapshot(int _1)
	{
		TravelLocalData travelLocalData = GetTravelLocalData();
		if (travelLocalData == null)
		{
			return null;
		}
		travelLocalData.TravelSnapshotDict.TryGetValue(_1, out var value);
		return value;
	}

	public void SaveTravelSnapshot(TravelSnapshot _1)
	{
		if (m_travelLocalData == null || _1 == null)
		{
			return;
		}
		if (m_travelLocalData.TravelSnapshotDict == null)
		{
			m_travelLocalData.TravelSnapshotDict = new Dictionary<int, TravelSnapshot>();
		}
		List<int> list = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityInfo().Keys.ToList();
		if (list.Contains(_1.City))
		{
			Log("Update TravelSnapshot cityId " + _1.City);
			m_travelLocalData.TravelSnapshotDict.set_Item(_1.City, _1);
		}
		int[] array = m_travelLocalData.TravelSnapshotDict.Keys.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			if (!list.Contains(num))
			{
				LogWarning("Remove TravelSnapshot invalid cityId " + num);
				m_travelLocalData.TravelSnapshotDict.Remove(num);
			}
		}
		Save();
	}

	public string Encrypt_RijndaelManaged(string _1)
	{
		return Encrypt_RijndaelManaged(_1, "02345679323456796234567992345679");
	}

	public string Encrypt_RijndaelManaged(string _1, string _1)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(_1);
		ICryptoTransform cryptoTransform = new RijndaelManaged
		{
			Key = bytes,
			Mode = CipherMode.ECB,
			Padding = PaddingMode.PKCS7
		}.CreateEncryptor();
		byte[] bytes2 = Encoding.UTF8.GetBytes(_1);
		byte[] array = cryptoTransform.TransformFinalBlock(bytes2, 0, bytes2.Length);
		return Convert.ToBase64String(array, 0, array.Length);
	}

	public static string Decrypt_RijndaelManaged(string _1)
	{
		return Decrypt_RijndaelManaged(_1, "02345679323456796234567992345679");
	}

	public static string Decrypt_RijndaelManaged(string _1, string _1)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(_1);
		ICryptoTransform cryptoTransform = new RijndaelManaged
		{
			Key = bytes,
			Mode = CipherMode.ECB,
			Padding = PaddingMode.PKCS7
		}.CreateDecryptor();
		byte[] array = Convert.FromBase64String(_1);
		byte[] bytes2 = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		return Encoding.UTF8.GetString(bytes2);
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[TravelLocalSaveManager] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[TravelLocalSaveManager] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[TravelLocalSaveManager] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[TravelLocalSaveManager] {_1}");
	}

	public static void LogException(Exception _1, string _1 = "")
	{
		Debug.LogError($"[TravelLocalSaveManager] {_1}{_1.Message}");
	}
}
