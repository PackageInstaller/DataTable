using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftBattleSectionFinishedReq : IMessage<RiftBattleSectionFinishedReq>, IMessage, IEquatable<RiftBattleSectionFinishedReq>, IDeepCloneable<RiftBattleSectionFinishedReq>
{
	private static readonly MessageParser<RiftBattleSectionFinishedReq> _parser = new MessageParser<RiftBattleSectionFinishedReq>(() => new RiftBattleSectionFinishedReq());

	private UnknownFieldSet _unknownFields;

	public const int SectionIdFieldNumber = 1;

	private int SectionId_;

	public const int BattleReportFieldNumber = 2;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 3;

	private ProBattleStatisticsInfo StatisticsInfo_;

	public const int UseWorldRiftTicketFieldNumber = 4;

	private bool UseWorldRiftTicket_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftBattleSectionFinishedReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(2);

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
	public bool UseWorldRiftTicket
	{
		get
		{
			return UseWorldRiftTicket_;
		}
		set
		{
			UseWorldRiftTicket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedReq()
	{
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedReq(RiftBattleSectionFinishedReq p1)
		: this()
	{
		SectionId_ = p1.SectionId_;
		BattleReport_ = ((p1.BattleReport_ != null) ? p1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		UseWorldRiftTicket_ = p1.UseWorldRiftTicket_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedReq Clone()
	{
		return new RiftBattleSectionFinishedReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftBattleSectionFinishedReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftBattleSectionFinishedReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (!object.Equals(BattleReport, p1.BattleReport))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, p1.StatisticsInfo))
		{
			return false;
		}
		if (UseWorldRiftTicket != p1.UseWorldRiftTicket)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
		if (UseWorldRiftTicket)
		{
			num ^= UseWorldRiftTicket.GetHashCode();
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
		if (SectionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SectionId);
		}
		if (BattleReport_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(StatisticsInfo);
		}
		if (UseWorldRiftTicket)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(UseWorldRiftTicket);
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
		if (UseWorldRiftTicket)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftBattleSectionFinishedReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
		}
		if (p1.BattleReport_ != null)
		{
			if (BattleReport_ == null)
			{
				BattleReport_ = new ProBattleRecord();
			}
			BattleReport.MergeFrom(p1.BattleReport);
		}
		if (p1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(p1.StatisticsInfo);
		}
		if (p1.UseWorldRiftTicket)
		{
			UseWorldRiftTicket = p1.UseWorldRiftTicket;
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
				SectionId = p1.ReadInt32();
				break;
			case 18u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				p1.ReadMessage(BattleReport_);
				break;
			case 26u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				p1.ReadMessage(StatisticsInfo_);
				break;
			case 32u:
				UseWorldRiftTicket = p1.ReadBool();
				break;
			}
		}
	}
}
