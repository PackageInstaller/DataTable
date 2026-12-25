using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class EventRandomInfo : IMessage<EventRandomInfo>, IMessage, IEquatable<EventRandomInfo>, IDeepCloneable<EventRandomInfo>
{
	private static readonly MessageParser<EventRandomInfo> _parser = new MessageParser<EventRandomInfo>(() => new EventRandomInfo());

	private UnknownFieldSet _unknownFields;

	public const int RandTypeFieldNumber = 1;

	private TearlessGateEventRandomType RandType_;

	public const int IdFieldNumber = 2;

	private int Id_;

	public const int WeightFieldNumber = 3;

	private int Weight_;

	[DebuggerNonUserCode]
	public static MessageParser<EventRandomInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(89);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public TearlessGateEventRandomType RandType
	{
		get
		{
			return RandType_;
		}
		set
		{
			RandType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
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
	public EventRandomInfo()
	{
	}

	[DebuggerNonUserCode]
	public EventRandomInfo(EventRandomInfo p1)
		: this()
	{
		RandType_ = p1.RandType_;
		Id_ = p1.Id_;
		Weight_ = p1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EventRandomInfo Clone()
	{
		return new EventRandomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EventRandomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventRandomInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RandType != p1.RandType)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Invalid)
		{
			num ^= RandType.GetHashCode();
		}
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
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
		if (RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Invalid)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)RandType);
		}
		if (Id != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Id);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Weight);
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
		if (RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RandType);
		}
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EventRandomInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Invalid)
			{
				RandType = p1.RandType;
			}
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			if (p1.Weight != 0)
			{
				Weight = p1.Weight;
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
				RandType_ = (TearlessGateEventRandomType)p1.ReadEnum();
				break;
			case 16u:
				Id = p1.ReadInt32();
				break;
			case 24u:
				Weight = p1.ReadInt32();
				break;
			}
		}
	}
}
