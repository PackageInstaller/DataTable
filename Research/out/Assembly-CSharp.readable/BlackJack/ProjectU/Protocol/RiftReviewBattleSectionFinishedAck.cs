using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftReviewBattleSectionFinishedAck : IMessage<RiftReviewBattleSectionFinishedAck>, IMessage, IEquatable<RiftReviewBattleSectionFinishedAck>, IDeepCloneable<RiftReviewBattleSectionFinishedAck>
{
	private static readonly MessageParser<RiftReviewBattleSectionFinishedAck> _parser = new MessageParser<RiftReviewBattleSectionFinishedAck>(() => new RiftReviewBattleSectionFinishedAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SectionIdFieldNumber = 2;

	private int SectionId_;

	public const int IsWinFieldNumber = 3;

	private bool IsWin_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	public const int BattleTreasuresFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_BattleTreasures_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> BattleTreasures_ = new RepeatedField<int>();

	public const int AchievementIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_AchievementIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> AchievementIds_ = new RepeatedField<int>();

	public const int TreasureRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_TreasureRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> TreasureRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int AchievementRewardsFieldNumber = 8;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_AchievementRewards_codec = FieldCodec.ForMessage(66u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> AchievementRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int RecordRewardsFieldNumber = 9;

	private static readonly FieldCodec<ProRiftReviewSectionInfo> _repeated_RecordRewards_codec = FieldCodec.ForMessage(74u, ProRiftReviewSectionInfo.Parser);

	private readonly RepeatedField<ProRiftReviewSectionInfo> RecordRewards_ = new RepeatedField<ProRiftReviewSectionInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<RiftReviewBattleSectionFinishedAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReviewReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProRiftReviewSectionInfo> RecordRewards => RecordRewards_;

	[DebuggerNonUserCode]
	public RiftReviewBattleSectionFinishedAck()
	{
	}

	[DebuggerNonUserCode]
	public RiftReviewBattleSectionFinishedAck(RiftReviewBattleSectionFinishedAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SectionId_ = p1.SectionId_;
		IsWin_ = p1.IsWin_;
		Rewards_ = p1.Rewards_.Clone();
		BattleTreasures_ = p1.BattleTreasures_.Clone();
		AchievementIds_ = p1.AchievementIds_.Clone();
		TreasureRewards_ = p1.TreasureRewards_.Clone();
		AchievementRewards_ = p1.AchievementRewards_.Clone();
		RecordRewards_ = p1.RecordRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewBattleSectionFinishedAck Clone()
	{
		return new RiftReviewBattleSectionFinishedAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftReviewBattleSectionFinishedAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewBattleSectionFinishedAck p1)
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
		if (!RecordRewards_.Equals(p1.RecordRewards_))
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
		num ^= Rewards_.GetHashCode();
		num ^= BattleTreasures_.GetHashCode();
		num ^= AchievementIds_.GetHashCode();
		num ^= TreasureRewards_.GetHashCode();
		num ^= AchievementRewards_.GetHashCode();
		num ^= RecordRewards_.GetHashCode();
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
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
		BattleTreasures_.WriteTo(p1, _repeated_BattleTreasures_codec);
		AchievementIds_.WriteTo(p1, _repeated_AchievementIds_codec);
		TreasureRewards_.WriteTo(p1, _repeated_TreasureRewards_codec);
		AchievementRewards_.WriteTo(p1, _repeated_AchievementRewards_codec);
		RecordRewards_.WriteTo(p1, _repeated_RecordRewards_codec);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		num += BattleTreasures_.CalculateSize(_repeated_BattleTreasures_codec);
		num += AchievementIds_.CalculateSize(_repeated_AchievementIds_codec);
		num += TreasureRewards_.CalculateSize(_repeated_TreasureRewards_codec);
		num += AchievementRewards_.CalculateSize(_repeated_AchievementRewards_codec);
		num += RecordRewards_.CalculateSize(_repeated_RecordRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftReviewBattleSectionFinishedAck p1)
	{
		if (p1 != null)
		{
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
			Rewards_.Add(p1.Rewards_);
			BattleTreasures_.Add(p1.BattleTreasures_);
			AchievementIds_.Add(p1.AchievementIds_);
			TreasureRewards_.Add(p1.TreasureRewards_);
			AchievementRewards_.Add(p1.AchievementRewards_);
			RecordRewards_.Add(p1.RecordRewards_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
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
				TreasureRewards_.AddEntriesFrom(p1, _repeated_TreasureRewards_codec);
				break;
			case 66u:
				AchievementRewards_.AddEntriesFrom(p1, _repeated_AchievementRewards_codec);
				break;
			case 74u:
				RecordRewards_.AddEntriesFrom(p1, _repeated_RecordRewards_codec);
				break;
			}
		}
	}
}
