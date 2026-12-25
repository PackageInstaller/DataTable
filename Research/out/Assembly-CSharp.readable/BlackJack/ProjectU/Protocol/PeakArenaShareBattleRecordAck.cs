using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaShareBattleRecordAck : IMessage<PeakArenaShareBattleRecordAck>, IMessage, IEquatable<PeakArenaShareBattleRecordAck>, IDeepCloneable<PeakArenaShareBattleRecordAck>
{
	private static readonly MessageParser<PeakArenaShareBattleRecordAck> _parser = new MessageParser<PeakArenaShareBattleRecordAck>(() => new PeakArenaShareBattleRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private long InstanceId_;

	public const int DestinationFieldNumber = 3;

	private int Destination_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaShareBattleRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(31);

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
	public long InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Destination
	{
		get
		{
			return Destination_;
		}
		set
		{
			Destination_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaShareBattleRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaShareBattleRecordAck(PeakArenaShareBattleRecordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		InstanceId_ = p1.InstanceId_;
		Destination_ = p1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaShareBattleRecordAck Clone()
	{
		return new PeakArenaShareBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaShareBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaShareBattleRecordAck p1)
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
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (Destination != p1.Destination)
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
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Destination != 0)
		{
			num ^= Destination.GetHashCode();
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
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(InstanceId);
		}
		if (Destination != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Destination);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(InstanceId);
		}
		if (Destination != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Destination);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaShareBattleRecordAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.InstanceId != 0L)
			{
				InstanceId = p1.InstanceId;
			}
			if (p1.Destination != 0)
			{
				Destination = p1.Destination;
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
				InstanceId = p1.ReadInt64();
				break;
			case 24u:
				Destination = p1.ReadInt32();
				break;
			}
		}
	}
}
