using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenShareBattleRecordAck : IMessage<SouShenShareBattleRecordAck>, IMessage, IEquatable<SouShenShareBattleRecordAck>, IDeepCloneable<SouShenShareBattleRecordAck>
{
	private static readonly MessageParser<SouShenShareBattleRecordAck> _parser = new MessageParser<SouShenShareBattleRecordAck>(() => new SouShenShareBattleRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ReportInsIdFieldNumber = 2;

	private ulong ReportInsId_;

	public const int DestinationFieldNumber = 3;

	private int Destination_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenShareBattleRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(53);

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
	public ulong ReportInsId
	{
		get
		{
			return ReportInsId_;
		}
		set
		{
			ReportInsId_ = value;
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
	public SouShenShareBattleRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public SouShenShareBattleRecordAck(SouShenShareBattleRecordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		ReportInsId_ = _1.ReportInsId_;
		Destination_ = _1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenShareBattleRecordAck Clone()
	{
		return new SouShenShareBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenShareBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenShareBattleRecordAck _1)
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
		if (ReportInsId != _1.ReportInsId)
		{
			return false;
		}
		if (Destination != _1.Destination)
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
		if (ReportInsId != 0L)
		{
			num ^= ReportInsId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (ReportInsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(ReportInsId);
		}
		if (Destination != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Destination);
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
		if (ReportInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ReportInsId);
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
	public void MergeFrom(SouShenShareBattleRecordAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.ReportInsId != 0L)
			{
				ReportInsId = _1.ReportInsId;
			}
			if (_1.Destination != 0)
			{
				Destination = _1.Destination;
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
				ReportInsId = _1.ReadUInt64();
				break;
			case 24u:
				Destination = _1.ReadInt32();
				break;
			}
		}
	}
}
