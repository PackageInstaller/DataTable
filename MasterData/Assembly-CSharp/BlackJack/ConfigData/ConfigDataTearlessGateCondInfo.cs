using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateCondInfo : IMessage<ConfigDataTearlessGateCondInfo>, IMessage, IEquatable<ConfigDataTearlessGateCondInfo>, IDeepCloneable<ConfigDataTearlessGateCondInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateCondInfo> _parser = new MessageParser<ConfigDataTearlessGateCondInfo>(() => new ConfigDataTearlessGateCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CondTypeFieldNumber = 3;

	private TearlessGateCondType CondType_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int TargetTypeFieldNumber = 6;

	private int TargetType_;

	public const int CompareTypeFieldNumber = 7;

	private int CompareType_;

	public const int CompareValueFieldNumber = 8;

	private int CompareValue_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public TearlessGateCondType CondType
	{
		get
		{
			return CondType_;
		}
		set
		{
			CondType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetType
	{
		get
		{
			return TargetType_;
		}
		set
		{
			TargetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompareType
	{
		get
		{
			return CompareType_;
		}
		set
		{
			CompareType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CompareValue
	{
		get
		{
			return CompareValue_;
		}
		set
		{
			CompareValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCondInfo(ConfigDataTearlessGateCondInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CondType_ = _1.CondType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		TargetType_ = _1.TargetType_;
		CompareType_ = _1.CompareType_;
		CompareValue_ = _1.CompareValue_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCondInfo Clone()
	{
		return new ConfigDataTearlessGateCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateCondInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (CondType != _1.CondType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (TargetType != _1.TargetType)
		{
			return false;
		}
		if (CompareType != _1.CompareType)
		{
			return false;
		}
		if (CompareValue != _1.CompareValue)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CondType != TearlessGateCondType.TearlessGateCondType_None)
		{
			num ^= CondType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		if (TargetType != 0)
		{
			num ^= TargetType.GetHashCode();
		}
		if (CompareType != 0)
		{
			num ^= CompareType.GetHashCode();
		}
		if (CompareValue != 0)
		{
			num ^= CompareValue.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CondType != TearlessGateCondType.TearlessGateCondType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CondType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P2);
		}
		if (TargetType != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TargetType);
		}
		if (CompareType != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CompareType);
		}
		if (CompareValue != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CompareValue);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CondType != TearlessGateCondType.TearlessGateCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CondType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		if (TargetType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetType);
		}
		if (CompareType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompareType);
		}
		if (CompareValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompareValue);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CondType != TearlessGateCondType.TearlessGateCondType_None)
			{
				CondType = _1.CondType;
			}
			if (_1.P1 != 0)
			{
				P1 = _1.P1;
			}
			if (_1.P2 != 0)
			{
				P2 = _1.P2;
			}
			if (_1.TargetType != 0)
			{
				TargetType = _1.TargetType;
			}
			if (_1.CompareType != 0)
			{
				CompareType = _1.CompareType;
			}
			if (_1.CompareValue != 0)
			{
				CompareValue = _1.CompareValue;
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CondType_ = (TearlessGateCondType)_1.ReadEnum();
				break;
			case 32u:
				P1 = _1.ReadInt32();
				break;
			case 40u:
				P2 = _1.ReadInt32();
				break;
			case 48u:
				TargetType = _1.ReadInt32();
				break;
			case 56u:
				CompareType = _1.ReadInt32();
				break;
			case 64u:
				CompareValue = _1.ReadInt32();
				break;
			}
		}
	}
}
