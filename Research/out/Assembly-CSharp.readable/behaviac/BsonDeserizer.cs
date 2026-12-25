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

	private byte[] _0024te;

	private BinaryReader _0024Te;

	public bool _0024Jd(byte[] p1)
	{
		try
		{
			_0024te = p1;
			if (_0024te != null && _0024te.Length != 0)
			{
				_0024Te = new BinaryReader(new MemoryStream(_0024te));
				if (_0024Kd())
				{
					return true;
				}
			}
		}
		catch (Exception ex)
		{
			Debug._0024TC($"Init failed: {ex.ToString()}");
		}
		return false;
	}

	private int _0024kd()
	{
		return (int)_0024Te.BaseStream.Position;
	}

	public bool _0024Kd()
	{
		int num = _0024kd();
		int num2 = _0024md();
		int num3 = num + num2 - 1;
		if (_0024te[num3] == 0)
		{
			return true;
		}
		return false;
	}

	public void _0024ld(bool p1)
	{
		int num = _0024kd();
		if (p1)
		{
			_0024Te.BaseStream.Position++;
		}
		else
		{
			num--;
		}
	}

	public BsonTypes _0024Ld()
	{
		return (BsonTypes)_0024Te.ReadByte();
	}

	public int _0024md()
	{
		return _0024Te.ReadInt32();
	}

	public ushort _0024Md()
	{
		return _0024Te.ReadUInt16();
	}

	public float _0024nd()
	{
		return _0024Te.ReadSingle();
	}

	public bool _0024Nd()
	{
		if (_0024Te.ReadByte() == 0)
		{
			return false;
		}
		return true;
	}

	public string _0024od()
	{
		ushort num = _0024Md();
		byte[] bytes = _0024Te.ReadBytes(num);
		return Encoding.UTF8.GetString(bytes, 0, num - 1);
	}

	public bool _0024Od()
	{
		return _0024te[_0024kd()] == 0;
	}
}
