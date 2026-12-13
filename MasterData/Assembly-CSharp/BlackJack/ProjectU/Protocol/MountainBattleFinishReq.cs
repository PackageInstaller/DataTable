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
	public MountainBattleFinishReq(MountainBattleFinishReq _1)
		: this()
	{
		BattleRecord_ = ((_1.BattleRecord_ != null) ? _1.BattleRecord_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MountainBattleFinishReq Clone()
	{
		return new MountainBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as MountainBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MountainBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(BattleRecord, _1.BattleRecord))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (BattleRecord_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(BattleRecord);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(18);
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
	public void MergeFrom(MountainBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(_1.BattleRecord);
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
			case 10u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleRecord_);
				break;
			case 18u:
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
