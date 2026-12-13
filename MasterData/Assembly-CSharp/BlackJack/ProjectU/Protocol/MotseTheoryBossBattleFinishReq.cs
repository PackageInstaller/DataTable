using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MotseTheoryBossBattleFinishReq : IMessage<MotseTheoryBossBattleFinishReq>, IMessage, IEquatable<MotseTheoryBossBattleFinishReq>, IDeepCloneable<MotseTheoryBossBattleFinishReq>
{
	private static readonly MessageParser<MotseTheoryBossBattleFinishReq> _parser = new MessageParser<MotseTheoryBossBattleFinishReq>(() => new MotseTheoryBossBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int BossBattleIdFieldNumber = 1;

	private int BossBattleId_;

	public const int RecordFieldNumber = 2;

	private ProBattleRecord Record_;

	public const int StatisticsInfoFieldNumber = 3;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<MotseTheoryBossBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MotseTheoryReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BossBattleId
	{
		get
		{
			return BossBattleId_;
		}
		set
		{
			BossBattleId_ = value;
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
	public MotseTheoryBossBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleFinishReq(MotseTheoryBossBattleFinishReq _1)
		: this()
	{
		BossBattleId_ = _1.BossBattleId_;
		Record_ = ((_1.Record_ != null) ? _1.Record_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MotseTheoryBossBattleFinishReq Clone()
	{
		return new MotseTheoryBossBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MotseTheoryBossBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MotseTheoryBossBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (BossBattleId != _1.BossBattleId)
		{
			return false;
		}
		if (!object.Equals(Record, _1.Record))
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
		if (BossBattleId != 0)
		{
			num ^= BossBattleId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BossBattleId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(BossBattleId);
		}
		if (Record_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(Record);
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
		if (BossBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossBattleId);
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
	public void MergeFrom(MotseTheoryBossBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BossBattleId != 0)
		{
			BossBattleId = _1.BossBattleId;
		}
		if (_1.Record_ != null)
		{
			if (Record_ == null)
			{
				Record_ = new ProBattleRecord();
			}
			Record.MergeFrom(_1.Record);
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
				BossBattleId = _1.ReadInt32();
				break;
			case 18u:
				if (Record_ == null)
				{
					Record_ = new ProBattleRecord();
				}
				_1.ReadMessage(Record_);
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
