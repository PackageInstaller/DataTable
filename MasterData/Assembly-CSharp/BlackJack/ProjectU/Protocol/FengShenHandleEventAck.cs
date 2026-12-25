using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenHandleEventAck : IMessage<FengShenHandleEventAck>, IMessage, IEquatable<FengShenHandleEventAck>, IDeepCloneable<FengShenHandleEventAck>
{
	private static readonly MessageParser<FengShenHandleEventAck> _parser = new MessageParser<FengShenHandleEventAck>(() => new FengShenHandleEventAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EventIdFieldNumber = 2;

	private int EventId_;

	public const int LocationFieldNumber = 3;

	private int Location_;

	public const int SelectedIndexFieldNumber = 4;

	private int SelectedIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenHandleEventAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public int Location
	{
		get
		{
			return Location_;
		}
		set
		{
			Location_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectedIndex
	{
		get
		{
			return SelectedIndex_;
		}
		set
		{
			SelectedIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenHandleEventAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenHandleEventAck(FengShenHandleEventAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EventId_ = p1.EventId_;
		Location_ = p1.Location_;
		SelectedIndex_ = p1.SelectedIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenHandleEventAck Clone()
	{
		return new FengShenHandleEventAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenHandleEventAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenHandleEventAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (Location != p1.Location)
		{
			return false;
		}
		if (SelectedIndex != p1.SelectedIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (Location != 0)
		{
			num ^= Location.GetHashCode();
		}
		if (SelectedIndex != 0)
		{
			num ^= SelectedIndex.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EventId);
		}
		if (Location != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Location);
		}
		if (SelectedIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SelectedIndex);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (Location != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Location);
		}
		if (SelectedIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenHandleEventAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EventId != 0)
			{
				EventId = p1.EventId;
			}
			if (p1.Location != 0)
			{
				Location = p1.Location;
			}
			if (p1.SelectedIndex != 0)
			{
				SelectedIndex = p1.SelectedIndex;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EventId = p1.ReadInt32();
				break;
			case 24u:
				Location = p1.ReadInt32();
				break;
			case 32u:
				SelectedIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
