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

	public static void Initialize(string p1)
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
		string arg = GameStaticVar.gamePlayer._0024qkD();
		return $"Travel_{arg}";
	}

	public TravelLocalData GetTravelLocalData()
	{
		return m_travelLocalData;
	}

	public string GetPrefValue(bool p1)
	{
		try
		{
			string realPrefKey = GetRealPrefKey();
			if (PlayerPrefs.HasKey(realPrefKey))
			{
				string text = PlayerPrefs.GetString(realPrefKey);
				if (!string.IsNullOrEmpty(text) && p1)
				{
					text = Decrypt_RijndaelManaged(text);
				}
				return text;
			}
			return string.Empty;
		}
		catch (Exception p2)
		{
			LogException(p2, "GetPrefValue failed: ");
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
		catch (Exception p)
		{
			LogException(p, "Load failed: ");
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

	public TravelSnapshot GetTravelSnapshot(int p1)
	{
		TravelLocalData travelLocalData = GetTravelLocalData();
		if (travelLocalData == null)
		{
			return null;
		}
		travelLocalData.TravelSnapshotDict.TryGetValue(p1, out var value);
		return value;
	}

	public void SaveTravelSnapshot(TravelSnapshot p1)
	{
		if (m_travelLocalData == null || p1 == null)
		{
			return;
		}
		if (m_travelLocalData.TravelSnapshotDict == null)
		{
			m_travelLocalData.TravelSnapshotDict = new Dictionary<int, TravelSnapshot>();
		}
		List<int> list = ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityInfo().Keys.ToList();
		if (list.Contains(p1.City))
		{
			Log("Update TravelSnapshot cityId " + p1.City);
			m_travelLocalData.TravelSnapshotDict.set_Item(p1.City, p1);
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

	public string Encrypt_RijndaelManaged(string p1)
	{
		return Encrypt_RijndaelManaged(p1, "02345679323456796234567992345679");
	}

	public string Encrypt_RijndaelManaged(string p1, string p2)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(p2);
		ICryptoTransform cryptoTransform = new RijndaelManaged
		{
			Key = bytes,
			Mode = CipherMode.ECB,
			Padding = PaddingMode.PKCS7
		}.CreateEncryptor();
		byte[] bytes2 = Encoding.UTF8.GetBytes(p1);
		byte[] array = cryptoTransform.TransformFinalBlock(bytes2, 0, bytes2.Length);
		return Convert.ToBase64String(array, 0, array.Length);
	}

	public static string Decrypt_RijndaelManaged(string p1)
	{
		return Decrypt_RijndaelManaged(p1, "02345679323456796234567992345679");
	}

	public static string Decrypt_RijndaelManaged(string p1, string p2)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(p2);
		ICryptoTransform cryptoTransform = new RijndaelManaged
		{
			Key = bytes,
			Mode = CipherMode.ECB,
			Padding = PaddingMode.PKCS7
		}.CreateDecryptor();
		byte[] array = Convert.FromBase64String(p1);
		byte[] bytes2 = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
		return Encoding.UTF8.GetString(bytes2);
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[TravelLocalSaveManager] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[TravelLocalSaveManager] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[TravelLocalSaveManager] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[TravelLocalSaveManager] {p1}");
	}

	public static void LogException(Exception p1, string p2 = "")
	{
		Debug.LogError($"[TravelLocalSaveManager] {p2}{p1.Message}");
	}
}
