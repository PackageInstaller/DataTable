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
	public SixXuanXuBattleFinishAck(SixXuanXuBattleFinishAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		LevelId_ = p1.LevelId_;
		IsFirstComplete_ = p1.IsFirstComplete_;
		IsRecordUpdated_ = p1.IsRecordUpdated_;
		Rewards_ = p1.Rewards_.Clone();
		UnlockedTalismanIds_ = p1.UnlockedTalismanIds_.Clone();
		ClaimedDamageRewardStageIds_ = p1.ClaimedDamageRewardStageIds_.Clone();
		RankScore_ = p1.RankScore_;
		LevelRecord_ = ((p1.LevelRecord_ != null) ? p1.LevelRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SixXuanXuBattleFinishAck Clone()
	{
		return new SixXuanXuBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SixXuanXuBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SixXuanXuBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (IsFirstComplete != p1.IsFirstComplete)
		{
			return false;
		}
		if (IsRecordUpdated != p1.IsRecordUpdated)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
		{
			return false;
		}
		if (!UnlockedTalismanIds_.Equals(p1.UnlockedTalismanIds_))
		{
			return false;
		}
		if (!ClaimedDamageRewardStageIds_.Equals(p1.ClaimedDamageRewardStageIds_))
		{
			return false;
		}
		if (RankScore != p1.RankScore)
		{
			return false;
		}
		if (!object.Equals(LevelRecord, p1.LevelRecord))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
		}
		if (IsFirstComplete)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsFirstComplete);
		}
		if (IsRecordUpdated)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsRecordUpdated);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		UnlockedTalismanIds_.WriteTo(p1, _repeated_UnlockedTalismanIds_codec);
		ClaimedDamageRewardStageIds_.WriteTo(p1, _repeated_ClaimedDamageRewardStageIds_codec);
		if (RankScore != 0)
		{
			p1.WriteRawTag(80);
			p1.WriteInt32(RankScore);
		}
		if (LevelRecord_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(LevelRecord);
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
	public void MergeFrom(SixXuanXuBattleFinishAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.EntryId != 0)
		{
			EntryId = p1.EntryId;
		}
		if (p1.LevelId != 0)
		{
			LevelId = p1.LevelId;
		}
		if (p1.IsFirstComplete)
		{
			IsFirstComplete = p1.IsFirstComplete;
		}
		if (p1.IsRecordUpdated)
		{
			IsRecordUpdated = p1.IsRecordUpdated;
		}
		Rewards_.Add(p1.Rewards_);
		UnlockedTalismanIds_.Add(p1.UnlockedTalismanIds_);
		ClaimedDamageRewardStageIds_.Add(p1.ClaimedDamageRewardStageIds_);
		if (p1.RankScore != 0)
		{
			RankScore = p1.RankScore;
		}
		if (p1.LevelRecord_ != null)
		{
			if (LevelRecord_ == null)
			{
				LevelRecord_ = new ProSixXuanXuLevelRecordInfo();
			}
			LevelRecord.MergeFrom(p1.LevelRecord);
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 32u:
				IsFirstComplete = p1.ReadBool();
				break;
			case 40u:
				IsRecordUpdated = p1.ReadBool();
				break;
			case 50u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 56u:
			case 58u:
				UnlockedTalismanIds_.AddEntriesFrom(p1, _repeated_UnlockedTalismanIds_codec);
				break;
			case 72u:
			case 74u:
				ClaimedDamageRewardStageIds_.AddEntriesFrom(p1, _repeated_ClaimedDamageRewardStageIds_codec);
				break;
			case 80u:
				RankScore = p1.ReadInt32();
				break;
			case 90u:
				if (LevelRecord_ == null)
				{
					LevelRecord_ = new ProSixXuanXuLevelRecordInfo();
				}
				p1.ReadMessage(LevelRecord_);
				break;
			}
		}
	}
}
