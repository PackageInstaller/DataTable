using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftReviewBattleSectionFinishedReq : IMessage<RiftReviewBattleSectionFinishedReq>, IMessage, IEquatable<RiftReviewBattleSectionFinishedReq>, IDeepCloneable<RiftReviewBattleSectionFinishedReq>
{
	private static readonly MessageParser<RiftReviewBattleSectionFinishedReq> _parser = new MessageParser<RiftReviewBattleSectionFinishedReq>(() => new RiftReviewBattleSectionFinishedReq());

	private UnknownFieldSet _unknownFields;

	public const int SectionIdFieldNumber = 1;

	private int SectionId_;

	public const int BattleReportFieldNumber = 2;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 3;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftReviewBattleSectionFinishedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReviewReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleReport
	{
		get
		{
			return BattleReport_;
		}
		set
		{
			BattleReport_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleStatisticsInfo StatisticsInfo
	{
		get
		{
			return StatisticsInfo_;
		}
		set
		{
			StatisticsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftReviewBattleSectionFinishedReq()
	{
	}

	[DebuggerNonUserCode]
	public RiftReviewBattleSectionFinishedReq(RiftReviewBattleSectionFinishedReq _1)
		: this()
	{
		SectionId_ = _1.SectionId_;
		BattleReport_ = ((_1.BattleReport_ != null) ? _1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewBattleSectionFinishedReq Clone()
	{
		return new RiftReviewBattleSectionFinishedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftReviewBattleSectionFinishedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewBattleSectionFinishedReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (!object.Equals(BattleReport, _1.BattleReport))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, _1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (BattleReport_ != null)
		{
			num ^= BattleReport.GetHashCode();
		}
		if (StatisticsInfo_ != null)
		{
			num ^= StatisticsInfo.GetHashCode();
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
		if (SectionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(SectionId);
		}
		if (BattleReport_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(StatisticsInfo);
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
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (BattleReport_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(StatisticsInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftReviewBattleSectionFinishedReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SectionId != 0)
		{
			SectionId = _1.SectionId;
		}
		if (_1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProBattleRecord();
			}
			BattleReport.MergeFrom(_1.BattleReport);
		}
		if (_1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(_1.StatisticsInfo);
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
				SectionId = _1.ReadInt32();
				break;
			case 18u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleReport_);
				break;
			case 26u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				_1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}
