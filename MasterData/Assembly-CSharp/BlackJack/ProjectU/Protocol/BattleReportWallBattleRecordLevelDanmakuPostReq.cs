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
	public BattleReportWallBattleRecordLevelDanmakuPostReq(BattleReportWallBattleRecordLevelDanmakuPostReq p1)
		: this()
	{
		InstanceId_ = p1.InstanceId_;
		Entry_ = ((p1.Entry_ != null) ? p1.Entry_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleReportWallBattleRecordLevelDanmakuPostReq Clone()
	{
		return new BattleReportWallBattleRecordLevelDanmakuPostReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleReportWallBattleRecordLevelDanmakuPostReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleReportWallBattleRecordLevelDanmakuPostReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstanceId != p1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(Entry, p1.Entry))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(InstanceId);
		}
		if (Entry_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Entry);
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
	public void MergeFrom(BattleReportWallBattleRecordLevelDanmakuPostReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.InstanceId != 0L)
		{
			InstanceId = p1.InstanceId;
		}
		if (p1.Entry_ != null)
		{
			if (Entry_ == null)
			{
				Entry_ = new ProPostDanmakuEntry();
			}
			Entry.MergeFrom(p1.Entry);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				InstanceId = p1.ReadUInt64();
				break;
			case 18u:
				if (Entry_ == null)
				{
					Entry_ = new ProPostDanmakuEntry();
				}
				p1.ReadMessage(Entry_);
				break;
			}
		}
	}
}
