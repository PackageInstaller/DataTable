#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CSnap.Core;
using CSnap.Math;
using UnityEngine;

namespace CSnap.Client;

public static class ChatDataManager
{
	private const string ChatPath = "ChatData";

	private const string RedDotName = "redDot.chat";

	private const string ChatDataName = "player_{0}.chat";

	private const string ChatDataBackupName = "player_{0}_backup.chat";

	private const int BaseDataLen = 15;

	private const int MaxChatData = 1000;

	public static uint OwnerId = 0u;

	private static string OwnerChatDataPath = string.Empty;

	public static void SetOwnerUserId(uint ownerId)
	{
		OwnerId = ownerId;
		OwnerChatDataPath = Path.Combine(Application.persistentDataPath, "ChatData", ownerId.ToString());
	}

	public static void UpdateRedDot(Dictionary<uint, int> dict)
	{
		if (string.IsNullOrEmpty(OwnerChatDataPath))
		{
			return;
		}
		using FileStream output = new FileStream(GetRedDotFilePath(), FileMode.Create, FileAccess.ReadWrite);
		using BinaryWriter binaryWriter = new BinaryWriter(output);
		binaryWriter.Write(dict.Count);
		byte[] array = new byte[8 * dict.Count];
		int num = 0;
		foreach (KeyValuePair<uint, int> item in dict)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(item.Key), 0, array, num, 4);
			Buffer.BlockCopy(BitConverter.GetBytes(item.Value), 0, array, num + 4, 4);
			num += 8;
		}
		binaryWriter.Write(array);
	}

	public static void GetRedDot(ref Dictionary<uint, int> redDotDic)
	{
		string redDotFilePath = GetRedDotFilePath();
		redDotDic.Clear();
		if (!File.Exists(redDotFilePath))
		{
			return;
		}
		try
		{
			using FileStream fileStream = new FileStream(redDotFilePath, FileMode.Open, FileAccess.Read);
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			if (fileStream.Length < 4)
			{
				Debug.LogError("文件数据不完整（缺少count字段）");
				return;
			}
			int num = binaryReader.ReadInt32();
			redDotDic.EnsureCapacity(num);
			long num2 = num * 8;
			if (fileStream.Length - fileStream.Position < num2)
			{
				Debug.LogError($"文件数据不完整，预期剩余 {num2} 字节，实际剩余 {fileStream.Length - fileStream.Position} 字节");
				return;
			}
			for (int i = 0; i < num; i++)
			{
				uint key = binaryReader.ReadUInt32();
				int value = binaryReader.ReadInt32();
				redDotDic.set_Item(key, value);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("文件读取失败: " + ex.Message);
		}
	}

	public static void AppendMessage(uint playerId, SimpleChatMsg msg)
	{
		string playerFilePath = GetPlayerFilePath(playerId);
		using FileStream fileStream = new FileStream(playerFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite);
		short num = 0;
		short num2 = 0;
		if (fileStream.Length >= 8)
		{
			byte[] array = new byte[8];
			fileStream.Read(array, 0, 4);
			num2 = BitConverter.ToInt16(array, 0);
			num = BitConverter.ToInt16(array, 2);
			if (num == 0)
			{
				List<SimpleChatMsg> list = CollectionPool<List<SimpleChatMsg>, SimpleChatMsg>.Get();
				for (int i = 0; i < num2; i++)
				{
					list.Add(ReadMsg(fileStream, num));
				}
				WriteMsg(fileStream, list, reset: true);
				CollectionPool<List<SimpleChatMsg>, SimpleChatMsg>.Release(list);
			}
		}
		WriteMsg(fileStream, msg);
		if (num2 > 1000)
		{
			ArchiveOldMessages(playerId, playerFilePath);
		}
	}

	public static bool IsChatDataExist(uint uid)
	{
		if (File.Exists(GetPlayerFilePath(uid)))
		{
			return true;
		}
		if (File.Exists(GetPlayerBackupFilePath(uid)))
		{
			return true;
		}
		return false;
	}

	public static List<SimpleChatMsg> ReadChatDataByPlayer(uint playerId)
	{
		List<SimpleChatMsg> list = new List<SimpleChatMsg>();
		string playerFilePath = GetPlayerFilePath(playerId);
		if (File.Exists(playerFilePath))
		{
			using FileStream fileStream = new FileStream(playerFilePath, FileMode.Open, FileAccess.ReadWrite);
			byte[] array = new byte[8];
			fileStream.Read(array, 0, 8);
			short num = BitConverter.ToInt16(array, 0);
			short num2 = BitConverter.ToInt16(array, 2);
			for (int i = 0; i < num; i++)
			{
				list.Add(ReadMsg(fileStream, num2));
			}
			if (num2 == 0)
			{
				WriteMsg(fileStream, list, reset: true);
			}
		}
		if (list.Count < 1000)
		{
			int count = 1000 - list.Count;
			List<SimpleChatMsg> list2 = ReadBackupMessages(playerId, count);
			list2.AddRange(list);
			return list2;
		}
		return list;
	}

	public static bool TryDeleteFriendMessages(uint playerId)
	{
		bool result = false;
		string playerFilePath = GetPlayerFilePath(playerId);
		if (File.Exists(playerFilePath))
		{
			File.Delete(playerFilePath);
			result = true;
		}
		string playerBackupFilePath = GetPlayerBackupFilePath(playerId);
		if (File.Exists(playerBackupFilePath))
		{
			File.Delete(playerBackupFilePath);
			result = true;
		}
		return result;
	}

	private static List<SimpleChatMsg> ReadBackupMessages(uint playerId, int count)
	{
		List<SimpleChatMsg> list = new List<SimpleChatMsg>();
		string playerBackupFilePath = GetPlayerBackupFilePath(playerId);
		if (File.Exists(playerBackupFilePath))
		{
			using FileStream fileStream = new FileStream(playerBackupFilePath, FileMode.Open, FileAccess.Read);
			byte[] array = new byte[8];
			fileStream.Read(array, 0, 8);
			short num = BitConverter.ToInt16(array, 0);
			short num2 = BitConverter.ToInt16(array, 2);
			int y = num - count;
			y = math.max(0, y);
			count = math.min(count, num);
			for (int i = 0; i < y; i++)
			{
				byte[] array2 = new byte[4];
				fileStream.Read(array2, 0, 4);
				int num3 = BitConverter.ToInt32(array2, 0);
				fileStream.Seek(15 + num3 - 4, SeekOrigin.Current);
			}
			for (int j = 0; j < count; j++)
			{
				list.Add(ReadMsg(fileStream, num2));
			}
			if (num2 == 0)
			{
				WriteMsg(fileStream, list, reset: true);
			}
		}
		return list;
	}

	private static string GetRedDotFilePath()
	{
		return Path.Combine(GetDir(), "redDot.chat");
	}

	private static string GetPlayerFilePath(uint playerId)
	{
		return Path.Combine(GetDir(), $"player_{playerId}.chat");
	}

	private static string GetPlayerBackupFilePath(uint playerId)
	{
		return Path.Combine(GetDir(), $"player_{playerId}_backup.chat");
	}

	private static string GetDir()
	{
		if (!Directory.Exists(OwnerChatDataPath))
		{
			Directory.CreateDirectory(OwnerChatDataPath);
		}
		return OwnerChatDataPath;
	}

	private static void ArchiveOldMessages(uint playerId, string currentPath)
	{
		string playerBackupFilePath = GetPlayerBackupFilePath(playerId);
		try
		{
			if (File.Exists(playerBackupFilePath))
			{
				File.Delete(playerBackupFilePath);
			}
			File.Move(currentPath, playerBackupFilePath);
		}
		catch (Exception ex)
		{
			CSnapLogInstance.Error(ex.ToString());
		}
	}

	private static SimpleChatMsg ReadMsg(FileStream fs, short version)
	{
		if (version == 0)
		{
			byte[] array = new byte[1];
			fs.Read(array, 0, 1);
			byte[] array2 = new byte[8];
			fs.Read(array2, 0, 8);
			byte[] array3 = new byte[4];
			fs.Read(array3, 0, 4);
			byte[] array4 = new byte[4];
			fs.Read(array4, 0, 4);
			int num = BitConverter.ToInt32(array4, 0);
			short msgType = 1;
			string content = string.Empty;
			if (num > 0)
			{
				byte[] array5 = new byte[num];
				fs.Read(array5, 0, num);
				content = Encoding.UTF8.GetString(array5);
			}
			else
			{
				msgType = 2;
			}
			return new SimpleChatMsg
			{
				msgType = msgType,
				isOwner = (array[0] == 1),
				timeStamp = BitConverter.ToInt64(array2, 0),
				cfgId = BitConverter.ToInt32(array3, 0),
				content = content
			};
		}
		byte[] array6 = new byte[4];
		fs.Read(array6, 0, 4);
		int num2 = BitConverter.ToInt32(array6, 0);
		byte[] array7 = new byte[2];
		fs.Read(array7, 0, 2);
		short num3 = BitConverter.ToInt16(array7, 0);
		byte[] array8 = new byte[8];
		fs.Read(array8, 0, 8);
		byte[] array9 = new byte[1];
		fs.Read(array9, 0, 1);
		SimpleChatMsg result = new SimpleChatMsg
		{
			msgType = num3,
			isOwner = (array9[0] == 1),
			timeStamp = BitConverter.ToInt64(array8, 0)
		};
		if (num3 == 1)
		{
			string empty = string.Empty;
			if (num2 > 0)
			{
				byte[] array10 = new byte[num2];
				fs.Read(array10, 0, num2);
				empty = Encoding.UTF8.GetString(array10);
				result.content = empty;
			}
		}
		else
		{
			byte[] array11 = new byte[4];
			fs.Read(array11, 0, 4);
			result.cfgId = BitConverter.ToInt32(array11, 0);
		}
		return result;
	}

	public static void WriteMsg(FileStream fs, SimpleChatMsg simpleMsg)
	{
		fs.Seek(0L, SeekOrigin.Begin);
		short value = 1;
		short num = 0;
		int num2 = 8;
		if (fs.Length >= 8)
		{
			byte[] array = new byte[8];
			fs.Read(array, 0, 8);
			num = BitConverter.ToInt16(array, 0);
			value = BitConverter.ToInt16(array, 2);
			num2 = BitConverter.ToInt32(array, 4);
			if (num2 < 8 || num2 > fs.Length)
			{
				num2 = 8;
				fs.SetLength(num2);
				CSnapLogInstance.Error("玩家聊天记录 损坏...");
			}
		}
		fs.Seek(num2, SeekOrigin.Begin);
		int num3 = 0;
		byte[] array2 = null;
		if (simpleMsg.msgType == 1)
		{
			array2 = Encoding.UTF8.GetBytes(simpleMsg.content);
			num3 = array2.Length;
		}
		else
		{
			array2 = BitConverter.GetBytes(simpleMsg.cfgId);
			num3 = array2.Length;
		}
		byte[] bytes = BitConverter.GetBytes(num3);
		byte[] bytes2 = BitConverter.GetBytes(simpleMsg.msgType);
		byte[] bytes3 = BitConverter.GetBytes(simpleMsg.timeStamp);
		byte[] buffer = new byte[1] { (byte)(simpleMsg.isOwner ? 1u : 0u) };
		fs.Write(bytes, 0, 4);
		fs.Write(bytes2, 0, 2);
		fs.Write(bytes3, 0, 8);
		fs.Write(buffer, 0, 1);
		fs.Write(array2, 0, num3);
		num++;
		num2 += 15 + num3;
		fs.Seek(0L, SeekOrigin.Begin);
		fs.Write(BitConverter.GetBytes(num), 0, 2);
		fs.Write(BitConverter.GetBytes(value), 0, 2);
		fs.Write(BitConverter.GetBytes(num2), 0, 4);
	}

	public static void WriteMsg(FileStream fs, List<SimpleChatMsg> msgs, bool reset = false)
	{
		if (reset)
		{
			fs.SetLength(0L);
			fs.Seek(2L, SeekOrigin.Begin);
			fs.Write(BitConverter.GetBytes(1), 0, 2);
		}
		fs.Seek(0L, SeekOrigin.Begin);
		short value = 1;
		short num = 0;
		int num2 = 8;
		if (fs.Length >= 8)
		{
			byte[] array = new byte[8];
			fs.Read(array, 0, 8);
			num = BitConverter.ToInt16(array, 0);
			value = BitConverter.ToInt16(array, 2);
			num2 = BitConverter.ToInt32(array, 4);
			if (num2 < 8 || num2 > fs.Length)
			{
				num2 = 8;
				fs.SetLength(num2);
				CSnapLogInstance.Error("玩家聊天记录 损坏...");
			}
		}
		fs.Seek(num2, SeekOrigin.Begin);
		for (int i = 0; i < msgs.Count; i++)
		{
			SimpleChatMsg simpleChatMsg = msgs.get_Item(i);
			int num3 = 0;
			byte[] array2 = null;
			if (simpleChatMsg.msgType == 1)
			{
				array2 = Encoding.UTF8.GetBytes(simpleChatMsg.content);
				num3 = array2.Length;
			}
			else
			{
				array2 = BitConverter.GetBytes(simpleChatMsg.cfgId);
				num3 = array2.Length;
			}
			byte[] bytes = BitConverter.GetBytes(num3);
			byte[] bytes2 = BitConverter.GetBytes(simpleChatMsg.msgType);
			byte[] bytes3 = BitConverter.GetBytes(simpleChatMsg.timeStamp);
			byte[] buffer = new byte[1] { (byte)(simpleChatMsg.isOwner ? 1u : 0u) };
			fs.Write(bytes, 0, 4);
			fs.Write(bytes2, 0, 2);
			fs.Write(bytes3, 0, 8);
			fs.Write(buffer, 0, 1);
			fs.Write(array2, 0, num3);
			num++;
			num2 += 15 + num3;
		}
		fs.Seek(0L, SeekOrigin.Begin);
		fs.Write(BitConverter.GetBytes(num), 0, 2);
		fs.Write(BitConverter.GetBytes(value), 0, 2);
		fs.Write(BitConverter.GetBytes(num2), 0, 4);
	}
}
