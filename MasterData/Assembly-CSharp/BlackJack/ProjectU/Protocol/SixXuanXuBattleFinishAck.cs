using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SixXuanXuBattleFinishAck : IMessage<SixXuanXuBattleFinishAck>, IMessage, IEquatable<SixXuanXuBattleFinishAck>, IDeepCloneable<SixXuanXuBattleFinishAck>
{
	private static readonly MessageParser<SixXuanXuBattleFinishAck> _parser = new MessageParser<SixXuanXuBattleFinishAck>(() => new SixXuanXuBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int IsFirstCompleteFieldNumber = 4;

	private bool IsFirstComplete_;

	public const int IsRecordUpdatedFieldNumber = 5;

	private bool IsRecordUpdated_;

	public const int RewardsFieldNumber = 6;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(50u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int UnlockedTalismanIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_UnlockedTalismanIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> UnlockedTalismanIds_ = new RepeatedField<int>();

	public const int ClaimedDamageRewardStageIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_ClaimedDamageRewardStageIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> ClaimedDamageRewardStageIds_ = new RepeatedField<int>();

	public const int RankScoreFieldNumber = 10;

	private int RankScore_;

	public const int LevelRecordFieldNumber = 11;

	private ProSixXuanXuLevelRecordInfo LevelRecord_;

	[DebuggerNonUserCode]
	public static MessageParser<SixXuanXuBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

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
	public bool IsFirstComplete
	{
		get
		{
			return IsFirstComplete_;
		}
		set
		{
			IsFirstComplete_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsRecordUpdated
	{
		get
		{
			return IsRecordUpdated_;
		}
		set
		{
			IsRecordUpdated_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> UnlockedTalismanIds => UnlockedTalismanIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ClaimedDamageRewardStageIds => ClaimedDamageRewardStageIds_;

	[DebuggerNonUserCode]
	public int RankScore
	{
		get
		{
			return RankScore_;
		}
		set
		{
			RankScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuLevelRecordInfo LevelRecord
	{
		get
		{
			return LevelRecord_;
		}
		set
		{
			LevelRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SixXuanXuBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public SixXuanXuBattleFinishAck(SixXuanXuBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		LevelId_ = _1.LevelId_;
		IsFirstComplete_ = _1.IsFirstComplete_;
		IsRecordUpdated_ = _1.IsRecordUpdated_;
		Rewards_ = _1.Rewards_.Clone();
		UnlockedTalismanIds_ = _1.UnlockedTalismanIds_.Clone();
		ClaimedDamageRewardStageIds_ = _1.ClaimedDamageRewardStageIds_.Clone();
		RankScore_ = _1.RankScore_;
		LevelRecord_ = ((_1.LevelRecord_ != null) ? _1.LevelRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SixXuanXuBattleFinishAck Clone()
	{
		return new SixXuanXuBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SixXuanXuBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SixXuanXuBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (IsFirstComplete != _1.IsFirstComplete)
		{
			return false;
		}
		if (IsRecordUpdated != _1.IsRecordUpdated)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!UnlockedTalismanIds_.Equals(_1.UnlockedTalismanIds_))
		{
			return false;
		}
		if (!ClaimedDamageRewardStageIds_.Equals(_1.ClaimedDamageRewardStageIds_))
		{
			return false;
		}
		if (RankScore != _1.RankScore)
		{
			return false;
		}
		if (!object.Equals(LevelRecord, _1.LevelRecord))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (IsFirstComplete)
		{
			num ^= IsFirstComplete.GetHashCode();
		}
		if (IsRecordUpdated)
		{
			num ^= IsRecordUpdated.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= UnlockedTalismanIds_.GetHashCode();
		num ^= ClaimedDamageRewardStageIds_.GetHashCode();
		if (RankScore != 0)
		{
			num ^= RankScore.GetHashCode();
		}
		if (LevelRecord_ != null)
		{
			num ^= LevelRecord.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelId);
		}
		if (IsFirstComplete)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsFirstComplete);
		}
		if (IsRecordUpdated)
		{
			_1.WriteRawTag(40);
			_1.WriteBool(IsRecordUpdated);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		UnlockedTalismanIds_.WriteTo(_1, _repeated_UnlockedTalismanIds_codec);
		ClaimedDamageRewardStageIds_.WriteTo(_1, _repeated_ClaimedDamageRewardStageIds_codec);
		if (RankScore != 0)
		{
			_1.WriteRawTag(80);
			_1.WriteInt32(RankScore);
		}
		if (LevelRecord_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(LevelRecord);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (IsFirstComplete)
		{
			num += 2;
		}
		if (IsRecordUpdated)
		{
			num += 2;
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += UnlockedTalismanIds_.CalculateSize(_repeated_UnlockedTalismanIds_codec);
		num += ClaimedDamageRewardStageIds_.CalculateSize(_repeated_ClaimedDamageRewardStageIds_codec);
		if (RankScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankScore);
		}
		if (LevelRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LevelRecord);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SixXuanXuBattleFinishAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.EntryId != 0)
		{
			EntryId = _1.EntryId;
		}
		if (_1.LevelId != 0)
		{
			LevelId = _1.LevelId;
		}
		if (_1.IsFirstComplete)
		{
			IsFirstComplete = _1.IsFirstComplete;
		}
		if (_1.IsRecordUpdated)
		{
			IsRecordUpdated = _1.IsRecordUpdated;
		}
		Rewards_.Add(_1.Rewards_);
		UnlockedTalismanIds_.Add(_1.UnlockedTalismanIds_);
		ClaimedDamageRewardStageIds_.Add(_1.ClaimedDamageRewardStageIds_);
		if (_1.RankScore != 0)
		{
			RankScore = _1.RankScore;
		}
		if (_1.LevelRecord_ != null)
		{
			if (LevelRecord_ == null)
			{
				LevelRecord_ = new ProSixXuanXuLevelRecordInfo();
			}
			LevelRecord.MergeFrom(_1.LevelRecord);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				LevelId = _1.ReadInt32();
				break;
			case 32u:
				IsFirstComplete = _1.ReadBool();
				break;
			case 40u:
				IsRecordUpdated = _1.ReadBool();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 56u:
			case 58u:
				UnlockedTalismanIds_.AddEntriesFrom(_1, _repeated_UnlockedTalismanIds_codec);
				break;
			case 72u:
			case 74u:
				ClaimedDamageRewardStageIds_.AddEntriesFrom(_1, _repeated_ClaimedDamageRewardStageIds_codec);
				break;
			case 80u:
				RankScore = _1.ReadInt32();
				break;
			case 90u:
				if (LevelRecord_ == null)
				{
					LevelRecord_ = new ProSixXuanXuLevelRecordInfo();
				}
				_1.ReadMessage(LevelRecord_);
				break;
			}
		}
	}
}
