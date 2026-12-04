#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using CSnap.Core;
using cfg.client;

namespace CSnap.Client;

public static class SettingUtility
{
	private const int AesKeySize = 32;

	private const int AesIvSize = 16;

	private static readonly byte[] Salt = new byte[16]
	{
		58, 155, 200, 47, 93, 110, 74, 24, 159, 124,
		179, 208, 46, 26, 85, 143
	};

	private const int KeyDerivationIterations = 10000;

	public static ESettingItemStatus GetSettingItemStatus(SettingItemData settingItemData, int currentSelectedRole)
	{
		if (settingItemData == null || settingItemData.SourcePlayerPrefsName == null)
		{
			return ESettingItemStatus.Enable;
		}
		bool selectedIsCommon = currentSelectedRole == 0;
		SettingStaticConfig settingStaticConfig = PbConfigManager.GetTables().TbSettingStaticConfig.Get(settingItemData.SourcePlayerPrefsName);
		if (settingStaticConfig == null || settingStaticConfig.Hide)
		{
			return ESettingItemStatus.Hide;
		}
		if (settingStaticConfig.PreKey.Count > 0)
		{
			foreach (KeyValuePair<string, int> item in settingStaticConfig.PreKey)
			{
				if (!CheckSettingScopeValid(GameSettingManager.GetPrefsSettingScope(item.Key), selectedIsCommon))
				{
					return ESettingItemStatus.Hide;
				}
			}
		}
		if (!CheckSettingScopeValid(GameSettingManager.GetPrefsSettingScope(settingItemData.SourcePlayerPrefsName), selectedIsCommon))
		{
			return ESettingItemStatus.Disable;
		}
		return ESettingItemStatus.Enable;
	}

	public static bool CheckSettingScopeValid(GameSettingManager.ESettingScope settingScope, bool selectedIsCommon)
	{
		switch (settingScope)
		{
		case GameSettingManager.ESettingScope.RoleOnly:
			if (selectedIsCommon)
			{
				return false;
			}
			return true;
		case GameSettingManager.ESettingScope.CommonOnly:
			if (!selectedIsCommon)
			{
				return false;
			}
			return true;
		default:
			return true;
		}
	}

	public static void SetGroupButtonItemText(List<ulong> showStrs, GroupItemButton btn, int index)
	{
		if (showStrs != null && showStrs.Count >= index)
		{
			if (btn.normalLanguageText != null)
			{
				btn.normalLanguageText.textId = showStrs.get_Item(index - 1);
				btn.normalLanguageText.Init();
			}
			if (btn.isOnLanguageText != null)
			{
				btn.isOnLanguageText.textId = showStrs.get_Item(index - 1);
				btn.isOnLanguageText.Init();
			}
		}
	}

	public static void BindButtonLogic(GroupItemButton btn, Func<bool> action, List<ulong> showStrs, int targetCount)
	{
		if (btn != null)
		{
			btn.AddButtonRealLogic(action);
			SetGroupButtonItemText(showStrs, btn, targetCount);
		}
	}

	public static void CheckButtonCountAndBind(int count, int targetCount, GroupItemButton btn, Func<bool> action, List<ulong> showStrs)
	{
		if (count >= targetCount)
		{
			btn.gameObject.SetActive(value: true);
			btn.SetLineActive(count != targetCount);
			BindButtonLogic(btn, action, showStrs, targetCount);
		}
		else
		{
			btn.gameObject.SetActive(value: false);
		}
	}

	public static string Serialize(Dictionary<string, int> dictionary, string password)
	{
		return Serialize(dictionary, password, (BinaryWriter writer, string key) =>
		{
			writer.Write(key);
		}, (BinaryWriter writer, int value) =>
		{
			writer.Write(value);
		});
	}

	public static Dictionary<string, int> Deserialize(string base64String, string password)
	{
		return Deserialize(base64String, password, (BinaryReader reader) => reader.ReadString(), (BinaryReader reader) => reader.ReadInt32());
	}

