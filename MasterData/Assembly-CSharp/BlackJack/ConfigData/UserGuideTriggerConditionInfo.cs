using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class UserGuideTriggerConditionInfo : IMessage<UserGuideTriggerConditionInfo>, IMessage, IEquatable<UserGuideTriggerConditionInfo>, IDeepCloneable<UserGuideTriggerConditionInfo>
{
	private static readonly MessageParser<UserGuideTriggerConditionInfo> _parser = new MessageParser<UserGuideTriggerConditionInfo>(() => new UserGuideTriggerConditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private UserGuideTriggerConditionType Type_;

	public const int Param1FieldNumber = 2;

	private string Param1_ = "";

	public const int Param2FieldNumber = 3;

	private string Param2_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<UserGuideTriggerConditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(227);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public UserGuideTriggerConditionType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public UserGuideTriggerConditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public UserGuideTriggerConditionInfo(UserGuideTriggerConditionInfo _1)
		: this()
	{
		Type_ = _1.Type_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserGuideTriggerConditionInfo Clone()
	{
		return new UserGuideTriggerConditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UserGuideTriggerConditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserGuideTriggerConditionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Type != _1.Type)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (Param2 != _1.Param2)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Type != UserGuideTriggerConditionType.UserGuideTriggerConditionType_Unknow)
		{
			num ^= Type.GetHashCode();
		}
		if (Param1.Length != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2.Length != 0)
		{
			num ^= Param2.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Type != UserGuideTriggerConditionType.UserGuideTriggerConditionType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)Type);
		}
		if (Param1.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(Param1);
		}
		if (Param2.Length != 0)
		{
			_1.WriteRawTag(26);
			_1.WriteString(Param2);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Type != UserGuideTriggerConditionType.UserGuideTriggerConditionType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Param1.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Param1);
		}
		if (Param2.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Param2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserGuideTriggerConditionInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Type != UserGuideTriggerConditionType.UserGuideTriggerConditionType_Unknow)
			{
				Type = _1.Type;
			}
			if (_1.Param1.Length != 0)
			{
				Param1 = _1.Param1;
			}
			if (_1.Param2.Length != 0)
			{
				Param2 = _1.Param2;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Type_ = (UserGuideTriggerConditionType)_1.ReadEnum();
				break;
			case 18u:
				Param1 = string.Intern(_1.ReadString());
				break;
			case 26u:
				Param2 = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
