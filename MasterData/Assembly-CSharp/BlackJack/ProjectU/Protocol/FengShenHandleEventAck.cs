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
	public FengShenHandleEventAck(FengShenHandleEventAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EventId_ = _1.EventId_;
		Location_ = _1.Location_;
		SelectedIndex_ = _1.SelectedIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenHandleEventAck Clone()
	{
		return new FengShenHandleEventAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenHandleEventAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenHandleEventAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (EventId != _1.EventId)
		{
			return false;
		}
		if (Location != _1.Location)
		{
			return false;
		}
		if (SelectedIndex != _1.SelectedIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EventId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EventId);
		}
		if (Location != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Location);
		}
		if (SelectedIndex != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SelectedIndex);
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
	public void MergeFrom(FengShenHandleEventAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EventId != 0)
			{
				EventId = _1.EventId;
			}
			if (_1.Location != 0)
			{
				Location = _1.Location;
			}
			if (_1.SelectedIndex != 0)
			{
				SelectedIndex = _1.SelectedIndex;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				EventId = _1.ReadInt32();
				break;
			case 24u:
				Location = _1.ReadInt32();
				break;
			case 32u:
				SelectedIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
