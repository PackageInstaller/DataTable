using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class WayPointEventBattleFinishedAck : IMessage<WayPointEventBattleFinishedAck>, IMessage, IEquatable<WayPointEventBattleFinishedAck>, IDeepCloneable<WayPointEventBattleFinishedAck>
{
	private static readonly MessageParser<WayPointEventBattleFinishedAck> _parser = new MessageParser<WayPointEventBattleFinishedAck>(() => new WayPointEventBattleFinishedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int WayPointIdFieldNumber = 2;

	private int WayPointId_;

	public const int EventIdFieldNumber = 3;

	private int EventId_;

	public const int SelectIndexFieldNumber = 4;

	private int SelectIndex_;

	public const int IsWinFieldNumber = 5;

	private bool IsWin_;

	public const int GradeFieldNumber = 6;

	private int Grade_;

	public const int RewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int BattleTreasuresFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_BattleTreasures_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> BattleTreasures_ = new RepeatedField<int>();

	public const int AchievementIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int TreasureRewardsFieldNumber = 10;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(82u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementRewardsFieldNumber = 11;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(90u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int FriendRewardInfoFieldNumber = 12;

	private ProFriendAidRewardInfo FriendRewardInfo_;

	public const int UseWorldRiftTicketFieldNumber = 13;

	private bool UseWorldRiftTicket_;

	[DebuggerNonUserCode]
	public static MessageParser<WayPointEventBattleFinishedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => WorldMapReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int WayPointId
	{
		get
		{
			return WayPointId_;
		}
		set
		{
			WayPointId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EventId
	{
		get
		{
			return EventId_;
		}
		set
		{
			EventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SelectIndex
	{
		get
		{
			return SelectIndex_;
		}
		set
		{
			SelectIndex_ = value;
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
	public WayPointEventBattleFinishedAck()
	{
	}

	[DebuggerNonUserCode]
	public WayPointEventBattleFinishedAck(WayPointEventBattleFinishedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		WayPointId_ = p1.WayPointId_;
		EventId_ = p1.EventId_;
		SelectIndex_ = p1.SelectIndex_;
		IsWin_ = p1.IsWin_;
		Grade_ = p1.Grade_;
		Rewards_ = p1.Rewards_.Clone();
		BattleTreasures_ = p1.BattleTreasures_.Clone();
		AchievementIds_ = p1.AchievementIds_.Clone();
		TreasureRewards_ = p1.TreasureRewards_.Clone();
		AchievementRewards_ = p1.AchievementRewards_.Clone();
		FriendRewardInfo_ = ((p1.FriendRewardInfo_ != null) ? p1.FriendRewardInfo_.Clone() : null);
		UseWorldRiftTicket_ = p1.UseWorldRiftTicket_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WayPointEventBattleFinishedAck Clone()
	{
		return new WayPointEventBattleFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as WayPointEventBattleFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(WayPointEventBattleFinishedAck p1)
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
		if (WayPointId != p1.WayPointId)
		{
			return false;
		}
		if (EventId != p1.EventId)
		{
			return false;
		}
		if (SelectIndex != p1.SelectIndex)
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
		if (WayPointId != 0)
		{
			num ^= WayPointId.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (SelectIndex != 0)
		{
			num ^= SelectIndex.GetHashCode();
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
		if (WayPointId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(WayPointId);
		}
		if (EventId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EventId);
		}
		if (SelectIndex != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SelectIndex);
		}
		if (IsWin)
		{
			p1.WriteRawTag(40);
			p1.WriteBool(IsWin);
		}
		if (Grade != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(Grade);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		BattleTreasures_.WriteTo(p1, _repeated_BattleTreasures_codec);
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		TreasureRewards_.WriteTo(p1, _repeated_TreasureRewards_codec);
		AchievementRewards_.WriteTo(p1, _repeated_AchievementRewards_codec);
		if (FriendRewardInfo_ != null)
		{
			p1.WriteRawTag(98);
			p1.WriteMessage(FriendRewardInfo);
		}
		if (UseWorldRiftTicket)
		{
			p1.WriteRawTag(104);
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
		if (WayPointId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WayPointId);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (SelectIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectIndex);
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
	public void MergeFrom(WayPointEventBattleFinishedAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.WayPointId != 0)
		{
			WayPointId = p1.WayPointId;
		}
		if (p1.EventId != 0)
		{
			EventId = p1.EventId;
		}
		if (p1.SelectIndex != 0)
		{
			SelectIndex = p1.SelectIndex;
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
				WayPointId = p1.ReadInt32();
				break;
			case 24u:
				EventId = p1.ReadInt32();
				break;
			case 32u:
				SelectIndex = p1.ReadInt32();
				break;
			case 40u:
				IsWin = p1.ReadBool();
				break;
			case 48u:
				Grade = p1.ReadInt32();
				break;
			case 58u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			case 64u:
			case 66u:
				BattleTreasures_.AddEntriesFrom(p1, _repeated_BattleTreasures_codec);
				break;
			case 72u:
			case 74u:
				AchievementIds_.AddEntriesFrom(p1, _repeated_AchievementIds_codec);
				break;
			case 82u:
				TreasureRewards_.AddEntriesFrom(p1, _repeated_TreasureRewards_codec);
				break;
			case 90u:
				AchievementRewards_.AddEntriesFrom(p1, _repeated_AchievementRewards_codec);
				break;
			case 98u:
				if (FriendRewardInfo_ == null)
				{
					FriendRewardInfo_ = new ProFriendAidRewardInfo();
				}
				p1.ReadMessage(FriendRewardInfo_);
				break;
			case 104u:
				UseWorldRiftTicket = p1.ReadBool();
				break;
			}
		}
	}
}
