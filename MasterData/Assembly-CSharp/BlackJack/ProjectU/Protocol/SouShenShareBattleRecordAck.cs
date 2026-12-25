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
	public SouShenShareBattleRecordAck(SouShenShareBattleRecordAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ReportInsId_ = p1.ReportInsId_;
		Destination_ = p1.Destination_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenShareBattleRecordAck Clone()
	{
		return new SouShenShareBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenShareBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenShareBattleRecordAck p1)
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
		if (ReportInsId != p1.ReportInsId)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ReportInsId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(ReportInsId);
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
	public void MergeFrom(SouShenShareBattleRecordAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ReportInsId != 0L)
			{
				ReportInsId = p1.ReportInsId;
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
				ReportInsId = p1.ReadUInt64();
				break;
			case 24u:
				Destination = p1.ReadInt32();
				break;
			}
		}
	}
}
