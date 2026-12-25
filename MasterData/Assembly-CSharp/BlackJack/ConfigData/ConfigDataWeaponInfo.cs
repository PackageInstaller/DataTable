using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWeaponInfo : IMessage<ConfigDataWeaponInfo>, IMessage, IEquatable<ConfigDataWeaponInfo>, IDeepCloneable<ConfigDataWeaponInfo>
{
	private static readonly MessageParser<ConfigDataWeaponInfo> _parser = new MessageParser<ConfigDataWeaponInfo>(() => new ConfigDataWeaponInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ResPath1FieldNumber = 3;

	private string ResPath1_ = "";

	public const int SocketType1FieldNumber = 4;

	private CharacterSocketType SocketType1_;

	public const int ResPath2FieldNumber = 5;

	private string ResPath2_ = "";

	public const int SocketType2FieldNumber = 6;

	private CharacterSocketType SocketType2_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWeaponInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWeaponInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ResPath1
	{
		get
		{
			return ResPath1_;
		}
		set
		{
			ResPath1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CharacterSocketType SocketType1
	{
		get
		{
			return SocketType1_;
		}
		set
		{
			SocketType1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string ResPath2
	{
		get
		{
			return ResPath2_;
		}
		set
		{
			ResPath2_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public CharacterSocketType SocketType2
	{
		get
		{
			return SocketType2_;
		}
		set
		{
			SocketType2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponInfo(ConfigDataWeaponInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ResPath1_ = p1.ResPath1_;
		SocketType1_ = p1.SocketType1_;
		ResPath2_ = p1.ResPath2_;
		SocketType2_ = p1.SocketType2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWeaponInfo Clone()
	{
		return new ConfigDataWeaponInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWeaponInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWeaponInfo p1)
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
		if (ResPath1 != p1.ResPath1)
		{
			return false;
		}
		if (SocketType1 != p1.SocketType1)
		{
			return false;
		}
		if (ResPath2 != p1.ResPath2)
		{
			return false;
		}
		if (SocketType2 != p1.SocketType2)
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
		if (ResPath1.Length != 0)
		{
			num ^= ResPath1.GetHashCode();
		}
		if (SocketType1 != CharacterSocketType.CharacterSocketType_None)
		{
			num ^= SocketType1.GetHashCode();
		}
		if (ResPath2.Length != 0)
		{
			num ^= ResPath2.GetHashCode();
		}
		if (SocketType2 != CharacterSocketType.CharacterSocketType_None)
		{
			num ^= SocketType2.GetHashCode();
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
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ResPath1.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(ResPath1);
		}
		if (SocketType1 != CharacterSocketType.CharacterSocketType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)SocketType1);
		}
		if (ResPath2.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(ResPath2);
		}
		if (SocketType2 != CharacterSocketType.CharacterSocketType_None)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)SocketType2);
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
		if (ResPath1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath1);
		}
		if (SocketType1 != CharacterSocketType.CharacterSocketType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SocketType1);
		}
		if (ResPath2.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResPath2);
		}
		if (SocketType2 != CharacterSocketType.CharacterSocketType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SocketType2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWeaponInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.ResPath1.Length != 0)
			{
				ResPath1 = p1.ResPath1;
			}
			if (p1.SocketType1 != CharacterSocketType.CharacterSocketType_None)
			{
				SocketType1 = p1.SocketType1;
			}
			if (p1.ResPath2.Length != 0)
			{
				ResPath2 = p1.ResPath2;
			}
			if (p1.SocketType2 != CharacterSocketType.CharacterSocketType_None)
			{
				SocketType2 = p1.SocketType2;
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 26u:
				ResPath1 = string.Intern(p1.ReadString());
				break;
			case 32u:
				SocketType1_ = (CharacterSocketType)p1.ReadEnum();
				break;
			case 42u:
				ResPath2 = string.Intern(p1.ReadString());
				break;
			case 48u:
				SocketType2_ = (CharacterSocketType)p1.ReadEnum();
				break;
			}
		}
	}
}
