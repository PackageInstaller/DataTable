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
	public RiftBattleSectionFinishedAck(RiftBattleSectionFinishedAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SectionId_ = _1.SectionId_;
		IsWin_ = _1.IsWin_;
		Grade_ = _1.Grade_;
		Rewards_ = _1.Rewards_.Clone();
		BattleTreasures_ = _1.BattleTreasures_.Clone();
		AchievementIds_ = _1.AchievementIds_.Clone();
		TreasureRewards_ = _1.TreasureRewards_.Clone();
		AchievementRewards_ = _1.AchievementRewards_.Clone();
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		FriendRewardInfo_ = ((_1.FriendRewardInfo_ != null) ? _1.FriendRewardInfo_.Clone() : null);
		UseWorldRiftTicket_ = _1.UseWorldRiftTicket_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftBattleSectionFinishedAck Clone()
	{
		return new RiftBattleSectionFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftBattleSectionFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftBattleSectionFinishedAck _1)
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
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (IsWin != _1.IsWin)
		{
			return false;
		}
		if (Grade != _1.Grade)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (!TreasureRewards_.Equals(_1.TreasureRewards_))
		{
			return false;
		}
		if (!AchievementRewards_.Equals(_1.AchievementRewards_))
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
		if (UseWorldRiftTicket != _1.UseWorldRiftTicket)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SectionId);
		}
		if (IsWin)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(IsWin);
		}
		if (Grade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Grade);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		BattleTreasures_.WriteTo(_1, _repeated_BattleTreasures_codec);
		AchievementIds_.WriteTo(_1, _repeated_AchievementIds_codec);
		TreasureRewards_.WriteTo(_1, _repeated_TreasureRewards_codec);
		AchievementRewards_.WriteTo(_1, _repeated_AchievementRewards_codec);
		NoviceSpeedRewards_.WriteTo(_1, _repeated_NoviceSpeedRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			_1.WriteRawTag(90);
			_1.WriteMessage(FriendRewardInfo);
		}
		if (UseWorldRiftTicket)
		{
			_1.WriteRawTag(96);
			_1.WriteBool(UseWorldRiftTicket);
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
	public void MergeFrom(RiftBattleSectionFinishedAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.SectionId != 0)
		{
			SectionId = _1.SectionId;
		}
		if (_1.IsWin)
		{
			IsWin = _1.IsWin;
		}
		if (_1.Grade != 0)
		{
			Grade = _1.Grade;
		}
		Rewards_.Add(_1.Rewards_);
		BattleTreasures_.Add(_1.BattleTreasures_);
		AchievementIds_.Add(_1.AchievementIds_);
		TreasureRewards_.Add(_1.TreasureRewards_);
		AchievementRewards_.Add(_1.AchievementRewards_);
		NoviceSpeedRewards_.Add(_1.NoviceSpeedRewards_);
		if (_1.FriendRewardInfo_ != null)
		{
			if (FriendRewardInfo_ == null)
			{
				FriendRewardInfo_ = new ProFriendAidRewardInfo();
			}
			FriendRewardInfo.MergeFrom(_1.FriendRewardInfo);
		}
		if (_1.UseWorldRiftTicket)
		{
			UseWorldRiftTicket = _1.UseWorldRiftTicket;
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
				SectionId = _1.ReadInt32();
				break;
			case 24u:
				IsWin = _1.ReadBool();
				break;
			case 32u:
				Grade = _1.ReadInt32();
				break;
			case 42u:
				Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				break;
			case 48u:
			case 50u:
				BattleTreasures_.AddEntriesFrom(_1, _repeated_BattleTreasures_codec);
				break;
			case 56u:
			case 58u:
				AchievementIds_.AddEntriesFrom(_1, _repeated_AchievementIds_codec);
				break;
			case 66u:
				TreasureRewards_.AddEntriesFrom(_1, _repeated_TreasureRewards_codec);
				break;
			case 74u:
				AchievementRewards_.AddEntriesFrom(_1, _repeated_AchievementRewards_codec);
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
			case 96u:
				UseWorldRiftTicket = _1.ReadBool();
				break;
			}
		}
	}
}
