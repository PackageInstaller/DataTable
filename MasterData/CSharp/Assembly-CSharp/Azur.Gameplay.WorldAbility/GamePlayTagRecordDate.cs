using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;

namespace Azur.Gameplay.WorldAbility;

public class GamePlayTagRecordDate
{
	public class ValueDate
	{
		public string Tag { get; private set; } = string.Empty;

		public bool Add { get; private set; }

		public bool Old { get; private set; }

		public string[] Log { get; private set; }

		public string Time { get; private set; } = string.Empty;

		public int FrameIndex { get; private set; }

		public ValueDate(string tag, bool add, bool old)
		{
			Tag = tag;
			Add = add;
			Old = old;
			Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ff");
			FrameIndex = UnityEngine.Time.frameCount;
			new StringBuilder();
			string[] array = new StackTrace().ToString().Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
			Log = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Log[i] = array[i];
			}
		}

		public ValueDate(string tag, bool add, bool old, string time, int index, string[] log)
		{
			Tag = tag;
			Add = add;
			Old = old;
			Time = time;
			FrameIndex = index;
			Log = log;
		}
	}

	public Dictionary<string, List<ValueDate>> ValueDateDic { get; private set; } = new Dictionary<string, List<ValueDate>>();

	public void Destroy()
	{
		ValueDateDic.Clear();
	}

	public void AddValueDate(string tag, bool add, bool old)
	{
		if (!string.IsNullOrEmpty(tag))
		{
			if (!ValueDateDic.ContainsKey(tag))
			{
				ValueDateDic.Add(tag, new List<ValueDate>());
			}
			ValueDate item = new ValueDate(tag, add, old);
			ValueDateDic.get_Item(tag).Add(item);
		}
	}

	public void AddValueDateNoRecord(string tag, bool add)
	{
		if (!string.IsNullOrEmpty(tag))
		{
			if (add && !ValueDateDic.ContainsKey(tag))
			{
				ValueDateDic.Add(tag, null);
			}
			else if (!add && ValueDateDic.ContainsKey(tag))
			{
				ValueDateDic.Remove(tag);
			}
		}
	}

	public byte[] SaveToDate()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(ValueDateDic.Count);
		foreach (KeyValuePair<string, List<ValueDate>> item in ValueDateDic)
		{
			binaryWriter.Write(item.Key);
			if (item.Value != null)
			{
				binaryWriter.Write(item.Value.Count);
				for (int i = 0; i < item.Value.Count; i++)
				{
					binaryWriter.Write(item.Value.get_Item(i).Add);
					binaryWriter.Write(item.Value.get_Item(i).Old);
					binaryWriter.Write(item.Value.get_Item(i).Time);
					binaryWriter.Write(item.Value.get_Item(i).FrameIndex);
					binaryWriter.Write(item.Value.get_Item(i).Log.Length);
					for (int j = 0; j < item.Value.get_Item(i).Log.Length; j++)
					{
						binaryWriter.Write(item.Value.get_Item(i).Log[j]);
					}
				}
			}
			else
			{
				binaryWriter.Write(0);
			}
		}
		byte[] result = memoryStream.ToArray();
		binaryWriter.Close();
		memoryStream.Close();
		return result;
	}

	public void LoadDate(byte[] bytes)
	{
		MemoryStream memoryStream = new MemoryStream(bytes);
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		ValueDateDic.Clear();
		int num = binaryReader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string text = binaryReader.ReadString();
			int num2 = binaryReader.ReadInt32();
			if (num2 > 0)
			{
				ValueDateDic.Add(text, new List<ValueDate>());
				for (int j = 0; j < num2; j++)
				{
					bool add = binaryReader.ReadBoolean();
					bool old = binaryReader.ReadBoolean();
					string time = binaryReader.ReadString();
					int index = binaryReader.ReadInt32();
					int num3 = binaryReader.ReadInt32();
					string[] array = new string[num3];
					for (int k = 0; k < num3; k++)
					{
						array[k] = binaryReader.ReadString();
					}
					ValueDate item = new ValueDate(text, add, old, time, index, array);
					ValueDateDic.get_Item(text).Add(item);
				}
			}
			else
			{
				ValueDateDic.Add(text, null);
			}
		}
		binaryReader.Close();
		memoryStream.Close();
	}
}