	public static string Serialize<TKey, TValue>(Dictionary<TKey, TValue> dictionary, string password, Action<BinaryWriter, TKey> keyWriter, Action<BinaryWriter, TValue> valueWriter)
	{
		if (dictionary == null || string.IsNullOrEmpty(password) || keyWriter == null || valueWriter == null)
		{
			return null;
		}
		try
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.UTF8, leaveOpen: false);
				binaryWriter.Write(dictionary.Count);
				foreach (KeyValuePair<TKey, TValue> item in dictionary)
				{
					keyWriter(binaryWriter, item.Key);
					valueWriter(binaryWriter, item.Value);
				}
				binaryWriter.Flush();
				array = memoryStream.ToArray();
			}
			byte[] array2;
			using (MemoryStream memoryStream2 = new MemoryStream())
			{
				using (GZipStream gZipStream = new GZipStream(memoryStream2, CompressionMode.Compress, leaveOpen: true))
				{
					gZipStream.Write(array, 0, array.Length);
				}
				array2 = memoryStream2.ToArray();
			}
			byte[] inArray;
			using (Aes aes = Aes.Create())
			{
				byte[] bytes = new Rfc2898DeriveBytes(password, Salt, 10000).GetBytes(32);
				aes.Key = bytes;
				aes.GenerateIV();
				byte[] iV = aes.IV;
				using ICryptoTransform transform = aes.CreateEncryptor(aes.Key, aes.IV);
				using MemoryStream memoryStream3 = new MemoryStream();
				memoryStream3.Write(iV, 0, iV.Length);
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream3, transform, CryptoStreamMode.Write))
				{
					cryptoStream.Write(array2, 0, array2.Length);
				}
				inArray = memoryStream3.ToArray();
			}
			return Convert.ToBase64String(inArray);
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error("[SecureDictionarySerializer] Serialization failed: " + ex.Message);
			return null;
		}
	}

	public static Dictionary<TKey, TValue> Deserialize<TKey, TValue>(string base64String, string password, Func<BinaryReader, TKey> keyReader, Func<BinaryReader, TValue> valueReader)
	{
		if (string.IsNullOrEmpty(base64String) || string.IsNullOrEmpty(password) || keyReader == null || valueReader == null)
		{
			return null;
		}
		try
		{
			byte[] array = Convert.FromBase64String(base64String);
			if (array.Length <= 16)
			{
				return null;
			}
			byte[] buffer;
			using (Aes aes = Aes.Create())
			{
				byte[] bytes = new Rfc2898DeriveBytes(password, Salt, 10000).GetBytes(32);
				aes.Key = bytes;
				byte[] array2 = new byte[16];
				Array.Copy(array, 0, array2, 0, array2.Length);
				aes.IV = array2;
				using ICryptoTransform transform = aes.CreateDecryptor(aes.Key, aes.IV);
				using MemoryStream memoryStream = new MemoryStream();
				using (CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write))
				{
					cryptoStream.Write(array, array2.Length, array.Length - array2.Length);
				}
				buffer = memoryStream.ToArray();
			}
			byte[] buffer2;
			using (MemoryStream stream = new MemoryStream(buffer))
			{
				using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
				using MemoryStream memoryStream2 = new MemoryStream();
				gZipStream.CopyTo(memoryStream2);
				buffer2 = memoryStream2.ToArray();
			}
			Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
			using (MemoryStream input = new MemoryStream(buffer2))
			{
				using BinaryReader binaryReader = new BinaryReader(input, Encoding.UTF8, leaveOpen: false);
				int num = binaryReader.ReadInt32();
				for (int i = 0; i < num; i++)
				{
					dictionary.set_Item(keyReader(binaryReader), valueReader(binaryReader));
				}
			}
			return dictionary;
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error("[SecureDictionarySerializer] Deserialization failed: " + ex.Message);
			return null;
		}
	}
}
