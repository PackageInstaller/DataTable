using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProPlayerDetailInfo : IMessage<ProPlayerDetailInfo>, IMessage, IEquatable<ProPlayerDetailInfo>, IDeepCloneable<ProPlayerDetailInfo>
{
	private static readonly MessageParser<ProPlayerDetailInfo> _parser = new MessageParser<ProPlayerDetailInfo>(() => new ProPlayerDetailInfo());

	private UnknownFieldSet _unknownFields;

	public const int BattlePowerFieldNumber = 1;

	private int BattlePower_;

	public const int MissionAchievementCountFieldNumber = 2;

	private int MissionAchievementCount_;

	public const int RiftStarsFieldNumber = 3;

	private int RiftStars_;

	public const int RiftAchievementCountFieldNumber = 4;

	private int RiftAchievementCount_;

	public const int CharactersFieldNumber = 5;

	private static readonly FieldCodec<ProCharSimplestInfo> _repeated_Characters_codec = FieldCodec.ForMessage(42u, ProCharSimplestInfo.Parser);

	private readonly RepeatedField<ProCharSimplestInfo> Characters_ = new RepeatedField<ProCharSimplestInfo>();

	public const int CardInfoSetFieldNumber = 6;

	private ProBusinessCardInfoSet CardInfoSet_;

	public const int Site2DisplayCharacterMapFieldNumber = 7;

	private static readonly MapField<int, ProCharSimplestInfo>.Codec _map_Site2DisplayCharacterMap_codec = new MapField<int, ProCharSimplestInfo>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForMessage(18u, ProCharSimplestInfo.Parser), 58u);

	private readonly MapField<int, ProCharSimplestInfo> Site2DisplayCharacterMap_ = new MapField<int, ProCharSimplestInfo>();

	public const int PeakArenaInfosFieldNumber = 8;

	private static readonly FieldCodec<ProPeakArenaInfo> _repeated_PeakArenaInfos_codec = FieldCodec.ForMessage(66u, ProPeakArenaInfo.Parser);

	private readonly RepeatedField<ProPeakArenaInfo> PeakArenaInfos_ = new RepeatedField<ProPeakArenaInfo>();

	public const int SelectedPeakArenaIndexFieldNumber = 9;

	private int SelectedPeakArenaIndex_;

	public const int EquipBadgeIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_EquipBadgeIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> EquipBadgeIds_ = new RepeatedField<int>();

	public const int EquipBadgeGainTimeFieldNumber = 11;

	private static readonly FieldCodec<long> _repeated_EquipBadgeGainTime_codec = FieldCodec.ForInt64(90u);

	private readonly RepeatedField<long> EquipBadgeGainTime_ = new RepeatedField<long>();

	public const int PrizeTypeAndCountFieldNumber = 12;

	private static readonly MapField<int, int>.Codec _map_PrizeTypeAndCount_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 98u);

	private readonly MapField<int, int> PrizeTypeAndCount_ = new MapField<int, int>();

	public const int UnlockBadgeCountFieldNumber = 13;

	private int UnlockBadgeCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ProPlayerDetailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int MissionAchievementCount
	{
		get
		{
			return MissionAchievementCount_;
		}
		set
		{
			MissionAchievementCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RiftStars
	{
		get
		{
			return RiftStars_;
		}
		set
		{
			RiftStars_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RiftAchievementCount
	{
		get
		{
			return RiftAchievementCount_;
		}
		set
		{
			RiftAchievementCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimplestInfo> Characters => Characters_;

	[DebuggerNonUserCode]
	public ProBusinessCardInfoSet CardInfoSet
	{
		get
		{
			return CardInfoSet_;
		}
		set
		{
			CardInfoSet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, ProCharSimplestInfo> Site2DisplayCharacterMap => Site2DisplayCharacterMap_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPeakArenaInfo> PeakArenaInfos => PeakArenaInfos_;

	[DebuggerNonUserCode]
	public int SelectedPeakArenaIndex
	{
		get
		{
			return SelectedPeakArenaIndex_;
		}
		set
		{
			SelectedPeakArenaIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EquipBadgeIds => EquipBadgeIds_;

	[DebuggerNonUserCode]
	public RepeatedField<long> EquipBadgeGainTime => EquipBadgeGainTime_;

	[DebuggerNonUserCode]
	public MapField<int, int> PrizeTypeAndCount => PrizeTypeAndCount_;

	[DebuggerNonUserCode]
	public int UnlockBadgeCount
	{
		get
		{
			return UnlockBadgeCount_;
		}
		set
		{
			UnlockBadgeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProPlayerDetailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProPlayerDetailInfo(ProPlayerDetailInfo p1)
		: this()
	{
		BattlePower_ = p1.BattlePower_;
		MissionAchievementCount_ = p1.MissionAchievementCount_;
		RiftStars_ = p1.RiftStars_;
		RiftAchievementCount_ = p1.RiftAchievementCount_;
		Characters_ = p1.Characters_.Clone();
		CardInfoSet_ = ((p1.CardInfoSet_ != null) ? p1.CardInfoSet_.Clone() : null);
		Site2DisplayCharacterMap_ = p1.Site2DisplayCharacterMap_.Clone();
		PeakArenaInfos_ = p1.PeakArenaInfos_.Clone();
		SelectedPeakArenaIndex_ = p1.SelectedPeakArenaIndex_;
		EquipBadgeIds_ = p1.EquipBadgeIds_.Clone();
		EquipBadgeGainTime_ = p1.EquipBadgeGainTime_.Clone();
		PrizeTypeAndCount_ = p1.PrizeTypeAndCount_.Clone();
		UnlockBadgeCount_ = p1.UnlockBadgeCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProPlayerDetailInfo Clone()
	{
		return new ProPlayerDetailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProPlayerDetailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProPlayerDetailInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (MissionAchievementCount != p1.MissionAchievementCount)
		{
			return false;
		}
		if (RiftStars != p1.RiftStars)
		{
			return false;
		}
		if (RiftAchievementCount != p1.RiftAchievementCount)
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (!object.Equals(CardInfoSet, p1.CardInfoSet))
		{
			return false;
		}
		if (!Site2DisplayCharacterMap.Equals(p1.Site2DisplayCharacterMap))
		{
			return false;
		}
		if (!PeakArenaInfos_.Equals(p1.PeakArenaInfos_))
		{
			return false;
		}
		if (SelectedPeakArenaIndex != p1.SelectedPeakArenaIndex)
		{
			return false;
		}
		if (!EquipBadgeIds_.Equals(p1.EquipBadgeIds_))
		{
			return false;
		}
		if (!EquipBadgeGainTime_.Equals(p1.EquipBadgeGainTime_))
		{
			return false;
		}
		if (!PrizeTypeAndCount.Equals(p1.PrizeTypeAndCount))
		{
			return false;
		}
		if (UnlockBadgeCount != p1.UnlockBadgeCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (MissionAchievementCount != 0)
		{
			num ^= MissionAchievementCount.GetHashCode();
		}
		if (RiftStars != 0)
		{
			num ^= RiftStars.GetHashCode();
		}
		if (RiftAchievementCount != 0)
		{
			num ^= RiftAchievementCount.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (CardInfoSet_ != null)
		{
			num ^= CardInfoSet.GetHashCode();
		}
		num ^= Site2DisplayCharacterMap.GetHashCode();
		num ^= PeakArenaInfos_.GetHashCode();
		if (SelectedPeakArenaIndex != 0)
		{
			num ^= SelectedPeakArenaIndex.GetHashCode();
		}
		num ^= EquipBadgeIds_.GetHashCode();
		num ^= EquipBadgeGainTime_.GetHashCode();
		num ^= PrizeTypeAndCount.GetHashCode();
		if (UnlockBadgeCount != 0)
		{
			num ^= UnlockBadgeCount.GetHashCode();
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
		if (BattlePower != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattlePower);
		}
		if (MissionAchievementCount != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(MissionAchievementCount);
		}
		if (RiftStars != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(RiftStars);
		}
		if (RiftAchievementCount != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(RiftAchievementCount);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (CardInfoSet_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(CardInfoSet);
		}
		Site2DisplayCharacterMap_.WriteTo(p1, _map_Site2DisplayCharacterMap_codec);
		PeakArenaInfos_.WriteTo(p1, _repeated_PeakArenaInfos_codec);
		if (SelectedPeakArenaIndex != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SelectedPeakArenaIndex);
		}
		EquipBadgeIds_.WriteTo(p1, _repeated_EquipBadgeIds_codec);
		EquipBadgeGainTime_.WriteTo(p1, _repeated_EquipBadgeGainTime_codec);
		PrizeTypeAndCount_.WriteTo(p1, _map_PrizeTypeAndCount_codec);
		if (UnlockBadgeCount != 0)
		{
			p1.WriteRawTag(104);
			p1.WriteInt32(UnlockBadgeCount);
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
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (MissionAchievementCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MissionAchievementCount);
		}
		if (RiftStars != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftStars);
		}
		if (RiftAchievementCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftAchievementCount);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (CardInfoSet_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CardInfoSet);
		}
		num += Site2DisplayCharacterMap_.CalculateSize(_map_Site2DisplayCharacterMap_codec);
		num += PeakArenaInfos_.CalculateSize(_repeated_PeakArenaInfos_codec);
		if (SelectedPeakArenaIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedPeakArenaIndex);
		}
		num += EquipBadgeIds_.CalculateSize(_repeated_EquipBadgeIds_codec);
		num += EquipBadgeGainTime_.CalculateSize(_repeated_EquipBadgeGainTime_codec);
		num += PrizeTypeAndCount_.CalculateSize(_map_PrizeTypeAndCount_codec);
		if (UnlockBadgeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockBadgeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProPlayerDetailInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		if (p1.MissionAchievementCount != 0)
		{
			MissionAchievementCount = p1.MissionAchievementCount;
		}
		if (p1.RiftStars != 0)
		{
			RiftStars = p1.RiftStars;
		}
		if (p1.RiftAchievementCount != 0)
		{
			RiftAchievementCount = p1.RiftAchievementCount;
		}
		Characters_.Add(p1.Characters_);
		if (p1.CardInfoSet_ != null)
		{
			if (CardInfoSet_ == null)
			{
				CardInfoSet_ = new ProBusinessCardInfoSet();
			}
			CardInfoSet.MergeFrom(p1.CardInfoSet);
		}
		Site2DisplayCharacterMap_.Add(p1.Site2DisplayCharacterMap_);
		PeakArenaInfos_.Add(p1.PeakArenaInfos_);
		if (p1.SelectedPeakArenaIndex != 0)
		{
			SelectedPeakArenaIndex = p1.SelectedPeakArenaIndex;
		}
		EquipBadgeIds_.Add(p1.EquipBadgeIds_);
		EquipBadgeGainTime_.Add(p1.EquipBadgeGainTime_);
		PrizeTypeAndCount_.Add(p1.PrizeTypeAndCount_);
		if (p1.UnlockBadgeCount != 0)
		{
			UnlockBadgeCount = p1.UnlockBadgeCount;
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
				BattlePower = p1.ReadInt32();
				break;
			case 16u:
				MissionAchievementCount = p1.ReadInt32();
				break;
			case 24u:
				RiftStars = p1.ReadInt32();
				break;
			case 32u:
				RiftAchievementCount = p1.ReadInt32();
				break;
			case 42u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 50u:
				if (CardInfoSet_ == null)
				{
					CardInfoSet_ = new ProBusinessCardInfoSet();
				}
				p1.ReadMessage(CardInfoSet_);
				break;
			case 58u:
				Site2DisplayCharacterMap_.AddEntriesFrom(p1, _map_Site2DisplayCharacterMap_codec);
				break;
			case 66u:
				PeakArenaInfos_.AddEntriesFrom(p1, _repeated_PeakArenaInfos_codec);
				break;
			case 72u:
				SelectedPeakArenaIndex = p1.ReadInt32();
				break;
			case 80u:
			case 82u:
				EquipBadgeIds_.AddEntriesFrom(p1, _repeated_EquipBadgeIds_codec);
				break;
			case 88u:
			case 90u:
				EquipBadgeGainTime_.AddEntriesFrom(p1, _repeated_EquipBadgeGainTime_codec);
				break;
			case 98u:
				PrizeTypeAndCount_.AddEntriesFrom(p1, _map_PrizeTypeAndCount_codec);
				break;
			case 104u:
				UnlockBadgeCount = p1.ReadInt32();
				break;
			}
		}
	}
}
