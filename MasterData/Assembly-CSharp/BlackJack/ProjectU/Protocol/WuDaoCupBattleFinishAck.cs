using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WuDaoCupBattleFinishAck : IMessage<WuDaoCupBattleFinishAck>, IMessage, IEquatable<WuDaoCupBattleFinishAck>, IDeepCloneable<WuDaoCupBattleFinishAck>
{
	private static readonly MessageParser<WuDaoCupBattleFinishAck> _parser = new MessageParser<WuDaoCupBattleFinishAck>(() => new WuDaoCupBattleFinishAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RewardSlotsFieldNumber = 5;

	private static readonly FieldCodec<ProWuDaoCupRewardSlot> _repeated_RewardSlots_codec = FieldCodec.ForMessage(42u, ProWuDaoCupRewardSlot.Parser);

	private readonly RepeatedField<ProWuDaoCupRewardSlot> RewardSlots_ = new RepeatedField<ProWuDaoCupRewardSlot>();

	public const int NewProsperityLevelFieldNumber = 6;

	private int NewProsperityLevel_;

	public const int ChallengeUnlockedFieldNumber = 7;

	private bool ChallengeUnlocked_;

	public const int FinishedLevelsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_FinishedLevels_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> FinishedLevels_ = new RepeatedField<int>();

	public const int CompleteAchievementIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_CompleteAchievementIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> CompleteAchievementIds_ = new RepeatedField<int>();

	public const int AchievementRewardsFieldNumber = 10;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(82u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<WuDaoCupBattleFinishAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WuDaoCupReflection.Descriptor.MessageTypes.get_Item(6);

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
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProWuDaoCupRewardSlot> RewardSlots => RewardSlots_;

	[DebuggerNonUserCode]
	public int NewProsperityLevel
	{
		get
		{
			return NewProsperityLevel_;
		}
		set
		{
			NewProsperityLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ChallengeUnlocked
	{
		get
		{
			return ChallengeUnlocked_;
		}
		set
		{
			ChallengeUnlocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FinishedLevels => FinishedLevels_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteAchievementIds => CompleteAchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

	[DebuggerNonUserCode]
	public WuDaoCupBattleFinishAck()
	{
	}

	[DebuggerNonUserCode]
	public WuDaoCupBattleFinishAck(WuDaoCupBattleFinishAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		LevelId_ = _1.LevelId_;
		Rewards_ = _1.Rewards_.Clone();
		RewardSlots_ = _1.RewardSlots_.Clone();
		NewProsperityLevel_ = _1.NewProsperityLevel_;
		ChallengeUnlocked_ = _1.ChallengeUnlocked_;
		FinishedLevels_ = _1.FinishedLevels_.Clone();
		CompleteAchievementIds_ = _1.CompleteAchievementIds_.Clone();
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WuDaoCupBattleFinishAck Clone()
	{
		return new WuDaoCupBattleFinishAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WuDaoCupBattleFinishAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WuDaoCupBattleFinishAck _1)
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
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (!RewardSlots_.Equals(_1.RewardSlots_))
		{
			return false;
		}
		if (NewProsperityLevel != _1.NewProsperityLevel)
		{
			return false;
		}
		if (ChallengeUnlocked != _1.ChallengeUnlocked)
		{
			return false;
		}
		if (!FinishedLevels_.Equals(_1.FinishedLevels_))
		{
			return false;
		}
		if (!CompleteAchievementIds_.Equals(_1.CompleteAchievementIds_))
		{
			return false;
		}
		if (!AchievementRewards_.Equals(_1.AchievementRewards_))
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
		num ^= Rewards_.GetHashCode();
		num ^= RewardSlots_.GetHashCode();
		if (NewProsperityLevel != 0)
		{
			num ^= NewProsperityLevel.GetHashCode();
		}
		if (ChallengeUnlocked)
		{
			num ^= ChallengeUnlocked.GetHashCode();
		}
		num ^= FinishedLevels_.GetHashCode();
		num ^= CompleteAchievementIds_.GetHashCode();
		num ^= AchievementRewards_.GetHashCode();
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
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		RewardSlots_.WriteTo(_1, _repeated_RewardSlots_codec);
		if (NewProsperityLevel != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NewProsperityLevel);
		}
		if (ChallengeUnlocked)
		{
			_1.WriteRawTag(56);
			_1.WriteBool(ChallengeUnlocked);
		}
		FinishedLevels_.WriteTo(_1, _repeated_FinishedLevels_codec);
		CompleteAchievementIds_.WriteTo(_1, _repeated_CompleteAchievementIds_codec);
		AchievementRewards_.WriteTo(_1, _repeated_AchievementRewards_codec);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += RewardSlots_.CalculateSize(_repeated_RewardSlots_codec);
		if (NewProsperityLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewProsperityLevel);
		}
		if (ChallengeUnlocked)
		{
			num += 2;
		}
		num += FinishedLevels_.CalculateSize(_repeated_FinishedLevels_codec);
		num += CompleteAchievementIds_.CalculateSize(_repeated_CompleteAchievementIds_codec);
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WuDaoCupBattleFinishAck _1)
	{
		if (_1 != null)
		{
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
			Rewards_.Add(_1.Rewards_);
			RewardSlots_.Add(_1.RewardSlots_);
			if (_1.NewProsperityLevel != 0)
			{
				NewProsperityLevel = _1.NewProsperityLevel;
			}
			if (_1.ChallengeUnlocked)
			{
				ChallengeUnlocked = _1.ChallengeUnlocked;
			}
			FinishedLevels_.Add(_1.FinishedLevels_);
			CompleteAchievementIds_.Add(_1.CompleteAchievementIds_);
			AchievementRewards_.Add(_1.AchievementRewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 34u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 42u:
				RewardSlots_.AddEntriesFrom(_1, _repeated_RewardSlots_codec);
				break;
			case 48u:
				NewProsperityLevel = _1.ReadInt32();
				break;
			case 56u:
				ChallengeUnlocked = _1.ReadBool();
				break;
			case 64u:
			case 66u:
				FinishedLevels_.AddEntriesFrom(_1, _repeated_FinishedLevels_codec);
				break;
			case 72u:
			case 74u:
				CompleteAchievementIds_.AddEntriesFrom(_1, _repeated_CompleteAchievementIds_codec);
				break;
			case 82u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
				break;
			}
		}
	}
}
