using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsDailyCopyFinishedAck : IMessage<SecretsDailyCopyFinishedAck>, IMessage, IEquatable<SecretsDailyCopyFinishedAck>, IDeepCloneable<SecretsDailyCopyFinishedAck>
{
	private static readonly MessageParser<SecretsDailyCopyFinishedAck> _parser = new MessageParser<SecretsDailyCopyFinishedAck>(() => new SecretsDailyCopyFinishedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CopyTypeFieldNumber = 2;

	private int CopyType_;

	public const int SectionIdFieldNumber = 3;

	private int SectionId_;

	public const int IsWinFieldNumber = 4;

	private bool IsWin_;

	public const int BattleTreasuresFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleTreasures_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> BattleTreasures_ = new RepeatedField<int>();

	public const int AchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int CompletedRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int DailyRewardsFieldNumber = 8;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_DailyRewards_codec = FieldCodec.ForMessage(66u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> DailyRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int CliqueMissionIdFieldNumber = 9;

	private int CliqueMissionId_;

	public const int NoviceSpeedRewardsFieldNumber = 10;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(82u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int FriendRewardInfoFieldNumber = 11;

	private ProFriendAidRewardInfo FriendRewardInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<SecretsDailyCopyFinishedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecretsReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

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
	public bool IsWin
	{
		get
		{
			return IsWin_;
		}
		set
		{
			IsWin_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleTreasures => BattleTreasures_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> DailyRewards => DailyRewards_;

	[DebuggerNonUserCode]
	public int CliqueMissionId
	{
		get
		{
			return CliqueMissionId_;
		}
		set
		{
			CliqueMissionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NoviceSpeedRewards => NoviceSpeedRewards_;

	[DebuggerNonUserCode]
	public ProFriendAidRewardInfo FriendRewardInfo
	{
		get
		{
			return FriendRewardInfo_;
		}
		set
		{
			FriendRewardInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyFinishedAck()
	{
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyFinishedAck(SecretsDailyCopyFinishedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CopyType_ = _1.CopyType_;
		SectionId_ = _1.SectionId_;
		IsWin_ = _1.IsWin_;
		BattleTreasures_ = _1.BattleTreasures_.Clone();
		AchievementIds_ = _1.AchievementIds_.Clone();
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		DailyRewards_ = _1.DailyRewards_.Clone();
		CliqueMissionId_ = _1.CliqueMissionId_;
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		FriendRewardInfo_ = ((_1.FriendRewardInfo_ != null) ? _1.FriendRewardInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyFinishedAck Clone()
	{
		return new SecretsDailyCopyFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SecretsDailyCopyFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyFinishedAck _1)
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
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (!BattleTreasures_.Equals(_1.BattleTreasures_))
		{
			return false;
		}
		if (!AchievementIds_.Equals(_1.AchievementIds_))
		{
			return false;
		}
		if (!CompletedRewards_.Equals(_1.CompletedRewards_))
		{
			return false;
		}
		if (!DailyRewards_.Equals(_1.DailyRewards_))
		{
			return false;
		}
		if (CliqueMissionId != _1.CliqueMissionId)
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(_1.NoviceSpeedRewards_))
		{
			return false;
		}
		if (!object.Equals(FriendRewardInfo, _1.FriendRewardInfo))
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
		if (CopyType != 0)
		{
			num ^= CopyType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		num ^= BattleTreasures_.GetHashCode();
		num ^= AchievementIds_.GetHashCode();
		num ^= CompletedRewards_.GetHashCode();
		num ^= DailyRewards_.GetHashCode();
		if (CliqueMissionId != 0)
		{
			num ^= CliqueMissionId.GetHashCode();
		}
		num ^= NoviceSpeedRewards_.GetHashCode();
		if (FriendRewardInfo_ != null)
		{
			num ^= FriendRewardInfo.GetHashCode();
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
		if (CopyType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SectionId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsWin);
		}
		BattleTreasures_.WriteTo(_1, _repeated_BattleTreasures_codec);
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		DailyRewards_.WriteTo(_1, _repeated_DailyRewards_codec);
		if (CliqueMissionId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(CliqueMissionId);
		}
		NoviceSpeedRewards_.WriteTo(_1, _repeated_NoviceSpeedRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(FriendRewardInfo);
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
		if (CopyType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CopyType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (IsWin)
		{
			num += 2;
		}
		num += BattleTreasures_.CalculateSize(_repeated_BattleTreasures_codec);
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		num += DailyRewards_.CalculateSize(_repeated_DailyRewards_codec);
		if (CliqueMissionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CliqueMissionId);
		}
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FriendRewardInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SecretsDailyCopyFinishedAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.CopyType != 0)
		{
			CopyType = _1.CopyType;
		}
		if (_1.SectionId != 0)
		{
			SectionId = _1.SectionId;
		}
		if (_1.IsWin)
		{
			IsWin = _1.IsWin;
		}
		BattleTreasures_.Add(_1.BattleTreasures_);
		AchievementIds_.Add(_1.AchievementIds_);
		CompletedRewards_.Add(_1.CompletedRewards_);
		DailyRewards_.Add(_1.DailyRewards_);
		if (_1.CliqueMissionId != 0)
		{
			CliqueMissionId = _1.CliqueMissionId;
		}
		NoviceSpeedRewards_.Add(_1.NoviceSpeedRewards_);
		if (_1.FriendRewardInfo_ != null)
		{
			if (FriendRewardInfo_ == null)
			{
				FriendRewardInfo_ = new ProFriendAidRewardInfo();
			}
			FriendRewardInfo.MergeFrom(_1.FriendRewardInfo);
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
				CopyType = _1.ReadInt32();
				break;
			case 24u:
				SectionId = _1.ReadInt32();
				break;
			case 32u:
				IsWin = _1.ReadBool();
				break;
			case 40u:
			case 42u:
				BattleTreasures_.AddEntriesFrom(_1, _repeated_BattleTreasures_codec);
				break;
			case 48u:
			case 50u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 58u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			case 66u:
				DailyRewards_.AddEntriesFrom(_1, _repeated_DailyRewards_codec);
				break;
			case 72u:
				CliqueMissionId = _1.ReadInt32();
				break;
			case 82u:
				NoviceSpeedRewards_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewards_codec);
				break;
			case 90u:
				if (FriendRewardInfo_ == null)
				{
					FriendRewardInfo_ = new ProFriendAidRewardInfo();
				}
				_1.ReadMessage(FriendRewardInfo_);
				break;
			}
		}
	}
}
