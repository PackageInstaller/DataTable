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
	public EventPoolProbabilityInfo(EventPoolProbabilityInfo _1)
		: this()
	{
		PoolType_ = _1.PoolType_;
		Probability_ = _1.Probability_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EventPoolProbabilityInfo Clone()
	{
		return new EventPoolProbabilityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EventPoolProbabilityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(EventPoolProbabilityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PoolType != _1.PoolType)
		{
			return false;
		}
		if (Probability != _1.Probability)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (PoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
		{
			_1.WriteRawTag(8);
			_1.WriteEnum((int)PoolType);
		}
		if (Probability != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Probability);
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
	public void MergeFrom(EventPoolProbabilityInfo _1)
	{
		if (_1 != null)
		{
			if (_1.PoolType != HomeTravelEventPoolType.HomeTravelEventPoolType_None)
			{
				PoolType = _1.PoolType;
			}
			if (_1.Probability != 0)
			{
				Probability = _1.Probability;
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
				PoolType_ = (HomeTravelEventPoolType)_1.ReadEnum();
				break;
			case 16u:
				Probability = _1.ReadInt32();
				break;
			}
		}
	}
}
