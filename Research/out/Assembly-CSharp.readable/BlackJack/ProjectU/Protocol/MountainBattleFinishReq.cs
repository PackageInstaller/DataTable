using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MountainBattleFinishReq : IMessage<MountainBattleFinishReq>, IMessage, IEquatable<MountainBattleFinishReq>, IDeepCloneable<MountainBattleFinishReq>
{
	private static readonly MessageParser<MountainBattleFinishReq> _parser = new MessageParser<MountainBattleFinishReq>(() => new MountainBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleRecordFieldNumber = 1;

	private ProBattleRecord BattleRecord_;

	public const int StatisticsInfoFieldNumber = 2;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<MountainBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MountainReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProBattleRecord BattleRecord
	{
		get
		{
			return BattleRecord_;
		}
		set
		{
			BattleRecord_ = value;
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
	public MountainBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public MountainBattleFinishReq(MountainBattleFinishReq p1)
		: this()
	{
		BattleRecord_ = ((p1.BattleRecord_ != null) ? p1.BattleRecord_.Clone() : null);
		StatisticsInfo_ = ((p1.StatisticsInfo_ != null) ? p1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainBattleFinishReq Clone()
	{
		return new MountainBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MountainBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(BattleRecord, p1.BattleRecord))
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
		if (BattleRecord_ != null)
		{
			num ^= BattleRecord.GetHashCode();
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
		if (BattleRecord_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(BattleRecord);
		}
		if (StatisticsInfo_ != null)
		{
			p1.WriteRawTag(18);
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
		if (BattleRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleRecord);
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
	public void MergeFrom(MountainBattleFinishReq p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(p1.BattleRecord);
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
			case 10u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				p1.ReadMessage(BattleRecord_);
				break;
			case 18u:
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
