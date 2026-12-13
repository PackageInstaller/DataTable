using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleReportWallBattleRecordLevelDanmakuPostReq : IMessage<BattleReportWallBattleRecordLevelDanmakuPostReq>, IMessage, IEquatable<BattleReportWallBattleRecordLevelDanmakuPostReq>, IDeepCloneable<BattleReportWallBattleRecordLevelDanmakuPostReq>
{
	private static readonly MessageParser<BattleReportWallBattleRecordLevelDanmakuPostReq> _parser = new MessageParser<BattleReportWallBattleRecordLevelDanmakuPostReq>(() => new BattleReportWallBattleRecordLevelDanmakuPostReq());

	private UnknownFieldSet _unknownFields;

	public const int InstanceIdFieldNumber = 1;

	private ulong InstanceId_;

	public const int EntryFieldNumber = 2;

	private ProPostDanmakuEntry Entry_;

	[DebuggerNonUserCode]
	public static MessageParser<BattleReportWallBattleRecordLevelDanmakuPostReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleReportWallReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BattleReportWallBattleRecordLevelDanmakuPostReq()
	{
	}

	[DebuggerNonUserCode]
	public BattleReportWallBattleRecordLevelDanmakuPostReq(BattleReportWallBattleRecordLevelDanmakuPostReq _1)
		: this()
	{
		InstanceId_ = _1.InstanceId_;
		Entry_ = ((_1.Entry_ != null) ? _1.Entry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleReportWallBattleRecordLevelDanmakuPostReq Clone()
	{
		return new BattleReportWallBattleRecordLevelDanmakuPostReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleReportWallBattleRecordLevelDanmakuPostReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleReportWallBattleRecordLevelDanmakuPostReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(InstanceId);
		}
		if (Entry_ != null)
		{
			_1.WriteRawTag(18);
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
	public void MergeFrom(BattleReportWallBattleRecordLevelDanmakuPostReq _1)
	{
		if (_1 == null)
		{
			return;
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
				InstanceId = _1.ReadUInt64();
				break;
			case 18u:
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
