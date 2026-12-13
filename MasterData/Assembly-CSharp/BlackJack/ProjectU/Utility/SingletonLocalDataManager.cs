using System;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public abstract class SingletonLocalDataManager<T, D> : Singleton<T> where T : SingletonLocalDataManager<T, D>, new() where D : class, new()
{
	protected D m_localData;

	private bool m_isDirty;

	private JsonSerializerSettings m_jsonSerializerSettings;

	private const string Key_RijndaelManaged = "02345679323456796234567992345679";

	protected virtual bool m_enableEncrypt => false;

	protected abstract string GetRealPrefKey();

	protected override void Init()
	{
		base.Init();
		m_jsonSerializerSettings = new JsonSerializerSettings
		{
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore
		};
		Load();
	}

	protected override void UnInit()
	{
		base.UnInit();
		Unload();
	}

	private void Load()
	{
		try
		{
			string realPrefKey = GetRealPrefKey();
			if (PlayerPrefs.HasKey(realPrefKey))
			{
				string text = PlayerPrefs.GetString(realPrefKey);
				if (m_enableEncrypt)
				{
					text = Decrypt_RijndaelManaged(text);
				}
				m_localData = ((!string.IsNullOrEmpty(text)) ? JsonConvert.DeserializeObject<D>(text) : new D());
			}
			else
			{
				m_localData = new D();
			}
		}
		catch (Exception)
		{
			m_localData = new D();
		}
	}

	private void Unload()
	{
		m_localData = null;
	}

	public void Save(bool _1 = false)
	{
		m_isDirty = true;
		if (_1)
		{
			FlushSave();
		}
	}

	public void FlushSave()
	{
		if (m_isDirty)
		{
			RealSave();
		}
	}

	private void RealSave()
	{
		string text = JsonConvert.SerializeObject(m_localData, m_jsonSerializerSettings);
		string value = text;
		if (m_enableEncrypt)
		{
			value = Encrypt_RijndaelManaged(text);
		}
		PlayerPrefs.SetString(GetRealPrefKey(), value);
		PlayerPrefs.Save();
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
}
