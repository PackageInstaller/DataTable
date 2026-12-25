using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftBattleSectionFinishedAck : IMessage<RiftBattleSectionFinishedAck>, IMessage, IEquatable<RiftBattleSectionFinishedAck>, IDeepCloneable<RiftBattleSectionFinishedAck>
{
	private static readonly MessageParser<RiftBattleSectionFinishedAck> _parser = new MessageParser<RiftBattleSectionFinishedAck>(() => new RiftBattleSectionFinishedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	public const int GradeFieldNumber = 4;

	private int Grade_;

	public const int RewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int BattleTreasuresFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BattleTreasures_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> BattleTreasures_ = new RepeatedField<int>();

	public const int AchievementIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int TreasureRewardsFieldNumber = 8;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(66u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementRewardsFieldNumber = 9;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(74u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int NoviceSpeedRewardsFieldNumber = 10;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(82u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int FriendRewardInfoFieldNumber = 11;

	private ProFriendAidRewardInfo FriendRewardInfo_;

	public const int UseWorldRiftTicketFieldNumber = 12;

	private bool UseWorldRiftTicket_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftBattleSectionFinishedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int Grade
	{
		get
		{
			return Grade_;
		}
		set
		{
			Grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BattleTreasures => BattleTreasures_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementIds => AchievementIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> TreasureRewards => TreasureRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> AchievementRewards => AchievementRewards_;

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
	public bool UseWorldRiftTicket
	{
		get
		{
			return UseWorldRiftTicket_;
		}
		set
		{
			UseWorldRiftTicket_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedAck()
	{
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedAck(RiftBattleSectionFinishedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SectionId_ = p1.SectionId_;
		IsWin_ = p1.IsWin_;
		Grade_ = p1.Grade_;
		Rewards_ = p1.Rewards_.Clone();
		BattleTreasures_ = p1.BattleTreasures_.Clone();
		AchievementIds_ = p1.AchievementIds_.Clone();
		TreasureRewards_ = p1.TreasureRewards_.Clone();
		AchievementRewards_ = p1.AchievementRewards_.Clone();
		NoviceSpeedRewards_ = p1.NoviceSpeedRewards_.Clone();
		FriendRewardInfo_ = ((p1.FriendRewardInfo_ != null) ? p1.FriendRewardInfo_.Clone() : null);
		UseWorldRiftTicket_ = p1.UseWorldRiftTicket_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedAck Clone()
	{
		return new RiftBattleSectionFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftBattleSectionFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftBattleSectionFinishedAck p1)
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
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (IsWin != p1.IsWin)
		{
			return false;
		}
		if (Grade != p1.Grade)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (!TreasureRewards_.Equals(p1.TreasureRewards_))
		{
			return false;
		}
		if (!AchievementRewards_.Equals(p1.AchievementRewards_))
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
		if (UseWorldRiftTicket != p1.UseWorldRiftTicket)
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
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		if (IsWin)
		{
			num ^= IsWin.GetHashCode();
		}
		if (Grade != 0)
		{
			num ^= Grade.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
		num ^= BattleTreasures_.GetHashCode();
		num ^= AchievementIds_.GetHashCode();
		num ^= TreasureRewards_.GetHashCode();
		num ^= AchievementRewards_.GetHashCode();
		num ^= NoviceSpeedRewards_.GetHashCode();
		if (FriendRewardInfo_ != null)
		{
			num ^= FriendRewardInfo.GetHashCode();
		}
		if (UseWorldRiftTicket)
		{
			num ^= UseWorldRiftTicket.GetHashCode();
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
		if (SectionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SectionId);
		}
		if (IsWin)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsWin);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Grade);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		BattleTreasures_.WriteTo(p1, _repeated_BattleTreasures_codec);
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		TreasureRewards_.WriteTo(p1, _repeated_TreasureRewards_codec);
		AchievementRewards_.WriteTo(p1, _repeated_AchievementRewards_codec);
		NoviceSpeedRewards_.WriteTo(p1, _repeated_NoviceSpeedRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			p1.WriteRawTag(90);
			p1.WriteMessage(FriendRewardInfo);
		}
		if (UseWorldRiftTicket)
		{
			p1.WriteRawTag(96);
			p1.WriteBool(UseWorldRiftTicket);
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
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		if (IsWin)
		{
			num += 2;
		}
		if (Grade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Grade);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += BattleTreasures_.CalculateSize(_repeated_BattleTreasures_codec);
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += TreasureRewards_.CalculateSize(_repeated_TreasureRewards_codec);
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FriendRewardInfo);
		}
		if (UseWorldRiftTicket)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftBattleSectionFinishedAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.SectionId != 0)
		{
			SectionId = p1.SectionId;
		}
		if (p1.IsWin)
		{
			IsWin = p1.IsWin;
		}
		if (p1.Grade != 0)
		{
			Grade = p1.Grade;
		}
		Rewards_.Add(p1.Rewards_);
		BattleTreasures_.Add(p1.BattleTreasures_);
		AchievementIds_.Add(p1.AchievementIds_);
		TreasureRewards_.Add(p1.TreasureRewards_);
		AchievementRewards_.Add(p1.AchievementRewards_);
		NoviceSpeedRewards_.Add(p1.NoviceSpeedRewards_);
		if (p1.FriendRewardInfo_ != null)
		{
			if (FriendRewardInfo_ == null)
			{
				FriendRewardInfo_ = new ProFriendAidRewardInfo();
			}
			FriendRewardInfo.MergeFrom(p1.FriendRewardInfo);
		}
		if (p1.UseWorldRiftTicket)
		{
			UseWorldRiftTicket = p1.UseWorldRiftTicket;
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
				SectionId = p1.ReadInt32();
				break;
			case 24u:
				IsWin = p1.ReadBool();
				break;
			case 32u:
				Grade = p1.ReadInt32();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 48u:
			case 50u:
				BattleTreasures_.AddEntriesFrom(p1, _repeated_BattleTreasures_codec);
				break;
			case 56u:
			case 58u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			case 66u:
				TreasureRewards_.AddEntriesFrom(p1, _repeated_TreasureRewards_codec);
				break;
			case 74u:
				AchievementRewards_.AddEntriesFrom(p1, _repeated_AchievementRewards_codec);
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
			case 96u:
				UseWorldRiftTicket = p1.ReadBool();
				break;
			}
		}
	}
}
