using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorBufActiveCondInfo : IMessage<ConfigDataActorBufActiveCondInfo>, IMessage, IEquatable<ConfigDataActorBufActiveCondInfo>, IDeepCloneable<ConfigDataActorBufActiveCondInfo>
{
	private static readonly MessageParser<ConfigDataActorBufActiveCondInfo> _parser = new MessageParser<ConfigDataActorBufActiveCondInfo>(() => new ConfigDataActorBufActiveCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActiveCondTypeFieldNumber = 3;

	private ActorBufActiveCondType ActiveCondType_;

	public const int CondParam1FieldNumber = 4;

	private int CondParam1_;

	public const int CondParam2FieldNumber = 5;

	private int CondParam2_;

	public const int CondParam3FieldNumber = 6;

	private int CondParam3_;

	public const int CondParam4FieldNumber = 7;

	private int CondParam4_;

	public const int CondParam5FieldNumber = 8;

	private int CondParam5_;

	public const int ConditionInverseFieldNumber = 9;

	private bool ConditionInverse_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorBufActiveCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorBufActiveCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ActorBufActiveCondType ActiveCondType
	{
		get
		{
			return ActiveCondType_;
		}
		set
		{
			ActiveCondType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam1
	{
		get
		{
			return CondParam1_;
		}
		set
		{
			CondParam1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam2
	{
		get
		{
			return CondParam2_;
		}
		set
		{
			CondParam2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam3
	{
		get
		{
			return CondParam3_;
		}
		set
		{
			CondParam3_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam4
	{
		get
		{
			return CondParam4_;
		}
		set
		{
			CondParam4_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CondParam5
	{
		get
		{
			return CondParam5_;
		}
		set
		{
			CondParam5_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ConditionInverse
	{
		get
		{
			return ConditionInverse_;
		}
		set
		{
			ConditionInverse_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufActiveCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufActiveCondInfo(ConfigDataActorBufActiveCondInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActiveCondType_ = _1.ActiveCondType_;
		CondParam1_ = _1.CondParam1_;
		CondParam2_ = _1.CondParam2_;
		CondParam3_ = _1.CondParam3_;
		CondParam4_ = _1.CondParam4_;
		CondParam5_ = _1.CondParam5_;
		ConditionInverse_ = _1.ConditionInverse_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorBufActiveCondInfo Clone()
	{
		return new ConfigDataActorBufActiveCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataActorBufActiveCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorBufActiveCondInfo _1)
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
		if (ActiveCondType != _1.ActiveCondType)
		{
			return false;
		}
		if (CondParam1 != _1.CondParam1)
		{
			return false;
		}
		if (CondParam2 != _1.CondParam2)
		{
			return false;
		}
		if (CondParam3 != _1.CondParam3)
		{
			return false;
		}
		if (CondParam4 != _1.CondParam4)
		{
			return false;
		}
		if (CondParam5 != _1.CondParam5)
		{
			return false;
		}
		if (ConditionInverse != _1.ConditionInverse)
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
		if (ActiveCondType != ActorBufActiveCondType.ActorBufActiveCondType_TriggerStageTypeStage)
		{
			num ^= ActiveCondType.GetHashCode();
		}
		if (CondParam1 != 0)
		{
			num ^= CondParam1.GetHashCode();
		}
		if (CondParam2 != 0)
		{
			num ^= CondParam2.GetHashCode();
		}
		if (CondParam3 != 0)
		{
			num ^= CondParam3.GetHashCode();
		}
		if (CondParam4 != 0)
		{
			num ^= CondParam4.GetHashCode();
		}
		if (CondParam5 != 0)
		{
			num ^= CondParam5.GetHashCode();
		}
		if (ConditionInverse)
		{
			num ^= ConditionInverse.GetHashCode();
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
		if (ActiveCondType != ActorBufActiveCondType.ActorBufActiveCondType_TriggerStageTypeStage)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)ActiveCondType);
		}
		if (CondParam1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(CondParam1);
		}
		if (CondParam2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CondParam2);
		}
		if (CondParam3 != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(CondParam3);
		}
		if (CondParam4 != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(CondParam4);
		}
		if (CondParam5 != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CondParam5);
		}
		if (ConditionInverse)
		{
			_1.WriteRawTag(72);
			_1.WriteBool(ConditionInverse);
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
		if (ActiveCondType != ActorBufActiveCondType.ActorBufActiveCondType_TriggerStageTypeStage)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ActiveCondType);
		}
		if (CondParam1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam1);
		}
		if (CondParam2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam2);
		}
		if (CondParam3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam3);
		}
		if (CondParam4 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam4);
		}
		if (CondParam5 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CondParam5);
		}
		if (ConditionInverse)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorBufActiveCondInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.ActiveCondType != ActorBufActiveCondType.ActorBufActiveCondType_TriggerStageTypeStage)
			{
				ActiveCondType = _1.ActiveCondType;
			}
			if (_1.CondParam1 != 0)
			{
				CondParam1 = _1.CondParam1;
			}
			if (_1.CondParam2 != 0)
			{
				CondParam2 = _1.CondParam2;
			}
			if (_1.CondParam3 != 0)
			{
				CondParam3 = _1.CondParam3;
			}
			if (_1.CondParam4 != 0)
			{
				CondParam4 = _1.CondParam4;
			}
			if (_1.CondParam5 != 0)
			{
				CondParam5 = _1.CondParam5;
			}
			if (_1.ConditionInverse)
			{
				ConditionInverse = _1.ConditionInverse;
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
				ActiveCondType_ = (ActorBufActiveCondType)_1.ReadEnum();
				break;
			case 32u:
				CondParam1 = _1.ReadInt32();
				break;
			case 40u:
				CondParam2 = _1.ReadInt32();
				break;
			case 48u:
				CondParam3 = _1.ReadInt32();
				break;
			case 56u:
				CondParam4 = _1.ReadInt32();
				break;
			case 64u:
				CondParam5 = _1.ReadInt32();
				break;
			case 72u:
				ConditionInverse = _1.ReadBool();
				break;
			}
		}
	}
}
