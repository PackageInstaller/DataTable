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
	public ProHomeTravelGmEventResultInfo(ProHomeTravelGmEventResultInfo p1)
		: this()
	{
		EventId_ = p1.EventId_;
		Count_ = p1.Count_;
		Ratio_ = p1.Ratio_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProHomeTravelGmEventResultInfo Clone()
	{
		return new ProHomeTravelGmEventResultInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProHomeTravelGmEventResultInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProHomeTravelGmEventResultInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (Count != p1.Count)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(Ratio, p1.Ratio))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EventId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EventId);
		}
		if (Count != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Count);
		}
		if (Ratio != 0.0)
		{
			p1.WriteRawTag(25);
			p1.WriteDouble(Ratio);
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
	public void MergeFrom(ProHomeTravelGmEventResultInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.Count != 0)
			{
				Count = p1.Count;
			}
			if (p1.Ratio != 0.0)
			{
				Ratio = p1.Ratio;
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
				EventId = p1.ReadInt32();
				break;
			case 16u:
				Count = p1.ReadInt32();
				break;
			case 25u:
				Ratio = p1.ReadDouble();
				break;
			}
		}
	}
}
