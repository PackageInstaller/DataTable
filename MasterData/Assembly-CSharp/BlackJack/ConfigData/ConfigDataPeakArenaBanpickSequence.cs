using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataPeakArenaBanpickSequence : IMessage<ConfigDataPeakArenaBanpickSequence>, IMessage, IEquatable<ConfigDataPeakArenaBanpickSequence>, IDeepCloneable<ConfigDataPeakArenaBanpickSequence>
{
	public static Dictionary<int, List<ConfigDataPeakArenaBanpickSequence>> s_sequenceByGroup = new Dictionary<int, List<ConfigDataPeakArenaBanpickSequence>>();

	public static Dictionary<BattleType, int> s_battleType2Group = new Dictionary<BattleType, int>();

	private static readonly MessageParser<ConfigDataPeakArenaBanpickSequence> _parser = new MessageParser<ConfigDataPeakArenaBanpickSequence>(() => new ConfigDataPeakArenaBanpickSequence());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	public const int SequenceFieldNumber = 4;

	private int Sequence_;

	public const int BanpickOperatorFieldNumber = 5;

	private BanpickOperatorType BanpickOperator_;

	public const int BanpickTypeFieldNumber = 6;

	private BanpickType BanpickType_;

	public const int BanpickCountFieldNumber = 7;

	private int BanpickCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataPeakArenaBanpickSequence> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataPeakArenaBanpickSequenceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Sequence
	{
		get
		{
			return Sequence_;
		}
		set
		{
			Sequence_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BanpickOperatorType BanpickOperator
	{
		get
		{
			return BanpickOperator_;
		}
		set
		{
			BanpickOperator_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BanpickType BanpickType
	{
		get
		{
			return BanpickType_;
		}
		set
		{
			BanpickType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BanpickCount
	{
		get
		{
			return BanpickCount_;
		}
		set
		{
			BanpickCount_ = value;
		}
	}

	public static IEnumerable<ConfigDataPeakArenaBanpickSequence> GetSequences(int _1)
	{
		if (!s_sequenceByGroup.TryGetValue(_1, out var value))
		{
			yield break;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value)
		{
			yield return item;
		}
	}

	public static IEnumerable<ConfigDataPeakArenaBanpickSequence> GetSequences(BattleType _1, int _1 = 0)
	{
		if (!s_battleType2Group.TryGetValue(_1, out var value))
		{
			value = _1;
		}
		if (!s_sequenceByGroup.TryGetValue(value, out var value2))
		{
			yield break;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value2)
		{
			yield return item;
		}
	}

	public static ConfigDataPeakArenaBanpickSequence GetSequence(BattleType _1, int _1)
	{
		if (!s_battleType2Group.TryGetValue(_1, out var value))
		{
			return null;
		}
		if (!s_sequenceByGroup.TryGetValue(value, out var value2))
		{
			return null;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value2)
		{
			if (item.Sequence == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static ConfigDataPeakArenaBanpickSequence GetSequenceByGroupId(int _1, int _1)
	{
		if (!s_sequenceByGroup.TryGetValue(_1, out var value))
		{
			return null;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value)
		{
			if (item.Sequence == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static void BindBattleTypeAndGroup(BattleType _1, int _1)
	{
		if (s_sequenceByGroup.ContainsKey(_1))
		{
			s_battleType2Group.set_Item(_1, _1);
		}
	}

	public static void Regist2Group(ConfigDataPeakArenaBanpickSequence _1)
	{
		if (_1 != null)
		{
			if (!s_sequenceByGroup.TryGetValue(_1.Group, out var value))
			{
				value = new List<ConfigDataPeakArenaBanpickSequence>();
				s_sequenceByGroup.set_Item(_1.Group, value);
			}
			value.Add(_1);
			value.Sort((ConfigDataPeakArenaBanpickSequence configDataPeakArenaBanpickSequence, ConfigDataPeakArenaBanpickSequence configDataPeakArenaBanpickSequence2) => configDataPeakArenaBanpickSequence.Sequence - configDataPeakArenaBanpickSequence2.Sequence);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBanpickSequence()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBanpickSequence(ConfigDataPeakArenaBanpickSequence _1)
		: this()
	{
		ID_ = _1.ID_;
		Group_ = _1.Group_;
		Sequence_ = _1.Sequence_;
		BanpickOperator_ = _1.BanpickOperator_;
		BanpickType_ = _1.BanpickType_;
		BanpickCount_ = _1.BanpickCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBanpickSequence Clone()
	{
		return new ConfigDataPeakArenaBanpickSequence(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataPeakArenaBanpickSequence);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaBanpickSequence _1)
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
		if (Group != _1.Group)
		{
			return false;
		}
		if (Sequence != _1.Sequence)
		{
			return false;
		}
		if (BanpickOperator != _1.BanpickOperator)
		{
			return false;
		}
		if (BanpickType != _1.BanpickType)
		{
			return false;
		}
		if (BanpickCount != _1.BanpickCount)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (Sequence != 0)
		{
			num ^= Sequence.GetHashCode();
		}
		if (BanpickOperator != BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			num ^= BanpickOperator.GetHashCode();
		}
		if (BanpickType != BanpickType.BanpickType_Ban)
		{
			num ^= BanpickType.GetHashCode();
		}
		if (BanpickCount != 0)
		{
			num ^= BanpickCount.GetHashCode();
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
		if (Group != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Group);
		}
		if (Sequence != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Sequence);
		}
		if (BanpickOperator != BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			_1.WriteRawTag(40);
			_1.WriteEnum((int)BanpickOperator);
		}
		if (BanpickType != BanpickType.BanpickType_Ban)
		{
			_1.WriteRawTag(48);
			_1.WriteEnum((int)BanpickType);
		}
		if (BanpickCount != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(BanpickCount);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (Sequence != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sequence);
		}
		if (BanpickOperator != BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BanpickOperator);
		}
		if (BanpickType != BanpickType.BanpickType_Ban)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BanpickType);
		}
		if (BanpickCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BanpickCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataPeakArenaBanpickSequence _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Group != 0)
			{
				Group = _1.Group;
			}
			if (_1.Sequence != 0)
			{
				Sequence = _1.Sequence;
			}
			if (_1.BanpickOperator != BanpickOperatorType.BanpickOperatorType_FirstHand)
			{
				BanpickOperator = _1.BanpickOperator;
			}
			if (_1.BanpickType != BanpickType.BanpickType_Ban)
			{
				BanpickType = _1.BanpickType;
			}
			if (_1.BanpickCount != 0)
			{
				BanpickCount = _1.BanpickCount;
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
				Group = _1.ReadInt32();
				break;
			case 32u:
				Sequence = _1.ReadInt32();
				break;
			case 40u:
				BanpickOperator_ = (BanpickOperatorType)_1.ReadEnum();
				break;
			case 48u:
				BanpickType_ = (BanpickType)_1.ReadEnum();
				break;
			case 56u:
				BanpickCount = _1.ReadInt32();
				break;
			}
		}
	}
}
