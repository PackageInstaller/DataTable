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
	public SecretsDailyCopyFinishedAck(SecretsDailyCopyFinishedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CopyType_ = p1.CopyType_;
		SectionId_ = p1.SectionId_;
		IsWin_ = p1.IsWin_;
		BattleTreasures_ = p1.BattleTreasures_.Clone();
		AchievementIds_ = p1.AchievementIds_.Clone();
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		DailyRewards_ = p1.DailyRewards_.Clone();
		CliqueMissionId_ = p1.CliqueMissionId_;
		NoviceSpeedRewards_ = p1.NoviceSpeedRewards_.Clone();
		FriendRewardInfo_ = ((p1.FriendRewardInfo_ != null) ? p1.FriendRewardInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopyFinishedAck Clone()
	{
		return new SecretsDailyCopyFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SecretsDailyCopyFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopyFinishedAck p1)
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
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (!BattleTreasures_.Equals(p1.BattleTreasures_))
		{
			return false;
		}
		if (!AchievementIds_.Equals(p1.AchievementIds_))
		{
			return false;
		}
		if (!CompletedRewards_.Equals(p1.CompletedRewards_))
		{
			return false;
		}
		if (!DailyRewards_.Equals(p1.DailyRewards_))
		{
			return false;
		}
		if (CliqueMissionId != p1.CliqueMissionId)
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(p1.NoviceSpeedRewards_))
		{
			return false;
		}
		if (!object.Equals(FriendRewardInfo, p1.FriendRewardInfo))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (CopyType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SectionId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsWin);
		}
		BattleTreasures_.WriteTo(p1, _repeated_BattleTreasures_codec);
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		CompletedRewards_.WriteTo(p1, _repeated_CompletedRewards_codec);
		DailyRewards_.WriteTo(p1, _repeated_DailyRewards_codec);
		if (CliqueMissionId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(CliqueMissionId);
		}
		NoviceSpeedRewards_.WriteTo(p1, _repeated_NoviceSpeedRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(FriendRewardInfo);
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
	public void MergeFrom(SecretsDailyCopyFinishedAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.CopyType != 0)
		{
			CopyType = p1.CopyType;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
		}
		if (p1.IsWin)
		{
			IsWin = p1.IsWin;
		}
		BattleTreasures_.Add(p1.BattleTreasures_);
		AchievementIds_.Add(p1.AchievementIds_);
		CompletedRewards_.Add(p1.CompletedRewards_);
		DailyRewards_.Add(p1.DailyRewards_);
		if (p1.CliqueMissionId != 0)
		{
			CliqueMissionId = p1.CliqueMissionId;
		}
		NoviceSpeedRewards_.Add(p1.NoviceSpeedRewards_);
		if (p1.FriendRewardInfo_ != null)
		{
			if (FriendRewardInfo_ == null)
			{
				FriendRewardInfo_ = new ProFriendAidRewardInfo();
			}
			FriendRewardInfo.MergeFrom(p1.FriendRewardInfo);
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
				CopyType = p1.ReadInt32();
				break;
			case 24u:
				SectionId = p1.ReadInt32();
				break;
			case 32u:
				IsWin = p1.ReadBool();
				break;
			case 40u:
			case 42u:
				BattleTreasures_.AddEntriesFrom(p1, _repeated_BattleTreasures_codec);
				break;
			case 48u:
			case 50u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			case 58u:
				CompletedRewards_.AddEntriesFrom(p1, _repeated_CompletedRewards_codec);
				break;
			case 66u:
				DailyRewards_.AddEntriesFrom(p1, _repeated_DailyRewards_codec);
				break;
			case 72u:
				CliqueMissionId = p1.ReadInt32();
				break;
			case 82u:
				NoviceSpeedRewards_.AddEntriesFrom(p1, _repeated_NoviceSpeedRewards_codec);
				break;
			case 90u:
				if (FriendRewardInfo_ == null)
				{
					FriendRewardInfo_ = new ProFriendAidRewardInfo();
				}
				p1.ReadMessage(FriendRewardInfo_);
				break;
			}
		}
	}
}
