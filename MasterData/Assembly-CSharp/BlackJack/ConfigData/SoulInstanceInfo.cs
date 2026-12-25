using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class SoulInstanceInfo : IMessage<SoulInstanceInfo>, IMessage, IEquatable<SoulInstanceInfo>, IDeepCloneable<SoulInstanceInfo>
{
	private static readonly MessageParser<SoulInstanceInfo> _parser = new MessageParser<SoulInstanceInfo>(() => new SoulInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 1;

	private int ID_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int PropertiesId1FieldNumber = 3;

	private PropertiesId PropertiesId1_;

	public const int Value1FieldNumber = 4;

	private int Value1_;

	public const int PropertiesId2FieldNumber = 5;

	private PropertiesId PropertiesId2_;

	public const int Value2FieldNumber = 6;

	private int Value2_;

	public const int PropertiesId3FieldNumber = 7;

	private PropertiesId PropertiesId3_;

	public const int Value3FieldNumber = 8;

	private int Value3_;

	public const int PropertiesId4FieldNumber = 9;

	private PropertiesId PropertiesId4_;

	public const int Value4FieldNumber = 10;

	private int Value4_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(194);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertiesId PropertiesId1
	{
		get
		{
			return PropertiesId1_;
		}
		set
		{
			PropertiesId1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Value1
	{
		get
		{
			return Value1_;
		}
		set
		{
			Value1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertiesId PropertiesId2
	{
		get
		{
			return PropertiesId2_;
		}
		set
		{
			PropertiesId2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Value2
	{
		get
		{
			return Value2_;
		}
		set
		{
			Value2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertiesId PropertiesId3
	{
		get
		{
			return PropertiesId3_;
		}
		set
		{
			PropertiesId3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Value3
	{
		get
		{
			return Value3_;
		}
		set
		{
			Value3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PropertiesId PropertiesId4
	{
		get
		{
			return PropertiesId4_;
		}
		set
		{
			PropertiesId4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Value4
	{
		get
		{
			return Value4_;
		}
		set
		{
			Value4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public SoulInstanceInfo(SoulInstanceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Level_ = p1.Level_;
		PropertiesId1_ = p1.PropertiesId1_;
		Value1_ = p1.Value1_;
		PropertiesId2_ = p1.PropertiesId2_;
		Value2_ = p1.Value2_;
		PropertiesId3_ = p1.PropertiesId3_;
		Value3_ = p1.Value3_;
		PropertiesId4_ = p1.PropertiesId4_;
		Value4_ = p1.Value4_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulInstanceInfo Clone()
	{
		return new SoulInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulInstanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (PropertiesId1 != p1.PropertiesId1)
		{
			return false;
		}
		if (Value1 != p1.Value1)
		{
			return false;
		}
		if (PropertiesId2 != p1.PropertiesId2)
		{
			return false;
		}
		if (Value2 != p1.Value2)
		{
			return false;
		}
		if (PropertiesId3 != p1.PropertiesId3)
		{
			return false;
		}
		if (Value3 != p1.Value3)
		{
			return false;
		}
		if (PropertiesId4 != p1.PropertiesId4)
		{
			return false;
		}
		if (Value4 != p1.Value4)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (PropertiesId1 != PropertiesId.PropertiesId_Level)
		{
			num ^= PropertiesId1.GetHashCode();
		}
		if (Value1 != 0)
		{
			num ^= Value1.GetHashCode();
		}
		if (PropertiesId2 != PropertiesId.PropertiesId_Level)
		{
			num ^= PropertiesId2.GetHashCode();
		}
		if (Value2 != 0)
		{
			num ^= Value2.GetHashCode();
		}
		if (PropertiesId3 != PropertiesId.PropertiesId_Level)
		{
			num ^= PropertiesId3.GetHashCode();
		}
		if (Value3 != 0)
		{
			num ^= Value3.GetHashCode();
		}
		if (PropertiesId4 != PropertiesId.PropertiesId_Level)
		{
			num ^= PropertiesId4.GetHashCode();
		}
		if (Value4 != 0)
		{
			num ^= Value4.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ID);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		if (PropertiesId1 != PropertiesId.PropertiesId_Level)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)PropertiesId1);
		}
		if (Value1 != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Value1);
		}
		if (PropertiesId2 != PropertiesId.PropertiesId_Level)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)PropertiesId2);
		}
		if (Value2 != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Value2);
		}
		if (PropertiesId3 != PropertiesId.PropertiesId_Level)
		{
			p1.WriteRawTag(56);
			p1.WriteEnum((int)PropertiesId3);
		}
		if (Value3 != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(Value3);
		}
		if (PropertiesId4 != PropertiesId.PropertiesId_Level)
		{
			p1.WriteRawTag(72);
			p1.WriteEnum((int)PropertiesId4);
		}
		if (Value4 != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(Value4);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (PropertiesId1 != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertiesId1);
		}
		if (Value1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value1);
		}
		if (PropertiesId2 != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertiesId2);
		}
		if (Value2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value2);
		}
		if (PropertiesId3 != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertiesId3);
		}
		if (Value3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value3);
		}
		if (PropertiesId4 != PropertiesId.PropertiesId_Level)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PropertiesId4);
		}
		if (Value4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value4);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulInstanceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			if (p1.PropertiesId1 != PropertiesId.PropertiesId_Level)
			{
				PropertiesId1 = p1.PropertiesId1;
			}
			if (p1.Value1 != 0)
			{
				Value1 = p1.Value1;
			}
			if (p1.PropertiesId2 != PropertiesId.PropertiesId_Level)
			{
				PropertiesId2 = p1.PropertiesId2;
			}
			if (p1.Value2 != 0)
			{
				Value2 = p1.Value2;
			}
			if (p1.PropertiesId3 != PropertiesId.PropertiesId_Level)
			{
				PropertiesId3 = p1.PropertiesId3;
			}
			if (p1.Value3 != 0)
			{
				Value3 = p1.Value3;
			}
			if (p1.PropertiesId4 != PropertiesId.PropertiesId_Level)
			{
				PropertiesId4 = p1.PropertiesId4;
			}
			if (p1.Value4 != 0)
			{
				Value4 = p1.Value4;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				ID = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 24u:
				PropertiesId1_ = (PropertiesId)p1.ReadEnum();
				break;
			case 32u:
				Value1 = p1.ReadInt32();
				break;
			case 40u:
				PropertiesId2_ = (PropertiesId)p1.ReadEnum();
				break;
			case 48u:
				Value2 = p1.ReadInt32();
				break;
			case 56u:
				PropertiesId3_ = (PropertiesId)p1.ReadEnum();
				break;
			case 64u:
				Value3 = p1.ReadInt32();
				break;
			case 72u:
				PropertiesId4_ = (PropertiesId)p1.ReadEnum();
				break;
			case 80u:
				Value4 = p1.ReadInt32();
				break;
			}
		}
	}
}
