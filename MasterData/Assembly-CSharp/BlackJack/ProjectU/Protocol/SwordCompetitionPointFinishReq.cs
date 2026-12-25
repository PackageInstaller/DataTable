using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SwordCompetitionPointFinishReq : IMessage<SwordCompetitionPointFinishReq>, IMessage, IEquatable<SwordCompetitionPointFinishReq>, IDeepCloneable<SwordCompetitionPointFinishReq>
{
	private static readonly MessageParser<SwordCompetitionPointFinishReq> _parser = new MessageParser<SwordCompetitionPointFinishReq>(() => new SwordCompetitionPointFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int PointIdFieldNumber = 1;

	private int PointId_;

	public const int RecordFieldNumber = 2;

	private ProBattleRecord Record_;

	public const int StatisticsInfoFieldNumber = 3;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SwordCompetitionPointFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SwordCompetitionReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PointId
	{
		get
		{
			return PointId_;
		}
		set
		{
			PointId_ = value;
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
	public SwordCompetitionPointFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public SwordCompetitionPointFinishReq(SwordCompetitionPointFinishReq p1)
		: this()
	{
		PointId_ = p1.PointId_;
		Record_ = ((p1.Record_ != null) ? p1.Record_.Clone() : null);
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionPointFinishReq Clone()
	{
		return new SwordCompetitionPointFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SwordCompetitionPointFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionPointFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (PointId != p1.PointId)
		{
			return false;
		}
		if (!object.Equals(Record, p1.Record))
		{
			return false;
		}
		if (!object.Equals(StatisticsInfo, p1.StatisticsInfo))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PointId != 0)
		{
			num ^= PointId.GetHashCode();
		}
		if (Record_ != null)
		{
			num ^= Record.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (PointId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(PointId);
		}
		if (Record_ != null)
		{
			p1.WriteRawTag(18);
			p1.WriteMessage(Record);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(StatisticsInfo);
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
		if (PointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PointId);
		}
		if (Record_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Record);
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
	public void MergeFrom(SwordCompetitionPointFinishReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.PointId != 0)
		{
			PointId = p1.PointId;
		}
		if (p1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProBattleRecord();
			}
			Record.MergeFrom(p1.Record);
		}
		if (p1.StatisticsInfo_ != null)
		{
			if (StatisticsInfo_ == null)
			{
				StatisticsInfo_ = new ProBattleStatisticsInfo();
			}
			StatisticsInfo.MergeFrom(p1.StatisticsInfo);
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
				PointId = p1.ReadInt32();
				break;
			case 18u:
				if (Record_ == null)
				{
					Record_ = new ProBattleRecord();
				}
				p1.ReadMessage(Record_);
				break;
			case 26u:
				if (StatisticsInfo_ == null)
				{
					StatisticsInfo_ = new ProBattleStatisticsInfo();
				}
				p1.ReadMessage(StatisticsInfo_);
				break;
			}
		}
	}
}
