using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleFormationCondition : IMessage<ConfigDataBattleFormationCondition>, IMessage, IEquatable<ConfigDataBattleFormationCondition>, IDeepCloneable<ConfigDataBattleFormationCondition>
{
	private static readonly MessageParser<ConfigDataBattleFormationCondition> _parser = new MessageParser<ConfigDataBattleFormationCondition>(() => new ConfigDataBattleFormationCondition());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CondTypeFieldNumber = 3;

	private BattleFormationConditionType CondType_;

	public const int Param1FieldNumber = 4;

	private int Param1_;

	public const int Param2FieldNumber = 5;

	private int Param2_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleFormationCondition> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleFormationConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public BattleFormationConditionType CondType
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
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleFormationCondition()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleFormationCondition(ConfigDataBattleFormationCondition _1)
		: this()
	{
		ID_ = _1.ID_;
		CondType_ = _1.CondType_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleFormationCondition Clone()
	{
		return new ConfigDataBattleFormationCondition(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleFormationCondition);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleFormationCondition _1)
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
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CondType != BattleFormationConditionType.BattleFormationConditionType_Gender)
		{
			num ^= CondType.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CondType != BattleFormationConditionType.BattleFormationConditionType_Gender)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CondType);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Param2);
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
		if (CondType != BattleFormationConditionType.BattleFormationConditionType_Gender)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CondType);
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleFormationCondition _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CondType != BattleFormationConditionType.BattleFormationConditionType_Gender)
			{
				CondType = _1.CondType;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
			}
			if (_1.Param2 != 0)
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CondType_ = (BattleFormationConditionType)_1.ReadEnum();
				break;
			case 32u:
				Param1 = _1.ReadInt32();
				break;
			case 40u:
				Param2 = _1.ReadInt32();
				break;
			}
		}
	}
}
