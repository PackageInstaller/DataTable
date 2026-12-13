using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleReportWallBattleRecordLevelDanmakuPostAck : IMessage<BattleReportWallBattleRecordLevelDanmakuPostAck>, IMessage, IEquatable<BattleReportWallBattleRecordLevelDanmakuPostAck>, IDeepCloneable<BattleReportWallBattleRecordLevelDanmakuPostAck>
{
	private static readonly MessageParser<BattleReportWallBattleRecordLevelDanmakuPostAck> _parser = new MessageParser<BattleReportWallBattleRecordLevelDanmakuPostAck>(() => new BattleReportWallBattleRecordLevelDanmakuPostAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstanceIdFieldNumber = 2;

	private ulong InstanceId_;

	public const int EntryFieldNumber = 3;

	private ProPostDanmakuEntry Entry_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleReportWallBattleRecordLevelDanmakuPostAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReportWallReflection.Descriptor.MessageTypes.get_Item(7);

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
	public ProPostDanmakuEntry Entry
	{
		get
		{
			return Entry_;
		}
		set
		{
			Entry_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattleReportWallBattleRecordLevelDanmakuPostAck()
	{
	}

	[DebuggerNonUserCode]
	public BattleReportWallBattleRecordLevelDanmakuPostAck(BattleReportWallBattleRecordLevelDanmakuPostAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstanceId_ = _1.InstanceId_;
		Entry_ = ((_1.Entry_ != null) ? _1.Entry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleReportWallBattleRecordLevelDanmakuPostAck Clone()
	{
		return new BattleReportWallBattleRecordLevelDanmakuPostAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleReportWallBattleRecordLevelDanmakuPostAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleReportWallBattleRecordLevelDanmakuPostAck _1)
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
		if (!object.Equals(Entry, _1.Entry))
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
		if (Entry_ != null)
		{
			num ^= Entry.GetHashCode();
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
		if (Entry_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Entry);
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
		if (Entry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Entry);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleReportWallBattleRecordLevelDanmakuPostAck _1)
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
		if (_1.Entry_ != null)
		{
			if (Entry_ == null)
			{
				Entry_ = new ProPostDanmakuEntry();
			}
			Entry.MergeFrom(_1.Entry);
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
				if (Entry_ == null)
				{
					Entry_ = new ProPostDanmakuEntry();
				}
				_1.ReadMessage(Entry_);
				break;
			}
		}
	}
}
