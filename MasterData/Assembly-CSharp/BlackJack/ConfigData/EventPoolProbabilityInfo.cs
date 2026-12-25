using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class EventPoolProbabilityInfo : IMessage<EventPoolProbabilityInfo>, IMessage, IEquatable<EventPoolProbabilityInfo>, IDeepCloneable<EventPoolProbabilityInfo>
{
	private static readonly MessageParser<EventPoolProbabilityInfo> _parser = new MessageParser<EventPoolProbabilityInfo>(() => new EventPoolProbabilityInfo());

	private UnknownFieldSet _unknownFields;

	public const int PoolTypeFieldNumber = 1;

	private HomeTravelEventPoolType PoolType_;

	public const int ProbabilityFieldNumber = 2;

	private int Probability_;

	[DebuggerNonUserCode]
	public static MessageParser<EventPoolProbabilityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(88);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public HomeTravelEventPoolType PoolType
	{
		get
		{
			return PoolType_;
		}
		set
		{
			PoolType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Probability
	{
		get
		{
			return Probability_;
		}
		set
		{
			Probability_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EventPoolProbabilityInfo()
	{
	}

	[DebuggerNonUserCode]
	public EventPoolProbabilityInfo(EventPoolProbabilityInfo p1)
		: this()
	{
		PoolType_ = p1.PoolType_;
		Probability_ = p1.Probability_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EventPoolProbabilityInfo Clone()
	{
		return new EventPoolProbabilityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EventPoolProbabilityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventPoolProbabilityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PoolType != p1.PoolType)
		{
			return false;
		}
		if (Probability != p1.Probability)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			num ^= PoolType.GetHashCode();
		}
		if (Probability != 0)
		{
			num ^= Probability.GetHashCode();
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
		if (PoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			p1.WriteRawTag(8);
			p1.WriteEnum((int)PoolType);
		}
		if (Probability != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Probability);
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
		if (PoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PoolType);
		}
		if (Probability != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Probability);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EventPoolProbabilityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.PoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
			{
				PoolType = p1.PoolType;
			}
			if (p1.Probability != 0)
			{
				Probability = p1.Probability;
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
				PoolType_ = (HomeTravelEventPoolType)p1.ReadEnum();
				break;
			case 16u:
				Probability = p1.ReadInt32();
				break;
			}
		}
	}
}
