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
	public EventRandomInfo(EventRandomInfo _1)
		: this()
	{
		RandType_ = _1.RandType_;
		Id_ = _1.Id_;
		Weight_ = _1.Weight_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EventRandomInfo Clone()
	{
		return new EventRandomInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EventRandomInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventRandomInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RandType != _1.RandType)
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Invalid)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)RandType);
		}
		if (Id != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Id);
		}
		if (Weight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Weight);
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
	public void MergeFrom(EventRandomInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RandType != TearlessGateEventRandomType.TearlessGateEventRandomType_Invalid)
			{
				RandType = _1.RandType;
			}
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			if (_1.Weight != 0)
			{
				Weight = _1.Weight;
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
				RandType_ = (TearlessGateEventRandomType)_1.ReadEnum();
				break;
			case 16u:
				Id = _1.ReadInt32();
				break;
			case 24u:
				Weight = _1.ReadInt32();
				break;
			}
		}
	}
}
