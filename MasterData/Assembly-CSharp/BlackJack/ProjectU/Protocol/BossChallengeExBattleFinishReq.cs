using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BossChallengeExBattleFinishReq : IMessage<BossChallengeExBattleFinishReq>, IMessage, IEquatable<BossChallengeExBattleFinishReq>, IDeepCloneable<BossChallengeExBattleFinishReq>
{
	private static readonly MessageParser<BossChallengeExBattleFinishReq> _parser = new MessageParser<BossChallengeExBattleFinishReq>(() => new BossChallengeExBattleFinishReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int IsOverwriteFieldNumber = 2;

	private bool IsOverwrite_;

	public const int RecordFieldNumber = 3;

	private ProBattleRecord Record_;

	public const int StatisticsInfoFieldNumber = 4;

	private ProBattleStatisticsInfo StatisticsInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<BossChallengeExBattleFinishReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BossChallengeExReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsOverwrite
	{
		get
		{
			return IsOverwrite_;
		}
		set
		{
			IsOverwrite_ = value;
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
	public BossChallengeExBattleFinishReq()
	{
	}

	[DebuggerNonUserCode]
	public BossChallengeExBattleFinishReq(BossChallengeExBattleFinishReq _1)
		: this()
	{
		LevelId_ = _1.LevelId_;
		IsOverwrite_ = _1.IsOverwrite_;
		Record_ = ((_1.Record_ != null) ? _1.Record_.Clone() : null);
		StatisticsInfo_ = ((_1.StatisticsInfo_ != null) ? _1.StatisticsInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeExBattleFinishReq Clone()
	{
		return new BossChallengeExBattleFinishReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BossChallengeExBattleFinishReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeExBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (IsOverwrite != _1.IsOverwrite)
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsOverwrite)
		{
			num ^= IsOverwrite.GetHashCode();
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
		if (LevelId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LevelId);
		}
		if (IsOverwrite)
		{
			_1.WriteRawTag(16);
			_1.WriteBool(IsOverwrite);
		}
		if (Record_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Record);
		}
		if (StatisticsInfo_ != null)
		{
			_1.WriteRawTag(34);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsOverwrite)
		{
			num += 2;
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
	public void MergeFrom(BossChallengeExBattleFinishReq _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.IsOverwrite)
		{
			IsOverwrite = _1.IsOverwrite;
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
				LevelId = _1.ReadInt32();
				break;
			case 16u:
				IsOverwrite = _1.ReadBool();
				break;
			case 26u:
				if (Record_ == null)
				{
					Record_ = new ProBattleRecord();
				}
				_1.ReadMessage(Record_);
				break;
			case 34u:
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
