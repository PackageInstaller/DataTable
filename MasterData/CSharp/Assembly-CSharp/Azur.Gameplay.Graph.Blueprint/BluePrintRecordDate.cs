using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class BluePrintRecordDate
{
	public class NodeDate
	{
		public int Index { get; private set; }

		public int NodeId { get; private set; }

		public int LastNodeId { get; private set; }

		public int ScreenShotTextureIndex { get; private set; } = -1;

		public List<ValueDate> ValueDateList { get; private set; } = new List<ValueDate>();

		public NodeDate(int index, int node_id, int last_node_id)
		{
			Index = index;
			NodeId = node_id;
			LastNodeId = last_node_id;
		}

		public void SetTexture(int tex_index)
		{
			ScreenShotTextureIndex = tex_index;
		}
	}

	public class ValueDate
	{
		public string Name { get; private set; } = string.Empty;

		public string Value { get; private set; } = string.Empty;

		public int NodeId { get; private set; } = -1;

		public string Time { get; private set; } = string.Empty;

		public int FrameIndex { get; private set; }

		public ValueDate(string name, string value, int node_id)
		{
			Name = name;
			Value = value;
			NodeId = node_id;
			Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:ff");
			FrameIndex = UnityEngine.Time.frameCount;
		}

		public ValueDate(string name, string value, int node_id, string time, int index)
		{
			Name = name;
			Value = value;
			NodeId = node_id;
			Time = time;
			FrameIndex = index;
		}
	}

	public enum ESaveDateType
	{
		NodeBegin,
		Value,
		ScreenShot
	}

	private int m_LastScreenShotFrame = -1;

	private Dictionary<string, string> m_LastValue = new Dictionary<string, string>();

	private FileStream m_FileSteam;

	private BinaryWriter m_BinaryWriter;

	public List<NodeDate> NodeDateList { get; private set; } = new List<NodeDate>();

	public List<Texture2D> ScreenShotList { get; private set; } = new List<Texture2D>();

	public void BeginRecord(FileStream fs)
	{
		m_FileSteam = fs;
		m_BinaryWriter = new BinaryWriter(fs);
	}

	public void EndRecord()
	{
		m_BinaryWriter.Close();
		m_FileSteam.Close();
	}

	public void Destroy()
	{
		for (int i = 0; i < ScreenShotList.Count; i++)
		{
			if (ScreenShotList.get_Item(i) != null)
			{
				UnityEngine.Object.Destroy(ScreenShotList.get_Item(i));
			}
		}
		ScreenShotList.Clear();
		NodeDateList.Clear();
		m_LastValue.Clear();
	}

	public void AddNodeBegin(int id, int last_id)
	{
		NodeDate item = new NodeDate(NodeDateList.Count, id, last_id);
		NodeDateList.Add(item);
		m_LastValue.Clear();
		m_BinaryWriter.Write((byte)0);
		m_BinaryWriter.Write(id);
		m_BinaryWriter.Write(last_id);
		if (!BluePrintRecordManager.Instance.GetIsScreenShot())
		{
			return;
		}
		if (m_LastScreenShotFrame != Time.frameCount)
		{
			Texture2D texture2D = null;
			if (!(texture2D == null))
			{
				byte[] array = texture2D.EncodeToJPG();
				ScreenShotList.Add(texture2D);
				NodeDateList.get_Item(NodeDateList.Count - 1).SetTexture(ScreenShotList.Count - 1);
				m_LastScreenShotFrame = Time.frameCount;
				m_BinaryWriter.Write((byte)2);
				m_BinaryWriter.Write(array.Length);
				m_BinaryWriter.Write(array);
				m_BinaryWriter.Write(ScreenShotList.Count - 1);
			}
		}
		else
		{
			NodeDateList.get_Item(NodeDateList.Count - 1).SetTexture(ScreenShotList.Count - 1);
			m_BinaryWriter.Write((byte)2);
			m_BinaryWriter.Write(0);
			m_BinaryWriter.Write(ScreenShotList.Count - 1);
		}
	}

	public void AddValueDate(string name, string value, int node_id)
	{
		if (string.IsNullOrEmpty(name))
		{
			return;
		}
		if (value == null)
		{
			value = string.Empty;
		}
		if (NodeDateList.Count != 0)
		{
			string key = name + node_id;
			if (!m_LastValue.ContainsKey(key) || !(m_LastValue.get_Item(key) == value))
			{
				m_LastValue.set_Item(key, value);
				ValueDate valueDate = new ValueDate(name, value, node_id);
				NodeDateList.get_Item(NodeDateList.Count - 1).ValueDateList.Add(valueDate);
				m_BinaryWriter.Write((byte)1);
				m_BinaryWriter.Write(name);
				m_BinaryWriter.Write(value);
				m_BinaryWriter.Write(node_id);
				m_BinaryWriter.Write(valueDate.Time);
				m_BinaryWriter.Write(valueDate.FrameIndex);
			}
		}
	}

	public byte[] SaveToDate()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		int num = -1;
		for (int i = 0; i < NodeDateList.Count; i++)
		{
			binaryWriter.Write((byte)0);
			binaryWriter.Write(NodeDateList.get_Item(i).NodeId);
			binaryWriter.Write(NodeDateList.get_Item(i).LastNodeId);
			if (NodeDateList.get_Item(i).ScreenShotTextureIndex >= 0)
			{
				if (NodeDateList.get_Item(i).ScreenShotTextureIndex >= num)
				{
					num = NodeDateList.get_Item(i).ScreenShotTextureIndex;
					byte[] array = ScreenShotList.get_Item(NodeDateList.get_Item(i).ScreenShotTextureIndex).EncodeToJPG();
					binaryWriter.Write((byte)2);
					binaryWriter.Write(array.Length);
					binaryWriter.Write(array);
					binaryWriter.Write(ScreenShotList.Count - 1);
				}
				else
				{
					binaryWriter.Write((byte)2);
					binaryWriter.Write(0);
					binaryWriter.Write(ScreenShotList.Count - 1);
				}
			}
			for (int j = 0; j < NodeDateList.get_Item(i).ValueDateList.Count; j++)
			{
				binaryWriter.Write((byte)1);
				binaryWriter.Write(NodeDateList.get_Item(i).ValueDateList.get_Item(j).Name);
				binaryWriter.Write(NodeDateList.get_Item(i).ValueDateList.get_Item(j).Value);
				binaryWriter.Write(NodeDateList.get_Item(i).ValueDateList.get_Item(j).NodeId);
				binaryWriter.Write(NodeDateList.get_Item(i).ValueDateList.get_Item(j).Time);
				binaryWriter.Write(NodeDateList.get_Item(i).ValueDateList.get_Item(j).FrameIndex);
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
		while (memoryStream.Position < memoryStream.Length)
		{
			switch ((ESaveDateType)binaryReader.ReadByte())
			{
			case ESaveDateType.NodeBegin:
			{
				int node_id2 = binaryReader.ReadInt32();
				int last_node_id = binaryReader.ReadInt32();
				NodeDate item2 = new NodeDate(NodeDateList.Count, node_id2, last_node_id);
				NodeDateList.Add(item2);
				break;
			}
			case ESaveDateType.ScreenShot:
			{
				int num = binaryReader.ReadInt32();
				byte[] data = binaryReader.ReadBytes(num);
				int texture = binaryReader.ReadInt32();
				if (num > 0)
				{
					Texture2D texture2D = new Texture2D(256, 256, TextureFormat.RGB24, mipChain: false);
					texture2D.LoadImage(data);
					ScreenShotList.Add(texture2D);
					NodeDateList.get_Item(NodeDateList.Count - 1).SetTexture(texture);
				}
				break;
			}
			case ESaveDateType.Value:
			{
				string name = binaryReader.ReadString();
				string value = binaryReader.ReadString();
				int node_id = binaryReader.ReadInt32();
				string time = binaryReader.ReadString();
				int index = binaryReader.ReadInt32();
				ValueDate item = new ValueDate(name, value, node_id, time, index);
				NodeDateList.get_Item(NodeDateList.Count - 1).ValueDateList.Add(item);
				break;
			}
			}
		}
		binaryReader.Close();
		memoryStream.Close();
	}
}
