using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class MountainEventRandom : IMessage<MountainEventRandom>, IMessage, IEquatable<MountainEventRandom>, IDeepCloneable<MountainEventRandom>
{
	private static readonly MessageParser<MountainEventRandom> _parser = new MessageParser<MountainEventRandom>(() => new MountainEventRandom());

	private UnknownFieldSet _unknownFields;

	public const int EventTypeFieldNumber = 1;

	private MountainEventNodeType EventType_;

	public const int WeightFieldNumber = 2;

	private int Weight_;

	public const int GroupFieldNumber = 3;

	private int Group_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainEventRandom> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(155);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MountainEventNodeType EventType
	{
		get
		{
			return EventType_;
		}
		set
		{
			EventType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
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
	public MountainEventRandom()
	{
	}

	[DebuggerNonUserCode]
	public MountainEventRandom(MountainEventRandom _1)
		: this()
	{
		EventType_ = _1.EventType_;
		Weight_ = _1.Weight_;
		Group_ = _1.Group_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainEventRandom Clone()
	{
		return new MountainEventRandom(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainEventRandom);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainEventRandom _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventType != _1.EventType)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (Group != _1.Group)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventType != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			num ^= EventType.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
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
		if (EventType != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)EventType);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Group);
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
		if (EventType != MountainEventNodeType.MountainEventNodeType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MountainEventRandom _1)
	{
		if (_1 != null)
		{
			if (_1.EventType != MountainEventNodeType.MountainEventNodeType_Unknow)
			{
				EventType = _1.EventType;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
			}
			if (_1.Group != 0)
			{
				Group = _1.Group;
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
				EventType_ = (MountainEventNodeType)_1.ReadEnum();
				break;
			case 16u:
				Weight = _1.ReadInt32();
				break;
			case 24u:
				Group = _1.ReadInt32();
				break;
			}
		}
	}
}
