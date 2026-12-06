using System;
using System.IO;
using System.Text;

namespace behaviac;

public class BsonDeserizer
{
	public enum BsonTypes
	{
		BT_None,
		BT_Double,
		BT_String,
		BT_Object,
		BT_Array,
		BT_Binary,
		BT_Undefined,
		BT_ObjectId,
		BT_Boolean,
		BT_DateTime,
		BT_Null,
		BT_Regex,
		BT_Reference,
		BT_Code,
		BT_Symbol,
		BT_ScopedCode,
		BT_Int32,
		BT_Timestamp,
		BT_Int64,
		BT_Float,
		BT_Element,
		BT_Set,
		BT_BehaviorElement,
		BT_PropertiesElement,
		BT_ParsElement,
		BT_ParElement,
		BT_NodeElement,
		BT_AttachmentsElement,
		BT_AttachmentElement,
		BT_AgentsElement,
		BT_AgentElement,
		BT_PropertyElement,
		BT_MethodsElement,
		BT_MethodElement,
		BT_Custom,
		BT_ParameterElement
	}

	private byte[] m_pBuffer;

	private BinaryReader m_BinaryReader;

	public bool Init(byte[] pBuffer)
	{
		try
		{
			m_pBuffer = pBuffer;
			if (m_pBuffer != null && m_pBuffer.Length != 0)
			{
				m_BinaryReader = new BinaryReader(new MemoryStream(m_pBuffer));
				if (OpenDocument())
				{
					return true;
				}
			}
		}
		catch (Exception)
		{
		}
		return false;
	}

	private int GetCurrentIndex()
	{
		return (int)m_BinaryReader.BaseStream.Position;
	}

	public bool OpenDocument()
	{
		int currentIndex = GetCurrentIndex();
		int num = ReadInt32();
		int num2 = currentIndex + num - 1;
		if (m_pBuffer[num2] == 0)
		{
			return true;
		}
		return false;
	}

	public void CloseDocument(bool bEatEod)
	{
		int currentIndex = GetCurrentIndex();
		if (bEatEod)
		{
			m_BinaryReader.BaseStream.Position++;
		}
		else
		{
			currentIndex--;
		}
	}

	public BsonTypes ReadType()
	{
		return (BsonTypes)m_BinaryReader.ReadByte();
	}

	public int ReadInt32()
	{
		return m_BinaryReader.ReadInt32();
	}

	public ushort ReadUInt16()
	{
		return m_BinaryReader.ReadUInt16();
	}

	public float ReadFloat()
	{
		return m_BinaryReader.ReadSingle();
	}

	public bool ReadBool()
	{
		if (m_BinaryReader.ReadByte() == 0)
		{
			return false;
		}
		return true;
	}

	public string ReadString()
	{
		ushort num = ReadUInt16();
		byte[] bytes = m_BinaryReader.ReadBytes(num);
		return Encoding.UTF8.GetString(bytes, 0, num - 1);
	}

	public bool eod()
	{
		return m_pBuffer[GetCurrentIndex()] == 0;
	}
}
