using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProHomeTravelGmEventResultInfo : IMessage<ProHomeTravelGmEventResultInfo>, IMessage, IEquatable<ProHomeTravelGmEventResultInfo>, IDeepCloneable<ProHomeTravelGmEventResultInfo>
{
	private static readonly MessageParser<ProHomeTravelGmEventResultInfo> _parser = new MessageParser<ProHomeTravelGmEventResultInfo>(() => new ProHomeTravelGmEventResultInfo());

	private UnknownFieldSet _unknownFields;

	public const int EventIdFieldNumber = 1;

	private int EventId_;

	public const int CountFieldNumber = 2;

	private int Count_;

	public const int RatioFieldNumber = 3;

	private double Ratio_;

	[DebuggerNonUserCode]
	public static MessageParser<ProHomeTravelGmEventResultInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Count
	{
		get
		{
			return Count_;
		}
		set
		{
			Count_ = value;
		}
	}

	[DebuggerNonUserCode]
	public double Ratio
	{
		get
		{
			return Ratio_;
		}
		set
		{
			Ratio_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProHomeTravelGmEventResultInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProHomeTravelGmEventResultInfo(ProHomeTravelGmEventResultInfo _1)
		: this()
	{
		EventId_ = _1.EventId_;
		Count_ = _1.Count_;
		Ratio_ = _1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelGmEventResultInfo Clone()
	{
		return new ProHomeTravelGmEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProHomeTravelGmEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelGmEventResultInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (Count != _1.Count)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Ratio, _1.Ratio))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (Ratio != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(Ratio);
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
		if (EventId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EventId);
		}
		if (Count != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Count);
		}
		if (Ratio != 0.0)
		{
			_1.WriteRawTag(25);
			_1.WriteDouble(Ratio);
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
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (Ratio != 0.0)
		{
			num += 9;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProHomeTravelGmEventResultInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.Count != 0)
			{
				Count = _1.Count;
			}
			if (_1.Ratio != 0.0)
			{
				Ratio = _1.Ratio;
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
				EventId = _1.ReadInt32();
				break;
			case 16u:
				Count = _1.ReadInt32();
				break;
			case 25u:
				Ratio = _1.ReadDouble();
				break;
			}
		}
	}
}
