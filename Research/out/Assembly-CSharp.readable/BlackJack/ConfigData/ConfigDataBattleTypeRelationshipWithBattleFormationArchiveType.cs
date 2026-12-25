using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType : IMessage<ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType>, IMessage, IEquatable<ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType>, IDeepCloneable<ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType>
{
	private static readonly MessageParser<ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType> _parser = new MessageParser<ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType>(() => new ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BattleTypeFieldNumber = 3;

	private BattleType BattleType_;

	public const int BattleFormationArchiveTypeFieldNumber = 4;

	private BattleFormationArchiveType BattleFormationArchiveType_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleTypeRelationshipWithBattleFormationArchiveTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleType BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleFormationArchiveType BattleFormationArchiveType
	{
		get
		{
			return BattleFormationArchiveType_;
		}
		set
		{
			BattleFormationArchiveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType(ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType p1)
		: this()
	{
		ID_ = p1.ID_;
		BattleType_ = p1.BattleType_;
		BattleFormationArchiveType_ = p1.BattleFormationArchiveType_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType Clone()
	{
		return new ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType p1)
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
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (BattleFormationArchiveType != p1.BattleFormationArchiveType)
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
		if (BattleType != BattleType.BattleType_None)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleFormationArchiveType != BattleFormationArchiveType.BattleFormationArchiveType_None)
		{
			num ^= BattleFormationArchiveType.GetHashCode();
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
		if (BattleType != BattleType.BattleType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)BattleType);
		}
		if (BattleFormationArchiveType != BattleFormationArchiveType.BattleFormationArchiveType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)BattleFormationArchiveType);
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
		if (BattleType != BattleType.BattleType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BattleType);
		}
		if (BattleFormationArchiveType != BattleFormationArchiveType.BattleFormationArchiveType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BattleFormationArchiveType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleTypeRelationshipWithBattleFormationArchiveType p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.BattleType != BattleType.BattleType_None)
			{
				BattleType = p1.BattleType;
			}
			if (p1.BattleFormationArchiveType != BattleFormationArchiveType.BattleFormationArchiveType_None)
			{
				BattleFormationArchiveType = p1.BattleFormationArchiveType;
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
			case 24u:
				BattleType_ = (BattleType)p1.ReadEnum();
				break;
			case 32u:
				BattleFormationArchiveType_ = (BattleFormationArchiveType)p1.ReadEnum();
				break;
			}
		}
	}
}
