using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaGetBattleRecordAck : IMessage<PeakArenaGetBattleRecordAck>, IMessage, IEquatable<PeakArenaGetBattleRecordAck>, IDeepCloneable<PeakArenaGetBattleRecordAck>
{
	private static readonly MessageParser<PeakArenaGetBattleRecordAck> _parser = new MessageParser<PeakArenaGetBattleRecordAck>(() => new PeakArenaGetBattleRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int RecordFieldNumber = 3;

	private ProBattleRecord Record_;

	public const int ReportInfoFieldNumber = 4;

	private ProPeakArenaBattleReportInfo ReportInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaGetBattleRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(26);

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
	public ulong InstanceId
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
	public ProBattleRecord Record
	{
		get
		{
			return Record_;
		}
		set
		{
			Record_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPeakArenaBattleReportInfo ReportInfo
	{
		get
		{
			return ReportInfo_;
		}
		set
		{
			ReportInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaGetBattleRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaGetBattleRecordAck(PeakArenaGetBattleRecordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		Record_ = ((_1.Record_ != null) ? _1.Record_.Clone() : null);
		ReportInfo_ = ((_1.ReportInfo_ != null) ? _1.ReportInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaGetBattleRecordAck Clone()
	{
		return new PeakArenaGetBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaGetBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaGetBattleRecordAck _1)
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
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(Record, _1.Record))
		{
			return false;
		}
		if (!object.Equals(ReportInfo, _1.ReportInfo))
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
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (Record_ != null)
		{
			num ^= Record.GetHashCode();
		}
		if (ReportInfo_ != null)
		{
			num ^= ReportInfo.GetHashCode();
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(InstanceId);
		}
		if (Record_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Record);
		}
		if (ReportInfo_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ReportInfo);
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
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (Record_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Record);
		}
		if (ReportInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ReportInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaGetBattleRecordAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProBattleRecord();
			}
			Record.MergeFrom(_1.Record);
		}
		if (_1.ReportInfo_ != null)
		{
			if (ReportInfo_ == null)
			{
				ReportInfo_ = new ProPeakArenaBattleReportInfo();
			}
			ReportInfo.MergeFrom(_1.ReportInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				InstanceId = _1.ReadUInt64();
				break;
			case 26u:
				if (Record_ == null)
				{
					Record_ = new ProBattleRecord();
				}
				_1.ReadMessage(Record_);
				break;
			case 34u:
				if (ReportInfo_ == null)
				{
					ReportInfo_ = new ProPeakArenaBattleReportInfo();
				}
				_1.ReadMessage(ReportInfo_);
				break;
			}
		}
	}
}
