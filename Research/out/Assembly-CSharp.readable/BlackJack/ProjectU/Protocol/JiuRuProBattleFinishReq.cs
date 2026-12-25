using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class JiuRuProBattleFinishReq : IMessage<JiuRuProBattleFinishReq>, IMessage, IEquatable<JiuRuProBattleFinishReq>, IDeepCloneable<JiuRuProBattleFinishReq>
{
	private static readonly MessageParser<JiuRuProBattleFinishReq> _parser = new MessageParser<JiuRuProBattleFinishReq>(() => new JiuRuProBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int LevelFieldNumber = 3;

	private int Level_;

	public const int BattleReportFieldNumber = 4;

	private ProBattleRecord BattleReport_;

	public const int StatisticsInfoFieldNumber = 5;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<JiuRuProBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => JiuRuProReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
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
	public JiuRuProBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleFinishReq(JiuRuProBattleFinishReq p1)
		: this()
	{
		ActivityId_ = p1.ActivityId_;
		Level_ = p1.Level_;
		BattleReport_ = ((p1.BattleReport_ != null) ? p1.BattleReport_.Clone() : null);
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public JiuRuProBattleFinishReq Clone()
	{
		return new JiuRuProBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as JiuRuProBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(JiuRuProBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (Level != p1.Level)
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
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Level);
		}
		if (BattleReport_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(BattleReport);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(42);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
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
	public void MergeFrom(JiuRuProBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ActivityId != 0)
		{
			ActivityId = p1.ActivityId;
		}
		if (p1.Level != 0)
		{
			Level = p1.Level;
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
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				Level = p1.ReadInt32();
				break;
			case 34u:
				if (BattleReport_ == null)
				{
					BattleReport_ = new ProBattleRecord();
				}
				p1.ReadMessage(BattleReport_);
				break;
			case 42u:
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
