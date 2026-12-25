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

	public static IEnumerable<ConfigDataPeakArenaBanpickSequence> GetSequences(int p1)
	{
		if (!s_sequenceByGroup.TryGetValue(p1, out var value))
		{
			yield break;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value)
		{
			yield return item;
		}
	}

	public static IEnumerable<ConfigDataPeakArenaBanpickSequence> GetSequences(BattleType p1, int p2 = 0)
	{
		if (!s_battleType2Group.TryGetValue(p1, out var value))
		{
			value = p2;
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

	public static ConfigDataPeakArenaBanpickSequence GetSequence(BattleType p1, int p2)
	{
		if (!s_battleType2Group.TryGetValue(p1, out var value))
		{
			return null;
		}
		if (!s_sequenceByGroup.TryGetValue(value, out var value2))
		{
			return null;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value2)
		{
			if (item.Sequence == p2)
			{
				return item;
			}
		}
		return null;
	}

	public static ConfigDataPeakArenaBanpickSequence GetSequenceByGroupId(int p1, int p2)
	{
		if (!s_sequenceByGroup.TryGetValue(p1, out var value))
		{
			return null;
		}
		foreach (ConfigDataPeakArenaBanpickSequence item in value)
		{
			if (item.Sequence == p2)
			{
				return item;
			}
		}
		return null;
	}

	public static void BindBattleTypeAndGroup(BattleType p1, int p2)
	{
		if (s_sequenceByGroup.ContainsKey(p2))
		{
			s_battleType2Group.set_Item(p1, p2);
		}
	}

	public static void Regist2Group(ConfigDataPeakArenaBanpickSequence p1)
	{
		if (p1 != null)
		{
			if (!s_sequenceByGroup.TryGetValue(p1.Group, out var value))
			{
				value = new List<ConfigDataPeakArenaBanpickSequence>();
				s_sequenceByGroup.set_Item(p1.Group, value);
			}
			value.Add(p1);
			value.Sort((ConfigDataPeakArenaBanpickSequence configDataPeakArenaBanpickSequence, ConfigDataPeakArenaBanpickSequence configDataPeakArenaBanpickSequence2) => configDataPeakArenaBanpickSequence.Sequence - configDataPeakArenaBanpickSequence2.Sequence);
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBanpickSequence()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBanpickSequence(ConfigDataPeakArenaBanpickSequence p1)
		: this()
	{
		ID_ = p1.ID_;
		Group_ = p1.Group_;
		Sequence_ = p1.Sequence_;
		BanpickOperator_ = p1.BanpickOperator_;
		BanpickType_ = p1.BanpickType_;
		BanpickCount_ = p1.BanpickCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataPeakArenaBanpickSequence Clone()
	{
		return new ConfigDataPeakArenaBanpickSequence(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataPeakArenaBanpickSequence);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataPeakArenaBanpickSequence p1)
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
		if (Group != p1.Group)
		{
			return false;
		}
		if (Sequence != p1.Sequence)
		{
			return false;
		}
		if (BanpickOperator != p1.BanpickOperator)
		{
			return false;
		}
		if (BanpickType != p1.BanpickType)
		{
			return false;
		}
		if (BanpickCount != p1.BanpickCount)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Group);
		}
		if (Sequence != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sequence);
		}
		if (BanpickOperator != BanpickOperatorType.BanpickOperatorType_FirstHand)
		{
			p1.WriteRawTag(40);
			p1.WriteEnum((int)BanpickOperator);
		}
		if (BanpickType != BanpickType.BanpickType_Ban)
		{
			p1.WriteRawTag(48);
			p1.WriteEnum((int)BanpickType);
		}
		if (BanpickCount != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(BanpickCount);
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
	public void MergeFrom(ConfigDataPeakArenaBanpickSequence p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Group != 0)
			{
				Group = p1.Group;
			}
			if (p1.Sequence != 0)
			{
				Sequence = p1.Sequence;
			}
			if (p1.BanpickOperator != BanpickOperatorType.BanpickOperatorType_FirstHand)
			{
				BanpickOperator = p1.BanpickOperator;
			}
			if (p1.BanpickType != BanpickType.BanpickType_Ban)
			{
				BanpickType = p1.BanpickType;
			}
			if (p1.BanpickCount != 0)
			{
				BanpickCount = p1.BanpickCount;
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
				Group = p1.ReadInt32();
				break;
			case 32u:
				Sequence = p1.ReadInt32();
				break;
			case 40u:
				BanpickOperator_ = (BanpickOperatorType)p1.ReadEnum();
				break;
			case 48u:
				BanpickType_ = (BanpickType)p1.ReadEnum();
				break;
			case 56u:
				BanpickCount = p1.ReadInt32();
				break;
			}
		}
	}
}
